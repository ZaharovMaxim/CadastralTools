Imports NetTopologySuite.Geometries
Imports NetTopologySuite.Mathematics
Imports System.Globalization
Imports System.Net.Mime.MediaTypeNames
Imports System.Reflection.Metadata
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions
Imports System.Transactions


Public Class MathFunction
    '===================================================================================================
    'функция ищет значение в двумерном массиве
    Public Shared Function findValueToArray2d(ByVal ArrayData As String(,), ByVal nameField As String, Optional indexField As Integer = 0, Optional indexVal As Integer = 1) As String
        findValueToArray2d = ""
        If IsNothing(nameField) Then Return ""
        If IsArray(ArrayData) = False Then Return ""
        If ArrayData.GetUpperBound(0) < indexField Then Return ""
        If ArrayData.GetUpperBound(0) < indexVal Then Return ""
        Try
            If IsArray(ArrayData) = True Then
                For i As Integer = 0 To ArrayData.GetUpperBound(1)
                    Dim userField As String = ArrayData(indexField, i)
                    If IsNothing(userField) = False Then
                        If userField.Trim Like nameField.Trim Then
                            Dim valStr As String = ArrayData(indexVal, i)
                            If IsNothing(valStr) = True Then valStr = ""
                            Return valStr.Trim
                        End If
                    End If
                Next i
            End If
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'функция ищет значение в двумерном массиве
    Public Shared Function HasValueToArray2d(ByVal ArrayData As String(,), ByVal value As String, Optional indexVal As Integer = 1) As Boolean
        HasValueToArray2d = False
        If IsNothing(value) Then Return ""
        If IsArray(ArrayData) = False Then Return ""
        If ArrayData.GetUpperBound(0) < indexVal Then Return ""
        Try
            If IsArray(ArrayData) = True Then
                For i As Integer = 0 To ArrayData.GetUpperBound(1)
                    Dim userValue As String = ArrayData(indexVal, i)
                    If IsNothing(userValue) = False Then
                        If userValue.Trim Like value Then
                            Return True
                        End If
                    End If
                Next i
            End If
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'функция округляет чило вниз 3.7777777 - 7.77
    Public Shared Function trimDigitFloo(ByVal a As Double, ByVal n As Integer) As Double
        Return Math.Floor(a * 10 ^ n) / 10 ^ n
    End Function
    '===================================================================================================
    'функция округляет чило вверх 3.7777777 - 7.78
    Public Shared Function trimDigitCall(ByVal a As Double, ByVal n As Integer) As Double
        Return Math.Ceiling(a * 10 ^ n) / 10 ^ n
    End Function
    'массивы
    '===================================================================================================
    'Функция сортирует числовой двухмерный массив по выбранному элементу (для любой размерности)
    Public Shared Function sortDblArray(ByRef GeoArray(,) As Double, ByVal ind As Integer) As Boolean
        Dim Temp1 As Double() = Nothing
        Dim Temp2 As Double() = Nothing
        Dim st1 As Double = Nothing
        Dim st2 As Double = Nothing
        If IsArray(GeoArray) = False Then
            sortDblArray = False
            Exit Function
        End If
        If GeoArray.GetUpperBound(1) < 1 Then
            sortDblArray = False
            Exit Function
        End If
        If ind > GeoArray.GetUpperBound(1) Then
            sortDblArray = False
            Exit Function
        End If
        Try
            For i As Integer = 0 To GeoArray.GetUpperBound(1) - 1 'берем первый элемет
                For j As Integer = i + 1 To GeoArray.GetUpperBound(1) 'берем второй элемент
                    'копируем из него первую строку во временный массив
                    Erase Temp2
                    For k As Integer = 0 To GeoArray.GetUpperBound(0)
                        ReDim Preserve Temp2(k)
                        Temp2(k) = GeoArray(k, j)
                    Next k
                    st1 = GeoArray(ind, i)
                    st2 = Temp2(ind)
                    If st2 < st1 Then
                        For k As Integer = 0 To Temp2.GetUpperBound(0)
                            GeoArray(k, j) = GeoArray(k, i)
                        Next k

                        For k As Integer = 0 To Temp2.GetUpperBound(0)
                            GeoArray(k, i) = Temp2(k)
                        Next k
                    End If
                Next j
            Next i
        Catch
            sortDblArray = False
        End Try
        sortDblArray = True
    End Function
    '===================================================================================================
    'Функция сортирует строковый двухмерный массив по выбранному элементу (для любой размерности)
    Public Shared Function sortStrArray(ByRef GeoArray(,) As String, ByVal ind As Integer) As Boolean
        sortStrArray = False
        If IsArray(GeoArray) = False Then
            sortStrArray = False
            Exit Function
        End If
        If GeoArray.GetUpperBound(1) < 1 Then
            sortStrArray = False
            Exit Function
        End If
        If ind > GeoArray.GetUpperBound(0) Then
            sortStrArray = False
            Exit Function
        End If
        Dim Temp1 As String() = Nothing
        Dim Temp2 As String() = Nothing
        Dim st1 As Double = Nothing
        Dim st2 As Double = Nothing
        Dim st3 As String = Nothing
        Dim st4 As String = Nothing
        Try
            For i As Integer = 0 To GeoArray.GetUpperBound(1) - 1 'берем первый элемет
                For j As Integer = i + 1 To GeoArray.GetUpperBound(1) 'берем второй элемент
                    'копируем из него первую строку во временный массив
                    Erase Temp2
                    For k As Integer = 0 To GeoArray.GetUpperBound(0)
                        ReDim Preserve Temp2(k)
                        Temp2(k) = GeoArray(k, j)
                    Next k
                    If IsNumeric(GeoArray(ind, i)) And IsNumeric(Temp2(ind)) Then
                        st1 = Val(GeoArray(ind, i))
                        st2 = Val(Temp2(ind))
                        If st2 < st1 Then
                            For k As Integer = 0 To Temp2.GetUpperBound(0)
                                GeoArray(k, j) = GeoArray(k, i)
                            Next k

                            For k As Integer = 0 To Temp2.GetUpperBound(0)
                                GeoArray(k, i) = Temp2(k)
                            Next k
                        End If
                    Else
                        st3 = GeoArray(ind, i)
                        st4 = Temp2(ind)
                        If st4 < st3 Then
                            For k As Integer = 0 To Temp2.GetUpperBound(0)
                                GeoArray(k, j) = GeoArray(k, i)
                            Next k

                            For k As Integer = 0 To Temp2.GetUpperBound(0)
                                GeoArray(k, i) = Temp2(k)
                            Next k
                        End If
                    End If
                Next j
            Next i
        Catch
            sortStrArray = False
        End Try
        sortStrArray = True
    End Function
    '===================================================================================================
    'функция ищет координаты точки в двумерном массиве
    Public Shared Function FuncFindCoordinatesPointToArray(ByVal ArrayPoint As String(,), ByVal pt1 As Point, Optional ByVal posX As Integer = 0, Optional ByVal posY As Integer = 1, Optional ByVal tolerance As Double = 0.01) As Integer
        FuncFindCoordinatesPointToArray = -1
        Try
            If IsNothing(ArrayPoint) = False Then
                If ArrayPoint.Length > 0 Then
                    For i As Integer = 0 To ArrayPoint.GetUpperBound(1)
                        If IsNothing(ArrayPoint(posX, i)) = False And IsNothing(ArrayPoint(posY, i)) = False Then
                            If IsNumeric(ArrayPoint(posX, i)) = True And IsNumeric(ArrayPoint(posY, i)) = True Then
                                Dim x As Double = ArrayPoint(posX, i)
                                Dim y As Double = ArrayPoint(posY, i)
                                If Math.Abs(x - pt1.X) <= tolerance And Math.Abs(y - pt1.Y) <= tolerance Then
                                    Return i
                                End If
                            End If
                        End If
                    Next i
                End If
            End If
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'функция ищет значение в одномерном массиве
    Public Shared Function getValueToArray(ByVal ArrayData As String(), ByVal value As String) As Integer
        getValueToArray = -1
        Try
            If IsNothing(value) = False Then
                If IsNothing(ArrayData) = False Then
                    If IsArray(ArrayData) = True Then
                        For i As Integer = 0 To ArrayData.Length - 1
                            Dim userValue As String = ArrayData(i)
                            If IsNothing(userValue) = False Then
                                If userValue.Trim Like value.Trim Then
                                    Return i
                                End If
                            End If
                        Next i
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'записывает значение в двумерный массив
    Public Shared Function setValueToArray2d(ByVal ArrayData As String(,), ByVal nameField As String, ByVal value As String, Optional indexField As Integer = 0, Optional indexVal As Integer = 1) As Boolean
        setValueToArray2d = False
        If IsNothing(nameField) Then Return False
        If IsArray(ArrayData) = False Then Return False
        If ArrayData.GetUpperBound(0) < indexField Then Return False
        If ArrayData.GetUpperBound(0) < indexVal Then Return False
        Try
            If IsArray(ArrayData) = True Then
                For i As Integer = 0 To ArrayData.GetUpperBound(1)
                    Dim userField As String = ArrayData(indexField, i)
                    If IsNothing(userField) = False Then
                        If userField.Trim Like nameField.Trim Then
                            ArrayData(indexVal, i) = value
                            Return True
                        End If
                    End If
                Next i
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    '===================================================================================================
    'функция перенумеровывает словарь
    ''' <summary>
    ''' Перенумеровывает ключи словаря, начиная с заданного номера.
    ''' Работает с любым типом значения.
    ''' Порядок обхода — по возрастанию старых ключей.
    ''' </summary>
    ''' <typeparam name="TValue">Тип значения словаря.</typeparam>
    ''' <param name="source">Исходный словарь.</param>
    ''' <param name="startNumber">Начальный номер (по умолчанию 1).</param>
    ''' <returns>Новый словарь с ключами startNumber, startNumber+1, ...</returns>
    Public Shared Function RenumberDictionary(Of TValue)(ByVal source As Dictionary(Of Integer, TValue), Optional ByVal startNumber As Integer = 1) As Dictionary(Of Integer, TValue)
        Dim result As New Dictionary(Of Integer, TValue)()
        If source Is Nothing OrElse source.Count = 0 Then
            Return result
        End If
        Dim number As Integer = startNumber
        For Each kvp As KeyValuePair(Of Integer, TValue) In source.OrderBy(Function(k) k.Key)
            result.Add(number, kvp.Value)
            number += 1
        Next
        Return result
    End Function



    '===================================================================================================
    'функция вычисляет точку пересечения двух отрезков
    Public Shared Function FuncIntersectLines(ByVal Pt1 As Point, ByVal Pt2 As Point, ByVal Pt3 As Point, ByVal pt4 As Point, ByRef InPoint As Point) As Boolean
        FuncIntersectLines = False
        Dim x1 As Double = Pt1.X
        Dim y1 As Double = Pt1.Y

        Dim x2 As Double = Pt2.X
        Dim y2 As Double = Pt2.Y

        Dim x3 As Double = Pt3.X
        Dim y3 As Double = Pt3.Y

        Dim x4 As Double = pt4.X
        Dim y4 As Double = pt4.Y
        Try
            Dim d As Double = (Pt1.X - Pt2.X) * (pt4.Y - Pt3.Y) - (Pt1.Y - Pt2.Y) * (pt4.X - Pt3.X)
            Dim da As Double = (Pt1.X - Pt3.X) * (pt4.Y - Pt3.Y) - (Pt1.Y - Pt3.Y) * (pt4.X - Pt3.X)
            Dim db As Double = (Pt1.X - Pt2.X) * (Pt1.Y - Pt3.Y) - (Pt1.Y - Pt2.Y) * (Pt1.X - Pt3.X)

            Dim ta As Double = da / d
            Dim tb As Double = db / d

            If (ta >= 0 And ta <= 1 And tb >= 0 And tb <= 1) Then
                Dim dx As Double = Pt1.X + ta * (Pt2.X - Pt1.X)
                Dim dy As Double = Pt1.Y + ta * (Pt2.Y - Pt1.Y)
                InPoint = New Point(dx, dy)
                Return True
            End If
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'нахождение расстояние между двумя точками
    Public Shared Function GetDistanceRoundedToMillimeter(firstPoint As Point, secondPoint As Point) As Double

        If firstPoint Is Nothing OrElse secondPoint Is Nothing Then
            Throw New ArgumentNullException("Точки не могут быть Nothing.")
        End If
        If firstPoint.IsEmpty OrElse secondPoint.IsEmpty Then
            Return 0.0
        End If

        ' Расстояние между точками (2D)
        Dim dist As Double = firstPoint.Distance(secondPoint)

        ' Округление до 1 мм = 0.001 м
        Return Math.Round(dist, 3, MidpointRounding.AwayFromZero)
    End Function

    ' Положительное смещение удлиняет отрезок, отрицательное укорачивает.
    Public Shared Function extendLine(ByRef startPoint As Point, ByRef endPoint As Point,
                                      ByVal startLenght As Double, ByVal endLenght As Double,
                                      Optional round As Integer = 3) As Boolean
        If startPoint Is Nothing OrElse endPoint Is Nothing Then Return False
        If startPoint.IsEmpty OrElse endPoint.IsEmpty OrElse round < 0 OrElse round > 15 Then Return False

        Dim segment As New LineSegment(startPoint.Coordinate, endPoint.Coordinate)
        Dim length As Double = segment.Length
        If Not (length > 0) OrElse Double.IsInfinity(length) Then Return False

        Dim startFraction As Double = -startLenght / length
        Dim endFraction As Double = 1 + endLenght / length
        If Not (startFraction < endFraction) Then Return False

        Dim newStart As Point = startPoint
        Dim newEnd As Point = endPoint
        If startLenght <> 0 Then newStart = CreateExtendedPoint(startPoint, segment, startFraction, round)
        If endLenght <> 0 Then newEnd = CreateExtendedPoint(endPoint, segment, endFraction, round)
        If Not newStart.Coordinate.IsValid OrElse Not newEnd.Coordinate.IsValid Then Return False

        ' Округление может совместить концы или поменять их порядок.
        Dim directionX As Double = (segment.P1.X - segment.P0.X) / length
        Dim directionY As Double = (segment.P1.Y - segment.P0.Y) / length
        Dim projectedLength As Double = (newEnd.X - newStart.X) * directionX +
                                        (newEnd.Y - newStart.Y) * directionY
        If Not (projectedLength > 0) Then Return False

        startPoint = newStart
        endPoint = newEnd
        Return True
    End Function

    Private Shared Function CreateExtendedPoint(point As Point, segment As LineSegment,
                                                fraction As Double, digits As Integer) As Point
        Dim position As Coordinate = segment.PointAlong(fraction)
        Dim coordinates As CoordinateSequence = point.CoordinateSequence.Copy()
        coordinates.SetX(0, Math.Round(position.X, digits))
        coordinates.SetY(0, Math.Round(position.Y, digits))

        Dim startZ As Double = segment.P0.Z
        Dim endZ As Double = segment.P1.Z
        If coordinates.HasZ AndAlso Not (Double.IsNaN(startZ) OrElse Double.IsNaN(endZ) OrElse
                                        Double.IsInfinity(startZ) OrElse Double.IsInfinity(endZ)) Then
            coordinates.SetZ(0, Math.Round(startZ + fraction * (endZ - startZ), digits))
        End If

        Dim result As Point = point.Factory.CreatePoint(coordinates)
        result.UserData = point.UserData
        Return result
    End Function
    '========================================================================================================
    'вычисление координаты точки на отрезке
    Public Shared Function GetPointAtDistance(startPoint As Point, endPoint As Point, distance As Double, Optional ByRef z As Double = 0) As Point

        If startPoint Is Nothing OrElse endPoint Is Nothing Then
            Throw New ArgumentNullException("Точки не могут быть Nothing.")
        End If
        If startPoint.IsEmpty OrElse endPoint.IsEmpty Then
            Return Nothing
        End If

        ' Длина отрезка
        Dim segmentLength As Double = startPoint.Distance(endPoint)

        ' Если точки совпадают — отрезок нулевой длины
        If segmentLength < 0.000000000001 Then
            If Math.Abs(distance) < 0.000000000001 Then
                Return startPoint.Factory.CreatePoint(startPoint.Coordinate)
            End If
            Return Nothing
        End If

        ' Если расстояние вне диапазона — возвращаем Nothing
        If distance < 0 OrElse distance > segmentLength Then
            Return Nothing
        End If

        ' Коэффициент пропорциональности
        Dim t As Double = distance / segmentLength

        ' Интерполяция координат
        Dim sx As Double = startPoint.X
        Dim sy As Double = startPoint.Y
        Dim ex As Double = endPoint.X
        Dim ey As Double = endPoint.Y

        Dim newX As Double = sx + (ex - sx) * t
        Dim newY As Double = sy + (ey - sy) * t

        ' Z-координата (если есть)
        Dim sz As Double = startPoint.Coordinate.Z
        Dim ez As Double = endPoint.Coordinate.Z
        z = sz + (ez - sz) * t

        Return startPoint.Factory.CreatePoint(New Coordinate(newX, newY))
    End Function
    '===================================================================================================
    'функция ищет координаты середины отрезка
    Public Shared Function FuncFindCenterLine(ByVal startPoint As Point, ByVal endPoint As Point) As Point
        FuncFindCenterLine = New Point(-1, -1, -1)
        Try
            FuncFindCenterLine = New Point((startPoint.X + endPoint.X) / 2, (startPoint.Y + endPoint.Y) / 2, (startPoint.Z + endPoint.Z) / 2)
        Catch ex As Exception
        End Try
    End Function
    '===================================================================================================
    'функция ищет центр окружности по координатам 3 точек
    Public Shared Function FuncFindCenterCircleByThreePoint(ByVal pt1 As Point, ByVal pt2 As Point, ByVal pt3 As Point) As Point
        FuncFindCenterCircleByThreePoint = Nothing
        Try
            Dim X1 As Double = pt1.X
            Dim Y1 As Double = pt1.Y

            Dim X2 As Double = pt2.X
            Dim Y2 As Double = pt2.Y

            Dim X3 As Double = pt3.X
            Dim Y3 As Double = pt3.Y

            Dim A As Double = X2 - X1
            Dim B As Double = Y2 - Y1
            Dim C As Double = X3 - X1
            Dim D As Double = Y3 - Y1

            Dim E As Double = A * (X1 + X2) + B * (Y1 + Y2)
            Dim F As Double = C * (X1 + X3) + D * (Y1 + Y3)
            Dim G As Double = 2 * (A * (Y3 - Y2) - B * (X3 - X2))
            If G = 0 Then
                Exit Function
            End If

            Dim Cx As Double = Math.Round((D * E - B * F) / G, 3)
            Dim Cy As Double = Math.Round((A * F - C * E) / G, 3)
            Return New Point(Cx, Cy)
        Catch ex As Exception
        End Try
    End Function
    '====================================================================================================
    'функция ищет полярные координаты по углу и расстоянию
    Public Shared Function FuncReturnPolarCoordinates2(ByVal startPoint As Point, ByVal a As Double, ByVal l As Double, Optional round As Integer = 3) As Point
        FuncReturnPolarCoordinates2 = New Point(-1, -1)
        Try
            Dim X As Double = startPoint.X + l * Math.Cos(a)
            Dim Y As Double = startPoint.Y + l * Math.Sin(a)
            FuncReturnPolarCoordinates2 = New Point(Math.Round(X, round), Math.Round(Y, round))
        Catch ex As Exception
        End Try
    End Function
    '====================================================================================================
    'функция вычисляет площадь полигона по коллекции точек
    Public Shared Function getAreaPolygon(ByVal pt3dCollection As Polygon, Optional RoundVertZn As Integer = 2, Optional RoundAreatZn As Integer = 0) As Double
        Dim result As Double = 0
        Try
            If IsNothing(pt3dCollection) Then Return 0
            If pt3dCollection.IsEmpty Then Return 0

            'площадь внешнего кольца минус площади внутренних колец (островков)
            Dim exteriorArea As Double = RingAreaByCoordinates(pt3dCollection.Shell.Coordinates, RoundVertZn)
            Dim interiorArea As Double = 0
            For Each hole As LineString In pt3dCollection.Holes
                interiorArea += RingAreaByCoordinates(hole.Coordinates, RoundVertZn)
            Next
            result = Math.Round(Math.Abs(exteriorArea - interiorArea), RoundAreatZn)
        Catch ex As Exception
            result = 0
        End Try
        Return result
    End Function
    '====================================================================================================
    'вспомогательная функция: площадь одного замкнутого кольца по формуле шнуровки с округлением вершин
    Private Shared Function RingAreaByCoordinates(ByVal coords As Coordinate(), ByVal RoundVertZn As Integer) As Double
        RingAreaByCoordinates = 0
        If IsNothing(coords) Then Return 0
        If coords.Length < 3 Then Return 0

        Dim psqr As Double = 0
        Dim x1, y1, x2, y2 As Double
        For i As Integer = 0 To coords.Length - 2
            x1 = Math.Round(coords(i).X, RoundVertZn)
            y1 = Math.Round(coords(i).Y, RoundVertZn)
            x2 = Math.Round(coords(i + 1).X, RoundVertZn)
            y2 = Math.Round(coords(i + 1).Y, RoundVertZn)
            psqr += (y1 + y2) * (x1 - x2)
        Next
        'замыкающий сегмент добавляем только если кольцо разомкнуто
        '(округление симметричное с обеих сторон сравнения)
        Dim xFirst As Double = Math.Round(coords(0).X, RoundVertZn)
        Dim yFirst As Double = Math.Round(coords(0).Y, RoundVertZn)
        Dim xLast As Double = Math.Round(coords(coords.Length - 1).X, RoundVertZn)
        Dim yLast As Double = Math.Round(coords(coords.Length - 1).Y, RoundVertZn)
        If xFirst <> xLast OrElse yFirst <> yLast Then
            psqr += (yLast + yFirst) * (xLast - xFirst)
        End If
        RingAreaByCoordinates = Math.Abs(psqr) / 2
    End Function
    '====================================================================================================
    'функция преобразут форматирует число с нужным количеством знаков после запятой
    Public Shared Function formatNumber(ByVal Dist As Double, Optional ByVal r As Integer = 2) As String
        Try
            Dim ind As Integer = r - 1
            Dist = Math.Round(Dist, r)
            'преобразуем в строку
            Dim NumbStr As String = CStr(Dist)
            Dim pos1 As Integer = NumbStr.LastIndexOf(".")
            If pos1 > -1 Then
                Dim ost As String = Mid(NumbStr, pos1 + 2)
                'смотрим сколько символов после точки
                ind = r - ost.Length - 1
            Else
                NumbStr = NumbStr & "."
            End If
            If ind > -1 Then
                For i As Integer = 0 To ind
                    NumbStr = NumbStr & "0"
                Next i
            End If
            formatNumber = NumbStr
        Catch
            formatNumber = Dist
            Exit Function
        End Try
    End Function

    ''' <summary>
    ''' Находит первое вхождение числа в строке и возвращает его.
    ''' Поддерживает знак минус, целые и дробные числа (разделитель '.' или ',').
    ''' Если число не найдено — возвращает Nothing.
    ''' </summary>
    ''' <param name="input">Входная строка</param>
    ''' <returns>Число (Double) или Nothing, если число не найдено</returns>
    Public Shared Function ExtractNumber(ByVal input As String) As Double
        If String.IsNullOrEmpty(input) Then Return 0.0
        ' Регулярное выражение:
        '   -?            — необязательный минус
        '   \d+           — одна или более цифр
        '   ([.,]\d+)?    — необязательная дробная часть (точка или запятая + цифры)
        Dim m As Match = Regex.Match(input, "-?\d+([.,]\d+)?")
        If Not m.Success Then Return 0.0
        ' Нормализуем запятую в точку для корректного парсинга
        Dim numberStr As String = m.Value.Replace(","c, "."c)
        Dim result As Double
        If Double.TryParse(numberStr, NumberStyles.Float, CultureInfo.InvariantCulture, result) Then
            Return result
        End If
        Return 0.0
    End Function
    '============================================================================================================================
    'полярные координаты: точка на расстоянии lenght от startPoint под углом angle (радианы)
    Public Shared Function getPolarCoordinates(startPoint As Point, angle As Double, lenght As Double, Optional round As Integer = 3) As Point
        Dim result As Point = startPoint
        Try
            Dim X As Double = startPoint.X + lenght * Math.Cos(angle)
            Dim Y As Double = startPoint.Y + lenght * Math.Sin(angle)
            result = New Point(Math.Round(X, round), Math.Round(Y, round))
        Catch ex As Exception
        End Try
        Return result
    End Function
    'градусы в радианы
    Public Shared Function DegreesToRadians(degrees As Double) As Double
        Return degrees * Math.PI / 180
    End Function
    'радианы в градусы
    Public Shared Function RadiansToDegrees(radians As Double) As Double
        Return radians * 180 / Math.PI
    End Function
End Class
