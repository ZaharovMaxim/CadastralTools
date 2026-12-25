Imports System.Collections.Generic
Imports System.Linq
Imports NetTopologySuite.Geometries

Public Class SelectCadastralObject
    Public Shared listNumber As List(Of String) = New List(Of String) From {"number", "conditionalNumber", "cad_number", "Reg_numb_border"}
    Public Shared listProjectNumber As List(Of String) = New List(Of String) From {"conditionalNumber", "Number"}
    ''' <summary>
    ''' Упорядочивает объекты списка по описанию объекта (Description)
    ''' и возвращает результат в виде словаря, ключом которого является Description объекта.
    ''' </summary>
    ''' <param name="listCadastralObject">Список объектов StructureElement для группировки.</param>
    ''' <returns>
    ''' Словарь, где ключ — описание объекта (Description), а значение — список объектов с этим описанием.
    ''' </returns>
    Public Shared Function getCadastralObjectByDesk(ByVal listCadastralObject As List(Of StructureElement), Optional typeObject As StructureElement.typeGeometryObject = StructureElement.typeGeometryObject.none) As Dictionary(Of String, List(Of StructureElement))
        Dim result As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)
        If listCadastralObject Is Nothing Then
            Return result
        End If
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            'проверяем тип объектов
            If Not typeObject = StructureElement.typeGeometryObject.none Then
                If Not typeObject = cadastralObject.TypeGeometry Then
                    Continue For
                End If
            End If
            Dim desk As String = cadastralObject.Description
            If String.IsNullOrWhiteSpace(desk) Then
                desk = "Иной объект"
            Else
                desk = desk.Trim()
            End If
            ' Если ключа ещё нет — создаём список
            If Not result.ContainsKey(desk) Then
                result(desk) = New List(Of StructureElement)()
            End If
            ' Добавляем элемент в список
            result(desk).Add(cadastralObject)
        Next
        Return result
    End Function
    ''' <summary>
    ''' Упорядочивает объекты списка по таблице свойств объекта (TablePS)
    ''' и возвращает результат в виде словаря, ключом которого является TablePS объекта.
    ''' </summary>
    ''' <param name="listCadastralObject">Список объектов StructureElement для группировки.</param>
    ''' <returns>
    ''' Словарь, где ключ — описание объекта (TablePS), а значение — список объектов с этим описанием.
    ''' </returns>
    Public Shared Function getCadastralObjectByTablePS(ByVal listCadastralObject As List(Of StructureElement)) As Dictionary(Of String, List(Of StructureElement))
        Dim result As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)
        If listCadastralObject Is Nothing Then
            Return result
        End If
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            Dim tablePS As String = cadastralObject.TablePS
            If String.IsNullOrWhiteSpace(tablePS) Then
                tablePS = "OBJECT"
            Else
                tablePS = tablePS.Trim()
            End If
            ' Если ключа ещё нет — создаём список
            If Not result.ContainsKey(tablePS) Then
                result(tablePS) = New List(Of StructureElement)()
            End If
            ' Добавляем элемент в список
            result(tablePS).Add(cadastralObject)
        Next
        Return result
    End Function
    ''' <summary>
    ''' Упорядочивает объекты списка по проектноми номеру объекта (ConditionalNumber или Number)
    ''' и возвращает результат в виде словаря, ключом которого является Проектный номер объекта, Значением - несортированный список входящих контуров.
    ''' Если объект (участок) список состоит из одного контура. Ошибочные контура и ли номера объектов (их отсутствие или дубликаты, имеют номер больше 1000000
    ''' </summary>
    ''' <param name="descriptionObject">Фильтр для объектов.</param>
    ''' <param name="listCadastralObject">Список объектов StructureElement для группировки.</param>
    ''' <returns>
    ''' Словарь, где ключ — проектный номер объекта (Number), а значение — несортированный список входящих контуров объектов.
    ''' </returns>
    Public Shared Function getCadastralObjectByProjectNumber(ByVal descriptionObject As String, ByVal listCadastralObject As List(Of StructureElement)) As Dictionary(Of Integer, List(Of StructureElement))
        Dim result As New Dictionary(Of Integer, List(Of StructureElement))
        If listCadastralObject Is Nothing Then
            Return result
        End If
        If listCadastralObject.Count = 0 Then
            Return result
        End If
        If IsNothing(descriptionObject) = True Then
            Return result
        End If
        If descriptionObject.Trim.Length = 0 Then
            Return result
        End If
        Dim errNumberParcels As Integer = 1000001
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            Dim tempDescriptionObject = cadastralObject.Description
            If IsNothing(tempDescriptionObject) Then Continue For
            If tempDescriptionObject.Trim Like descriptionObject.Trim Then
                Dim keyParam As String = cadastralObject.KeyParameter
                If IsNothing(keyParam) = True Then Continue For
                'проверям список 
                Dim tempNumberObject As Integer = 0
                For i As Integer = 0 To listProjectNumber.Count - 1
                    Dim nameField As String = listProjectNumber(i)
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        Dim tempNumber As Integer = DataFormatting.GetNumberBeforeParenthesis(valParametr)
                        If tempNumber > 0 Then
                            tempNumberObject = tempNumber
                            Exit For
                        End If
                    End If
                Next i
                If tempNumberObject < 1 Then
                    tempNumberObject = errNumberParcels
                    errNumberParcels += 1
                End If
                'заполняем словарь
                If result.ContainsKey(tempNumberObject) = False Then
                    result.Add(tempNumberObject, New List(Of StructureElement) From {cadastralObject})
                Else
                    Dim listCounters As List(Of StructureElement) = result.Item(tempNumberObject)
                    listCounters.Add(cadastralObject)
                    result.Item(tempNumberObject) = listCadastralObject
                End If
                If result.Count > 1 Then
                    result = result.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
                End If
            End If
        Next
        Return result
    End Function
    ''' <summary>
    ''' Получает все контура объекта по его номеру из общего списка объектов
    ''' и возвращает результат в виде словаря, ключом которого является Проектный номер объекта, Значением - несортированный список входящих контуров.
    ''' </summary>
    ''' <param name="numberObject">Номер объекта.</param>
    ''' <param name="descriptionObject">Фильтр для объектов.</param>
    ''' <param name="listCadastralObject">Список объектов StructureElement для группировки.</param>
    ''' <returns>
    ''' Словарь, где ключ — проектный номер объекта (Number), а значение — несортированный список входящих контуров объектов.
    ''' </returns>
    Public Shared Function getCadastralObjectCountersByNumber(ByVal numberObject As Integer, ByVal descriptionObject As String, listCadastralObject As List(Of StructureElement)) As Dictionary(Of Integer, List(Of StructureElement))
        Dim result As New Dictionary(Of Integer, List(Of StructureElement))
        If listCadastralObject Is Nothing Then
            Return result
        End If
        If numberObject <= 0 Then
            Return result
        End If
        If IsNothing(descriptionObject) = True Then
            Return result
        ElseIf descriptionObject.Trim.Length = 0 Then
            Return result
        Else
            descriptionObject = descriptionObject.Trim
        End If
        Dim errNumber As Integer = 10000001
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            Dim tempDeskObject As String = cadastralObject.Description
            If IsNothing(tempDeskObject) = True Then Continue For
            If tempDeskObject.Trim.Length = 0 Then
                Continue For
            Else
                tempDeskObject = tempDeskObject.Trim
            End If
            If tempDeskObject Like descriptionObject Then
                Dim keyParam As String = cadastralObject.KeyParameter
                If IsNothing(keyParam) = True Then Continue For
                Dim numberCounter As Integer = 0
                For i As Integer = 0 To listProjectNumber.Count - 1
                    Dim nameField As String = listProjectNumber(i)
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        Dim tempNumberObject As Integer = DataFormatting.GetNumberBeforeParenthesis(valParametr)
                        If tempNumberObject = numberObject Then
                            If result.ContainsKey(numberObject) = False Then
                                result.Add(numberObject, New List(Of StructureElement) From {cadastralObject})
                            Else
                                result.Item(numberObject).Add(cadastralObject)
                            End If
                        End If
                    End If
                Next
            End If
        Next
        Return result
    End Function
    ''' <summary>
    ''' Получает все номера контуров объекта по его проекному номеру
    ''' и возвращает результат в виде отсортированного по номеру контура словаря, ключом которого является Проектный номер контура.
    ''' </summary>
    ''' <param name="listCounters">Словарь, Key-Номер объекта, Value-Список входящих контуров.</param>
    ''' <returns>
    ''' Словарь, где ключ — проектный номер контура, а значение — StuctureElemrnt.
    ''' </returns>
    Public Shared Function sortingCountersCadastralObject(ByVal listCounters As List(Of StructureElement)) As Dictionary(Of Integer, StructureElement)
        Dim result As New Dictionary(Of Integer, StructureElement)
        If listCounters Is Nothing Then
            Return result
        End If
        If listCounters.Count = 0 Then
            Return result
        End If
        Dim errNumber As Integer = 10000001
        If listCounters.Count = 1 Then
            result.Add(0, listCounters.First)
            Return result
        End If

        For Each cadastralObject As StructureElement In listCounters
            If cadastralObject Is Nothing Then Continue For

            Dim keyParam As String = cadastralObject.KeyParameter
            If String.IsNullOrEmpty(keyParam) Then Continue For

            Dim numberCounter As Integer = 0
            If listProjectNumber IsNot Nothing Then
                For i As Integer = 0 To listProjectNumber.Count - 1
                    Dim nameField As String = listProjectNumber(i)
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If valParametr IsNot Nothing Then
                        numberCounter = DataFormatting.GetNumberInParenthesis(valParametr)
                        If numberCounter > 0 Then Exit For
                    End If
                Next
            End If

            ' Если номер не найден или уже занят — ищем свободный ключ в диапазоне errNumber
            If numberCounter = 0 OrElse result.ContainsKey(numberCounter) Then
                Do While result.ContainsKey(errNumber)
                    errNumber += 1
                    ' Защита от переполнения
                    If errNumber = Integer.MaxValue Then
                        Throw New InvalidOperationException("Не удалось найти свободный ключ для счётчика.")
                    End If
                Loop
                numberCounter = errNumber
                errNumber += 1
            End If

            result.Add(numberCounter, cadastralObject)
        Next
        If result.Count > 1 Then
            result = result.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
        End If
        Return result
    End Function
    ''' <summary>
    ''' Получает объект типа Polygon с учетом внутренних островков,
    ''' в StructureElement обязательно должны быть координаты объекта _geometry
    ''' </summary>
    ''' <param name="parentPolygon">Исходный внешний контур.</param>
    ''' <param name="incomingObject">Объекты которые полность входят во внешний контур.</param>
    ''' <returns>
    ''' Объект типа Polygon
    ''' </returns>
    Public Shared Function getCadastralCounter(ByVal parentPolygon As Polygon, Optional incomingObject As Dictionary(Of String, List(Of StructureElement)) = Nothing) As Polygon
        Dim result As Polygon = parentPolygon
        Dim dataParent As StructureElement = parentPolygon.UserData
        If IsNothing(dataParent) = True Then Return result
        Dim deskParent As String = dataParent.Description
        Dim localId As String = dataParent.IdElement
        If IsNothing(incomingObject) = True Then Return result
        If IsNothing(incomingObject) = True Then Return result
        If incomingObject.ContainsKey(deskParent) = True Then
            Dim listCadastralObject As List(Of StructureElement) = incomingObject.Item(deskParent)
            Dim cadastralTopolguSuite As FuncNetTopologySuite = New FuncNetTopologySuite()
            For i As Integer = 0 To listCadastralObject.Count - 1
                Dim dataChild As StructureElement = listCadastralObject.Item(i)
                If IsNothing(dataChild._geometry) = True Then Continue For
                If TypeOf dataChild._geometry Is Polygon = True Then
                    Dim childPolygon As Polygon = dataChild._geometry
                    result = cadastralTopolguSuite.AddPolygonAsHole(result, childPolygon, dataChild)
                End If
            Next
        End If
        If incomingObject.ContainsKey("Внутренний островок") = True Then
            Dim dictOstrov As New Dictionary(Of Integer, StructureElement)
            Dim listOstrov As List(Of StructureElement) = incomingObject.Item("Внутренний островок")
            If listOstrov.Count > 0 Then
                For i As Integer = 0 To listOstrov.Count - 1
                    Dim errNumber As Integer = 10000000
                    Dim dataChild As StructureElement = listOstrov.Item(i)
                    If IsNothing(dataChild._geometry) = True Then Continue For
                    If TypeOf dataChild._geometry Is Polygon = True Then
                        Dim childPolygon As Polygon = dataChild._geometry
                        Dim idRng As String = JsonValidator.GetValueFromJson(dataChild.KeyParameter, "IDRNG")
                        If String.IsNullOrEmpty(idRng) = False Then
                            If localId Like idRng Then
                                Dim number As Integer = Val(JsonValidator.GetValueFromJson(dataChild.KeyParameter, "Number"))
                                Do
                                    If dictOstrov.ContainsKey(number) = False Then
                                        dictOstrov.Add(number, dataChild)
                                        Exit Do
                                    Else
                                        number = errNumber + 1
                                    End If
                                Loop
                            End If
                        End If
                    End If
                Next
            End If
            'сортируем внутренние островки по номеру
            If dictOstrov.Count > 1 Then
                dictOstrov = dictOstrov.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
            End If
            If dictOstrov.Count > 0 Then
                Dim cadastralTopolguSuite As FuncNetTopologySuite = New FuncNetTopologySuite()
                For Each item As KeyValuePair(Of Integer, StructureElement) In dictOstrov
                    Dim dataChild As StructureElement = item.Value
                    If IsNothing(dataChild._geometry) = True Then Continue For
                    If TypeOf dataChild._geometry Is Polygon = True Then
                        Dim childPolygon As Polygon = dataChild._geometry
                        result = cadastralTopolguSuite.AddPolygonAsHole(result, childPolygon, dataChild)
                    End If
                Next
            End If
        End If
        Return result
    End Function
    ''' <summary>
    ''' Создаёт MultiLineString из списка StructureElement.
    ''' Берёт только элементы, у которых _geometry — LineString (не пустая).
    ''' UserData каждой LineString = соответствующий StructureElement.
    ''' Возвращает Nothing, если подходящих LineString нет.
    ''' </summary>
    Public Shared Function createCadastralMPolyline(ByVal listLineString As List(Of StructureElement)) As MultiLineString
        createCadastralMPolyline = Nothing

        If listLineString Is Nothing OrElse listLineString.Count = 0 Then
            Return Nothing
        End If

        Dim lines As New List(Of LineString)()

        For Each dataLine As StructureElement In listLineString
            If dataLine Is Nothing Then Continue For
            If dataLine._geometry Is Nothing Then Continue For

            Dim line As LineString = TryCast(dataLine._geometry, LineString)
            If line Is Nothing OrElse line.IsEmpty Then Continue For

            ' Сохраняем UserData: каждая LineString помнит свой StructureElement
            line.UserData = dataLine

            lines.Add(line)
        Next

        If lines.Count = 0 Then
            Return Nothing
        End If

        ' Фабрику берём у первой LineString
        Dim factory As GeometryFactory = lines(0).Factory
        Dim result As MultiLineString = factory.CreateMultiLineString(lines.ToArray())
        Return result
    End Function
    ' --- Вспомогательные функции ---
    ''' <summary>Обрезает пробелы; Nothing → пустая строка.</summary>
    Private Shared Function TrimId(value As String) As String
        Return If(value, String.Empty).Trim()
    End Function
    ''' <summary>Проверяет, что dataChild — дочерний элемент с тем же GLOBALID.</summary>
    Private Shared Function IsChildOfParent(dataChild As StructureElement,
                                        dataParent As StructureElement,
                                        globalId As String) As Boolean
        If dataChild Is Nothing OrElse dataChild Is dataParent Then Return False
        Return String.Equals(globalId, TrimId(dataChild.IdStructure), StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Создаёт MultiLineString и назначает UserData.</summary>
    Private Shared Function CreateResult(parentLine As LineString,
                                     dataParent As StructureElement,
                                     lines As List(Of LineString)) As MultiLineString
        Dim result As MultiLineString = parentLine.Factory.CreateMultiLineString(lines.ToArray())
        result.UserData = dataParent
        Return result
    End Function

    ''' <summary>
    ''' Получает выноску для объекта, поиск идет по GLOBALID
    ''' </summary>
    ''' <param name="cadastralObject">Объект для которого надо найти мультивыноску.</param>
    ''' <param name="listCadastralObject">Список объектов чертежа.</param>
    ''' <returns>
    ''' Объект типа StructureElement
    ''' </returns>
    Public Shared Function getCadastralMLeader(ByVal cadastralObject As StructureElement, listCadastralObject As List(Of StructureElement)) As StructureElement
        Dim result As StructureElement = Nothing
        If listCadastralObject Is Nothing Then
            Return result
        End If
        If cadastralObject Is Nothing Then
            Return result
        End If
        Dim localId As String = cadastralObject.IdElement
        For Each userCadastralObject As StructureElement In listCadastralObject
            If userCadastralObject Is Nothing Then
                Continue For
            End If
            If userCadastralObject.TypeGeometry = StructureElement.typeGeometryObject.leader Then
                Dim tempLocalId As String = userCadastralObject.IdStructure
                If tempLocalId Like localId Then
                    result = userCadastralObject
                    Exit For
                End If
            End If
        Next
        Return result
    End Function
    ''' <summary>
    ''' Возвращает мультивыноску для мультилинии в виде StructureElement
    ''' </summary>
    ''' <param name="multiLineString">Исходный MultiLineString</param>
    ''' <returns>StructureElement мультивыноски</returns>
    Public Shared Function GetCadastralMLeaderFromMultiLineString(multiLineString As MultiLineString, listCadastralObject As List(Of StructureElement)) As StructureElement
        Dim result As StructureElement = Nothing

        If multiLineString Is Nothing OrElse multiLineString.IsEmpty Then
            Return result
        End If

        For i As Integer = 0 To multiLineString.NumGeometries - 1
            Dim geom As Geometry = multiLineString.GetGeometryN(i)
            Dim line As LineString = TryCast(geom, LineString)
            If line IsNot Nothing Then
                Dim dataLine As StructureElement = line.UserData
                If IsNothing(dataLine) = True Then Continue For
                Dim localId As String = dataLine.IdElement
                For Each userCadastralObject As StructureElement In listCadastralObject
                    If userCadastralObject Is Nothing Then
                        Continue For
                    End If
                    If userCadastralObject.TypeGeometry = StructureElement.typeGeometryObject.leader Then
                        Dim tempLocalId As String = userCadastralObject.IdStructure
                        If tempLocalId Like localId Then
                            result = userCadastralObject
                            Exit For
                        End If
                    End If
                Next
            End If
        Next
        Return result
    End Function


    'получить объекта по типу объектов
    Public Shared Function getCadastralObjectByDesk(ByVal nameTablePS As String, ByVal dictCadastralObject As Dictionary(Of String, List(Of StructureElement))) As Dictionary(Of String, List(Of StructureElement))
        Dim result As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)
        If dictCadastralObject Is Nothing Then
            Return result
        End If
        If nameTablePS Is Nothing Then
            Return result
        End If
        If dictCadastralObject.ContainsKey(nameTablePS) Then
            Dim listCadastralObject As List(Of StructureElement) = dictCadastralObject.Item(nameTablePS)
            For Each cadastralObject As StructureElement In listCadastralObject
                If cadastralObject Is Nothing Then
                    Continue For
                End If
                Dim desk As String = cadastralObject.Description
                If String.IsNullOrWhiteSpace(desk) Then
                    desk = "Иной объект"
                Else
                    desk = desk.Trim()
                End If
                ' Если ключа ещё нет — создаём список
                If Not result.ContainsKey(desk) Then
                    result(desk) = New List(Of StructureElement)()
                End If
                ' Добавляем элемент в список
                result(desk).Add(cadastralObject)
            Next
        End If
        Return result
    End Function
    'получить объекта по типу объектов
    Public Shared Function getCadastralObjectByNumber(ByVal deskObject As String, ByVal dictCadastralObject As Dictionary(Of String, List(Of StructureElement))) As Dictionary(Of String, List(Of StructureElement))
        Dim result As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)

        If dictCadastralObject Is Nothing Then
            Return result
        End If
        If deskObject Is Nothing Then
            Return result
        End If
        If dictCadastralObject.ContainsKey(deskObject) Then
            Dim listCadastralObject As List(Of StructureElement) = dictCadastralObject.Item(deskObject)
            Dim nextNumber As Integer = 1
            For Each cadastralObject As StructureElement In listCadastralObject
                If cadastralObject Is Nothing Then
                    Continue For
                End If
                Dim desk As String = cadastralObject.Description
                Dim keyParam As String = cadastralObject.KeyParameter
                Dim valParametr As String = ""

                For i As Integer = 0 To listNumber.Count - 1
                    Dim nameField As String = listNumber(i)
                    valParametr = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        'отделяем номер контура от обозначения участка
                        Dim numberParcel As Integer = DataFormatting.GetNumberBeforeParenthesis(valParametr)
                        Dim numberCounter As Integer = DataFormatting.GetNumberInParenthesis(valParametr)
                        If numberParcel > 0 And numberCounter > 0 Then
                            desk = numberParcel
                            If result.ContainsKey(numberParcel.ToString) = True Then
                                Dim listObject As List(Of StructureElement) = result.Item(numberParcel.ToString)
                                listObject.Add(cadastralObject)
                                result.Item(numberParcel.ToString) = listObject
                                Continue For
                            Else
                                result.Add(numberParcel, New List(Of StructureElement) From {cadastralObject})
                                Continue For
                            End If
                        ElseIf numberParcel > 0 Then
                            If result.ContainsKey(numberParcel) = False Then
                                result.Add(numberParcel, New List(Of StructureElement) From {cadastralObject})
                                Continue For
                            Else
                                Dim listObject As List(Of StructureElement) = result.Item(numberParcel.ToString)
                                listObject.Add(cadastralObject)
                                result.Item(numberParcel.ToString) = listObject
                                Continue For
                            End If
                        Else
                            Do
                                Dim numberObject As String = nextNumber
                                If result.ContainsKey(numberObject) = False Then
                                    result.Add(numberObject, New List(Of StructureElement) From {cadastralObject})
                                    Exit Do
                                End If
                                nextNumber += 1
                            Loop
                        End If
                    End If
                Next
            Next
        End If
        If result.Count > 1 Then
            result = result.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
        End If
        Return result
    End Function
    'получить все объекты по GLOBALID
    Public Shared Function getCadastralObjectByGlobalID(ByVal GlobalID As String, listCadastralObject As List(Of StructureElement)) As Dictionary(Of Integer, StructureElement)
        Dim result As New Dictionary(Of Integer, StructureElement)
        If listCadastralObject Is Nothing Then
            Return result
        End If
        If GlobalID Is Nothing Then
            Return result
        End If
        Dim errNumber As Integer = 10000000
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            Dim tempGlobalId As String = cadastralObject.IdStructure
            If GlobalID Like tempGlobalId Then
                Dim keyParam As String = cadastralObject.KeyParameter
                For i As Integer = 0 To listNumber.Count - 1
                    Dim nameField As String = listNumber(i)
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        Dim numberCounter As Integer = DataFormatting.GetNumberInParenthesis(valParametr)
                        If numberCounter = 0 Then
                            numberCounter = errNumber
                            errNumber += 1
                        End If
                        If result.ContainsKey(numberCounter) = False Then
                            result.Add(numberCounter, cadastralObject)
                        End If
                    End If
                Next
            End If
        Next
        If result.Count > 1 Then
            result = result.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
        End If
        Return result
    End Function

    'получить объекты по описанию с объединением внутренних контуров и островков
    Public Shared Function getCadastralObjectByDesk(ByVal dictCadastralObject As Dictionary(Of String, List(Of Geometry)), ByVal deskCadastralObject As String, Optional listRing As List(Of Geometry) = Nothing) As Dictionary(Of String, List(Of Geometry))
        Dim result As New Dictionary(Of String, List(Of Geometry))
        If IsNothing(dictCadastralObject) = True Then Return result
        If IsNothing(deskCadastralObject) = True Then Return result
        'внутренние островки
        Dim listOstrov As New List(Of Geometry)
        If dictCadastralObject.ContainsKey("Внутренний островок") = True Then
            listOstrov = dictCadastralObject.Item("Внутренний островок")
        ElseIf IsNothing(listRing) = False Then
            listOstrov = listRing
        End If
        Dim listCadastralObject As New List(Of Geometry)
        If dictCadastralObject.ContainsKey(deskCadastralObject) = True Then
            listCadastralObject = dictCadastralObject.Item(deskCadastralObject)
        End If
        result.Add(deskCadastralObject, listCadastralObject)
        If result.Count = 0 Then Return result
        Dim classNetTopo As FuncNetTopologySuite = New FuncNetTopologySuite()
        'объединение вложенных контуров одного типа (дырки)
        For Each item As KeyValuePair(Of String, List(Of Geometry)) In result
            Dim listSource As List(Of Geometry) = item.Value
            If IsNothing(listSource) = True Then Continue For
            If listSource.Count < 2 Then Continue For
            For j As Integer = 0 To listSource.Count - 1
                Dim sourceObject As Geometry = listSource.Item(j)
                If TypeOf sourceObject Is Polygon = False Then Continue For
                Dim sourcePolygon As Polygon = listSource.Item(j)
                If IsNothing(sourcePolygon) = True Then Continue For
                If TypeOf sourcePolygon.UserData Is StructureElement = False Then Continue For
                Dim dataSourcePolygon As StructureElement = sourcePolygon.UserData
                Dim areaSourcePolygon As Double = sourcePolygon.Area
                If areaSourcePolygon <= 0 Then Continue For
                Dim sourceChanged As Boolean = False
                For k As Integer = 0 To listSource.Count - 1
                    If k = j Then Continue For
                    Dim destPolygon As Polygon = listSource.Item(k)
                    If IsNothing(destPolygon) = True Then Continue For
                    If TypeOf destPolygon.UserData Is StructureElement = False Then Continue For
                    Dim dataDestPolygon As StructureElement = destPolygon.UserData
                    If CInt(dataDestPolygon.NameTypeObject).ToString = CInt(dataSourcePolygon.NameTypeObject).ToString Then
                        Dim areaDestPolygon As Double = destPolygon.Area
                        If areaDestPolygon > 0 Then
                            If areaDestPolygon < areaSourcePolygon Then
                                If classNetTopo.IsPolygonInside(sourcePolygon, destPolygon) = True Then
                                    Dim updated As Geometry = classNetTopo.AddPolygonAsHole(sourcePolygon, destPolygon, dataDestPolygon)
                                    If IsNothing(updated) = False Then
                                        sourcePolygon = updated
                                        If IsNothing(sourcePolygon) = False Then
                                            sourceChanged = True
                                            'handle вложенного контура (для экспорта в отдельный DWG)
                                            If IsNothing(dataDestPolygon.IdObject) = False Then
                                                If dataDestPolygon.IdObject.Trim.Length > 0 Then
                                                    If dataSourcePolygon.ListHandleIslands.Contains(dataDestPolygon.IdObject) = False Then
                                                        dataSourcePolygon.ListHandleIslands.Add(dataDestPolygon.IdObject)
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next k
                If sourceChanged = True Then
                    listSource.Item(j) = sourcePolygon
                End If
            Next j
        Next
        'добавление внутренних островков как дырок
        If listOstrov.Count = 0 Then Return result
        For Each item As KeyValuePair(Of String, List(Of Geometry)) In result
            Dim listSource As List(Of Geometry) = item.Value
            If IsNothing(listSource) = True Then Continue For
            If listSource.Count = 0 Then Continue For
            For i As Integer = 0 To listSource.Count - 1
                Dim sourceObject As Geometry = listSource.Item(i)
                If TypeOf sourceObject Is Polygon = False Then Continue For
                Dim sourcePolygon As Polygon = listSource.Item(i)
                If IsNothing(sourcePolygon) = True Then Continue For
                If TypeOf sourcePolygon.UserData Is StructureElement = False Then Continue For
                Dim userPolygon As StructureElement = sourcePolygon.UserData
                Dim areaSourcePolygon As Double = sourcePolygon.Area
                If areaSourcePolygon <= 0 Then Continue For
                Dim sourceChanged As Boolean = False
                For l As Integer = 0 To listOstrov.Count - 1
                    Dim destPolygon As Polygon = listOstrov.Item(l)
                    If IsNothing(destPolygon) = True Then Continue For
                    If TypeOf destPolygon.UserData Is StructureElement = False Then Continue For
                    Dim userRing As StructureElement = destPolygon.UserData
                    Dim parentType As String = JsonValidator.GetValueFromJson(userRing.KeyParameter, "ParentNameType")
                    If String.IsNullOrEmpty(parentType) = False Then
                        If parentType.Trim = CInt(userPolygon.NameTypeObject).ToString Or parentType.Trim Like userPolygon.Description Then
                            Dim areaDestPolygon As Double = destPolygon.Area
                            If areaDestPolygon > 0 Then
                                If areaDestPolygon < areaSourcePolygon Then
                                    If classNetTopo.IsPolygonInside(sourcePolygon, destPolygon) = True Then
                                        Dim updated As Geometry = classNetTopo.AddPolygonAsHole(sourcePolygon, destPolygon, userRing)
                                        If IsNothing(updated) = False Then
                                            sourcePolygon = updated
                                            If IsNothing(sourcePolygon) = False Then
                                                sourceChanged = True
                                                'handle внутреннего островка (для экспорта в отдельный DWG)
                                                If IsNothing(userRing.IdObject) = False Then
                                                    If userRing.IdObject.Trim.Length > 0 Then
                                                        If userPolygon.ListHandleIslands.Contains(userRing.IdObject) = False Then
                                                            userPolygon.ListHandleIslands.Add(userRing.IdObject)
                                                        End If
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next l
                If sourceChanged = True Then
                    listSource.Item(i) = sourcePolygon
                End If
            Next i
        Next
        Return result
    End Function
    'получить номера объектов с данными StructureElement
    Public Shared Function getNumbersCadastralObject(ByVal listCadastralObject As List(Of Geometry)) As Dictionary(Of Integer, StructureElement)
        Dim result As New Dictionary(Of Integer, StructureElement)
        If IsNothing(listCadastralObject) = True Then Return result
        If listCadastralObject.Count > 0 Then
            For Each cadastralObject As Geometry In listCadastralObject
                Dim dataStructures As StructureElement = cadastralObject.UserData
                If IsNothing(dataStructures) = True Then Continue For
                Dim keyParameters As String = dataStructures.KeyParameter
                Dim ConditionNumber As String = JsonValidator.GetValueFromJson(keyParameters, "ConditionalNumber")
                Dim numberParcel As Integer = DataFormatting.GetNumberBeforeParenthesis(ConditionNumber)
                If result.ContainsKey(numberParcel) = False Then
                    result.Add(numberParcel, dataStructures)
                End If
            Next
        End If
        If result.Count > 1 Then
            result = result.OrderBy(Function(pair) pair.Key).ToDictionary(Function(pair) pair.Key, Function(pair) pair.Value)
        End If
        Return result
    End Function
End Class
