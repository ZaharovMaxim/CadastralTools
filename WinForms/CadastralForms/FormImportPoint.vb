Option Strict On

Imports System.IO
Imports System.Windows.Forms

Public Class FormImportPoint
    Private ReadOnly templates As Dictionary(Of String, String)
    Private sourceFile As String
    Public Property Data As ImportPointFile
    Public Property Block As ImportPointBlock

    Public ReadOnly Property DrawLines As Boolean
        Get
            Return Not RBtn_insBlk.Checked
        End Get
    End Property

    Public Sub New(generalDirectory As String)
        InitializeComponent()
        CBox_razdColumn.Items.AddRange(New Object() {"Автоматически", "Запятая", "Точка с запятой", "Табуляция", "Пробел"})
        CBox_razdColumn.SelectedIndex = 0
        templates = TemplateXML.readTemplatesXML(generalDirectory)
        CBox_templateXML.DataSource = templates.Keys.ToArray()
        If templates.ContainsKey("Стандарт_ADSK.xml") Then CBox_templateXML.SelectedItem = "Стандарт_ADSK.xml"
    End Sub

    Private Function TemplateFile() As String
        Dim path As String = ""
        If templates IsNot Nothing Then templates.TryGetValue(CBox_templateXML.Text, path)
        Return path
    End Function

    Private Sub TemplateChanged() Handles CBox_templateXML.SelectedIndexChanged
        Dim names As String() = {}
        TemplateXML.FuncReadCategoryToXML(TemplateFile(), names)
        CBox_categoryZn.DataSource = names
        If CBox_categoryZn.Items.Count = 0 Then CategoryChanged()
    End Sub

    Private Sub CategoryChanged() Handles CBox_categoryZn.SelectedIndexChanged
        Dim names As String() = {}
        If CBox_categoryZn.SelectedIndex >= 0 Then TemplateXML.FuncReadTablesToXML(TemplateFile(), CBox_categoryZn.Text, names)
        CBox_tableZn.DataSource = names
        If CBox_tableZn.Items.Count = 0 Then TableChanged()
    End Sub

    Private Sub TableChanged() Handles CBox_tableZn.SelectedIndexChanged
        Dim names As String() = {}
        If CBox_tableZn.SelectedIndex >= 0 Then
            TemplateXML.FuncReadObjectToXML(TemplateFile(), CBox_categoryZn.Text, CBox_tableZn.Text, StructureElement.typeGeometryObject.block, names)
        End If
        CBox_deckriptionBlk.DataSource = names
    End Sub

    Private Sub ModeChanged() Handles RBtn_drawPline.CheckedChanged
        GroupBox1.Enabled = Not RBtn_drawPline.Checked
    End Sub

    Private Sub SelectFile() Handles Btn_selectFile.Click
        Using dialog As New OpenFileDialog With {
            .Title = "Выберите файл координат",
            .Filter = "Файлы координат|*.txt;*.csv;*.xlsx;*.xls|Текстовые файлы|*.txt;*.csv|Книги Excel|*.xlsx;*.xls",
            .RestoreDirectory = True}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            sourceFile = dialog.FileName
        End Using
        LabelFile.Text = Path.GetFileName(sourceFile)
        CBox_razdColumn.Enabled = Not Path.GetExtension(sourceFile).StartsWith(".xls", StringComparison.OrdinalIgnoreCase)
        LoadPreview()
    End Sub

    Private Sub LoadPreview() Handles CBox_razdColumn.SelectedIndexChanged
        If String.IsNullOrEmpty(sourceFile) Then Return
        Btn_OK.Enabled = False
        Data = Nothing
        DataGridView_Coordinates.DataSource = Nothing
        Try
            UseWaitCursor = True
            Dim separators As String() = {"", ",", ";", vbTab, " "}
            Data = ImportPointFile.Load(sourceFile, separators(CBox_razdColumn.SelectedIndex))
            Dim preview As New DataTable()
            preview.Columns.Add("Строка", GetType(Integer))
            preview.Columns.Add("Группа")
            For i As Integer = 0 To Data.Headers.Count - 1
                preview.Columns.Add("Field" & i)
            Next
            Dim groupIndex As Integer = 0
            For Each group In Data.Groups
                groupIndex += 1
                Dim label As String = groupIndex.ToString() & If(group.Closed, " (замкн.)", "")
                For Each point In group.Points
                    Dim row As DataRow = preview.NewRow()
                    row(0) = point.RowNumber
                    row(1) = label
                    For i As Integer = 0 To Data.Headers.Count - 1
                        row(i + 2) = point.Values(Data.Headers(i))
                    Next
                    preview.Rows.Add(row)
                Next
            Next
            DataGridView_Coordinates.DataSource = preview
            For Each column As DataGridViewColumn In DataGridView_Coordinates.Columns
                If column.Index >= 2 Then column.HeaderText = Data.Headers(column.Index - 2)
                column.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
            LabelStats.Text = $"Точек {preview.Rows.Count}    •    Групп {groupIndex}    •    Замкнутых {Data.Groups.Where(Function(g) g.Closed).Count()}"
            Btn_OK.Enabled = True
        Catch ex As Exception
            LabelStats.Text = "Не удалось прочитать файл."
            MessageBox.Show(Me, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            UseWaitCursor = False
        End Try
    End Sub

    Private Sub ConfirmImport() Handles Btn_OK.Click
        If Data Is Nothing Then Return
        Try
            Block = Nothing
            If Not RBtn_drawPline.Checked Then
                Block = New ImportPointBlock(TemplateFile(), CBox_categoryZn.Text, CBox_tableZn.Text, CBox_deckriptionBlk.Text)
                Block.ValidateHeaders(Data.Headers)
            End If
            If RBtn_drawPline.Checked Then
                For Each group In Data.Groups
                    If group.Points.Count < 2 Then Throw ImportPointFile.RowError(group.Points(0).RowNumber, "Для полилинии нужно не менее двух точек.")
                Next
            End If
            DialogResult = DialogResult.OK
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class
