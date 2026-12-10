Public Class FormProjectFence
    Public boolShow As Boolean = False

    Public diametrFund As Double = 0.2 'диаметр фундамента
    Public widthFund As Double = 0
    Public materialFund As String = ""
    Public heightFund As Double = 2
    Public heightPg As Double = 0.1
    Public deltaUshPg As Double = 0
    Public materialPg As String = ""

    Public depthPillar As Double = 2.5
    Public heightPost As Double = 2.0
    Public diameterPillar As Double = 0.6
    Public widthPillar As Double = 0.6
    Public materialPillar As String = ""
    Public tichnessPillar As Double = 0.004
    Public nameZg As String = ""

    Public namePanel As String = ""
    Public panelEdgeClearance As Double = 0.02
    Public diameterPr As Double = 0.004
    Public sizeBox As Double = 0.2
    Public offsetUpPillar As Double = 0.05
    Public firstUpGroundFastening As Double = 0.05
    Public distanceFastening As Double = 0.4
    Public nameLastHm As String = ""
    Public nameMiddleHm As String = ""
    Public boolHm As Boolean = True

    Public nameProjectSurface As String = ""
    Public nameEgSurface As String = ""
    Public putchTemplateXML As String = ""
    Public putshTemplateDWG As String = ""
    Public putchTemplateFieldData As String = ""
    Public dictTemplateFiles As Dictionary(Of String, String) = New Dictionary(Of String, String)

    Public Sub New(ByVal generalDirectory As String, ByVal listEgSurf As List(Of String), ByVal listProjectSurf As List(Of String))
        ' Этот вызов является обязательным для конструктора.
        InitializeComponent()
        RButton_Homut.Checked = True
        RButton_Skoba.Enabled = False
        'читаем шаблон оформления
        dictTemplateFiles = TemplateXML.readTemplatesXML(generalDirectory)
        putchTemplateFieldData = TemplateXML.readSemanticData("FieldData.xml", generalDirectory)
        If dictTemplateFiles.Count > 0 Then
            putchTemplateXML = dictTemplateFiles.First.Value
            CBox_templateXML.DataSource = dictTemplateFiles.Keys.ToList
        End If
        Dim listConcrete As List(Of String) = New List(Of String)
        Dim boolreadConcrete As Boolean = TemplateXML.readFieldDataToXML(putchTemplateFieldData, "ConcreteGrade", listConcrete)
        CBox_materiaFund.DataSource = listConcrete

        Dim listStone As List(Of String) = New List(Of String)
        Dim boolreadStone As Boolean = TemplateXML.readFieldDataToXML(putchTemplateFieldData, "CrushedStoneGrade", listStone)
        CBox_materialPg.DataSource = listStone

        Dim listTypePillar As List(Of String) = New List(Of String)
        Dim boolreadTypePillar As Boolean = TemplateXML.readFieldDataToXML(putchTemplateFieldData, "TypeFencePillar", listTypePillar)
        CBox_materialPillar.DataSource = listTypePillar
        ' Добавить код инициализации после вызова InitializeComponent().
        CBox_egSurface.DataSource = listEgSurf
        CBox_ProjectSurface.DataSource = listProjectSurf
    End Sub
    Private Sub FormProjectFence_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub CBox_materiaFund_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_materiaFund.SelectedIndexChanged

    End Sub

    Private Sub CBox_materialPg_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_materialPg.SelectedIndexChanged

    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_materialPillar.SelectedIndexChanged

    End Sub

    Private Sub Btn_OK_Click(sender As Object, e As EventArgs) Handles Btn_OK.Click
        If Not IO.File.Exists(putchTemplateXML) OrElse Not IO.File.Exists(putshTemplateDWG) Then
            Windows.Forms.MessageBox.Show("Выберите XML-шаблон с одноимённым DWG.")
            Return
        End If
        If CBox_typePanel.SelectedIndex < 0 OrElse CBox_nameZagl.SelectedIndex < 0 Then
            Windows.Forms.MessageBox.Show("Выберите профиль панели и заглушку из шаблона.")
            Return
        End If
        If NUpDown_heightPg.Value >= NUpDown_depthFund.Value Then
            Windows.Forms.MessageBox.Show("Полная глубина фундамента должна быть больше толщины подготовки.")
            Return
        End If
        If NUpDown_heightPost.Value <= 0 Then
            Windows.Forms.MessageBox.Show("Высота стойки над поверхностью должна быть больше нуля.")
            Return
        End If
        boolShow = True
        diametrFund = NUpDown_diametrFund.Value
        widthFund = NUpDown_widthFund.Value
        heightFund = NUpDown_depthFund.Value
        materialFund = CBox_materiaFund.Text

        heightPg = NUpDown_heightPg.Value
        deltaUshPg = NUpDown_deltaSizePreparation.Value
        materialPg = CBox_materialPg.Text
        'стойки
        depthPillar = NUpDown_depthPillar.Value
        heightPost = NUpDown_heightPost.Value
        diameterPillar = NUpDown_diameterPillar.Value
        widthPillar = NUpDown_widthPillar.Value
        tichnessPillar = NUpDown_tichnessPillar.Value / 1000
        materialPillar = CBox_materialPillar.Text
        nameZg = CBox_nameZagl.Text
        'панель
        namePanel = CBox_typePanel.Text
        panelEdgeClearance = NUpDown_panelEdgeClearance.Value
        diameterPr = NUpDown_diametrPr.Value / 1000
        sizeBox = NUpDown_sizeBox.Value / 1000
        offsetUpPillar = NUpDown_offsetUpGround.Value
        firstUpGroundFastening = NUpDown_FirstUpGrountFastening.Value
        distanceFastening = NUpDown_DistanceFastening.Value
        nameLastHm = CBox_KrlastPillar.Text
        nameMiddleHm = CBox_KrMiddlePillar.Text
        If RButton_Homut.Checked = True Then
            boolHm = True
        Else
            boolHm = False
        End If
        'поверхоности
        nameProjectSurface = CBox_ProjectSurface.Text
        nameEgSurface = CBox_egSurface.Text
        Me.Hide()
    End Sub

    Private Sub btn_Cancel_Click(sender As Object, e As EventArgs) Handles btn_Cancel.Click
        boolShow = False
        Me.Close()
    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click

    End Sub

    Private Sub NUpDown_heightPillar_ValueChanged(sender As Object, e As EventArgs) Handles NUpDown_depthPillar.ValueChanged

    End Sub
    '\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
    'выбор шаблона XML
    Private Sub CBox_templateXML_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBox_templateXML.SelectedIndexChanged
        Dim key = TryCast(CBox_templateXML.SelectedItem, String)
        putchTemplateXML = ""
        putshTemplateDWG = ""
        Dim blockElement As String() = {}
        Dim modelElement As String() = {}
        If key IsNot Nothing AndAlso dictTemplateFiles.TryGetValue(key, putchTemplateXML) Then
            putshTemplateDWG = IO.Path.ChangeExtension(putchTemplateXML, ".dwg")
            TemplateXML.FuncReadObjectToXML(putchTemplateXML, "Благоустройство и озеленение территории",
                                            "Сетчатое ограждение автомобильной дороги", StructureElement.typeGeometryObject.block, blockElement)
            TemplateXML.FuncReadObjectToXML(putchTemplateXML, "Благоустройство и озеленение территории",
                                            "Сетчатое ограждение автомобильной дороги", StructureElement.typeGeometryObject.model, modelElement)
        End If
        For Each combo In {CBox_typePanel}
            combo.DataSource = blockElement.ToArray()
        Next
        For Each combo In {CBox_nameZagl, CBox_KrlastPillar, CBox_KrMiddlePillar}
            combo.DataSource = modelElement.ToArray()
        Next
        SelectFenceItem(CBox_typePanel, "профиль")
        SelectFenceItem(CBox_nameZagl, "заглуш")
        SelectFenceItem(CBox_KrlastPillar, "хомут", "крайн")
        SelectFenceItem(CBox_KrMiddlePillar, "хомут", "сред", "промежут")
    End Sub

    Private Shared Sub SelectFenceItem(combo As Windows.Forms.ComboBox, kind As String, ParamArray roles As String())
        For i = 0 To combo.Items.Count - 1
            Dim description = combo.Items(i).ToString()
            If description.IndexOf(kind, StringComparison.OrdinalIgnoreCase) >= 0 AndAlso
                (roles.Length = 0 OrElse roles.Any(Function(role) description.IndexOf(role, StringComparison.OrdinalIgnoreCase) >= 0)) Then
                combo.SelectedIndex = i
                Return
            End If
        Next
        combo.SelectedIndex = -1
    End Sub
End Class
