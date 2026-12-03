Public Class FormProjectFence
    Public boolShow As Boolean = False
    Public diametrFund As Double = 0.2
    Public materialFund As String = ""
    Public heightFund As Double = 2
    Public heightPg As Double = 0.1
    Public materialPg As String = ""

    Public heightPillar As Double = 2.5
    Public diameterPillar As Double = 0.6
    Public widthPillar As Double = 0.6
    Public materialPillar As String = ""
    Public tichnessPillar As Double = 0.004

    Public namePanel As String = ""
    Public widthPanel As Double = 2.4
    Public panelEdgeClearance As Double = 0.02
    Public diameterPr As Double = 0.004
    Public sizeBox As Double = 0.2
    Public offsetUpPillar As Double = 0.05

    Public nameProjectSurface As String = ""
    Public nameEgSurface As String = ""

    Public Sub New(ByVal listBlockName As List(Of String), ByVal listEgSurf As List(Of String), ByVal listProjectSurf As List(Of String))

        ' Этот вызов является обязательным для конструктора.
        InitializeComponent()
        Dim arrayMaterialFund As String() = {"Бетон B15 F150 W4"}
        CBox_materiaFund.DataSource = arrayMaterialFund
        Dim arrayMaterialPg As String() = {"Щебень М800, фр.20-40мм"}
        CBox_materialPg.DataSource = arrayMaterialPg
        Dim arrayMaterialPillar As String() = {"Сталь"}
        CBox_materialPillar.DataSource = arrayMaterialPillar
        '
        CBox_typePanel.DataSource = listBlockName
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
        boolShow = True
        diametrFund = NUpDown_diametrFund.Value
        materialFund = CBox_materiaFund.Text
        heightFund = NUpDown_depthFund.Value
        heightPg = NUpDown_heightPg.Value
        materialPg = CBox_materialPg.Text

        heightPillar = NUpDown_heightPillar.Value
        diameterPillar = NUpDown_diameterPillar.Value
        widthPillar = NUpDown_widthPillar.Value
        materialPillar = CBox_materialPillar.Text
        tichnessPillar = NUpDown_tichnessPillar.Value / 1000

        namePanel = CBox_typePanel.Text
        widthPanel = NUpDown_widthPanel.Value
        panelEdgeClearance = NUpDown_panelEdgeClearance.Value
        diameterPr = NUpDown_diametrPr.Value / 1000
        offsetUpPillar = NUpDown_offsetUpPillar.Value
        sizeBox = NUpDown_sizeBox.Value / 1000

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

    Private Sub NUpDown_heightPillar_ValueChanged(sender As Object, e As EventArgs) Handles NUpDown_heightPillar.ValueChanged

    End Sub
End Class
