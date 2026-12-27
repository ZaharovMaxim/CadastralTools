Option Strict On

Imports NetTopologySuite.Geometries
Imports NetTopologySuite.Algorithm
Imports NetTopologySuite.Operation.Buffer

''' <summary>Построение буферных зон и обработка свойств контуров независимо от САПР.</summary>
Public Class BufferZones
    ''' <summary>
    ''' Строит полосы по осям и объединяет перекрытия. Параметры участка применимы только к одной оси.
    ''' </summary>
    Public Shared Function CreateZones(lines As IList(Of LineString), width As Double, offset As Double,
                                       Optional endCapSegments As Integer = 0,
                                       Optional startPoint As Coordinate = Nothing,
                                       Optional endPoint As Coordinate = Nothing,
                                       Optional throughPoint As Coordinate = Nothing,
                                       Optional cornerSegments As Integer = 0) As List(Of Polygon)
        If lines Is Nothing OrElse lines.Count = 0 Then Throw New ArgumentException("Не выбраны исходные линии.")
        If lines.Count > 1 AndAlso (startPoint IsNot Nothing OrElse endPoint IsNot Nothing OrElse throughPoint IsNot Nothing) Then
            Throw New ArgumentException("Участок между точками можно выбрать только для одной линии.")
        End If
        Dim buffers As New List(Of Polygon)(lines.Count)
        For Each line In lines
            buffers.Add(FuncNetTopologySuite.CreateOffsetBufferZone(line, width, offset, endCapSegments,
                                                                   startPoint, endPoint, throughPoint, cornerSegments))
        Next
        Return New FuncNetTopologySuite().CombineBufferZones(buffers)
    End Function

    ''' <summary>
    ''' По щелчку выбирает одно из расстояний формы. Плюс означает влево по ходу линии
    ''' или наружу для замкнутого контура. Ноль означает, что сторону нужно указать повторно.
    ''' </summary>
    Public Shared Function GetOffsetDistance(line As LineString, point As Coordinate,
                                             width As Double, shift As Double) As Double
        Const tolerance As Double = 0.000001
        If line Is Nothing OrElse line.IsEmpty OrElse line.Length <= tolerance Then
            Throw New ArgumentException("У полилинии нет длины.")
        End If
        If point Is Nothing Then Throw New ArgumentNullException(NameOf(point))
        Dim half = width / 2
        If Not (half > Math.Abs(shift) AndAlso half < Double.PositiveInfinity) Then
            Throw New ArgumentException("Проверьте ширину и смещение оси зоны.")
        End If

        If line.IsClosed Then
            Dim area = FuncNetTopologySuite.BuildZonePolygon(line, Array.Empty(Of LineString)())
            Dim picked = line.Factory.CreatePoint(point)
            If line.IsWithinDistance(picked, tolerance) Then Return 0
            Return If(area.Contains(picked), shift - half, shift + half)
        End If

        Dim nearest = Double.PositiveInfinity
        Dim side As Integer = 0
        For i As Integer = 1 To line.NumPoints - 1
            Dim segment As New LineSegment(line.GetCoordinateN(i - 1), line.GetCoordinateN(i))
            If segment.Length <= tolerance Then Continue For
            Dim distance = segment.Distance(point)
            If distance <= tolerance Then Return 0
            If distance < nearest - tolerance Then
                nearest = distance
                side = segment.OrientationIndex(point)
            ElseIf Math.Abs(distance - nearest) <= tolerance AndAlso side <> segment.OrientationIndex(point) Then
                ' На равном расстоянии от разнонаправленных сторон нельзя однозначно выбрать сторону.
                side = 0
            End If
        Next
        If side = 0 Then Return 0
        Return If(side > 0, shift + half, shift - half)
    End Function

    ''' <summary>Смещает всю указанную ось в одну сторону без торцов и обратной границы.</summary>
    Public Shared Function CreateOffsetLine(source As LineString, distance As Double,
                                            Optional cornerSegments As Integer = 0) As LineString
        If source Is Nothing OrElse source.IsEmpty OrElse source.Length <= 0 Then
            Throw New ArgumentException("У полилинии нет длины.")
        End If
        If distance = 0 OrElse Double.IsNaN(distance) OrElse Double.IsInfinity(distance) Then
            Throw New ArgumentException("Задайте ненулевое расстояние смещения.")
        End If
        If cornerSegments < 0 OrElse cornerSegments > 64 Then Throw New ArgumentOutOfRangeException(NameOf(cornerSegments))
        Dim line = FuncNetTopologySuite.RemoveDuplicateVertices(source, 0.000000001)
        Dim options As New BufferParameters With {
            .QuadrantSegments = Math.Max(1, cornerSegments), .SimplifyFactor = 0,
            .JoinStyle = If(cornerSegments = 0, JoinStyle.Mitre, JoinStyle.Round)}
        Dim result As LineString
        If line.IsClosed Then
            ' Знак смещения замкнутого контура не зависит от порядка обхода вершин.
            Dim area = FuncNetTopologySuite.BuildZonePolygon(line, Array.Empty(Of LineString)())
            Dim shifted = TryCast(New BufferOp(area, options).GetResultGeometry(distance), Polygon)
            If shifted Is Nothing OrElse shifted.IsEmpty OrElse shifted.NumInteriorRings <> 0 Then
                Throw New InvalidOperationException("Смещение не даёт один замкнутый контур. Уменьшите расстояние.")
            End If
            result = shifted.ExteriorRing
            If Orientation.IsCCW(result.CoordinateSequence) <> Orientation.IsCCW(line.CoordinateSequence) Then
                result = line.Factory.CreateLineString(result.Coordinates.Reverse().ToArray())
            End If
        Else
            result = TryCast(New OffsetCurve(line, distance, options).GetCurve(), LineString)
            ' OffsetCurve строит минимум 8 отрезков на четверть окружности. Для простых сопряжений
            ' восстанавливаем заданную разбивку, если при отсечении петель концы не изменились.
            If cornerSegments > 0 AndAlso cornerSegments < 8 AndAlso result IsNot Nothing AndAlso Not result.IsEmpty Then
                Dim raw = line.Factory.CreateLineString(OffsetCurve.RawOffset(line, distance, options))
                If raw.IsSimple AndAlso Not raw.IsEmpty AndAlso raw.StartPoint.EqualsExact(result.StartPoint, 0.000001) AndAlso
                    raw.EndPoint.EqualsExact(result.EndPoint, 0.000001) Then result = raw
            End If
        End If
        If result Is Nothing OrElse result.IsEmpty OrElse result.Length <= 0 OrElse
            result.IsClosed <> line.IsClosed OrElse Not result.IsSimple Then
            Throw New InvalidOperationException("Не удалось построить одну подобную линию. Проверьте расстояние и повороты полилинии.")
        End If
        Return result
    End Function

    ''' <summary>
    ''' Объединяет все выбранные полигоны. Оставляет только части, содержащие хотя бы один
    ''' контур с тем же набором таблиц, что у первого. Отдельно лежащие чужие контуры не дублирует.
    ''' </summary>
    ''' <param name="areas">Все полигоны в порядке выбора.</param>
    ''' <param name="matching">Первый полигон и остальные с таким же набором таблиц.</param>
    Public Shared Function MergeZones(areas As IList(Of Polygon), matching As IList(Of Polygon)) As List(Of Polygon)
        If matching Is Nothing OrElse matching.Count = 0 Then Throw New ArgumentException("Не задан основной контур.")
        Dim parts = New FuncNetTopologySuite().CombineBufferZones(areas)
        If matching.Count = areas.Count Then Return parts

        ' Внутренняя точка лежит в своём полигоне даже для вогнутых границ с островками.
        Dim anchors = matching.Select(Function(area) area.InteriorPoint).ToList()
        parts = parts.Where(Function(part) anchors.Any(Function(pt) part.Covers(pt))).
            OrderByDescending(Function(part) part.Covers(anchors(0))).ToList()
        If anchors.Any(Function(pt) Not parts.Any(Function(part) part.Covers(pt))) Then
            Throw New InvalidOperationException("В результате объединения отсутствует один из выбранных контуров.")
        End If
        Return parts
    End Function

    ''' <summary>Имена и исходные типы полей одной таблицы контура.</summary>
    Public Class PropertyTable
        Public ReadOnly Name As String
        Public ReadOnly Fields As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

        Public Sub New(tableName As String)
            Name = tableName
        End Sub

        Protected Shared Function IsIdentifier(key As String) As Boolean
            Select Case key.ToUpperInvariant()
                Case "LOCALID", "GLOBALID", "IDRNG", "CONDITIONALNUMBER", "IDKOUNTER"
                    Return True
            End Select
            Return False
        End Function

        Friend Function TextFields() As Dictionary(Of String, String)
            Dim result As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each pair In Fields
                If IsIdentifier(pair.Key) AndAlso Not TypeOf pair.Value Is String Then Continue For
                result(pair.Key) = Convert.ToString(pair.Value)
            Next
            Return result
        End Function

        ''' <summary>Заменяет LOCALID во всех таблицах, а номер и связь только в основной таблице.</summary>
        Public Function PartValue(field As KeyValuePair(Of String, Object), part As BufferZoneData) As Object
            If Not TypeOf field.Value Is String Then Return field.Value
            If String.Equals(field.Key, "LOCALID", StringComparison.OrdinalIgnoreCase) Then Return part.LocalId
            If String.Equals(Name, part.PropertyTable, StringComparison.OrdinalIgnoreCase) Then
                If String.Equals(field.Key, part.GroupField, StringComparison.OrdinalIgnoreCase) Then Return part.GroupId
                If String.Equals(field.Key, "ConditionalNumber", StringComparison.OrdinalIgnoreCase) Then Return part.Number
            End If
            Return field.Value
        End Function
    End Class

    ''' <summary>
    ''' Выбирает основную таблицу по имени из StructureElement или по LOCALID.
    ''' Если таблиц нет, восстанавливает текстовые поля из сохранённых параметров объекта.
    ''' </summary>
    Public Shared Function ResolveContourData(record As StructureElement, tables As IEnumerable(Of PropertyTable)) As BufferZoneData
        Dim name = If(record Is Nothing, "", If(record.TablePS, ""))
        Dim main = tables.FirstOrDefault(Function(item) String.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
        If main Is Nothing AndAlso record IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(record.IdElement) Then
            main = tables.FirstOrDefault(Function(item) item.Fields.ContainsKey("LOCALID") AndAlso
                String.Equals(TryCast(item.Fields("LOCALID"), String), record.IdElement, StringComparison.OrdinalIgnoreCase))
        End If
        If main Is Nothing Then main = tables.FirstOrDefault(Function(item) String.Equals(item.Name, BufferZoneData.TableName, StringComparison.OrdinalIgnoreCase))
        If main Is Nothing Then main = tables.FirstOrDefault(Function(item) item.Fields.ContainsKey("LOCALID"))
        If main Is Nothing Then main = tables.FirstOrDefault()
        If main IsNot Nothing Then Return New BufferZoneData(record, main.TextFields(), main.Name)

        Dim values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        If record IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(name) Then
            For Each pair In JsonValidator.DeserializeJsonToDictionary(record.KeyParameter)
                If TypeOf pair.Value Is String Then values(pair.Key) = CStr(pair.Value)
            Next
        End If
        Return New BufferZoneData(record, values, name)
    End Function
End Class
