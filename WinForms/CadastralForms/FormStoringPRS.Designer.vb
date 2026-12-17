<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormStoringPRS
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.GroupBoxVolume = New System.Windows.Forms.GroupBox()
        Me.Label_Volume = New System.Windows.Forms.Label()
        Me.NUpDown_Volume = New System.Windows.Forms.NumericUpDown()
        Me.Label_Factor = New System.Windows.Forms.Label()
        Me.NUpDown_Factor = New System.Windows.Forms.NumericUpDown()
        Me.Label_Result = New System.Windows.Forms.Label()
        Me.Label_Loose = New System.Windows.Forms.Label()
        Me.GroupBoxShape = New System.Windows.Forms.GroupBox()
        Me.Label_Width = New System.Windows.Forms.Label()
        Me.NUpDown_Width = New System.Windows.Forms.NumericUpDown()
        Me.Label_Slope = New System.Windows.Forms.Label()
        Me.NUpDown_Slope = New System.Windows.Forms.NumericUpDown()
        Me.Label_Hint = New System.Windows.Forms.Label()
        Me.GroupBoxResults = New System.Windows.Forms.GroupBox()
        Me.Label_AxisTitle = New System.Windows.Forms.Label()
        Me.Label_Axis = New System.Windows.Forms.Label()
        Me.Label_BaseWidthTitle = New System.Windows.Forms.Label()
        Me.Label_BaseWidth = New System.Windows.Forms.Label()
        Me.Label_HeightTitle = New System.Windows.Forms.Label()
        Me.Label_Height = New System.Windows.Forms.Label()
        Me.Label_EndExtensionTitle = New System.Windows.Forms.Label()
        Me.Label_EndExtension = New System.Windows.Forms.Label()
        Me.Label_AreaTitle = New System.Windows.Forms.Label()
        Me.Label_Area = New System.Windows.Forms.Label()
        Me.Label_Status = New System.Windows.Forms.Label()
        Me.btn_Cancel = New System.Windows.Forms.Button()
        Me.Btn_Calculate = New System.Windows.Forms.Button()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.GroupBoxVolume.SuspendLayout()
        Me.GroupBoxShape.SuspendLayout()
        Me.GroupBoxResults.SuspendLayout()
        CType(Me.NUpDown_Volume, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_Factor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_Width, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_Slope, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        Me.GroupBoxVolume.Name = "GroupBoxVolume"
        Me.GroupBoxVolume.Location = New System.Drawing.Point(12, 10)
        Me.GroupBoxVolume.Size = New System.Drawing.Size(452, 128)
        Me.GroupBoxVolume.TabIndex = 0
        Me.GroupBoxVolume.Text = "Объём почвенно-растительного слоя"
        Me.Controls.Add(Me.GroupBoxVolume)
        Me.Label_Volume.Name = "Label_Volume"
        Me.Label_Volume.Location = New System.Drawing.Point(14, 24)
        Me.Label_Volume.Size = New System.Drawing.Size(270, 22)
        Me.Label_Volume.TabIndex = 0
        Me.Label_Volume.Text = "Объём грунта до разрыхления, м³"
        Me.Label_Volume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxVolume.Controls.Add(Me.Label_Volume)
        Me.NUpDown_Volume.Name = "NUpDown_Volume"
        Me.NUpDown_Volume.Location = New System.Drawing.Point(290, 25)
        Me.NUpDown_Volume.Size = New System.Drawing.Size(146, 22)
        Me.NUpDown_Volume.TabIndex = 0
        Me.NUpDown_Volume.DecimalPlaces = 2
        Me.NUpDown_Volume.Maximum = 1000000000D
        Me.NUpDown_Volume.Minimum = 0D
        Me.NUpDown_Volume.Increment = 1D
        Me.NUpDown_Volume.Value = 0D
        Me.NUpDown_Volume.ThousandsSeparator = True
        Me.NUpDown_Volume.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.GroupBoxVolume.Controls.Add(Me.NUpDown_Volume)
        Me.Label_Factor.Name = "Label_Factor"
        Me.Label_Factor.Location = New System.Drawing.Point(14, 55)
        Me.Label_Factor.Size = New System.Drawing.Size(270, 22)
        Me.Label_Factor.TabIndex = 0
        Me.Label_Factor.Text = "Коэффициент разрыхления"
        Me.Label_Factor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxVolume.Controls.Add(Me.Label_Factor)
        Me.NUpDown_Factor.Name = "NUpDown_Factor"
        Me.NUpDown_Factor.Location = New System.Drawing.Point(290, 56)
        Me.NUpDown_Factor.Size = New System.Drawing.Size(146, 22)
        Me.NUpDown_Factor.TabIndex = 1
        Me.NUpDown_Factor.DecimalPlaces = 2
        Me.NUpDown_Factor.Maximum = 100D
        Me.NUpDown_Factor.Minimum = 1D
        Me.NUpDown_Factor.Increment = 0.01D
        Me.NUpDown_Factor.Value = 1.15D
        Me.NUpDown_Factor.ThousandsSeparator = True
        Me.NUpDown_Factor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.GroupBoxVolume.Controls.Add(Me.NUpDown_Factor)
        Me.Label_Result.Name = "Label_Result"
        Me.Label_Result.Location = New System.Drawing.Point(14, 89)
        Me.Label_Result.Size = New System.Drawing.Size(270, 22)
        Me.Label_Result.TabIndex = 0
        Me.Label_Result.Text = "Объём грунта в бурте"
        Me.Label_Result.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxVolume.Controls.Add(Me.Label_Result)
        Me.Label_Loose.Name = "Label_Loose"
        Me.Label_Loose.Location = New System.Drawing.Point(250, 89)
        Me.Label_Loose.Size = New System.Drawing.Size(186, 22)
        Me.Label_Loose.TabIndex = 2
        Me.Label_Loose.Text = "—"
        Me.Label_Loose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxVolume.Controls.Add(Me.Label_Loose)
        Me.GroupBoxShape.Name = "GroupBoxShape"
        Me.GroupBoxShape.Location = New System.Drawing.Point(12, 146)
        Me.GroupBoxShape.Size = New System.Drawing.Size(452, 126)
        Me.GroupBoxShape.TabIndex = 1
        Me.GroupBoxShape.Text = "Сечение бурта"
        Me.Controls.Add(Me.GroupBoxShape)
        Me.Label_Width.Name = "Label_Width"
        Me.Label_Width.Location = New System.Drawing.Point(14, 24)
        Me.Label_Width.Size = New System.Drawing.Size(270, 22)
        Me.Label_Width.TabIndex = 0
        Me.Label_Width.Text = "Ширина по верху, м"
        Me.Label_Width.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxShape.Controls.Add(Me.Label_Width)
        Me.NUpDown_Width.Name = "NUpDown_Width"
        Me.NUpDown_Width.Location = New System.Drawing.Point(290, 25)
        Me.NUpDown_Width.Size = New System.Drawing.Size(146, 22)
        Me.NUpDown_Width.TabIndex = 0
        Me.NUpDown_Width.DecimalPlaces = 2
        Me.NUpDown_Width.Maximum = 10000D
        Me.NUpDown_Width.Minimum = 0.01D
        Me.NUpDown_Width.Increment = 0.1D
        Me.NUpDown_Width.Value = 1D
        Me.NUpDown_Width.ThousandsSeparator = True
        Me.NUpDown_Width.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.GroupBoxShape.Controls.Add(Me.NUpDown_Width)
        Me.Label_Slope.Name = "Label_Slope"
        Me.Label_Slope.Location = New System.Drawing.Point(14, 55)
        Me.Label_Slope.Size = New System.Drawing.Size(270, 22)
        Me.Label_Slope.TabIndex = 0
        Me.Label_Slope.Text = "Заложение откосов 1 : m, значение m"
        Me.Label_Slope.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxShape.Controls.Add(Me.Label_Slope)
        Me.NUpDown_Slope.Name = "NUpDown_Slope"
        Me.NUpDown_Slope.Location = New System.Drawing.Point(290, 56)
        Me.NUpDown_Slope.Size = New System.Drawing.Size(146, 22)
        Me.NUpDown_Slope.TabIndex = 1
        Me.NUpDown_Slope.DecimalPlaces = 2
        Me.NUpDown_Slope.Maximum = 100D
        Me.NUpDown_Slope.Minimum = 0.01D
        Me.NUpDown_Slope.Increment = 0.1D
        Me.NUpDown_Slope.Value = 1.5D
        Me.NUpDown_Slope.ThousandsSeparator = True
        Me.NUpDown_Slope.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.GroupBoxShape.Controls.Add(Me.NUpDown_Slope)
        Me.Label_Hint.Name = "Label_Hint"
        Me.Label_Hint.Location = New System.Drawing.Point(14, 87)
        Me.Label_Hint.Size = New System.Drawing.Size(422, 22)
        Me.Label_Hint.TabIndex = 0
        Me.Label_Hint.Text = "Одинаковый уклон боковых и торцевых откосов."
        Me.Label_Hint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxShape.Controls.Add(Me.Label_Hint)
        Me.GroupBoxResults.Name = "GroupBoxResults"
        Me.GroupBoxResults.Location = New System.Drawing.Point(12, 280)
        Me.GroupBoxResults.Size = New System.Drawing.Size(452, 163)
        Me.GroupBoxResults.TabIndex = 2
        Me.GroupBoxResults.Text = "Результат расчёта"
        Me.Controls.Add(Me.GroupBoxResults)
        Me.Label_AxisTitle.Name = "Label_AxisTitle"
        Me.Label_AxisTitle.Location = New System.Drawing.Point(14, 20)
        Me.Label_AxisTitle.Size = New System.Drawing.Size(220, 23)
        Me.Label_AxisTitle.TabIndex = 0
        Me.Label_AxisTitle.Text = "Длина оси по верху"
        Me.Label_AxisTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxResults.Controls.Add(Me.Label_AxisTitle)
        Me.Label_Axis.Name = "Label_Axis"
        Me.Label_Axis.Location = New System.Drawing.Point(234, 20)
        Me.Label_Axis.Size = New System.Drawing.Size(202, 23)
        Me.Label_Axis.TabIndex = 0
        Me.Label_Axis.Text = "—"
        Me.Label_Axis.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxResults.Controls.Add(Me.Label_Axis)
        Me.Label_BaseWidthTitle.Name = "Label_BaseWidthTitle"
        Me.Label_BaseWidthTitle.Location = New System.Drawing.Point(14, 47)
        Me.Label_BaseWidthTitle.Size = New System.Drawing.Size(220, 23)
        Me.Label_BaseWidthTitle.TabIndex = 0
        Me.Label_BaseWidthTitle.Text = "Ширина основания"
        Me.Label_BaseWidthTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label_BaseWidthTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxResults.Controls.Add(Me.Label_BaseWidthTitle)
        Me.Label_BaseWidth.Name = "Label_BaseWidth"
        Me.Label_BaseWidth.Location = New System.Drawing.Point(234, 47)
        Me.Label_BaseWidth.Size = New System.Drawing.Size(202, 23)
        Me.Label_BaseWidth.TabIndex = 0
        Me.Label_BaseWidth.Text = "—"
        Me.Label_BaseWidth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label_BaseWidth.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxResults.Controls.Add(Me.Label_BaseWidth)
        Me.Label_HeightTitle.Name = "Label_HeightTitle"
        Me.Label_HeightTitle.Location = New System.Drawing.Point(14, 74)
        Me.Label_HeightTitle.Size = New System.Drawing.Size(220, 23)
        Me.Label_HeightTitle.TabIndex = 0
        Me.Label_HeightTitle.Text = "Высота бурта"
        Me.Label_HeightTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxResults.Controls.Add(Me.Label_HeightTitle)
        Me.Label_Height.Name = "Label_Height"
        Me.Label_Height.Location = New System.Drawing.Point(234, 74)
        Me.Label_Height.Size = New System.Drawing.Size(202, 23)
        Me.Label_Height.TabIndex = 0
        Me.Label_Height.Text = "—"
        Me.Label_Height.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxResults.Controls.Add(Me.Label_Height)
        Me.Label_EndExtensionTitle.Name = "Label_EndExtensionTitle"
        Me.Label_EndExtensionTitle.Location = New System.Drawing.Point(14, 101)
        Me.Label_EndExtensionTitle.Size = New System.Drawing.Size(220, 23)
        Me.Label_EndExtensionTitle.TabIndex = 0
        Me.Label_EndExtensionTitle.Text = "Выход за каждый торец"
        Me.Label_EndExtensionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxResults.Controls.Add(Me.Label_EndExtensionTitle)
        Me.Label_EndExtension.Name = "Label_EndExtension"
        Me.Label_EndExtension.Location = New System.Drawing.Point(234, 101)
        Me.Label_EndExtension.Size = New System.Drawing.Size(202, 23)
        Me.Label_EndExtension.TabIndex = 0
        Me.Label_EndExtension.Text = "—"
        Me.Label_EndExtension.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxResults.Controls.Add(Me.Label_EndExtension)
        Me.Label_AreaTitle.Name = "Label_AreaTitle"
        Me.Label_AreaTitle.Location = New System.Drawing.Point(14, 128)
        Me.Label_AreaTitle.Size = New System.Drawing.Size(220, 23)
        Me.Label_AreaTitle.TabIndex = 0
        Me.Label_AreaTitle.Text = "Площадь основания"
        Me.Label_AreaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.GroupBoxResults.Controls.Add(Me.Label_AreaTitle)
        Me.Label_Area.Name = "Label_Area"
        Me.Label_Area.Location = New System.Drawing.Point(234, 128)
        Me.Label_Area.Size = New System.Drawing.Size(202, 23)
        Me.Label_Area.TabIndex = 0
        Me.Label_Area.Text = "—"
        Me.Label_Area.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.GroupBoxResults.Controls.Add(Me.Label_Area)
        Me.Label_Status.Name = "Label_Status"
        Me.Label_Status.Location = New System.Drawing.Point(16, 446)
        Me.Label_Status.Size = New System.Drawing.Size(444, 47)
        Me.Label_Status.TabIndex = 0
        Me.Label_Status.Text = "Введите объём грунта и нажмите «Расчёт»."
        Me.Label_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Controls.Add(Me.Label_Status)
        Me.btn_Cancel.Name = "btn_Cancel"
        Me.btn_Cancel.Location = New System.Drawing.Point(12, 499)
        Me.btn_Cancel.Size = New System.Drawing.Size(116, 29)
        Me.btn_Cancel.TabIndex = 5
        Me.btn_Cancel.Text = "Отмена"
        Me.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Controls.Add(Me.btn_Cancel)
        Me.Btn_Calculate.Name = "Btn_Calculate"
        Me.Btn_Calculate.Location = New System.Drawing.Point(180, 499)
        Me.Btn_Calculate.Size = New System.Drawing.Size(130, 29)
        Me.Btn_Calculate.TabIndex = 3
        Me.Btn_Calculate.Text = "Расчёт"
        Me.Controls.Add(Me.Btn_Calculate)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Location = New System.Drawing.Point(322, 499)
        Me.Btn_OK.Size = New System.Drawing.Size(142, 29)
        Me.Btn_OK.TabIndex = 4
        Me.Btn_OK.Text = "Построить"
        Me.Btn_OK.Enabled = False
        Me.Controls.Add(Me.Btn_OK)
        Me.AcceptButton = Me.Btn_Calculate
        Me.CancelButton = Me.btn_Cancel
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(476, 540)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormStoringPRS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Хранение ПРС в бурте"
        CType(Me.NUpDown_Volume, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_Factor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_Width, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_Slope, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxVolume.ResumeLayout(False)
        Me.GroupBoxShape.ResumeLayout(False)
        Me.GroupBoxResults.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBoxVolume As System.Windows.Forms.GroupBox
    Friend WithEvents Label_Volume As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Volume As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label_Factor As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Factor As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label_Result As System.Windows.Forms.Label
    Friend WithEvents Label_Loose As System.Windows.Forms.Label
    Friend WithEvents GroupBoxShape As System.Windows.Forms.GroupBox
    Friend WithEvents Label_Width As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Width As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label_Slope As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Slope As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label_Hint As System.Windows.Forms.Label
    Friend WithEvents GroupBoxResults As System.Windows.Forms.GroupBox
    Friend WithEvents Label_AxisTitle As System.Windows.Forms.Label
    Friend WithEvents Label_Axis As System.Windows.Forms.Label
    Friend WithEvents Label_BaseWidthTitle As System.Windows.Forms.Label
    Friend WithEvents Label_BaseWidth As System.Windows.Forms.Label
    Friend WithEvents Label_HeightTitle As System.Windows.Forms.Label
    Friend WithEvents Label_Height As System.Windows.Forms.Label
    Friend WithEvents Label_EndExtensionTitle As System.Windows.Forms.Label
    Friend WithEvents Label_EndExtension As System.Windows.Forms.Label
    Friend WithEvents Label_AreaTitle As System.Windows.Forms.Label
    Friend WithEvents Label_Area As System.Windows.Forms.Label
    Friend WithEvents Label_Status As System.Windows.Forms.Label
    Friend WithEvents btn_Cancel As System.Windows.Forms.Button
    Friend WithEvents Btn_Calculate As System.Windows.Forms.Button
    Friend WithEvents Btn_OK As System.Windows.Forms.Button
End Class
