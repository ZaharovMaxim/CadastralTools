Option Strict On

Imports NetTopologySuite.Algorithm
Imports NetTopologySuite.Geometries
Imports NetTopologySuite.LinearReferencing
Imports NetTopologySuite.Operation.Buffer

Partial Public Class FuncNetTopologySuite
    ''' <summary>Строит единую полосу. Плюс — влево по ходу линии, на замкнутом контуре — наружу.
    ''' Ноль сегментов означает прямые торцы или угловые сопряжения.</summary>
    Public Shared Function CreateOffsetBufferZone(source As LineString, width As Double, offset As Double,
                                                 Optional endCapSegments As Integer = 0,
                                                 Optional startPoint As Coordinate = Nothing,
                                                 Optional endPoint As Coordinate = Nothing,
                                                 Optional throughPoint As Coordinate = Nothing,
                                                 Optional cornerSegments As Integer = 0) As Polygon
        If source Is Nothing OrElse source.IsEmpty OrElse source.Length <= 0 Then
            Throw New ArgumentException("У полилинии нет участков ненулевой длины.")
        End If
        If Not (width > 0 AndAlso width < Double.PositiveInfinity AndAlso Math.Abs(offset) < width / 2) Then
            Throw New ArgumentException("Ширина должна быть положительной, а модуль смещения — меньше половины ширины зоны.")
        End If
        If endCapSegments < 0 OrElse endCapSegments = 1 OrElse endCapSegments > 128 OrElse
            cornerSegments < 0 OrElse cornerSegments > 64 Then Throw New ArgumentException("Недопустимое число сегментов.")
        If (startPoint Is Nothing) <> (endPoint Is Nothing) Then Throw New ArgumentException("Укажите обе границы участка.")

        Dim line = RemoveDuplicateVertices(source, 0.000000001)
        If line.IsClosed AndAlso (line.NumPoints < 4 OrElse Not line.IsSimple) Then
            Throw New ArgumentException("Замкнутый контур вырожден или имеет самопересечения.")
        End If
        Dim options As New BufferParameters With {
            .QuadrantSegments = Math.Max(1, cornerSegments),
            .JoinStyle = If(cornerSegments = 0, JoinStyle.Mitre, JoinStyle.Round),
            .EndCapStyle = EndCapStyle.Flat, .SimplifyFactor = 0}
        Dim result As Geometry
        If line.IsClosed AndAlso startPoint Is Nothing Then
            Dim area = line.Factory.CreatePolygon(line.Coordinates)
            If Not area.IsValid OrElse area.Area <= 0 Then Throw New ArgumentException("Некорректный контур полилинии.")
            Dim outer = New BufferOp(area, options).GetResultGeometry(width / 2 + offset)
            Dim inner = New BufferOp(area, options).GetResultGeometry(offset - width / 2)
            result = If(inner.IsEmpty, outer, outer.Difference(inner))
        Else
            Dim tools As New FuncNetTopologySuite()
            If startPoint IsNot Nothing Then
                ' На участке кольца сохраняем прежний смысл знака смещения при любом направлении обхода.
                If line.IsClosed AndAlso Orientation.IsCCW(line.CoordinateSequence) Then offset = -offset
                line = tools.ExtractLineSection(line, startPoint, endPoint, throughPoint)
            End If
            options.IsSingleSided = True
            Dim leftSide = TryCast(New BufferOp(line, options).GetResultGeometry(width / 2 + offset), Polygon)
            Dim rightSide = TryCast(New BufferOp(line, options).GetResultGeometry(offset - width / 2), Polygon)
            If leftSide Is Nothing OrElse rightSide Is Nothing Then Throw New InvalidOperationException("Не удалось построить стороны зоны.")
            result = tools.UnionTwoPolygons(leftSide, rightSide)
            If result Is Nothing Then Throw New InvalidOperationException("Не удалось объединить стороны зоны.")
            If endCapSegments > 0 Then
                result = result.Union(CreateBufferEndCap(line, True, width / 2, offset, endCapSegments))
                result = result.Union(CreateBufferEndCap(line, False, width / 2, offset, endCapSegments))
            End If
        End If
        Dim zone = TryCast(result, Polygon)
        If zone Is Nothing OrElse zone.IsEmpty OrElse Not zone.IsValid Then
            Throw New InvalidOperationException("Зона не образует единый корректный полигон. Проверьте ширину и геометрию полилинии.")
        End If
        Return zone
    End Function

    ''' <summary>Проецирует точки и вырезает участок по ходу исходной линии, включая переход через начало кольца.</summary>
    Public Function ExtractLineSection(line As LineString, startPoint As Coordinate, endPoint As Coordinate,
                                       Optional throughPoint As Coordinate = Nothing) As LineString
        Const tolerance As Double = 0.000001
        Dim first = GetDistAtPoint(line, startPoint)
        Dim last = GetDistAtPoint(line, endPoint)
        Dim low = Math.Min(first, last)
        Dim high = Math.Max(first, last)
        If high - low <= tolerance OrElse (line.IsClosed AndAlso line.Length - high + low <= tolerance) Then
            Throw New ArgumentException("Границы участка совпадают после проекции на полилинию.")
        End If
        Dim indexed As New LengthIndexedLine(line)
        If line.IsClosed Then
            If throughPoint Is Nothing Then Throw New ArgumentException("Укажите точку на нужной части контура.")
            Dim via = GetDistAtPoint(line, throughPoint)
            If Math.Abs(via - low) <= tolerance OrElse Math.Abs(via - high) <= tolerance OrElse
                line.Length - Math.Abs(via - low) <= tolerance OrElse line.Length - Math.Abs(via - high) <= tolerance Then
                Throw New ArgumentException("Третья точка должна находиться между границами участка.")
            End If
            If via < low OrElse via > high Then
                Dim vertices As New CoordinateList()
                If high < line.Length Then vertices.Add(indexed.ExtractLine(high, line.Length).Coordinates, False)
                If low > 0 Then vertices.Add(indexed.ExtractLine(0, low).Coordinates, False)
                Return line.Factory.CreateLineString(vertices.ToCoordinateArray())
            End If
        End If
        Return DirectCast(indexed.ExtractLine(low, high), LineString)
    End Function

    ''' <summary>Полукруг из прямых отрезков. Центр смещается относительно конца осевой линии.</summary>
    Private Shared Function CreateBufferEndCap(line As LineString, atStart As Boolean, radius As Double,
                                               offset As Double, segments As Integer) As Polygon
        Dim index = If(atStart, 0, line.NumPoints - 1)
        Dim tip = line.GetCoordinateN(index)
        Dim adjacent = line.GetCoordinateN(If(atStart, 1, index - 1))
        Dim length = tip.Distance(adjacent)
        Dim dx = (tip.X - adjacent.X) / length
        Dim dy = (tip.Y - adjacent.Y) / length
        Dim nx = If(atStart, dy, -dy)
        Dim ny = If(atStart, -dx, dx)
        Dim points(segments + 2) As Coordinate
        For i As Integer = 0 To segments
            Dim angle = Math.PI * i / segments
            Dim side = offset + radius * Math.Cos(angle)
            Dim forward = If(i = 0 OrElse i = segments, 0.0, radius * Math.Sin(angle))
            points(i) = New Coordinate(tip.X + nx * side + dx * forward, tip.Y + ny * side + dy * forward)
        Next
        points(segments + 1) = tip
        points(segments + 2) = points(0)
        Return line.Factory.CreatePolygon(points)
    End Function

    ' Собирает площадную зону по внешнему контуру и связанным с ним островкам.
    Public Shared Function BuildZonePolygon(shell As LineString, holes As IEnumerable(Of LineString)) As Polygon
        Dim inner As New List(Of LinearRing)
        For Each hole In holes
            inner.Add(ZoneRing(hole))
        Next
        Dim result = shell.Factory.CreatePolygon(ZoneRing(shell), inner.ToArray())
        CheckZone(result)
        Return result
    End Function

    Private Shared Function ZoneRing(line As LineString) As LinearRing
        If line Is Nothing OrElse Not line.IsClosed OrElse line.NumPoints < 4 Then
            Throw New ArgumentException("Для границы зоны требуется замкнутая полилиния минимум с тремя вершинами.")
        End If
        Return line.Factory.CreateLinearRing(line.Coordinates)
    End Function

    Private Shared Sub CheckZone(zone As Polygon)
        If zone Is Nothing OrElse zone.IsEmpty OrElse Not zone.IsValid OrElse Not (zone.Area > 0) Then
            Throw New ArgumentException("Некорректная зона. Проверьте самопересечения границы и расположение островков.")
        End If
    End Sub

    ' Сначала выбираем часть, сохраняющую исходный объект. При разрезе по центру берём наибольшую.
    Private Shared Function OrderZoneParts(source As Polygon, parts As List(Of Polygon)) As List(Of Polygon)
        For Each part In parts
            CheckZone(part)
        Next
        If parts.Count < 2 Then Return parts
        Dim center = source.Centroid
        Return parts.OrderByDescending(Function(part) part.Contains(center)).
            ThenByDescending(Function(part) part.Area).
            ThenBy(Function(part) part.EnvelopeInternal.MinX).
            ThenBy(Function(part) part.EnvelopeInternal.MinY).ToList()
    End Function

    ' Объединение выполняется для всей выборки, включая цепочки пересечений и раздельные контуры.
    Public Function CombineBufferZones(zones As IList(Of Polygon)) As List(Of Polygon)
        If zones Is Nothing OrElse zones.Count = 0 Then Throw New ArgumentException("Не выбраны зоны.")
        For Each zone In zones
            CheckZone(zone)
        Next
        Dim parts = UnionSeparate(zones)
        If parts.Count = 0 Then Throw New InvalidOperationException("Не удалось объединить зоны.")
        Return OrderZoneParts(zones(0), parts)
    End Function

    ' Для касания возвращает исходный объект, для полного покрытия — пустой список.
    Public Function SubtractBufferZone(source As Polygon, cutter As Polygon) As List(Of Polygon)
        CheckZone(source)
        CheckZone(cutter)
        If source.Disjoint(cutter) OrElse source.Touches(cutter) Then Return New List(Of Polygon) From {source}
        Dim parts = GetPolygonsOutsidePoly1(cutter, source)
        If parts.Count = 0 AndAlso Not cutter.Covers(source) Then
            Throw New InvalidOperationException("Не удалось определить остаток зоны.")
        End If
        Return OrderZoneParts(source, parts)
    End Function

    ' Разбивает границы по пересечениям с линией. Из полученных граней исключает островки и внешние области.
    Public Shared Function SplitBufferZone(source As Polygon, cutter As LineString) As List(Of Polygon)
        CheckZone(source)
        If cutter Is Nothing OrElse cutter.IsEmpty OrElse cutter.Length <= 0 Then Throw New ArgumentException("Режущая линия пуста.")
        Dim faces As New NetTopologySuite.Operation.Polygonize.Polygonizer()
        faces.Add(source.Boundary.Union(cutter))
        Dim parts As New List(Of Polygon)
        For Each face As Geometry In faces.GetPolygons()
            Dim part = DirectCast(face, Polygon)
            If source.Contains(part.InteriorPoint) Then parts.Add(part)
        Next
        Dim errorArea = Math.Abs(parts.Sum(Function(part) part.Area) - source.Area)
        If errorArea > Math.Max(0.000001, source.Area * 0.00000001) Then
            Throw New InvalidOperationException("После разреза изменилась суммарная площадь зоны.")
        End If
        If parts.Count < 2 Then Throw New ArgumentException("Линия не разделяет зону на части.")
        Return OrderZoneParts(source, parts)
    End Function

    ' Заменяет участок между проекциями двух точек отрезком. Направление выбора точек несущественно.
    ' ringIndex = -1 для внешнего контура, 0 и далее для островков.
    Public Shared Function DeleteZoneVertices(source As Polygon, first As Coordinate, last As Coordinate,
                                               Optional ringIndex As Integer = -1) As Polygon
        CheckZone(source)
        Dim ring = If(ringIndex < 0, source.ExteriorRing, source.GetInteriorRingN(ringIndex))
        Dim indexed As New LengthIndexedLine(ring)
        Dim a = indexed.Project(first)
        Dim b = indexed.Project(last)
        Dim low = Math.Min(a, b)
        Dim high = Math.Max(a, b)
        Const tolerance As Double = 0.01
        If high - low <= tolerance OrElse ring.Length - high + low <= tolerance Then
            Throw New ArgumentException("Границы участка совпадают.")
        End If
        Dim chainage As Double = 0
        Dim removed As Boolean = False
        Dim coords = ring.Coordinates
        Dim kept As New CoordinateList()
        Dim startPoint = indexed.ExtractPoint(low)
        Dim endPoint = indexed.ExtractPoint(high)
        For i As Integer = 0 To coords.Length - 1
            If i > 0 Then chainage += coords(i - 1).Distance(coords(i))
            If chainage <= low + tolerance Then
                kept.Add(coords(i), False)
            ElseIf chainage >= high - tolerance Then
                If Not removed Then Throw New ArgumentException("Между указанными точками нет вершин.")
                If kept(kept.Count - 1).Distance(startPoint) > tolerance Then kept.Add(startPoint, False)
                If coords(i).Distance(endPoint) > tolerance Then kept.Add(endPoint, False)
                For j As Integer = i To coords.Length - 1
                    kept.Add(coords(j), False)
                Next
                Exit For
            Else
                removed = True
            End If
        Next
        If kept.Count < 4 Then Throw New ArgumentException("После удаления останется меньше трёх вершин.")
        Dim replacement = source.Factory.CreateLinearRing(kept.ToCoordinateArray())
        Dim holes = source.InteriorRings.Cast(Of LinearRing)().ToArray()
        Dim shell = DirectCast(source.ExteriorRing, LinearRing)
        If ringIndex < 0 Then
            shell = replacement
        Else
            holes(ringIndex) = replacement
        End If
        Dim result = source.Factory.CreatePolygon(shell, holes)
        CheckZone(result)
        Return result
    End Function
End Class

' Значения PROJECT_ZONA и StructureElement формируются вместе до записи в DWG.
Public Class BufferZoneData
    Public Const TableName As String = "PROJECT_ZONA"
    Public Const IslandTable As String = "CADASTRAL_OSTROV"
    Public ReadOnly Element As StructureElement
    Public ReadOnly Values As Dictionary(Of String, String)

    Public Sub New(original As StructureElement, properties As IDictionary(Of String, String))
        Element = If(original, New StructureElement With {
            .NameClassObject = StructureElement.classObject.TERRITORIAL_PLANNING,
            .NameTypeObject = StructureElement.nameObject.ProjectSpecialZona,
            .TypeGeometry = StructureElement.typeGeometryObject.polygon,
            .TableObject = "ЗОУИТ"})
        Values = New Dictionary(Of String, String)(properties, StringComparer.OrdinalIgnoreCase)
        ' В старых чертежах часть полей могла сохраниться только в XRecord.
        Dim saved = JsonValidator.DeserializeJsonToDictionary(Element.KeyParameter)
        For Each field In {"ConditionalNumber", "Document", "Patronymic", "KeyParameter"}
            If Not Values.ContainsKey(field) AndAlso saved.ContainsKey(field) Then Values(field) = Convert.ToString(saved(field))
        Next
        If Not Values.ContainsKey("LABEL") Then
            Values("LABEL") = If(String.IsNullOrWhiteSpace(Element.Label), "Зона с особыми условиями использования территории", Element.Label)
        End If
        If original Is Nothing Then Element.Description = Values("LABEL")
        If Not Values.ContainsKey("NOTE") Then Values("NOTE") = If(Element.Note, "")
        If Not Values.ContainsKey("GLOBALID") Then Values("GLOBALID") = If(Element.IdStructure, "")
        If Not Values.ContainsKey("LOCALID") Then Values("LOCALID") = If(Element.IdElement, "")
        If Not Values.ContainsKey("ConditionalNumber") OrElse String.IsNullOrWhiteSpace(Values("ConditionalNumber")) Then Values("ConditionalNumber") = "1"
    End Sub

    ' Номера невыбранных контуров группы остаются занятыми. Новые части получают номера после них.
    Public Function MakeParts(count As Integer, keepOriginal As Boolean, occupied As ISet(Of Integer)) As List(Of BufferZoneData)
        Dim result As New List(Of BufferZoneData)
        If count = 0 Then Return result
        Dim number = Values("ConditionalNumber").Trim()
        Dim baseNumber = System.Text.RegularExpressions.Regex.Replace(number, "\(\d+\)$", "").Trim()
        If baseNumber.Length = 0 Then Throw New ArgumentException("Не задан условный номер зоны.")
        Dim grouped = count > 1 OrElse occupied.Count > 0
        Dim groupId = If(grouped AndAlso keepOriginal, Values("GLOBALID"), "")
        If grouped AndAlso String.IsNullOrWhiteSpace(groupId) Then groupId = Guid.NewGuid().ToString()
        Dim lastSuffix = If(occupied.Count = 0, 0, occupied.Max())
        For index As Integer = 0 To count - 1
            Dim fields As New Dictionary(Of String, String)(Values, StringComparer.OrdinalIgnoreCase)
            Dim localId = If(index = 0 AndAlso keepOriginal, Values("LOCALID"), "")
            If String.IsNullOrWhiteSpace(localId) Then localId = Guid.NewGuid().ToString()
            fields("LOCALID") = localId
            fields("GLOBALID") = groupId
            fields("ConditionalNumber") = baseNumber
            If grouped Then
                Dim suffix = If(index = 0 AndAlso occupied.Count > 0, DataFormatting.GetNumberInParenthesis(number), 0)
                If suffix <= 0 OrElse occupied.Contains(suffix) Then suffix = lastSuffix + 1
                lastSuffix = Math.Max(lastSuffix, suffix)
                occupied.Add(suffix)
                fields("ConditionalNumber") = baseNumber & "(" & suffix.ToString() & ")"
            End If
            Dim parameters = JsonValidator.DeserializeJsonToDictionary(Element.KeyParameter)
            For Each pair In fields
                Select Case pair.Key.ToUpperInvariant()
                    Case "LABEL", "GLOBALID", "LOCALID", "NOTE", "IDRNG"
                        parameters.Remove(pair.Key)
                    Case Else
                        parameters(pair.Key) = pair.Value
                End Select
            Next
            Dim data As New StructureElement With {
                .NameClassObject = Element.NameClassObject, .NameTypeObject = Element.NameTypeObject,
                .TableObject = Element.TableObject, .TablePS = TableName, .TypeGeometry = StructureElement.typeGeometryObject.polygon,
                .Label = fields("LABEL"), .Description = If(Element.Description, fields("LABEL")), .Note = fields("NOTE"),
                .IdStructure = groupId, .IdElement = localId,
                .KeyParameter = Newtonsoft.Json.JsonConvert.SerializeObject(parameters)}
            result.Add(New BufferZoneData(data, fields))
        Next
        Return result
    End Function

    Public Function IslandProperties(index As Integer) As Dictionary(Of String, String)
        Return New Dictionary(Of String, String) From {
            {"LABEL", "Внутренний островок"},
            {"ConditionalNumber", index.ToString()},
            {"ParentNameType", StructureElement.GetEnumNameByValue(GetType(StructureElement.nameObject), Element.NameTypeObject)},
            {"ParentNumber", Values("ConditionalNumber")},
            {"IDKOUNTER", Element.IdElement},
            {"LOCALID", Guid.NewGuid().ToString()}}
    End Function
End Class
