Option Strict On

Imports System.Globalization
Imports System.Windows.Forms
Imports System.Xml.Linq

Public Class FormBufferZone
    Public boolShow As Boolean = False
    Public zoneWidth As Double
    Public axisOffset As Double
    Public singleSide As Boolean
    Public endCapSegments As Integer
    Public cornerSegments As Integer
    Public Const ZoneTable As String = "PROJECT_ZONA"
    Private Const StyleCategory As String = "Проект планировки и межевания территории"
    Private Const StyleTable As String = "Зоны с особыми условиями использования территорий"
    Public ReadOnly templatePath As String
    Public zoneProperties As Dictionary(Of String, String)
    Public zoneData As StructureElement
    Public Property SourceLocalId As String = ""

    Private ReadOnly valueCells As New Dictionary(Of String, DataGridViewCell)(StringComparer.OrdinalIgnoreCase)

    Private ReadOnly closedContour As Boolean
    Private selectedClosed As Boolean
    Private mixedContours As Boolean
    Private ReadOnly types As List(Of XElement)
    Private networks As List(Of XElement)
    Private pipes As List(Of XElement)
    Private ready As Boolean

    Public Sub New(generalDirectory As String, isClosed As Boolean)
        InitializeComponent()
        closedContour = isClosed
        templatePath = LoadZoneTable(generalDirectory)
        selectedClosed = isClosed
        Dim fileName = TemplateXML.readSemanticData("BufferZone.xml", generalDirectory)
        If Not IO.File.Exists(fileName) Then
            Throw New IO.FileNotFoundException("Не найден файл FileResources\Sample\Semantic\BufferZone.xml.")
        End If
        Dim catalog = XDocument.Load(fileName)
        types = catalog.Root.Elements("TypeBuffer").ToList()
        If types.Count = 0 Then Throw New IO.InvalidDataException("В BufferZone.xml нет типов зон.")
        SetItems(CBox_TypeBuffer, types)
        ready = True
        UpdateSettings()
    End Sub

    Public Sub ConfigureMultipleLines(lineCount As Integer, hasClosed As Boolean, Optional pickedClosed As Boolean = False)
        If lineCount <= 1 Then Return
        mixedContours = hasClosed AndAlso Not closedContour
        selectedClosed = pickedClosed
        RButton_All.Checked = True
        RButton_All.Text = "Зона по всем частям (" & lineCount.ToString() & ")"
        UpdateSettings()
    End Sub

    Private Function LoadZoneTable(generalDirectory As String) As String
        Dim fields As String(,) = Nothing
        Dim templates = TemplateXML.readTemplatesXML(generalDirectory)
        For Each path In templates.Values
            If Not TemplateXML.FuncReadTablePSToXML(path, ZoneTable, fields) Then Continue For
            If fields Is Nothing OrElse fields.Length = 0 Then Continue For
            Dim styles As String() = Nothing
            If Not TemplateXML.FuncReadObjectToXML(path, StyleCategory, StyleTable,
                                                   StructureElement.typeGeometryObject.polygon, styles) Then Continue For
            ColumnValue.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            MathFunction.sortStrArray(fields, 5)
            If Not WinFormDataGrid.setDataTablePS(DataGridView_PropertiesObject, fields) Then Continue For
            For Each row As DataGridViewRow In DataGridView_PropertiesObject.Rows
                Dim nameField = CStr(row.Tag)
                valueCells.Add(nameField, row.Cells(1))
                If nameField.ToUpperInvariant() = "GLOBALID" OrElse nameField.ToUpperInvariant() = "LOCALID" OrElse nameField.ToUpperInvariant() = "IDRNG" Then
                    row.Visible = False
                End If
            Next
            For Each nameField In {"LABEL", "ConditionalNumber", "KeyParameter", "Document", "LOCALID", "IDRNG", "NOTE"}
                If Not valueCells.ContainsKey(nameField) Then
                    Throw New IO.InvalidDataException("В таблице " & ZoneTable & " отсутствует поле " & nameField & ".")
                End If
            Next
            CBox_LineStyle.Items.AddRange(styles)
            CBox_LineStyle.SelectedIndex = 0
            valueCells("ConditionalNumber").Value = "1"
            valueCells("KeyParameter").ReadOnly = True
            Return path
        Next
        Throw New IO.InvalidDataException("В FileResources\Sample не найден шаблон с таблицей " & ZoneTable &
                                          " и стилями полигонов «" & StyleTable & "».")
    End Function

    ''' <summary>После подтверждения формы читает параметры выбранной границы из того же XML, что и PROJECT_ZONA.</summary>
    Public Function ReadLineStyleProperties() As String(,)
        Dim properties As String(,) = Nothing
        Dim description = CStr(CBox_LineStyle.SelectedItem)
        If Not TemplateXML.FuncReadPropertiesObjectToXML(templatePath, StyleCategory, StyleTable,
                                                        StructureElement.typeGeometryObject.polygon, description, properties) Then
            Throw New IO.InvalidDataException("Не найдены параметры стиля границы «" & description & "» в " & templatePath)
        End If
        Return properties
    End Function

    Private Shared Sub SetItems(box As ComboBox, entries As List(Of XElement))
        box.Items.Clear()
        For Each entry In entries
            box.Items.Add(If(CStr(entry.Attribute("Desk")), ""))
        Next
        If box.Items.Count > 0 Then box.SelectedIndex = 0
    End Sub

    Private Sub CBox_TypeBuffer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_TypeBuffer.SelectedIndexChanged
        If CBox_TypeBuffer.SelectedIndex < 0 Then Return
        networks = types(CBox_TypeBuffer.SelectedIndex).Elements("NamePipeLine").ToList()
        valueCells("LABEL").Value = CBox_TypeBuffer.Text
        valueCells("Document").Value = String.Empty
        CBox_PipeLine.Items.Clear()
        SetItems(CBox_NamePipeLine, networks)
    End Sub

    Private Sub CBox_NamePipeLine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_NamePipeLine.SelectedIndexChanged
        If CBox_NamePipeLine.SelectedIndex < 0 Then Return
        Dim network = networks(CBox_NamePipeLine.SelectedIndex)
        valueCells("Document").Value = CStr(network.Attribute("Document"))
        pipes = network.Elements("PipeLine").ToList()
        SetItems(CBox_PipeLine, pipes)
    End Sub

    Private Sub CBox_PipeLine_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_PipeLine.SelectedIndexChanged
        If CBox_PipeLine.SelectedIndex < 0 Then Return
        Dim oneSide As Decimal
        Dim value = CStr(pipes(CBox_PipeLine.SelectedIndex).Attribute("Offset"))
        If Decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, oneSide) AndAlso
            oneSide > 0 AndAlso oneSide <= NUpDown_Width.Maximum / 2D Then
            NUpDown_Width.Value = 2D * oneSide
        Else
            NUpDown_Width.Value = 0D
            MessageBox.Show("Проверьте Offset выбранной позиции в BufferZone.xml.", Text)
        End If
    End Sub

    Private Sub UpdateSettings() Handles NUpDown_Width.ValueChanged, NUpDown_Offset.ValueChanged,
        RButton_Part.CheckedChanged, ChBox_Caps.CheckedChanged, ChBox_Corners.CheckedChanged
        If Not ready Then Return
        Dim half = NUpDown_Width.Value / 2D
        valueCells("KeyParameter").Value = "Ширина зоны — " &
            NUpDown_Width.Value.ToString("0.###", CultureInfo.GetCultureInfo("ru-RU")) & " м"
        Dim shift = NUpDown_Offset.Value
        Dim oneSide = RButton_Part.Checked
        Dim closed = If(oneSide, selectedClosed, closedContour)
        Dim mixed = mixedContours AndAlso Not oneSide
        Dim leftCaption = If(mixed, "Влево / наружу: ", If(closed, "Наружу: ", "Влево: "))
        Dim rightCaption = If(mixed, "Вправо / внутрь: ", If(closed, "Внутрь: ", "Вправо: "))
        LabelLeft.Text = leftCaption & (half + shift).ToString("0.000#") & " м"
        LabelRight.Text = rightCaption & (half - shift).ToString("0.000#") & " м"
        Dim color = If(Math.Abs(shift) >= half, Drawing.Color.Firebrick, Drawing.SystemColors.ControlText)
        LabelLeft.ForeColor = color
        LabelRight.ForeColor = color
        ChBox_Caps.Enabled = Not oneSide AndAlso Not closedContour
        NUpDown_Caps.Enabled = ChBox_Caps.Enabled AndAlso ChBox_Caps.Checked
        LabelCaps.Enabled = NUpDown_Caps.Enabled
        NUpDown_Corners.Enabled = ChBox_Corners.Checked
        LabelCorners.Enabled = NUpDown_Corners.Enabled
    End Sub

    Private Sub Btn_Swap_Click(sender As Object, e As EventArgs) Handles Btn_Swap.Click
        NUpDown_Offset.Value = -NUpDown_Offset.Value
    End Sub

    Private Sub Btn_OK_Click(sender As Object, e As EventArgs) Handles Btn_OK.Click
        If CBox_PipeLine.SelectedIndex < 0 OrElse NUpDown_Width.Value <= 0 Then
            MessageBox.Show("Выберите характеристику объекта и задайте положительную ширину зоны.", Text)
            Return
        End If
        If CBox_LineStyle.SelectedIndex < 0 Then
            MessageBox.Show("Выберите стиль границы зоны.", Text)
            CBox_LineStyle.Focus()
            Return
        End If
        If Math.Abs(NUpDown_Offset.Value) >= NUpDown_Width.Value / 2D Then
            MessageBox.Show("Полилиния должна проходить внутри зоны. Модуль смещения должен быть меньше " &
                            (NUpDown_Width.Value / 2D).ToString("0.000#") & " м.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            NUpDown_Offset.Focus()
            Return
        End If
        If Not DataGridView_PropertiesObject.EndEdit() Then Return
        zoneProperties = New Dictionary(Of String, String)(
            WinFormDataGrid.serializeWinFormDataGridToDictionary(DataGridView_PropertiesObject), StringComparer.OrdinalIgnoreCase)
        zoneProperties.Remove("GLOBALID")
        zoneProperties("IDRNG") = SourceLocalId
        zoneProperties("LOCALID") = Guid.NewGuid().ToString()
        singleSide = RButton_Part.Checked
        zoneData = CreateZoneStructure()
        zoneWidth = CDbl(NUpDown_Width.Value)
        axisOffset = CDbl(NUpDown_Offset.Value)
        endCapSegments = If(NUpDown_Caps.Enabled, CInt(NUpDown_Caps.Value), 0)
        cornerSegments = If(ChBox_Corners.Checked, CInt(NUpDown_Corners.Value), 0)
        boolShow = True
        Me.Hide()
    End Sub

    ' Поле KeyParameter в PROJECT_ZONA — текст ширины, в StructureElement — JSON свойств объекта.
    Private Function CreateZoneStructure() As StructureElement
        Dim parameters As New Dictionary(Of String, String)(zoneProperties, StringComparer.OrdinalIgnoreCase)
        For Each key In {"LABEL", "NOTE", "GLOBALID", "LOCALID", "IDRNG"}
            parameters.Remove(key)
        Next
        Dim temporary = CStr(types(CBox_TypeBuffer.SelectedIndex).Attribute("Name")) = "BuildZona"
        Return New StructureElement With {
            .NameClassObject = StructureElement.classObject.TERRITORIAL_PLANNING,
            .TypeGeometry = If(singleSide, StructureElement.typeGeometryObject.polyline, StructureElement.typeGeometryObject.polygon),
            .NameTypeObject = If(temporary, StructureElement.nameObject.ProjectZonaTempPPT, StructureElement.nameObject.ProjectSpecialZona),
            .TableObject = CBox_TypeBuffer.Text,
            .TablePS = ZoneTable,
            .Label = zoneProperties("LABEL"),
            .Description = zoneProperties("LABEL"),
            .Note = zoneProperties("NOTE"),
            .IdStructure = zoneProperties("IDRNG"),
            .IdElement = zoneProperties("LOCALID"),
            .KeyParameter = JsonValidator.convertDictionaryToJson(parameters)}
    End Function

    Private Sub btn_Cancel_Click(sender As Object, e As EventArgs) Handles btn_Cancel.Click
        boolShow = False
        Me.Close()
    End Sub

    Private Sub FormBufferZone_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
