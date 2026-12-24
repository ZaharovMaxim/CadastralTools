Imports System.Collections.Generic
Imports System.Linq
Imports NetTopologySuite.Geometries

Public Class SelectCadastralObject
    Public Shared listNumber As List(Of String) = New List(Of String) From {"number", "conditionalNumber", "cad_number", "Reg_numb_border"}
    'получить объекты по описанию
    Public Shared Function getCadastralObjectByDesk(ByVal listCadastralObject As List(Of StructureElement)) As Dictionary(Of String, List(Of StructureElement))
        Dim result As New Dictionary(Of String, List(Of StructureElement))(StringComparer.OrdinalIgnoreCase)
        If listCadastralObject Is Nothing Then
            Return result
        End If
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
        Return result
    End Function
    'получить объекта по имени PS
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
    'получить номера участков
    Public Shared Function getNumberCadastralObject(ByVal listCadastralObject As List(Of StructureElement)) As List(Of Integer)
        Dim result As New List(Of Integer)
        If listCadastralObject Is Nothing Then
            Return result
        End If
        For Each cadastralObject As StructureElement In listCadastralObject
            If cadastralObject Is Nothing Then
                Continue For
            End If
            Dim keyParam As String = cadastralObject.KeyParameter
            If IsNothing(keyParam) = True Then Continue For
            For i As Integer = 0 To listNumber.Count - 1
                Dim nameField As String = listNumber(i)
                If nameField Like "number" Or nameField Like "conditionalNumber" Then
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        Dim tempNumberObject As Integer = DataFormatting.GetNumberBeforeParenthesis(valParametr)
                        If result.Contains(tempNumberObject) = False Then
                            result.Add(tempNumberObject)
                        End If
                    End If
                End If
            Next i
        Next
        Return result
    End Function
    'получить объекты по описанию с объединением внутренних контуров и островков
    Public Shared Function getCadastralCounter(ByVal parentPolygon As Polygon, ByVal deskCadastralObject As String, Optional objectIn As Dictionary(Of String, List(Of StructureElement)) = Nothing) As Polygon
        'Dim result As New Dictionary(Of String, List(Of Geometry))
        'If IsNothing(dictCadastralObject) = True Then Return result
        'If IsNothing(deskCadastralObject) = True Then Return result
        ''внутренние островки
        'Dim listOstrov As New List(Of Geometry)
        'If dictCadastralObject.ContainsKey("Внутренний островок") = True Then
        '    listOstrov = dictCadastralObject.Item("Внутренний островок")
        'ElseIf IsNothing(listRing) = False Then
        '    listOstrov = listRing
        'End If
        'Dim listCadastralObject As New List(Of Geometry)
        'If dictCadastralObject.ContainsKey(deskCadastralObject) = True Then
        '    listCadastralObject = dictCadastralObject.Item(deskCadastralObject)
        'End If
        'result.Add(deskCadastralObject, listCadastralObject)
        'If result.Count = 0 Then Return result
        'Dim classNetTopo As FuncNetTopologySuite = New FuncNetTopologySuite()
        ''объединение вложенных контуров одного типа (дырки)
        'For Each item As KeyValuePair(Of String, List(Of Geometry)) In result
        '    Dim listSource As List(Of Geometry) = item.Value
        '    If IsNothing(listSource) = True Then Continue For
        '    If listSource.Count < 2 Then Continue For
        '    For j As Integer = 0 To listSource.Count - 1
        '        Dim sourceObject As Geometry = listSource.Item(j)
        '        If TypeOf sourceObject Is Polygon = False Then Continue For
        '        Dim sourcePolygon As Polygon = listSource.Item(j)
        '        If IsNothing(sourcePolygon) = True Then Continue For
        '        If TypeOf sourcePolygon.UserData Is StructureElement = False Then Continue For
        '        Dim dataSourcePolygon As StructureElement = sourcePolygon.UserData
        '        Dim areaSourcePolygon As Double = sourcePolygon.Area
        '        If areaSourcePolygon <= 0 Then Continue For
        '        Dim sourceChanged As Boolean = False
        '        For k As Integer = 0 To listSource.Count - 1
        '            If k = j Then Continue For
        '            Dim destPolygon As Polygon = listSource.Item(k)
        '            If IsNothing(destPolygon) = True Then Continue For
        '            If TypeOf destPolygon.UserData Is StructureElement = False Then Continue For
        '            Dim dataDestPolygon As StructureElement = destPolygon.UserData
        '            If CInt(dataDestPolygon.NameTypeObject).ToString = CInt(dataSourcePolygon.NameTypeObject).ToString Then
        '                Dim areaDestPolygon As Double = destPolygon.Area
        '                If areaDestPolygon > 0 Then
        '                    If areaDestPolygon < areaSourcePolygon Then
        '                        If classNetTopo.IsPolygonInside(sourcePolygon, destPolygon) = True Then
        '                            Dim updated As Geometry = classNetTopo.AddPolygonAsHole(sourcePolygon, destPolygon, dataDestPolygon)
        '                            If IsNothing(updated) = False Then
        '                                sourcePolygon = updated
        '                                If IsNothing(sourcePolygon) = False Then
        '                                    sourceChanged = True
        '                                    'handle вложенного контура (для экспорта в отдельный DWG)
        '                                    If IsNothing(dataDestPolygon.IdObject) = False Then
        '                                        If dataDestPolygon.IdObject.Trim.Length > 0 Then
        '                                            If dataSourcePolygon.ListHandleIslands.Contains(dataDestPolygon.IdObject) = False Then
        '                                                dataSourcePolygon.ListHandleIslands.Add(dataDestPolygon.IdObject)
        '                                            End If
        '                                        End If
        '                                    End If
        '                                End If
        '                            End If
        '                        End If
        '                    End If
        '                End If
        '            End If
        '        Next k
        '        If sourceChanged = True Then
        '            listSource.Item(j) = sourcePolygon
        '        End If
        '    Next j
        'Next
        ''добавление внутренних островков как дырок
        'If listOstrov.Count = 0 Then Return result
        'For Each item As KeyValuePair(Of String, List(Of Geometry)) In result
        '    Dim listSource As List(Of Geometry) = item.Value
        '    If IsNothing(listSource) = True Then Continue For
        '    If listSource.Count = 0 Then Continue For
        '    For i As Integer = 0 To listSource.Count - 1
        '        Dim sourceObject As Geometry = listSource.Item(i)
        '        If TypeOf sourceObject Is Polygon = False Then Continue For
        '        Dim sourcePolygon As Polygon = listSource.Item(i)
        '        If IsNothing(sourcePolygon) = True Then Continue For
        '        If TypeOf sourcePolygon.UserData Is StructureElement = False Then Continue For
        '        Dim userPolygon As StructureElement = sourcePolygon.UserData
        '        Dim areaSourcePolygon As Double = sourcePolygon.Area
        '        If areaSourcePolygon <= 0 Then Continue For
        '        Dim sourceChanged As Boolean = False
        '        For l As Integer = 0 To listOstrov.Count - 1
        '            Dim destPolygon As Polygon = listOstrov.Item(l)
        '            If IsNothing(destPolygon) = True Then Continue For
        '            If TypeOf destPolygon.UserData Is StructureElement = False Then Continue For
        '            Dim userRing As StructureElement = destPolygon.UserData
        '            Dim parentType As String = JsonValidator.GetValueFromJson(userRing.KeyParameter, "ParentNameType")
        '            If String.IsNullOrEmpty(parentType) = False Then
        '                If parentType.Trim = CInt(userPolygon.NameTypeObject).ToString Or parentType.Trim Like userPolygon.Description Then
        '                    Dim areaDestPolygon As Double = destPolygon.Area
        '                    If areaDestPolygon > 0 Then
        '                        If areaDestPolygon < areaSourcePolygon Then
        '                            If classNetTopo.IsPolygonInside(sourcePolygon, destPolygon) = True Then
        '                                Dim updated As Geometry = classNetTopo.AddPolygonAsHole(sourcePolygon, destPolygon, userRing)
        '                                If IsNothing(updated) = False Then
        '                                    sourcePolygon = updated
        '                                    If IsNothing(sourcePolygon) = False Then
        '                                        sourceChanged = True
        '                                        'handle внутреннего островка (для экспорта в отдельный DWG)
        '                                        If IsNothing(userRing.IdObject) = False Then
        '                                            If userRing.IdObject.Trim.Length > 0 Then
        '                                                If userPolygon.ListHandleIslands.Contains(userRing.IdObject) = False Then
        '                                                    userPolygon.ListHandleIslands.Add(userRing.IdObject)
        '                                                End If
        '                                            End If
        '                                        End If
        '                                    End If
        '                                End If
        '                            End If
        '                        End If
        '                    End If
        '                End If
        '            End If
        '        Next l
        '        If sourceChanged = True Then
        '            listSource.Item(i) = sourcePolygon
        '        End If
        '    Next i
        'Next
        'Return result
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
    'получить все контура объекта по его номеру
    Public Shared Function getCountersCadastralObjectByNumber(ByVal numberObject As String, ByVal deskObject As String, listCadastralObject As List(Of StructureElement)) As Dictionary(Of Integer, StructureElement)
        Dim result As New Dictionary(Of Integer, StructureElement)
        If listCadastralObject Is Nothing Then
            Return result
        End If
        If numberObject <= 0 Then
            Return result
        End If
        If IsNothing(deskObject) = True Then
            Return result
        ElseIf deskObject.Trim.Length = 0 Then
            Return result
        Else
            deskObject = deskObject.Trim
        End If
        Dim errNumber As Integer = 10000000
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
            If tempDeskObject Like deskObject Then
                Dim keyParam As String = cadastralObject.KeyParameter
                If IsNothing(keyParam) = True Then Continue For
                For i As Integer = 0 To listNumber.Count - 1
                    Dim nameField As String = listNumber(i)
                    Dim valParametr As String = JsonValidator.GetValueFromJson(keyParam, nameField)
                    If IsNothing(valParametr) = False Then
                        Dim tempNumberObject As Integer = DataFormatting.GetNumberBeforeParenthesis(valParametr)
                        Dim numberCounter As Integer = 0
                        If tempNumberObject = numberObject Then
                            numberCounter = DataFormatting.GetNumberInParenthesis(valParametr)
                            'если участок обычный, тоего номер контура 0
                            Do
                                If result.ContainsKey(numberCounter) = False Then
                                    result.Add(numberCounter, cadastralObject)
                                    Exit Do
                                Else
                                    numberCounter = errNumber
                                    errNumber += 1
                                End If
                            Loop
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
