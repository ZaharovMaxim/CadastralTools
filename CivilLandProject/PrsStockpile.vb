Option Strict On

Imports NetTopologySuite.Geometries

''' <summary>Размеры одного бурта ПРС и контур его основания в плане. Длины в метрах.</summary>
Public NotInheritable Class PrsStockpile
    Private Const OverlapMessage As String = "На повороте или у торца бурт перекрывает сам себя. Измените траекторию или разделите объём на несколько буртов."

    Public ReadOnly Property LooseVolume As Double
    Public ReadOnly Property AxisLength As Double
    Public ReadOnly Property Height As Double
    Public ReadOnly Property TopWidth As Double
    Public ReadOnly Property BaseWidth As Double
    Public ReadOnly Property EndExtension As Double
    Public ReadOnly Property Footprint As Polygon

    Private Sub New(volume As Double, length As Double, h As Double, width As Double, extension As Double, outline As Polygon)
        LooseVolume = volume
        AxisLength = length
        Height = h
        TopWidth = width
        EndExtension = extension
        BaseWidth = width + 2 * extension
        Footprint = outline
    End Sub

    ''' <summary>Объём грунта после разрыхления, м³. Для уже разрыхлённого грунта коэффициент равен 1.</summary>
    Public Shared Function GetLooseVolume(volume As Double, factor As Double) As Double
        Dim result = volume * factor
        If Not (volume > 0 AndAlso factor >= 1 AndAlso result > 0 AndAlso result < Double.PositiveInfinity) Then
            Throw New ArgumentException("Укажите положительный объём грунта и коэффициент разрыхления не менее 1.")
        End If
        Return result
    End Function

    ''' <summary>Подбирает высоту на горизонтальном основании. Ось проходит по верху бурта.
    ''' Боковые и торцевые откосы одинаковы (1 по вертикали к m по горизонтали).
    ''' На глубине y от верха площадь слоя равна (L + 2my) · (b + 2my).
    ''' Интеграл от 0 до h учитывает оба торца и углы без двойного счёта.</summary>
    Public Shared Function Calculate(axis As LineString, volume As Double, factor As Double,
                                     topWidth As Double, slope As Double) As PrsStockpile
        Dim target = GetLooseVolume(volume, factor)
        If Not (topWidth > 0 AndAlso topWidth < Double.PositiveInfinity AndAlso
                slope > 0 AndAlso slope < Double.PositiveInfinity) Then
            Throw New ArgumentException("Ширина верха и заложение откоса должны быть положительными.")
        End If
        If axis Is Nothing OrElse axis.IsEmpty OrElse axis.IsClosed OrElse Not axis.IsValid Then
            Throw New ArgumentException("Укажите разомкнутую полилинию ненулевой длины.")
        End If

        ' XY-копия без округления размеров до миллиметров при буферизации и без изменения исходной линии.
        Dim factory As New GeometryFactory()
        Dim points = axis.Coordinates.Select(Function(pt) New Coordinate(pt.X, pt.Y)).ToArray()
        Dim path = FuncNetTopologySuite.RemoveDuplicateVertices(factory.CreateLineString(points), 1.0E-9)
        If path Is Nothing OrElse path.IsEmpty OrElse Not (path.Length > 0 AndAlso path.Length < Double.PositiveInfinity) OrElse
           path.IsClosed OrElse Not path.IsSimple Then
            Throw New ArgumentException("Ось бурта должна быть разомкнутой, без самопересечений и обратных ходов.")
        End If
        Dim length = path.Length

        ' Объём строго возрастает. Верхняя граница — высота при вертикальных стенках.
        Dim low As Double = 0
        Dim high = target / (length * topWidth)
        If Not (high > 0 AndAlso high < Double.PositiveInfinity) Then Throw New ArgumentException("Проверьте размеры бурта.")
        For iteration As Integer = 1 To 80
            Dim mid = low + (high - low) / 2
            Dim run = slope * mid
            Dim capacity = mid * (length * topWidth + run * (length + topWidth) + 4.0 / 3.0 * run * run)
            If capacity < target Then
                low = mid
            Else
                high = mid
            End If
        Next

        ' Продлеваем только концы вдоль первого и последнего сегмента. Изломы оси остаются на месте.
        Dim extension = slope * high
        Dim width = topWidth + 2 * extension
        points = path.Coordinates
        Dim last = points.Length - 1
        Dim firstSegment As New LineSegment(points(0), points(1))
        Dim lastSegment As New LineSegment(points(last - 1), points(last))
        points(0) = firstSegment.PointAlong(-extension / firstSegment.Length)
        points(last) = lastSegment.PointAlong(1 + extension / lastSegment.Length)
        Dim baseAxis = factory.CreateLineString(points)
        If baseAxis.IsClosed OrElse Not baseAxis.IsSimple Then Throw New ArgumentException(OverlapMessage)

        Dim outline = CreateFootprint(baseAxis, width)
        Return New PrsStockpile(target, length, high, topWidth, extension, outline)
    End Function

    ''' <summary>Симметричный буфер с прямыми торцами. На поворотах смещённые прямые
    ''' пересекаются на биссектрисе. Углы не срезаются, площадь сохраняется равной L × B.</summary>
    Private Shared Function CreateFootprint(axis As LineString, width As Double) As Polygon
        Dim points = axis.Coordinates
        Dim last = points.Length - 1
        Dim left(last), right(last) As Coordinate
        Dim prevX As Double = 0, prevY As Double = 0
        For i As Integer = 0 To last
            Dim dx = prevX, dy = prevY
            If i < last Then
                Dim length = points(i).Distance(points(i + 1))
                dx = (points(i + 1).X - points(i).X) / length
                dy = (points(i + 1).Y - points(i).Y) / length
            End If
            If i = 0 Then
                prevX = dx
                prevY = dy
            End If
            ' Вектор смещения имеет проекцию B/2 на каждую из двух единичных нормалей.
            Dim divisor = 1 + prevX * dx + prevY * dy
            If divisor <= 1.0E-12 Then Throw New ArgumentException(OverlapMessage)
            Dim scale = width / (2 * divisor)
            Dim offsetX = -(prevY + dy) * scale
            Dim offsetY = (prevX + dx) * scale
            left(i) = New Coordinate(points(i).X + offsetX, points(i).Y + offsetY)
            right(i) = New Coordinate(points(i).X - offsetX, points(i).Y - offsetY)
            If i > 0 Then
                ' На тесном повороте внутренняя кромка может пойти в обратную сторону.
                Dim alongLeft = (left(i).X - left(i - 1).X) * prevX + (left(i).Y - left(i - 1).Y) * prevY
                Dim alongRight = (right(i).X - right(i - 1).X) * prevX + (right(i).Y - right(i - 1).Y) * prevY
                If alongLeft < 0 OrElse alongRight < 0 Then Throw New ArgumentException(OverlapMessage)
            End If
            prevX = dx
            prevY = dy
        Next

        Dim ring = axis.Factory.CreateLineString(left.Concat(right.Reverse()).Concat({left(0)}).ToArray())
        Try
            Return FuncNetTopologySuite.BuildZonePolygon(ring, Array.Empty(Of LineString)())
        Catch ex As ArgumentException
            Throw New ArgumentException(OverlapMessage, ex)
        End Try
    End Function
End Class
