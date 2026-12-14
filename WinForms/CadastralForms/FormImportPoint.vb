Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Windows.Forms
Imports ClosedXML.Excel
Imports Microsoft.Office.Interop.Excel
Imports Application = Microsoft.Office.Interop.Excel.Application

Public Class FormImportPoint
    Public boolShow As Boolean = False
    Public dictTemplates As Dictionary(Of String, String) = New Dictionary(Of String, String)
    Public PutchTemlateXML As String = ""
    Public categoryZn As String = ""
    Public tableZn As String = ""
    Public boolInsertBlkOnly As Boolean = False
    Public boolInsertBlkDrawPline As Boolean = False
    Public boolDrawPline As Boolean = False
    Public nameBlk As String = ""
    Public arrayData As String(,) = {}
    Public cols As CsvColumn() = {
    New CsvColumn("Number", GetType(Integer)),
    New CsvColumn("X", GetType(Double)),
    New CsvColumn("Y", GetType(Double)),
    New CsvColumn("Z", GetType(Double)),
    New CsvColumn("Desk", GetType(String))
}
    Public Sub New(ByVal generalDirectory As String)
        ' Этот вызов является обязательным для конструктора.
        InitializeComponent()
        dictTemplates = TemplateXML.readTemplatesXML(generalDirectory)
        If dictTemplates.Count > 0 Then
            PutchTemlateXML = dictTemplates.ElementAt(0).Value
            CBox_templateXML.DataSource = dictTemplates.Keys.ToList
        End If
        Dim arrayDataFormat As String() = {"Number,X,Y,Z,Desk", "Number,Y,X,Z,Desk", "Number,X,Y,Desk", "Number,Y,X,Desk", "X,Y,Desk", "Y,X,Desk"}
        CBox_dataFormat.DataSource = arrayDataFormat
        Dim arrayDataRazdCol As String() = {",", ";", " "}
        CBox_razdColumn.DataSource = arrayDataRazdCol
        Dim arrayDataRazdDec As String() = {".", ","}
        CBox_razdDecimal.DataSource = arrayDataRazdDec
    End Sub
    'поменяли шаблон
    Private Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_templateXML.SelectedIndexChanged
        '======================================================================
        Dim selectTemplateXML As String = CBox_templateXML.Text
        If dictTemplates.ContainsKey(selectTemplateXML) = True Then
            PutchTemlateXML = dictTemplates.Item(selectTemplateXML)
            Dim arrayCategoryObject As String() = {}
            If IO.File.Exists(PutchTemlateXML) = True Then
                Dim boolDeskPoint As Boolean = TemplateXML.FuncReadCategoryToXML(PutchTemlateXML, arrayCategoryObject)
                If arrayCategoryObject.Length > 0 Then
                    CBox_categoryZn.DataSource = arrayCategoryObject
                End If
            End If
        End If
    End Sub
    'меняем категорию
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_categoryZn.SelectedIndexChanged
        Dim selectTemplateXML As String = CBox_templateXML.Text
        Dim selectCategoryZn As String = CBox_categoryZn.Text
        If dictTemplates.ContainsKey(selectTemplateXML) = True Then
            PutchTemlateXML = dictTemplates.Item(selectTemplateXML)
            If selectCategoryZn.Trim.Length > 0 Then
                Dim arrayTableZn As String() = {}
                Dim boolReadTableZn As Boolean = TemplateXML.FuncReadTablesToXML(PutchTemlateXML, selectCategoryZn, arrayTableZn)
                CBox_tableZn.DataSource = arrayTableZn
            End If
        End If
    End Sub
    'меняем таблицу
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_tableZn.SelectedIndexChanged
        Dim selectTemplateXML As String = CBox_templateXML.Text
        Dim selectCategoryZn As String = CBox_categoryZn.Text
        Dim selectTableZn As String = CBox_tableZn.Text
        If dictTemplates.ContainsKey(selectTemplateXML) = True Then
            PutchTemlateXML = dictTemplates.Item(selectTemplateXML)
            If selectCategoryZn.Trim.Length > 0 Then
                If selectTableZn.Trim.Length > 0 Then
                    Dim arrayTypeObject As String() = {}
                    Dim boolReadTypeZn As Boolean = TemplateXML.FuncReadObjectToXML(PutchTemlateXML, selectCategoryZn, selectTableZn, StructureElement.typeGeometryObject.block, arrayTypeObject)
                    CBox_deckriptionBlk.DataSource = arrayTypeObject
                End If
            End If
        End If
    End Sub
    'вставлять толко блоки
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_insBlk.CheckedChanged
        boolInsertBlkOnly = True
        boolInsertBlkDrawPline = False
        boolDrawPline = False
    End Sub
    'вставить блок и нарисовать линию
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_insBlkAndPline.CheckedChanged
        boolInsertBlkOnly = False
        boolInsertBlkDrawPline = True
        boolDrawPline = False
    End Sub
    'рисовать линию
    Private Sub RBtn_drawPline_CheckedChanged(sender As Object, e As EventArgs) Handles RBtn_drawPline.CheckedChanged
        boolInsertBlkOnly = False
        boolInsertBlkDrawPline = False
        boolDrawPline = True
    End Sub
    '\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
    'выбираем файл
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Btn_selectFile.Click
        Dim selectedFile As String = ""
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Title = "Выберите файл"
            openFileDialog.Filter =
    "Все поддерживаемые файлы|*.txt;*.csv;*.xlsx;*.xls|" +
    "Текстовые файлы (*.txt)|*.txt|" +
    "CSV файлы (*.csv)|*.csv|" +
    "Excel файлы (*.xlsx;*.xls)|*.xlsx;*.xls|" +
    "Все файлы (*.*)|*.*"
            openFileDialog.FilterIndex = 1
            'openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            openFileDialog.InitialDirectory = "d:\Примеры NET\ДПТ_Nanocad\"
            openFileDialog.Multiselect = False ' Разрешить выбор только одного файла
            ' Показываем диалог и проверяем результат
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                ' Получаем выбранный файл
                selectedFile = openFileDialog.FileName
            End If
        End Using
        If IO.File.Exists(selectedFile) = False Then Exit Sub
        Dim ext As String = Path.GetExtension(selectedFile).ToLower()
        Dim decimalSeparator As String = CBox_razdDecimal.Text
        Dim fieldSeparator As String = CBox_razdColumn.Text
        Dim deskParam As Boolean = ChBox_DeskParam.Checked
        Select Case ext
            Case ".txt"
                LoadSimpleCSV(selectedFile, cols, False, decimalSeparator, fieldSeparator, deskParam)
            Case ".csv"
                LoadSimpleCSV(selectedFile, cols, False, decimalSeparator, fieldSeparator, deskParam)
            Case ".xlsx"
                LoadSimpleXlsxInterop(selectedFile, cols, False, decimalSeparator)
            Case Else
                MessageBox.Show($"Неподдерживаемый формат файла: {ext}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Select
        'LoadSimpleCSV(selectedFile)
    End Sub
    ''' </summary>
    ''' <param name="filePath">Путь к файлу.</param>
    ''' <param name="columns">Описание колонок (имя + тип + необязательность).</param>
    ''' <param name="hasHeader">Первая строка — заголовок.</param>
    ''' <param name="decimalSeparator">Разделитель дробной части: "." или ",".</param>
    ''' <param name="fieldSeparator">Разделитель полей: ",", ";", Tab и т.п.</param>
    ''' <param name="lastColumnTakesRest">
    '''   True — последняя колонка «съедает» все оставшиеся поля
    '''   (удобно для Desk, где может быть запятая).
    ''' </param>
    ''' <param name="encoding">Кодировка файла. По умолчанию UTF-8.</param>
    Private Sub LoadSimpleCSV(ByVal filePath As String,
                          ByVal columns As CsvColumn(),
                          Optional ByVal hasHeader As Boolean = False,
                          Optional ByVal decimalSeparator As String = ".",
                          Optional ByVal fieldSeparator As String = ",",
                          Optional ByVal lastColumnTakesRest As Boolean = True,
                          Optional ByVal encoding As Text.Encoding = Nothing)

        Try
            If encoding Is Nothing Then encoding = Global.System.Text.Encoding.UTF8
            If columns Is Nothing OrElse columns.Length = 0 Then
                MessageBox.Show("Не задано описание колонок.")
                Return
            End If

            Dim lines As String() = IO.File.ReadAllLines(filePath, encoding)
            If lines.Length = 0 Then Return

            ' --- Подготовка таблицы ---
            DataGridView_Coordinates.Columns.Clear()
            DataGridView_Coordinates.Rows.Clear()

            For Each c As CsvColumn In columns
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = c.Name
                col.HeaderText = c.Name
                DataGridView_Coordinates.Columns.Add(col)
            Next

            ' --- Культура для парсинга ---
            Dim culture As New Globalization.CultureInfo(Globalization.CultureInfo.InvariantCulture.Name)
            culture.NumberFormat.NumberDecimalSeparator = decimalSeparator

            Dim startIndex As Integer = If(hasHeader, 1, 0)
            Dim errors As Integer = 0
            Dim nCols As Integer = columns.Length

            For i As Integer = startIndex To lines.Length - 1
                Dim raw As String = lines(i)
                If String.IsNullOrWhiteSpace(raw) Then Continue For

                Dim values As String() = ParseCsvLine(raw, fieldSeparator)

                ' --- Приводим количество полей к числу колонок ---
                If values.Length < nCols Then
                    errors += 1 : Continue For
                ElseIf values.Length > nCols Then
                    If lastColumnTakesRest Then
                        ' Склеиваем «хвост» в последнюю колонку
                        Dim tail As String = String.Join(fieldSeparator,
                                                     values, nCols - 1,
                                                     values.Length - (nCols - 1)).Trim()
                        ReDim Preserve values(nCols - 1)
                        values(nCols - 1) = tail
                    Else
                        errors += 1 : Continue For
                    End If
                End If

                ' Триминг
                For j As Integer = 0 To values.Length - 1
                    values(j) = values(j).Trim()
                Next

                ' --- Парсинг по типам ---
                Dim row As New List(Of Object)()
                Dim rowOk As Boolean = True

                For j As Integer = 0 To nCols - 1
                    Dim c As CsvColumn = columns(j)
                    Dim s As String = values(j)
                    Dim parsed As Object = Nothing

                    If String.IsNullOrEmpty(s) Then
                        If c.Optional Then
                            row.Add(Nothing)
                            Continue For
                        Else
                            rowOk = False : Exit For
                        End If
                    End If

                    If c.Type Is GetType(Integer) Then
                        Dim v As Integer
                        If Integer.TryParse(s, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Double) Then
                        Dim v As Double
                        If Double.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Single) Then
                        Dim v As Single
                        If Single.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Decimal) Then
                        Dim v As Decimal
                        If Decimal.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Boolean) Then
                        Dim v As Boolean
                        If Boolean.TryParse(s, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Date) Then
                        Dim v As Date
                        If Date.TryParse(s, v) Then parsed = v Else rowOk = False
                    Else
                        parsed = s   ' String — как есть
                    End If

                    If Not rowOk Then Exit For
                    row.Add(parsed)
                Next

                If Not rowOk Then
                    errors += 1 : Continue For
                End If

                DataGridView_Coordinates.Rows.Add(row.ToArray())
            Next

            If errors > 0 Then
                MessageBox.Show($"Пропущено строк с ошибками: {errors}",
                            "Загрузка завершена",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("Ошибка чтения данных:" & vbCrLf & ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function ParseCsvLine(line As String, separator As String) As String()
        Dim result As New List(Of String)()
        Dim sb As New Text.StringBuilder()
        Dim inQuotes As Boolean = False
        Dim sepChar As Char = If(separator.Length > 0, separator(0), ","c)
        Dim i As Integer = 0

        While i < line.Length
            Dim c As Char = line(i)

            If inQuotes Then
                If c = """"c Then
                    If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                        sb.Append(""""c)
                        i += 2
                        Continue While
                    Else
                        inQuotes = False
                        i += 1
                        Continue While
                    End If
                Else
                    sb.Append(c)
                    i += 1
                    Continue While
                End If
            Else
                If c = """"c Then
                    inQuotes = True
                    i += 1
                    Continue While
                ElseIf c = sepChar Then
                    result.Add(sb.ToString())
                    sb.Clear()
                    i += 1
                    Continue While
                Else
                    sb.Append(c)
                    i += 1
                    Continue While
                End If
            End If
        End While

        result.Add(sb.ToString())
        Return result.ToArray()
    End Function

    ''' <summary>
    ''' Загружает XLSX с координатами в DataGridView.
    ''' </summary>
    ''' <param name="filePath">Путь к файлу.</param>
    ''' <param name="columns">Описание колонок (имя + тип + необязательность).</param>
    ''' <param name="hasHeader">Первая строка — заголовок.</param>
    ''' <param name="decimalSeparator">Разделитель дробной части в текстовых ячейках ("," или ".").</param>
    ''' <param name="sheetName">Имя листа. Nothing — первый лист.</param>
    ''' <param name="lastColumnTakesRest">
    '''   True — последняя колонка «съедает» все оставшиеся (для Desk с запятыми не нужно, но для совместимости).
    ''' </param>
    Private Sub LoadSimpleXlsxInterop(ByVal filePath As String,
                                  ByVal columns As CsvColumn(),
                                  Optional ByVal hasHeader As Boolean = False,
                                  Optional ByVal decimalSeparator As String = ".",
                                  Optional ByVal sheetName As String = Nothing,
                                  Optional ByVal lastColumnTakesRest As Boolean = True)

        Dim xlApp As Application = Nothing
        Dim xlWorkbook As Workbook = Nothing
        Dim xlWorksheet As Worksheet = Nothing
        Dim xlRange As Range = Nothing

        Try
            If columns Is Nothing OrElse columns.Length = 0 Then
                MessageBox.Show("Не задано описание колонок.")
                Return
            End If

            ' 初始化 Excel 应用（不显示界面，避免弹窗干扰）
            xlApp = New Application()
            xlApp.Visible = False
            xlApp.DisplayAlerts = False

            ' 打开工作簿
            xlWorkbook = xlApp.Workbooks.Open(filePath)

            ' 选择工作表
            If sheetName Is Nothing Then
                xlWorksheet = CType(xlWorkbook.Sheets(1), Worksheet)
            Else
                xlWorksheet = CType(xlWorkbook.Sheets(sheetName), Worksheet)
            End If

            ' 获取已使用区域
            xlRange = xlWorksheet.UsedRange
            If xlRange Is Nothing Then Return

            Dim firstRow As Integer = xlRange.Row
            Dim lastRow As Integer = firstRow + xlRange.Rows.Count - 1
            Dim startRow As Integer = If(hasHeader, firstRow + 1, firstRow)

            Dim nCols As Integer = columns.Length
            Dim culture As New Globalization.CultureInfo(Globalization.CultureInfo.InvariantCulture.Name)
            culture.NumberFormat.NumberDecimalSeparator = decimalSeparator

            ' 准备 DataGridView 列
            DataGridView_Coordinates.Columns.Clear()
            DataGridView_Coordinates.Rows.Clear()
            For Each c As CsvColumn In columns
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = c.Name
                col.HeaderText = c.Name
                DataGridView_Coordinates.Columns.Add(col)
            Next

            Dim errors As Integer = 0

            For r As Integer = startRow To lastRow
                Dim values As New List(Of String)()
                Dim rowOk As Boolean = True

                ' 读取当前行的各列数据（Excel 索引从 1 开始）
                For j As Integer = 0 To nCols - 1
                    Dim cell As Range = CType(xlWorksheet.Cells(r, j + 1), Range)
                    Dim val As Object = cell.Value
                    Dim s As String = If(val Is Nothing, "", val.ToString().Trim())
                    values.Add(s)
                Next

                ' 检查“尾随”列（若工作表右侧有额外数据）
                Dim lastColUsed As Integer = xlRange.Column + xlRange.Columns.Count - 1
                If lastColUsed > nCols Then
                    If lastColumnTakesRest Then
                        Dim tail As New Text.StringBuilder()
                        For j As Integer = nCols To lastColUsed - 1
                            Dim cell As Range = CType(xlWorksheet.Cells(r, j + 1), Range)
                            Dim val As Object = cell.Value
                            If val IsNot Nothing Then
                                If tail.Length > 0 Then tail.Append(",")
                                tail.Append(val.ToString().Trim())
                            End If
                        Next
                        values(nCols - 1) = (values(nCols - 1) & "," & tail.ToString()).Trim(","c)
                    Else
                        errors += 1
                        Continue For
                    End If
                End If

                ' 按类型解析每个字段
                Dim rowData As New List(Of Object)()
                For j As Integer = 0 To nCols - 1
                    Dim c As CsvColumn = columns(j)
                    Dim s As String = values(j)
                    Dim parsed As Object = Nothing

                    If String.IsNullOrEmpty(s) Then
                        If c.Optional Then
                            rowData.Add(Nothing)
                            Continue For
                        Else
                            rowOk = False : Exit For
                        End If
                    End If

                    If c.Type Is GetType(Integer) Then
                        Dim v As Integer
                        If Integer.TryParse(s, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Double) Then
                        Dim v As Double
                        If Double.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Single) Then
                        Dim v As Single
                        If Single.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Decimal) Then
                        Dim v As Decimal
                        If Decimal.TryParse(s, Globalization.NumberStyles.Float, culture, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Boolean) Then
                        Dim v As Boolean
                        If Boolean.TryParse(s, v) Then parsed = v Else rowOk = False
                    ElseIf c.Type Is GetType(Date) Then
                        Dim v As Date
                        If Date.TryParse(s, v) Then parsed = v Else rowOk = False
                    Else
                        parsed = s
                    End If

                    If Not rowOk Then Exit For
                    rowData.Add(parsed)
                Next

                If Not rowOk Then
                    errors += 1
                    Continue For
                End If

                DataGridView_Coordinates.Rows.Add(rowData.ToArray())
            Next

            If errors > 0 Then
                MessageBox.Show($"Пропущено строк с ошибками: {errors}",
                            "Загрузка завершена",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("Ошибка чтения XLSX (Interop):" & vbCrLf & ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' 严格按逆序释放 COM 对象，避免 Excel 进程残留
            If xlRange IsNot Nothing Then Marshal.ReleaseComObject(xlRange)
            If xlWorksheet IsNot Nothing Then Marshal.ReleaseComObject(xlWorksheet)
            If xlWorkbook IsNot Nothing Then
                xlWorkbook.Close(False)
                Marshal.ReleaseComObject(xlWorkbook)
            End If
            If xlApp IsNot Nothing Then
                xlApp.Quit()
                Marshal.ReleaseComObject(xlApp)
            End If
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    '\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
    'ОТМЕНА
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Btn_Cancel.Click
        boolShow = False
        Me.Close()
    End Sub
    '\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
    'OK
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Btn_OK.Click
        boolShow = True
        nameBlk = CBox_deckriptionBlk.Text
        categoryZn = CBox_categoryZn.Text
        tableZn = CBox_tableZn.Text
        Dim countColumns As Integer = DataGridView_Coordinates.Columns.Count - 1
        Dim countRows As Integer = DataGridView_Coordinates.Rows.Count
        ReDim arrayData(countColumns, countRows)
        For i As Integer = 0 To DataGridView_Coordinates.Rows.Count - 1
            For j As Integer = 0 To DataGridView_Coordinates.Columns.Count - 1
                If i = 0 Then
                    arrayData(j, 0) = DataGridView_Coordinates.Columns.Item(j).HeaderText
                End If
                arrayData(j, i + 1) = DataGridView_Coordinates.Rows(i).Cells(j).Value
            Next j
        Next i
        Me.Hide()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView_Coordinates.CellContentClick

    End Sub

    Private Sub FormImportPoint_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub CBox_dataFormat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_dataFormat.SelectedIndexChanged
        Dim dataFormat As String = CBox_dataFormat.Text
        If IsNothing(dataFormat) = False Then
            Select Case dataFormat
                Case "Number,X,Y,Z,Desk"
                    cols = {New CsvColumn("Number", GetType(Integer)), New CsvColumn("X", GetType(Double)), New CsvColumn("Y", GetType(Double)), New CsvColumn("Z", GetType(Double)), New CsvColumn("Desk", GetType(String))}
                Case "Number,Y,X,Z,Desk"
                    cols = {New CsvColumn("Number", GetType(Integer)), New CsvColumn("Y", GetType(Double)), New CsvColumn("X", GetType(Double)), New CsvColumn("Z", GetType(Double)), New CsvColumn("Desk", GetType(String))}
                Case "Number,X,Y,Desk"
                    cols = {New CsvColumn("Number", GetType(Integer)), New CsvColumn("X", GetType(Double)), New CsvColumn("Y", GetType(Double)), New CsvColumn("Desk", GetType(String))}
                Case "Number,Y,X,Desk"
                    cols = {New CsvColumn("Number", GetType(Integer)), New CsvColumn("Y", GetType(Double)), New CsvColumn("X", GetType(Double)), New CsvColumn("Desk", GetType(String))}
                Case "X,Y,Desk"
                    cols = {New CsvColumn("X", GetType(Double)), New CsvColumn("Y", GetType(Double)), New CsvColumn("Desk", GetType(String))}
                Case "Y,X,Desk"
                    cols = {New CsvColumn("Y", GetType(Double)), New CsvColumn("X", GetType(Double)), New CsvColumn("Desk", GetType(String))}
            End Select
        End If
    End Sub
End Class
Public Class CsvColumn
    Public Property Name As String
    Public Property Type As Type
    Public Property [Optional] As Boolean = False   ' если True — пустое значение допустимо

    Public Sub New(name As String, type As Type, Optional isOptional As Boolean = False)
        Me.Name = name
        Me.Type = type
        Me.Optional = isOptional
    End Sub
End Class