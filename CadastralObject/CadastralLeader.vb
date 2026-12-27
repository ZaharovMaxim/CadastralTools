Imports System.Text.RegularExpressions
Imports System.Linq
Imports CadastralTools.StructureElement
Imports NetTopologySuite.Geometries

Public Class CadastralLeader
    'сформировать данные выноски по родительскому объекту
    Public Shared Function createLeaderXData(ByVal parentObject As StructureElement, ByVal deskLeader As String, ByVal mask As String, ByVal templateFileXML As String) As StructureElement
        Dim dataLeader As StructureElement = Nothing
        If IsNothing(parentObject) = False Then
            If IsNothing(deskLeader) = True Then
                deskLeader = ""
            End If
            dataLeader = New StructureElement()
            dataLeader.Label = parentObject.Label
            dataLeader.NameClassObject = parentObject.NameClassObject
            dataLeader.TypeGeometry = StructureElement.typeGeometryObject.leader
            dataLeader.TableObject = parentObject.TableObject
            dataLeader.NameTypeObject = StructureElement.nameObject.ProjectLeader
            dataLeader.Description = deskLeader
            dataLeader.IdStructure = parentObject.IdElement
            dataLeader.IdElement = Guid.NewGuid().ToString()
            dataLeader.TablePS = "PROJECT_LABEL"
            Dim result As New Dictionary(Of String, String)
            Dim arrayProperties As String(,) = New String(0, 0) {}
            Dim boolFindTablePS As Boolean = TemplateXML.FuncReadTablePSToXML(templateFileXML, dataLeader.TablePS, arrayProperties)
            If arrayProperties.Length > 0 Then
                For i As Integer = 0 To arrayProperties.GetUpperBound(1)
                    Dim nameField As String = arrayProperties(0, i)
                    If IsNothing(nameField) = False Then
                        If nameField.Trim.Length > 0 Then
                            If nameField = "MASK" Then
                                result.Add(nameField, mask)
                            ElseIf nameField = "ParentName" Then
                                result.Add(nameField, parentObject.Description)
                            End If
                        End If
                    End If
                Next i
            End If
            Dim keyParameter As String = JsonValidator.convertDictionaryToJson(result)
            dataLeader.KeyParameter = keyParameter
        End If
        Return dataLeader
    End Function
    '===============================================================================================================================
    'получить точки расположения выноски для объекта
    Public Shared Function getPositionLeader(ByVal objectTopology As Geometry, Optional ByVal lenght As Double = 0) As List(Of Point)
        Dim result As New List(Of Point)
        If objectTopology Is Nothing OrElse objectTopology.IsEmpty Then Return result
        If TypeOf objectTopology Is MultiLineString Then
            Dim topology As New FuncNetTopologySuite()
            objectTopology = topology.GetLongestLineString(DirectCast(objectTopology, MultiLineString))
        End If
        If objectTopology IsNot Nothing Then
            Dim cadastralNetSuit As FuncNetTopologySuite = New FuncNetTopologySuite()
            Dim firstLeaderPoint As Point = Nothing
            Dim secondLederPoint As Point = Nothing
            If TypeOf objectTopology Is Polygon Then
                Dim polygon As Polygon = objectTopology
                firstLeaderPoint = cadastralNetSuit.GetInteriorPoint(polygon)
                Dim boundaryObject As Geometry = objectTopology.Boundary
                secondLederPoint = New Point(boundaryObject.EnvelopeInternal.MaxX, boundaryObject.EnvelopeInternal.MaxY)
            ElseIf TypeOf objectTopology Is LineString Then
                Dim polygon As LineString = objectTopology
                firstLeaderPoint = FuncNetTopologySuite.GetMidPointLineString(polygon)
                If lenght = 0 Then
                    lenght = polygon.Length / 2
                End If
                Dim angle As Double = FuncNetTopologySuite.GetMidPointDirection(polygon)
                Dim tempAngle As Double = MathFunction.DegreesToRadians(45)
                angle = angle + tempAngle
                If angle >= Math.PI * 2 Then
                    angle = angle - Math.PI * 2
                End If
                secondLederPoint = MathFunction.getPolarCoordinates(firstLeaderPoint, angle, lenght)
            ElseIf TypeOf objectTopology Is Point Then
                firstLeaderPoint = objectTopology
                Dim Angle As Double = MathFunction.DegreesToRadians(45)
                If lenght = 0 Then
                    lenght = 1
                End If
                secondLederPoint = MathFunction.getPolarCoordinates(firstLeaderPoint, Angle, lenght)
            Else
                Throw New ArgumentException("Геометрия не поддерживает выноску.")
            End If
            result.Add(firstLeaderPoint)
            result.Add(secondLederPoint)
        End If
        Return result
    End Function
    '===============================================================================================================================
    'получить выноски, привязанные к родительскому объекту
    Public Shared Function getCadastralLeader(ByVal parentObject As StructureElement, ByVal listCadastralObject As List(Of StructureElement)) As List(Of StructureElement)
        Dim result As New List(Of StructureElement)
        If IsNothing(parentObject) Then Return result
        If parentObject.IdElement.Trim.Length = 0 Then Return result
        If IsNothing(listCadastralObject) Then Return result
        Dim idParent As String = parentObject.IdElement
        For Each dataLeader As StructureElement In listCadastralObject
            If IsNothing(dataLeader) = False Then
                If dataLeader.TypeGeometry = typeGeometryObject.leader Then
                    Dim idLeader As String = dataLeader.IdStructure
                    If idLeader Like idParent Then
                        result.Add(dataLeader)
                        Exit For
                    End If
                End If
            End If
        Next
        Return result
    End Function

    '===============================================================================================================================
    'получить выноски, привязанные к родительскому объекту
    Public Shared Function getLeader(ByVal parentObject As StructureElement, ByVal dictLeader As Dictionary(Of String, StructureElement)) As List(Of StructureElement)
        Dim result As New List(Of StructureElement)
        If IsNothing(parentObject) = False Then
            If IsNothing(dictLeader) = False Then
                Dim idParent As String = parentObject.IdElement
                For Each dataLeader As StructureElement In dictLeader.Values
                    If IsNothing(dataLeader) = False Then
                        Dim idLeader As String = dataLeader.IdStructure
                        If idLeader Like idParent Then
                            result.Add(dataLeader)
                        End If
                    End If
                Next
            End If
        End If
        Return result
    End Function
    ' Разбирает строку вида  numerator=.....; denominator=......
    Public Shared Function ParseNumeratorDenominator(ByVal source As String) As String()
        If String.IsNullOrEmpty(source) Then Return Nothing

        Const numMarker As String = "numerator="
        Const denKeyword As String = "denominator"

        ' --- 1. Ищем "numerator=" ---
        Dim numIdx As Integer = source.IndexOf(numMarker, StringComparison.Ordinal)
        If numIdx < 0 Then Return Nothing

        Dim numValueStart As Integer = numIdx + numMarker.Length

        ' --- 2. Ищем ";" после numerator ---
        Dim semiIdx As Integer = source.IndexOf(";"c, numValueStart)

        ' Случай 2: denominator отсутствует — возвращаем numerator и ""
        If semiIdx < 0 Then
            Dim onlyNum As String = source.Substring(numValueStart).Trim()
            Return New String() {onlyNum, ""}
        End If

        ' Случай 1: есть ";" — берём numerator до ";"
        Dim numerator As String = source.Substring(numValueStart, semiIdx - numValueStart).Trim()

        ' --- 3. Пропускаем пробелы/табы после ";" ---
        Dim p As Integer = semiIdx + 1
        While p < source.Length AndAlso (source(p) = " "c OrElse source(p) = ControlChars.Tab)
            p += 1
        End While

        ' --- 4. Если "denominator" не идёт — считаем, что denominator пуст ---
        If p + denKeyword.Length > source.Length OrElse
           String.Compare(source, p, denKeyword, 0, denKeyword.Length, StringComparison.OrdinalIgnoreCase) <> 0 Then
            Return New String() {numerator, ""}
        End If
        p += denKeyword.Length

        ' --- 5. Пропускаем пробелы перед "=" ---
        While p < source.Length AndAlso (source(p) = " "c OrElse source(p) = ControlChars.Tab)
            p += 1
        End While

        ' --- 6. Ожидаем "=" ---
        If p >= source.Length OrElse source(p) <> "="c Then
            Return New String() {numerator, ""}
        End If
        p += 1

        ' --- 7. Остаток — значение denominator ---
        Dim denominator As String = source.Substring(p).Trim()

        Return New String() {numerator, denominator}
    End Function
    'поиск мультивыноски для участка
    Public Shared Function getMleaderCadastralObject(ByVal idElement As String, ByVal dictMleader As Dictionary(Of String, StructureElement)) As StructureElement
        Dim result As StructureElement = Nothing
        If IsNothing(idElement) = True Then Return result
        If idElement.Trim.Length = 0 Then Return result
        If IsNothing(dictMleader) = True Then Return result
        If dictMleader.Count = 0 Then Return result
        For i As Integer = 0 To dictMleader.Count - 1
            Dim dataMLeader As StructureElement = dictMleader.ElementAt(i).Value
            If dataMLeader.IdStructure Like idElement Then
                result = dataMLeader
                Exit Function
            End If
        Next i
        Return result
    End Function
    'функция составляет поле с площадью с учетом внутренних островков
    Public Shared Function getAreaCadastralObject(ByVal idCadastralObject As String, Optional ByRef listIDRing As List(Of String) = Nothing) As String
        Dim result As String = ""
        If IsNothing(idCadastralObject) = False Then
            If idCadastralObject.Length > 1 Then
                result = idCadastralObject.Replace("(", "")
                result = result.Replace(")", "")
            End If
        End If
        If result.Length = 0 Then Return result
        If IsNothing(listIDRing) = False Then
            If listIDRing.Count > 0 Then
                result = "%<\AcExpr (%<\AcObjProp Object(%<\_ObjId " & result & ">%).Area>%"
                For i As Integer = 0 To listIDRing.Count - 1
                    Dim strIDRing As String = listIDRing.Item(i)
                    If IsNothing(strIDRing) = True Then Continue For
                    If strIDRing.Trim.Length = 0 Then Continue For
                    strIDRing = strIDRing.Replace("(", "")
                    strIDRing = strIDRing.Replace(")", "")
                    result = result & "-%<\AcObjProp Object(%<\_ObjId " & strIDRing & ">%).Area>%"
                Next i
                result = result & ") \f " & Chr(34) & "%lu2%pr0" & Chr(34) & ">%"
            Else
                result = "%<\AcObjProp Object(%<\_ObjId " & result & ">%).Area \f " & Chr(34) & "%lu2%pr0" & Chr(34) & ">%"
            End If
        Else
            result = "%<\AcObjProp Object(%<\_ObjId " & result & ">%).Area \f " & Chr(34) & "%lu2%pr0" & Chr(34) & ">%"
        End If
        Return result
    End Function

    ' Общее для всех режимов заполнение полей маски. Разделяем строки до подстановки:
    ' точка с запятой в адресе не должна обрезать текст.
    Public Shared Function FormatLeaderText(text As String) As String
        If String.IsNullOrEmpty(text) Then Return String.Empty
        If text.TrimStart().StartsWith("numerator=", StringComparison.Ordinal) Then
            Dim parts = ParseNumeratorDenominator(text)
            text = parts(0)
            If parts.Length > 1 AndAlso Not String.IsNullOrWhiteSpace(parts(1)) Then text &= vbLf & parts(1)
        End If
        Return text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbLf, "\P")
    End Function

    Public Shared Function LeaderText(mask As String, values As Dictionary(Of String, String)) As String
        If String.IsNullOrWhiteSpace(mask) Then Throw New InvalidOperationException("Не выбрана маска выноски.")
        Dim text = Regex.Replace(FormatLeaderText(mask), "<([^<>]+)>",
            Function(token As Match) As String
                Dim key = token.Groups(1).Value
                Dim value As String = Nothing
                ' В PROJECT_PARCEL хранится полный номер. Краткий нужен только для текста выноски.
                If String.Equals(key, "Short_cad_number", StringComparison.OrdinalIgnoreCase) AndAlso
                   (Not values.TryGetValue(key, value) OrElse String.IsNullOrWhiteSpace(value)) AndAlso
                   values.TryGetValue("Cad_number", value) AndAlso Not String.IsNullOrWhiteSpace(value) Then
                    Dim pos = value.LastIndexOf(":"c)
                    Return If(pos < 0, value, value.Substring(pos))
                End If
                If values.TryGetValue(key, value) Then Return If(value, "")
                If key = "Address" AndAlso values.TryGetValue("Adress", value) Then Return If(value, "")
                If key = "Adress" AndAlso values.TryGetValue("Address", value) Then Return If(value, "")
                Throw New InvalidOperationException("В данных объекта отсутствует поле маски <" & key & ">.")
            End Function)
        If String.IsNullOrWhiteSpace(text.Replace("\P", "")) Then Throw New InvalidOperationException("Маска дала пустой текст выноски.")
        Return text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Replace(vbLf, "\P")
    End Function

    ' Данные существующего объекта не меняем при подстановке расчётных значений в маску.
    Public Shared Function LabelValues(parent As StructureElement) As Dictionary(Of String, String)
        Dim values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        For Each entry In JsonValidator.DeserializeJsonToDictionary(parent.KeyParameter)
            values(entry.Key) = Convert.ToString(entry.Value)
        Next
        If Not values.ContainsKey("LABEL") Then values("LABEL") = parent.Description
        values("LOCALID") = parent.IdElement
        values("GLOBALID") = parent.IdStructure
        Return values
    End Function

    ' У выбранного фрагмента берём все части с тем же GLOBALID. Пустой GLOBALID
    ' не является общей группой даже у линий с совпадающими условными номерами.
    Public Shared Function LineGroups(selected As IEnumerable(Of StructureElement),
                                      drawing As IEnumerable(Of StructureElement)) As List(Of List(Of StructureElement))
        Dim groups As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)
        Dim result As New List(Of List(Of StructureElement))
        For Each item In selected
            Dim key = If(item.IdStructure, "").Trim()
            If key = "" OrElse key = "-" Then
                result.Add(New List(Of StructureElement) From {item})
            ElseIf Not groups.ContainsKey(key) Then
                Dim group As New List(Of StructureElement)
                groups.Add(key, group)
                result.Add(group)
            End If
        Next
        For Each item In drawing
            If item Is Nothing OrElse (item.TypeGeometry <> typeGeometryObject.polyline AndAlso
                                       item.TypeGeometry <> typeGeometryObject.line) Then Continue For
            Dim group As List(Of StructureElement) = Nothing
            If groups.TryGetValue(If(item.IdStructure, "").Trim(), group) Then group.Add(item)
        Next
        Return result
    End Function

    ' Для выноски контура сохраняем идентификатор и примечание при повторном запуске.
    Public Shared Function LeaderProperties(parent As StructureElement, data As StructureElement,
                                            previous As StructureElement, mask As String) As Dictionary(Of String, String)
        If previous IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(previous.IdElement) Then
            data.IdElement = previous.IdElement
            data.Note = previous.Note
        End If
        Dim values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"LABEL", data.Description}, {"MASK", mask}, {"LOCALID", data.IdElement},
            {"ParentName", parent.Description}, {"IDRNG", parent.IdElement}, {"PARENTID", parent.IdElement}}
        If previous Is Nothing Then values("NOTE") = String.Empty
        Return values
    End Function

    Public Shared Function IsParcelIsland(data As StructureElement) As Boolean
        Return data.TablePS = "CADASTRAL_OSTROV" OrElse data.NameTypeObject = StructureElement.nameObject.ProjectOstrov OrElse
               If(data.Description, "").StartsWith("Внутренний островок", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function IntersectParcels(clip As Polygon, sources As List(Of Polygon), sort As Boolean) As List(Of Polygon)
        Dim processor As New CadastralTools.PolygonIntersectionInnerProcessor()
        Dim parts As New List(Of Polygon)
        For Each source In sources
            If Not clip.EnvelopeInternal.Intersects(source.EnvelopeInternal) Then Continue For
            For Each part In processor.GetIntersectionPolygonsWithFilter(clip, source, 1.0)
                part.UserData = source.UserData
                parts.Add(part)
            Next
        Next
        If sort AndAlso parts.Count > 1 Then Return CadastralTools.FuncNetTopologySuite.SortByNearestNeighborFirstElement(Of Polygon)(parts)
        Return parts
    End Function

    ' Данные формы копируются для каждой части. Отсутствующее поле источника не должно
    ' подменяться значением из предыдущего участка.
    Public Shared Function ClippedParcelValues(settings As FormCreateCadastralObject, source As StructureElement,
                                                data As StructureElement, number As String, area As Double) As Dictionary(Of String, String)
        Dim values As New Dictionary(Of String, String)(settings.resultDictionary, StringComparer.OrdinalIgnoreCase)
        Dim cadNumber = JsonValidator.GetValueFromJson(source.KeyParameter, "Cad_number")
        Dim address = JsonValidator.GetValueFromJson(source.KeyParameter, "Address")
        If String.IsNullOrWhiteSpace(address) Then address = JsonValidator.GetValueFromJson(source.KeyParameter, "Adress")
        Dim category = JsonValidator.GetValueFromJson(source.KeyParameter, "Category")
        If Not String.IsNullOrWhiteSpace(cadNumber) Then values("Cad_number") = cadNumber
        If Not String.IsNullOrWhiteSpace(address) Then
            If values.ContainsKey("Address") Then values("Address") = address
            If values.ContainsKey("Adress") Then values("Adress") = address
        End If
        If category = "Земли населенных пунктов" AndAlso values.ContainsKey("Category") Then values("Category") = category
        values("LABEL") = data.Description
        values("Area") = area.ToString()
        values("ConditionalNumber") = number
        values("LOCALID") = data.IdElement
        If values.ContainsKey("GLOBALID") Then values("GLOBALID") = data.IdStructure
        If data.TablePS = "PROJECT_ZONA" AndAlso values.ContainsKey("IDRNG") Then values("IDRNG") = data.IdStructure
        Return values
    End Function

End Class
