Imports System.Windows.Forms
Imports System.IO
Imports System.Xml
Imports CadastralTools.StructureElement

Public Class FormCreatePointCadastral
    Public boolShow As Boolean = False
    Public scalePoint As Double = 1
    Public deskBlockStyle As String = "Характерная точка границы образуемого земельного участка"
    Public deskObjectStyle As String = ""
    Public nameTable As String = "Земельные участки образуемые"
    Public boolNumber As Boolean = True
    Public prefNumber As String = ""
    Public hText As Double = 2
    Public offsetText As Double = 1.5
    Public boolIcnarisity As Boolean = False
    Public icnarisityPoint As Double = 0.1
    Public metodCoord As String = "Геодезический метод"
    Public zakrPoint As String = "Закрепление отсутствует"
    Public boolRoundVertex As Boolean = False
    Public boolClockVertex As Boolean = True
    Public boolSEVertex As Boolean = True
    Public roundVertex As Double = 0.01
    Public boolDublePoint As Boolean = True
    Public dictTemplates As Dictionary(Of String, String) = New Dictionary(Of String, String)
    Public PutchTemlateDwg As String = ""
    Public PutchTemlateXML As String = ""
    Public categoryZN As String = ""
    Public tableZN As String = ""
    Public tablePS As String = ""
    Public tolerance As Double = 0.01
    Public typeGeometry As StructureElement.typeGeometryObject = StructureElement.typeGeometryObject.polygon
    Public arrayAttribytes As String(,) = {}
    Public nameAttribyteNumber As String = "NUMBER"

    Private binding As Boolean

    Public Sub New(Optional scaleUserPoint As Integer = 1000, Optional generalDir As String = "")
        InitializeComponent()
        RButton_Polygon.Checked = True
        For Each combo In {CBox_TemplateXML, CBox_CategoryZn, CBox_TableZn, CBox_NameZn, CBox_DescriptionBlock, CBox_NameAttributes}
            combo.DropDownStyle = ComboBoxStyle.DropDownList
        Next
        CBox_PointZakr.DataSource = {"Закрепление отсутствует", "Временный межевой знак", "Долговременный межевой знак"}
        CBox_MetodCoordinate.DataSource = {"Геодезический метод", "Метод спутниковых геодезических измерений", "Аналитический метод", "Картометрический метод", "Фотограмметрический метод", "Иное описание"}
        CBox_PrefiNumber.DataSource = {"", "т", "н", "%%u"}
        If scaleUserPoint >= NUpDn_Scale.Minimum AndAlso scaleUserPoint <= NUpDn_Scale.Maximum Then
            rbtn_Scale500.Checked = False
            Dim buttons = Controls.Find("rbtn_Scale" & scaleUserPoint, True)
            If buttons.Length > 0 Then DirectCast(buttons(0), RadioButton).Checked = True
            NUpDn_Scale.Value = scaleUserPoint
        End If
        dictTemplates = TemplateXML.readTemplatesXML(generalDir)
        SetItems(CBox_TemplateXML, dictTemplates.Keys.ToArray())
        TemplateChanged()
    End Sub

    ' Список и выбранное значение меняются вместе, без чтения недозаполненных полей.
    Private Sub SetItems(box As ComboBox, names As String(), Optional preferred As String = "")
        binding = True
        Try
            box.Items.Clear()
            If names Is Nothing OrElse names.Length = 0 Then Return
            box.Items.AddRange(names)
            box.SelectedIndex = Math.Max(0, box.FindStringExact(preferred))
        Finally
            binding = False
        End Try
    End Sub

    Private Sub TemplateChanged() Handles CBox_TemplateXML.SelectedIndexChanged
        If binding Then Return
        Dim names As String() = {}
        PutchTemlateXML = ""
        PutchTemlateDwg = ""
        If dictTemplates.TryGetValue(CBox_TemplateXML.Text, PutchTemlateXML) Then
            PutchTemlateDwg = Path.ChangeExtension(PutchTemlateXML, ".dwg")
            TemplateXML.FuncReadCategoryToXML(PutchTemlateXML, names)
        End If
        SetItems(CBox_CategoryZn, names, "Проект планировки и межевания территории")
        CategoryChanged()
    End Sub

    Private Sub CategoryChanged() Handles CBox_CategoryZn.SelectedIndexChanged
        If binding Then Return
        categoryZN = CBox_CategoryZn.Text
        Dim names As String() = {}
        If categoryZN <> "" Then TemplateXML.FuncReadTablesToXML(PutchTemlateXML, categoryZN, names)
        SetItems(CBox_TableZn, names, nameTable)
        TableChanged()
    End Sub

    Private Sub TableChanged() Handles CBox_TableZn.SelectedIndexChanged
        If binding Then Return
        tableZN = CBox_TableZn.Text
        Dim blocks As String() = {}
        If tableZN <> "" Then TemplateXML.FuncReadObjectToXML(PutchTemlateXML, categoryZN, tableZN, typeGeometryObject.block, blocks)
        SetItems(CBox_DescriptionBlock, blocks, deskBlockStyle)
        BlockChanged()
        LoadObjectNames()
    End Sub

    Private Sub GeometryChanged(sender As Object, e As EventArgs) Handles RButton_Polygon.CheckedChanged, RButton_Polyline.CheckedChanged
        If Not DirectCast(sender, RadioButton).Checked Then Return
        typeGeometry = If(RButton_Polygon.Checked, typeGeometryObject.polygon, typeGeometryObject.polyline)
        LoadObjectNames()
    End Sub

    Private Sub LoadObjectNames()
        Dim names As String() = {}
        If tableZN <> "" Then TemplateXML.FuncReadObjectToXML(PutchTemlateXML, categoryZN, tableZN, typeGeometry, names)
        SetItems(CBox_NameZn, names, deskObjectStyle)
        deskObjectStyle = CBox_NameZn.Text
    End Sub

    Private Sub BlockChanged() Handles CBox_DescriptionBlock.SelectedIndexChanged
        If binding Then Return
        deskBlockStyle = CBox_DescriptionBlock.Text
        arrayAttribytes = New String(,) {}
        Dim fields As String(,) = {}
        Dim tags As New List(Of String)
        If TemplateXML.FuncReadPropertiesObjectToXML(PutchTemlateXML, categoryZN, tableZN, typeGeometryObject.block, deskBlockStyle, fields) Then
            Dim blockName = MathFunction.findValueToArray2d(fields, "Name")
            If TemplateXML.FuncReadBlockAttributesInfoToXML(PutchTemlateXML, blockName, arrayAttribytes) Then
                For i As Integer = 1 To arrayAttribytes.GetUpperBound(0)
                    tags.Add(MathFunction.findValueToArray2d(arrayAttribytes, "TagAttribute", 0, i))
                Next
            End If
        End If
        SetItems(CBox_NameAttributes, tags.ToArray(), "NUMBER")
    End Sub

    Private Sub ScaleChanged(sender As Object, e As EventArgs) Handles rbtn_Scale10000.CheckedChanged, rbtn_Scale8000.CheckedChanged,
        rbtn_Scale5000.CheckedChanged, rbtn_Scale3000.CheckedChanged, rbtn_Scale2000.CheckedChanged, rbtn_Scale1000.CheckedChanged,
        rbtn_Scale500.CheckedChanged, rbtn_Scale200.CheckedChanged, rbtn_Scale100.CheckedChanged, rbtn_Scale50.CheckedChanged

        Dim button = DirectCast(sender, RadioButton)
        If Not button.Checked OrElse button.Name = "" Then Return
        NUpDn_Scale.Value = Integer.Parse(button.Name.Substring("rbtn_Scale".Length))
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        deskObjectStyle = CBox_NameZn.Text
        nameAttribyteNumber = CBox_NameAttributes.Text
        If Not File.Exists(PutchTemlateXML) OrElse String.IsNullOrWhiteSpace(deskObjectStyle) OrElse
            String.IsNullOrWhiteSpace(deskBlockStyle) OrElse String.IsNullOrWhiteSpace(nameAttribyteNumber) Then
            MessageBox.Show(Me, "Выберите шаблон, вид объекта, блок и атрибут номера.", Text)
            Return
        End If
        scalePoint = CDbl(NUpDn_Scale.Value) / 1000
        prefNumber = CBox_PrefiNumber.Text
        hText = NUpDn_HeightText.Value
        offsetText = NumericUpDown3.Value
        boolIcnarisity = ChBox_DeltaPoint.Checked
        If boolIcnarisity Then icnarisityPoint = NUpDn_DeltaPoint.Value
        metodCoord = CBox_MetodCoordinate.Text
        zakrPoint = CBox_PointZakr.Text
        boolRoundVertex = ChBox_RoundVertex.Checked
        boolClockVertex = ChBox_ClockVertex.Checked
        boolSEVertex = ChBox_SZAmgle.Checked
        roundVertex = 0.01
        boolDublePoint = ChBox_DoubleCoordinates.Checked
        tolerance = NUpDn_FindPointDistance.Value
        boolShow = True
        Me.Hide()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        boolShow = False
        Me.Close()
    End Sub

    Private Sub ComboBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles CBox_DescriptionBlock.DrawItem
        If e.Index < 0 OrElse e.Index >= CBox_DescriptionBlock.Items.Count Then Return
        Dim Text As String = Me.CBox_DescriptionBlock.GetItemText(CBox_DescriptionBlock.Items(e.Index))
        e.DrawBackground()
        Dim br As Drawing.SolidBrush = New Drawing.SolidBrush(e.ForeColor)
        Using br
            e.Graphics.DrawString(Text, e.Font, br, e.Bounds)
            If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
                If (Text.Length > Math.Round(Convert.ToDecimal(Me.CBox_DescriptionBlock.Size.Width / 8))) Then
                    Me.ToolTip1.Show(Text, CBox_DescriptionBlock, e.Bounds.Right, e.Bounds.Bottom)
                End If
            Else
                Me.ToolTip1.Hide(CBox_DescriptionBlock)
            End If
            e.DrawFocusRectangle()
        End Using
    End Sub
    Private Sub ComboBox1_MouseHover(sender As Object, e As EventArgs) Handles CBox_DescriptionBlock.MouseHover
        CBox_DescriptionBlock.DrawMode = DrawMode.OwnerDrawVariable
    End Sub
End Class