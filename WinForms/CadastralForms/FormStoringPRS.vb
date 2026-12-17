Option Strict On

Imports System.Windows.Forms
Imports NetTopologySuite.Geometries

Public Class FormStoringPRS
    Private ReadOnly _axis As LineString
    Private _result As PrsStockpile

    Public ReadOnly Property CalculatedStockpile As PrsStockpile
        Get
            Return _result
        End Get
    End Property

    Public Sub New(axis As LineString)
        InitializeComponent()
        _axis = axis
        Label_Axis.Text = axis.Length.ToString("N3") & " м"
        UpdateVolume()
        For Each field As NumericUpDown In {NUpDown_Volume, NUpDown_Factor, NUpDown_Width, NUpDown_Slope}
            AddHandler field.TextChanged, AddressOf ParametersChanged
            AddHandler field.ValueChanged, AddressOf ParametersChanged
        Next
    End Sub

    Public ReadOnly Property SoilVolume As Double
        Get
            Return CDbl(NUpDown_Volume.Value)
        End Get
    End Property

    Public ReadOnly Property LooseFactor As Double
        Get
            Return CDbl(NUpDown_Factor.Value)
        End Get
    End Property

    Public ReadOnly Property TopWidth As Double
        Get
            Return CDbl(NUpDown_Width.Value)
        End Get
    End Property

    Public ReadOnly Property Slope As Double
        Get
            Return CDbl(NUpDown_Slope.Value)
        End Get
    End Property

    Private Sub UpdateVolume() Handles NUpDown_Volume.ValueChanged, NUpDown_Factor.ValueChanged
        If Label_Loose Is Nothing OrElse NUpDown_Factor Is Nothing OrElse NUpDown_Volume Is Nothing Then Return
        Label_Loose.Text = If(SoilVolume > 0, PrsStockpile.GetLooseVolume(SoilVolume, LooseFactor).ToString("N2") & " м³", "—")
    End Sub

    ' Сбрасываем и контур, и подписи сразу при вводе, ещё до потери фокуса полем.
    Private Sub ParametersChanged(sender As Object, e As EventArgs)
        ResetResult()
    End Sub

    Private Sub ResetResult()
        _result = Nothing
        Btn_OK.Enabled = False
        Label_BaseWidth.Text = "—"
        Label_Height.Text = "—"
        Label_EndExtension.Text = "—"
        Label_Area.Text = "—"
        Label_Status.ForeColor = System.Drawing.SystemColors.ControlText
        Label_Status.Text = "Для расчёта по текущим параметрам нажмите «Расчёт»."
    End Sub

    Private Sub Btn_Calculate_Click(sender As Object, e As EventArgs) Handles Btn_Calculate.Click
        ResetResult()
        Try
            Dim result = PrsStockpile.Calculate(_axis, SoilVolume, LooseFactor, TopWidth, Slope)
            Label_BaseWidth.Text = result.BaseWidth.ToString("N3") & " м"
            Label_Height.Text = result.Height.ToString("N3") & " м"
            Label_EndExtension.Text = result.EndExtension.ToString("N3") & " м"
            Label_Area.Text = result.Footprint.Area.ToString("N2") & " м²"
            Label_Status.Text = "Проверьте ширину основания. Для создания контура нажмите «Построить»."
            _result = result
            Btn_OK.Enabled = True
        Catch ex As Exception
            Label_Status.ForeColor = System.Drawing.Color.Firebrick
            Label_Status.Text = ex.Message
        End Try
    End Sub

    Private Sub Btn_OK_Click(sender As Object, e As EventArgs) Handles Btn_OK.Click
        If _result IsNot Nothing Then DialogResult = DialogResult.OK
    End Sub

    Private Sub FormStoringPRS_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        NUpDown_Volume.Focus()
        NUpDown_Volume.Select(0, NUpDown_Volume.Text.Length)
    End Sub
End Class
