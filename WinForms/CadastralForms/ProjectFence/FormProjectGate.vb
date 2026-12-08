Imports System.Windows.Forms

Public Class FormProjectGate
    Inherits Form

    Public boolShow As Boolean
    Public putchTemplateXML As String = ""
    Public putshTemplateDWG As String = ""
    Public nameGate As String = ""
    Public nameSurface As String = ""
    Public foundationType As String = "Под бетонирование"
    Public distanceFromGround As Double
    Public diametrFund As Double
    Public widthFund As Double
    Public heightFund As Double
    Public heightPg As Double
    Public deltaUshPg As Double
    Public materialFund As String = ""
    Public materialPg As String = ""
    Public depthPillar As Double
    Public diameterPillar As Double
    Public widthPillar As Double
    Public tichnessPillar As Double
    Public materialPillar As String = ""

    Private ReadOnly templateFiles As Dictionary(Of String, String)
    Private ReadOnly cboTemplate As New ComboBox()
    Private ReadOnly cboGate As New ComboBox()
    Private ReadOnly cboSurface As New ComboBox()
    Private ReadOnly cboFoundationType As New ComboBox()
    Private ReadOnly cboConcrete As New ComboBox()
    Private ReadOnly cboPreparation As New ComboBox()
    Private ReadOnly cboPillarMaterial As New ComboBox()
    Private ReadOnly fields As New Dictionary(Of String, NumericUpDown)(StringComparer.Ordinal)

    Public Sub New(generalDirectory As String, surfaceNames As IEnumerable(Of String))
        Text = "Параметры сетчатой калитки"
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        Width = 590
        Height = 670

        templateFiles = TemplateXML.readTemplatesXML(generalDirectory)
        Dim outer As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 0, .Padding = New Padding(10), .AutoScroll = True}
        outer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))
        outer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        Controls.Add(outer)

        AddSelector(outer, "Шаблон оформления", cboTemplate)
        AddSelector(outer, "Блок створки калитки", cboGate)
        AddSelector(outer, "Поверхность земли", cboSurface)
        AddSelector(outer, "Тип фундамента", cboFoundationType)
        layoutNote(outer, "Размер блока калитки фиксирован: ширина 1 000 мм с петлями, высота 1 900 мм. Масштаб не меняется.")
        AddNumber(outer, "Зазор от поверхности до калитки, м", "groundOffset", 0, 0.1D)
        AddNumber(outer, "Диаметр/длина фундамента, м", "foundationLength", 3, 0.2D)
        AddNumber(outer, "Ширина фундамента (0 — круглый), м", "foundationWidth", 3, 0)
        AddNumber(outer, "Полная глубина фундамента, м", "foundationDepth", 3, 2)
        AddNumber(outer, "Толщина подготовки, м", "preparationDepth", 3, 0.1D)
        AddNumber(outer, "Уширение подготовки с каждой стороны, м", "preparationWidening", 3, 0)
        AddSelector(outer, "Марка бетона", cboConcrete)
        AddSelector(outer, "Марка щебня", cboPreparation)
        AddNumber(outer, "Диаметр/длина стойки, м", "postDiameter", 3, 0.06D)
        AddNumber(outer, "Ширина стойки (0 — круглая), м", "postWidth", 3, 0.06D)
        AddNumber(outer, "Толщина стенки стойки, мм", "postThickness", 2, 4)
        AddNumber(outer, "Заглубление стойки, м", "postEmbedment", 3, 0.8D)
        AddSelector(outer, "Материал стойки", cboPillarMaterial)

        Dim buttons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .AutoSize = True}
        Dim ok As New Button With {.Text = "ОК", .AutoSize = True}
        Dim cancel As New Button With {.Text = "Отмена", .AutoSize = True, .DialogResult = DialogResult.Cancel}
        AddHandler ok.Click, AddressOf AcceptSettings
        AddHandler cancel.Click, Sub() Close()
        buttons.Controls.Add(ok)
        buttons.Controls.Add(cancel)
        outer.Controls.Add(buttons, 0, outer.RowCount)
        outer.SetColumnSpan(buttons, 2)
        outer.RowCount += 1
        AcceptButton = ok
        CancelButton = cancel

        cboTemplate.DropDownStyle = ComboBoxStyle.DropDownList
        cboGate.DropDownStyle = ComboBoxStyle.DropDownList
        cboSurface.DropDownStyle = ComboBoxStyle.DropDownList
        cboFoundationType.DropDownStyle = ComboBoxStyle.DropDownList
        cboFoundationType.Items.Add("Под бетонирование")
        cboFoundationType.SelectedIndex = 0
        For Each surfaceName In surfaceNames.Where(Function(value) Not String.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase)
            cboSurface.Items.Add(surfaceName)
        Next
        If cboSurface.Items.Count > 0 Then cboSurface.SelectedIndex = 0
        If templateFiles IsNot Nothing AndAlso templateFiles.Count > 0 Then
            cboTemplate.Items.AddRange(templateFiles.Keys.Cast(Of Object)().ToArray())
            cboTemplate.SelectedIndex = 0
        End If
        Dim fieldData = TemplateXML.readSemanticData("FieldData.xml", generalDirectory)
        LoadValues(fieldData, "ConcreteGrade", cboConcrete)
        LoadValues(fieldData, "CrushedStoneGrade", cboPreparation)
        LoadValues(fieldData, "TypeFencePillar", cboPillarMaterial)
        SetDefault(cboConcrete, "Бетон")
        SetDefault(cboPreparation, "Щебень")
        SetDefault(cboPillarMaterial, "Сталь")
        AddHandler cboTemplate.SelectedIndexChanged, AddressOf TemplateChanged
        If cboTemplate.SelectedIndex >= 0 Then TemplateChanged(cboTemplate, EventArgs.Empty)
    End Sub

    Private Shared Sub AddSelector(layout As TableLayoutPanel, caption As String, selector As ComboBox)
        layout.RowCount += 1
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim label As New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left, .Margin = New Padding(3, 8, 3, 3)}
        selector.Dock = DockStyle.Top
        selector.Margin = New Padding(3, 4, 3, 4)
        layout.Controls.Add(label, 0, layout.RowCount - 1)
        layout.Controls.Add(selector, 1, layout.RowCount - 1)
    End Sub

    Private Shared Sub layoutNote(layout As TableLayoutPanel, caption As String)
        layout.RowCount += 1
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim note As New Label With {.Text = caption, .AutoSize = True, .ForeColor = System.Drawing.Color.DarkSlateGray,
                                    .Margin = New Padding(3, 5, 3, 5)}
        layout.Controls.Add(note, 0, layout.RowCount - 1)
        layout.SetColumnSpan(note, 2)
    End Sub

    Private Sub AddNumber(layout As TableLayoutPanel, caption As String, key As String, decimals As Integer, initial As Decimal)
        layout.RowCount += 1
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim label As New Label With {.Text = caption, .AutoSize = True, .Anchor = AnchorStyles.Left, .Margin = New Padding(3, 8, 3, 3)}
        Dim value As New NumericUpDown With {
            .DecimalPlaces = decimals, .Minimum = 0, .Maximum = 1000000, .Increment = If(decimals = 2, 0.01D, 0.1D),
            .Value = initial, .Width = 150, .Anchor = AnchorStyles.Left
        }
        fields.Add(key, value)
        layout.Controls.Add(label, 0, layout.RowCount - 1)
        layout.Controls.Add(value, 1, layout.RowCount - 1)
    End Sub

    Private Sub TemplateChanged(sender As Object, e As EventArgs)
        Dim templateName = TryCast(cboTemplate.SelectedItem, String)
        If String.IsNullOrWhiteSpace(templateName) OrElse Not templateFiles.TryGetValue(templateName, putchTemplateXML) Then Return
        putshTemplateDWG = IO.Path.ChangeExtension(putchTemplateXML, ".dwg")
        Dim blocks As String() = {}
        If Not TemplateXML.FuncReadObjectToXML(putchTemplateXML, "Благоустройство и озеленение территории",
                                                "Сетчатое ограждение автомобильной дороги",
                                                StructureElement.typeGeometryObject.model, blocks) Then
            cboGate.DataSource = Nothing
            Return
        End If
        Dim gates = blocks.Where(Function(item) String.Equals(item.Trim(), "Створка калитки (1900x1000мм)",
                                                              StringComparison.OrdinalIgnoreCase)).ToArray()
        cboGate.DataSource = gates
        If gates.Length = 0 Then cboGate.SelectedIndex = -1
    End Sub

    Private Shared Sub LoadValues(fieldData As String, fieldName As String, selector As ComboBox)
        Dim values As New List(Of String)
        If Not String.IsNullOrWhiteSpace(fieldData) AndAlso TemplateXML.readFieldDataToXML(fieldData, fieldName, values) Then
            selector.Items.AddRange(values.Cast(Of Object)().ToArray())
        End If
        selector.DropDownStyle = ComboBoxStyle.DropDown
        selector.SelectedIndex = If(selector.Items.Count > 0, 0, -1)
    End Sub

    Private Shared Sub SetDefault(selector As ComboBox, prefix As String)
        If selector.Items.Count = 0 Then selector.Text = prefix
        If selector.SelectedIndex < 0 AndAlso selector.Items.Count > 0 Then selector.SelectedIndex = 0
    End Sub

    Private Sub AcceptSettings(sender As Object, e As EventArgs)
        If cboTemplate.SelectedIndex < 0 OrElse String.IsNullOrWhiteSpace(putchTemplateXML) OrElse Not IO.File.Exists(putchTemplateXML) Then
            MessageBox.Show("Выберите XML-шаблон оформления.")
            Return
        End If
        If Not IO.File.Exists(putshTemplateDWG) Then
            MessageBox.Show("Рядом с XML не найден одноимённый DWG.")
            Return
        End If
        If cboGate.SelectedIndex < 0 OrElse cboSurface.SelectedIndex < 0 OrElse String.IsNullOrWhiteSpace(cboFoundationType.Text) Then
            MessageBox.Show("Выберите блок калитки, поверхность и тип фундамента.")
            Return
        End If
        If fields("foundationLength").Value <= 0 OrElse
            fields("foundationDepth").Value <= fields("preparationDepth").Value OrElse
            fields("foundationWidth").Value < 0 OrElse fields("preparationDepth").Value < 0 OrElse
            fields("preparationWidening").Value < 0 OrElse fields("postDiameter").Value <= 0 OrElse
            fields("postWidth").Value < 0 OrElse fields("postThickness").Value <= 0 OrElse
            fields("postEmbedment").Value <= 0 OrElse
            Math.Min(CDbl(fields("postDiameter").Value), If(fields("postWidth").Value = 0, CDbl(fields("postDiameter").Value), CDbl(fields("postWidth").Value))) / 2 <= CDbl(fields("postThickness").Value) / 1000.0 OrElse
            (fields("postWidth").Value > 0 AndAlso fields("postWidth").Value <= 2 * fields("postThickness").Value / 1000D) Then
            MessageBox.Show("Проверьте размеры фундаментов и стоек.")
            Return
        End If

        nameGate = cboGate.Text
        nameSurface = cboSurface.Text
        foundationType = cboFoundationType.Text.Trim()
        distanceFromGround = CDbl(fields("groundOffset").Value)
        diametrFund = CDbl(fields("foundationLength").Value)
        widthFund = CDbl(fields("foundationWidth").Value)
        heightFund = CDbl(fields("foundationDepth").Value)
        heightPg = CDbl(fields("preparationDepth").Value)
        deltaUshPg = CDbl(fields("preparationWidening").Value)
        materialFund = cboConcrete.Text
        materialPg = cboPreparation.Text
        diameterPillar = CDbl(fields("postDiameter").Value)
        widthPillar = CDbl(fields("postWidth").Value)
        tichnessPillar = CDbl(fields("postThickness").Value) / 1000.0
        depthPillar = CDbl(fields("postEmbedment").Value)
        materialPillar = cboPillarMaterial.Text
        boolShow = True
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'FormProjectGate
        '
        Me.ClientSize = New System.Drawing.Size(284, 261)
        Me.Name = "FormProjectGate"
        Me.ResumeLayout(False)

    End Sub

    Private Sub FormProjectGate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
