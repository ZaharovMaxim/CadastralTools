Option Strict On

Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports Excel = Microsoft.Office.Interop.Excel

' Координаты хранятся в геодезическом порядке. Перестановка осей выполняется только при построении.
Public Class ImportedPoint
    Public RowNumber As Integer
    Public X As Double
    Public Y As Double
    Public Z As Double
    Public Values As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
End Class

Public Class ImportedPointGroup
    Public ReadOnly Points As New List(Of ImportedPoint)
    Public Closed As Boolean
End Class

Public Class ImportPointFile
    Public ReadOnly Groups As New List(Of ImportedPointGroup)
    Public ReadOnly Headers As New List(Of String)
    Private current As ImportedPointGroup

    ' Пустые строки разделяют группы, включая пропуски между строками листа Excel.
    Public Shared Function Load(fileName As String, Optional separator As String = "") As ImportPointFile
        Dim data As New ImportPointFile()
        Select Case Path.GetExtension(fileName).ToLowerInvariant()
            Case ".xls", ".xlsx"
                data.ReadExcel(fileName)
            Case ".csv", ".txt"
                data.ReadText(fileName, separator)
            Case Else
                Throw New InvalidDataException("Выберите TXT, CSV, XLS или XLSX.")
        End Select
        If data.Headers.Count = 0 Then Throw RowError(1, "Отсутствует заголовок с полями X и Y.")
        data.FinishGroup()
        If data.Groups.Count = 0 Then Throw RowError(2, "После заголовка нет точек.")
        data.FillNumbers()
        Return data
    End Function

    ' Сохраняем заданные номера. Для пропусков выбираем свободные номера по всему файлу.
    Private Sub FillNumbers()
        If Not Headers.Contains("NUMBER", StringComparer.OrdinalIgnoreCase) Then Headers.Insert(0, "NUMBER")
        Dim used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each group In Groups
            For Each point In group.Points
                Dim number As String = Nothing
                If point.Values.TryGetValue("NUMBER", number) AndAlso number <> "" Then used.Add(number)
            Next
        Next
        Dim nextNumber As Integer = 1
        For Each group In Groups
            For Each point In group.Points
                Dim number As String = Nothing
                If point.Values.TryGetValue("NUMBER", number) AndAlso number <> "" Then Continue For
                While used.Contains(nextNumber.ToString())
                    nextNumber += 1
                End While
                point.Values("NUMBER") = nextNumber.ToString()
                nextNumber += 1
            Next
        Next
    End Sub

    Public Shared Function RowError(row As Integer, message As String) As InvalidDataException
        Return New InvalidDataException($"Строка {row}. {message}")
    End Function

    Public Shared Function TryNumber(value As String, ByRef number As Double) As Boolean
        Return Double.TryParse(value.Replace(","c, "."c), NumberStyles.Float, CultureInfo.InvariantCulture, number) AndAlso
            Not Double.IsNaN(number) AndAlso Not Double.IsInfinity(number)
    End Function

    Private Shared Function Coordinate(point As ImportedPoint, key As String) As Double
        Dim value As String = point.Values(key)
        Dim number As Double
        If Not TryNumber(value, number) Then Throw RowError(point.RowNumber, $"Поле {key}. Ожидалось число, получено «{value}».")
        Return number
    End Function

    Private Sub ReadRow(row As Integer, cells As String())
        If row = 1 Then
            For Each key As String In cells
                If key = "" Then Throw RowError(1, $"Пустое имя столбца {Headers.Count + 1}.")
                If Headers.Contains(key, StringComparer.OrdinalIgnoreCase) Then Throw RowError(1, $"Повторяется поле «{key}».")
                Headers.Add(key)
            Next
            For Each key As String In {"X", "Y"}
                If Not Headers.Contains(key, StringComparer.OrdinalIgnoreCase) Then Throw RowError(1, $"Нет обязательного поля {key}.")
            Next
            If Headers.Contains("Z", StringComparer.OrdinalIgnoreCase) AndAlso Headers.Contains("H", StringComparer.OrdinalIgnoreCase) Then
                Throw RowError(1, "Для высоты укажите одно поле Z или H.")
            End If
            Return
        End If
        If cells.All(Function(s) s.Length = 0) Then
            FinishGroup()
            Return
        End If
        If cells.Length <> Headers.Count Then Throw RowError(row, $"Столбцов в заголовке {Headers.Count}, в строке {cells.Length}.")
        Dim point As New ImportedPoint With {.RowNumber = row}
        For i As Integer = 0 To Headers.Count - 1
            point.Values.Add(Headers(i), cells(i))
        Next
        point.X = Coordinate(point, "X")
        point.Y = Coordinate(point, "Y")
        For Each key As String In {"Z", "H"}
            If point.Values.ContainsKey(key) AndAlso point.Values(key) <> "" Then point.Z = Coordinate(point, key)
        Next
        If current Is Nothing Then current = New ImportedPointGroup()
        current.Points.Add(point)
    End Sub

    Private Sub FinishGroup()
        If current Is Nothing Then Return
        Dim points = current.Points
        If points.Count > 1 AndAlso points.First.X = points.Last.X AndAlso points.First.Y = points.Last.Y Then
            current.Closed = True
            points.RemoveAt(points.Count - 1)
        End If
        Groups.Add(current)
        current = Nothing
    End Sub

    Private Sub ReadText(fileName As String, separator As String)
        Dim lines As String()
        Try
            lines = File.ReadAllLines(fileName, New UTF8Encoding(False, True))
        Catch ex As DecoderFallbackException
            lines = File.ReadAllLines(fileName, Encoding.GetEncoding(1251))
        End Try
        If lines.Length = 0 Then Return
        If separator = "" Then
            separator = {vbTab, ";", ",", " "}.FirstOrDefault(Function(s) lines(0).Contains(s))
            If separator Is Nothing Then Throw RowError(1, "Не найден разделитель столбцов X и Y.")
        End If
        For i As Integer = 0 To lines.Length - 1
            If String.IsNullOrWhiteSpace(lines(i)) Then
                If i = 0 Then Throw RowError(1, "Ожидался заголовок с полями X и Y.")
                FinishGroup()
            Else
                ReadRow(i + 1, SplitRow(lines(i), separator(0), i + 1))
            End If
        Next
    End Sub

    ' Разделители внутри кавычек входят в значение, двойные кавычки обозначают одну.
    Private Shared Function SplitRow(line As String, separator As Char, row As Integer) As String()
        Dim result As New List(Of String)
        Dim field As New StringBuilder()
        Dim quoted As Boolean = False, ended As Boolean = False
        For i As Integer = 0 To line.Length - 1
            Dim ch As Char = line(i)
            If quoted Then
                If ch <> """"c Then
                    field.Append(ch)
                ElseIf i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                    field.Append(ch)
                    i += 1
                Else
                    quoted = False
                    ended = True
                End If
            ElseIf ch = separator Then
                If separator <> " "c OrElse field.Length > 0 OrElse ended Then result.Add(field.ToString().Trim())
                field.Clear()
                ended = False
            ElseIf ended Then
                If Not Char.IsWhiteSpace(ch) Then Throw RowError(row, "Лишний текст после закрывающей кавычки.")
            ElseIf ch = """"c Then
                If field.ToString().Trim().Length > 0 Then Throw RowError(row, "Кавычка внутри поля без экранирования.")
                quoted = True
            Else
                field.Append(ch)
            End If
        Next
        If quoted Then Throw RowError(row, "Нет закрывающей кавычки.")
        If separator <> " "c OrElse field.Length > 0 OrElse ended Then result.Add(field.ToString().Trim())
        Return result.ToArray()
    End Function

    ' Первый лист читаем одним обращением к Excel. Не запускаем макросы и не обновляем внешние ссылки.
    Private Sub ReadExcel(fileName As String)
        Dim app As Excel.Application = Nothing
        Dim books As Excel.Workbooks = Nothing, book As Excel.Workbook = Nothing
        Dim sheets As Excel.Sheets = Nothing, sheet As Excel.Worksheet = Nothing
        Dim used As Excel.Range = Nothing
        Try
            app = New Excel.Application()
            app.DisplayAlerts = False
            app.EnableEvents = False
            CallByName(app, "AutomationSecurity", CallType.Let, 3) ' msoAutomationSecurityForceDisable
            books = app.Workbooks
            book = books.Open(fileName, UpdateLinks:=0, [ReadOnly]:=True, AddToMru:=False, IgnoreReadOnlyRecommended:=True)
            sheets = book.Worksheets
            sheet = DirectCast(sheets.Item(1), Excel.Worksheet)
            used = sheet.UsedRange
            If used.Row <> 1 Then Throw RowError(1, "Заголовок должен быть в первой строке листа.")
            Dim values = TryCast(used.Value2, Object(,))
            If values Is Nothing Then Throw RowError(1, "Нет заголовка с полями X и Y.")
            Dim width As Integer = values.GetLength(1)
            While width > 0 AndAlso String.IsNullOrWhiteSpace(Convert.ToString(values(1, width)))
                width -= 1
            End While
            For row As Integer = 1 To values.GetLength(0)
                Dim cells(width - 1) As String
                For col As Integer = 1 To values.GetLength(1)
                    Dim value = values(row, col)
                    If TypeOf value Is ErrorWrapper Then Throw RowError(row, $"Ошибка Excel в столбце {col}.")
                    Dim s = Convert.ToString(value, CultureInfo.InvariantCulture).Trim()
                    If col <= width Then
                        cells(col - 1) = s
                    ElseIf s <> "" Then
                        Throw RowError(row, $"Нет заголовка у столбца {col}.")
                    End If
                Next
                ReadRow(row, cells)
            Next
        Finally
            Try
                If book IsNot Nothing Then book.Close(False)
            Finally
                If app IsNot Nothing Then app.Quit()
                For Each obj As Object In New Object() {used, sheet, sheets, book, books, app}
                    If obj IsNot Nothing Then Marshal.FinalReleaseComObject(obj)
                Next
            End Try
        End Try
    End Sub
End Class

' Описание блока и его полей из выбранной строки шаблона.
Public Class ImportPointBlock
    Public ReadOnly XmlFile As String
    Public ReadOnly Category As String
    Public ReadOnly Table As String
    Public ReadOnly Description As String
    Public ReadOnly Name As String
    Public ReadOnly PropertyTable As String
    Public ReadOnly Tags As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Public ReadOnly Defaults As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Public Properties As String(,) = {}

    Public Sub New(path As String, categoryName As String, tableName As String, descriptionText As String)
        XmlFile = path
        Category = categoryName
        Table = tableName
        Description = descriptionText
        If Not TemplateXML.FuncReadPropertiesObjectToXML(path, Category, Table, StructureElement.typeGeometryObject.block, Description, Properties) Then
            Throw New InvalidDataException("Выберите описание блока в таблице шаблона.")
        End If
        Name = MathFunction.findValueToArray2d(Properties, "Name")
        If String.IsNullOrWhiteSpace(Name) Then Throw New InvalidDataException("В шаблоне не задано имя блока.")
        PropertyTable = MathFunction.findValueToArray2d(Properties, "PS")
        Dim attributes As String(,) = {}
        If TemplateXML.FuncReadBlockAttributesInfoToXML(path, Name, attributes) Then
            For i As Integer = 1 To attributes.GetUpperBound(0)
                Tags.Add(MathFunction.findValueToArray2d(attributes, "TagAttribute", 0, i))
            Next
        End If
        If Not String.IsNullOrWhiteSpace(PropertyTable) Then
            Dim fields As String(,) = {}
            If Not TemplateXML.FuncReadTablePSToXML(path, PropertyTable, fields) Then
                Throw New InvalidDataException($"В шаблоне не найдена таблица PropertySet «{PropertyTable}».")
            End If
            For i As Integer = 0 To fields.GetUpperBound(1)
                Defaults.Add(fields(0, i), fields(4, i))
            Next
        End If
    End Sub

    Public Sub ValidateHeaders(headers As IEnumerable(Of String))
        For Each key In headers
            Select Case key.ToUpperInvariant()
                Case "X", "Y", "NUMBER", "Z", "H"
                    Continue For
            End Select
            If Not Tags.Contains(key) AndAlso Not Defaults.ContainsKey(key) Then
                Throw ImportPointFile.RowError(1, $"Столбец «{key}» не найден в атрибутах блока {Name} или его PropertySet «{PropertyTable}».")
            End If
        Next
    End Sub

    Public Shared Function TryValue(point As ImportedPoint, key As String, ByRef value As String) As Boolean
        If point.Values.TryGetValue(key, value) Then Return True
        Select Case key.ToUpperInvariant()
            Case "NUM_GEOPOINT"
                Return point.Values.TryGetValue("NUMBER", value)
            Case "H"
                Return point.Values.TryGetValue("Z", value)
            Case "Z"
                Return point.Values.TryGetValue("H", value)
        End Select
        Return False
    End Function
End Class
