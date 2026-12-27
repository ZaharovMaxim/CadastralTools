<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormBufferZone
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CBox_TypeBuffer = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CBox_NamePipeLine = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CBox_PipeLine = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CBox_LineStyle = New System.Windows.Forms.ComboBox()
        Me.DataGridView_PropertiesObject = New System.Windows.Forms.DataGridView()
        Me.ColumnDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColumnValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.NUpDown_Width = New System.Windows.Forms.NumericUpDown()
        Me.NUpDown_Offset = New System.Windows.Forms.NumericUpDown()
        Me.LabelLeft = New System.Windows.Forms.Label()
        Me.LabelRight = New System.Windows.Forms.Label()
        Me.Btn_Swap = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.RButton_All = New System.Windows.Forms.RadioButton()
        Me.RButton_Part = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ChBox_Caps = New System.Windows.Forms.CheckBox()
        Me.LabelCaps = New System.Windows.Forms.Label()
        Me.NUpDown_Caps = New System.Windows.Forms.NumericUpDown()
        Me.ChBox_Corners = New System.Windows.Forms.CheckBox()
        Me.LabelCorners = New System.Windows.Forms.Label()
        Me.NUpDown_Corners = New System.Windows.Forms.NumericUpDown()
        Me.btn_Cancel = New System.Windows.Forms.Button()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridView_PropertiesObject, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.NUpDown_Width, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.NUpDown_Caps, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_Corners, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.CBox_TypeBuffer)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.CBox_NamePipeLine)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CBox_PipeLine)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CBox_LineStyle)
        Me.GroupBox1.Controls.Add(Me.DataGridView_PropertiesObject)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(500, 364)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Нормативные параметры"
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(12, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(460, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Тип зоны"
        '
        'CBox_TypeBuffer
        '
        Me.CBox_TypeBuffer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_TypeBuffer.DropDownWidth = 790
        Me.CBox_TypeBuffer.FormattingEnabled = True
        Me.CBox_TypeBuffer.Location = New System.Drawing.Point(12, 36)
        Me.CBox_TypeBuffer.Name = "CBox_TypeBuffer"
        Me.CBox_TypeBuffer.Size = New System.Drawing.Size(476, 21)
        Me.CBox_TypeBuffer.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(12, 60)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(460, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Вид инженерной сети"
        '
        'CBox_NamePipeLine
        '
        Me.CBox_NamePipeLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_NamePipeLine.DropDownWidth = 790
        Me.CBox_NamePipeLine.FormattingEnabled = True
        Me.CBox_NamePipeLine.Location = New System.Drawing.Point(12, 77)
        Me.CBox_NamePipeLine.Name = "CBox_NamePipeLine"
        Me.CBox_NamePipeLine.Size = New System.Drawing.Size(476, 21)
        Me.CBox_NamePipeLine.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(12, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(460, 17)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Характеристика объекта"
        '
        'CBox_PipeLine
        '
        Me.CBox_PipeLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_PipeLine.DropDownWidth = 790
        Me.CBox_PipeLine.FormattingEnabled = True
        Me.CBox_PipeLine.Location = New System.Drawing.Point(12, 118)
        Me.CBox_PipeLine.Name = "CBox_PipeLine"
        Me.CBox_PipeLine.Size = New System.Drawing.Size(476, 21)
        Me.CBox_PipeLine.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(12, 142)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(460, 17)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Стиль границы зоны"
        '
        'CBox_LineStyle
        '
        Me.CBox_LineStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_LineStyle.DropDownWidth = 580
        Me.CBox_LineStyle.FormattingEnabled = True
        Me.CBox_LineStyle.Location = New System.Drawing.Point(12, 159)
        Me.CBox_LineStyle.Name = "CBox_LineStyle"
        Me.CBox_LineStyle.Size = New System.Drawing.Size(476, 21)
        Me.CBox_LineStyle.TabIndex = 7
        '
        'DataGridView_PropertiesObject
        '
        Me.DataGridView_PropertiesObject.AllowUserToAddRows = False
        Me.DataGridView_PropertiesObject.AllowUserToDeleteRows = False
        Me.DataGridView_PropertiesObject.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView_PropertiesObject.BackgroundColor = System.Drawing.SystemColors.Window
        Me.DataGridView_PropertiesObject.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ColumnDescription, Me.ColumnValue})
        Me.DataGridView_PropertiesObject.Location = New System.Drawing.Point(12, 188)
        Me.DataGridView_PropertiesObject.Name = "DataGridView_PropertiesObject"
        Me.DataGridView_PropertiesObject.RowHeadersVisible = False
        Me.DataGridView_PropertiesObject.Size = New System.Drawing.Size(476, 164)
        Me.DataGridView_PropertiesObject.TabIndex = 8
        '
        'ColumnDescription
        '
        Me.ColumnDescription.FillWeight = 33.0!
        Me.ColumnDescription.HeaderText = "Свойство"
        Me.ColumnDescription.Name = "ColumnDescription"
        Me.ColumnDescription.ReadOnly = True
        Me.ColumnDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'ColumnValue
        '
        Me.ColumnValue.FillWeight = 67.0!
        Me.ColumnValue.HeaderText = "Значение"
        Me.ColumnValue.Name = "ColumnValue"
        Me.ColumnValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.NUpDown_Width)
        Me.GroupBox2.Controls.Add(Me.NUpDown_Offset)
        Me.GroupBox2.Controls.Add(Me.LabelLeft)
        Me.GroupBox2.Controls.Add(Me.LabelRight)
        Me.GroupBox2.Controls.Add(Me.Btn_Swap)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 380)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(500, 122)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Геометрические параметры"
        '
        'Label5
        '
        Me.Label5.Location = New System.Drawing.Point(12, 20)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(198, 17)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Общая ширина зоны, м"
        '
        'Label6
        '
        Me.Label6.Location = New System.Drawing.Point(263, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(210, 17)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Смещение оси зоны, м"
        '
        'NUpDown_Width
        '
        Me.NUpDown_Width.DecimalPlaces = 3
        Me.NUpDown_Width.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NUpDown_Width.Location = New System.Drawing.Point(12, 38)
        Me.NUpDown_Width.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.NUpDown_Width.Name = "NUpDown_Width"
        Me.NUpDown_Width.Size = New System.Drawing.Size(215, 20)
        Me.NUpDown_Width.TabIndex = 2
        Me.NUpDown_Width.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NUpDown_Width.Value = New Decimal(New Integer() {7, 0, 0, 0})
        '
        'NUpDown_Offset
        '
        Me.NUpDown_Offset.DecimalPlaces = 3
        Me.NUpDown_Offset.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NUpDown_Offset.Location = New System.Drawing.Point(263, 38)
        Me.NUpDown_Offset.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.NUpDown_Offset.Minimum = New Decimal(New Integer() {100000, 0, 0, -2147483648})
        Me.NUpDown_Offset.Name = "NUpDown_Offset"
        Me.NUpDown_Offset.Size = New System.Drawing.Size(225, 20)
        Me.NUpDown_Offset.TabIndex = 3
        Me.NUpDown_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LabelLeft
        '
        Me.LabelLeft.Location = New System.Drawing.Point(12, 70)
        Me.LabelLeft.Name = "LabelLeft"
        Me.LabelLeft.Size = New System.Drawing.Size(260, 17)
        Me.LabelLeft.TabIndex = 4
        Me.LabelLeft.Text = "Влево:"
        '
        'LabelRight
        '
        Me.LabelRight.Location = New System.Drawing.Point(12, 91)
        Me.LabelRight.Name = "LabelRight"
        Me.LabelRight.Size = New System.Drawing.Size(260, 17)
        Me.LabelRight.TabIndex = 5
        Me.LabelRight.Text = "Вправо:"
        '
        'Btn_Swap
        '
        Me.Btn_Swap.Location = New System.Drawing.Point(290, 73)
        Me.Btn_Swap.Name = "Btn_Swap"
        Me.Btn_Swap.Size = New System.Drawing.Size(198, 28)
        Me.Btn_Swap.TabIndex = 6
        Me.Btn_Swap.Text = "Поменять стороны"
        Me.Btn_Swap.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.RButton_All)
        Me.GroupBox3.Controls.Add(Me.RButton_Part)
        Me.GroupBox3.Location = New System.Drawing.Point(10, 510)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(500, 56)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Способ построения"
        '
        'RButton_All
        '
        Me.RButton_All.Checked = True
        Me.RButton_All.Location = New System.Drawing.Point(12, 22)
        Me.RButton_All.Name = "RButton_All"
        Me.RButton_All.Size = New System.Drawing.Size(195, 22)
        Me.RButton_All.TabIndex = 0
        Me.RButton_All.TabStop = True
        Me.RButton_All.Text = "Буферная зона"
        '
        'RButton_Part
        '
        Me.RButton_Part.Location = New System.Drawing.Point(263, 22)
        Me.RButton_Part.Name = "RButton_Part"
        Me.RButton_Part.Size = New System.Drawing.Size(224, 22)
        Me.RButton_Part.TabIndex = 1
        Me.RButton_Part.Text = "Смещение в одну сторону"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.ChBox_Caps)
        Me.GroupBox4.Controls.Add(Me.LabelCaps)
        Me.GroupBox4.Controls.Add(Me.NUpDown_Caps)
        Me.GroupBox4.Controls.Add(Me.ChBox_Corners)
        Me.GroupBox4.Controls.Add(Me.LabelCorners)
        Me.GroupBox4.Controls.Add(Me.NUpDown_Corners)
        Me.GroupBox4.Location = New System.Drawing.Point(10, 574)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(500, 92)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Оформление"
        '
        'ChBox_Caps
        '
        Me.ChBox_Caps.Checked = True
        Me.ChBox_Caps.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChBox_Caps.Location = New System.Drawing.Point(12, 21)
        Me.ChBox_Caps.Name = "ChBox_Caps"
        Me.ChBox_Caps.Size = New System.Drawing.Size(183, 22)
        Me.ChBox_Caps.TabIndex = 0
        Me.ChBox_Caps.Text = "Скруглять торцы"
        '
        'LabelCaps
        '
        Me.LabelCaps.Location = New System.Drawing.Point(207, 25)
        Me.LabelCaps.Name = "LabelCaps"
        Me.LabelCaps.Size = New System.Drawing.Size(196, 17)
        Me.LabelCaps.TabIndex = 1
        Me.LabelCaps.Text = "Отрезков на полукруг:"
        '
        'NUpDown_Caps
        '
        Me.NUpDown_Caps.Location = New System.Drawing.Point(416, 22)
        Me.NUpDown_Caps.Maximum = New Decimal(New Integer() {128, 0, 0, 0})
        Me.NUpDown_Caps.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NUpDown_Caps.Name = "NUpDown_Caps"
        Me.NUpDown_Caps.Size = New System.Drawing.Size(72, 20)
        Me.NUpDown_Caps.TabIndex = 2
        Me.NUpDown_Caps.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NUpDown_Caps.Value = New Decimal(New Integer() {6, 0, 0, 0})
        '
        'ChBox_Corners
        '
        Me.ChBox_Corners.Location = New System.Drawing.Point(12, 53)
        Me.ChBox_Corners.Name = "ChBox_Corners"
        Me.ChBox_Corners.Size = New System.Drawing.Size(183, 22)
        Me.ChBox_Corners.TabIndex = 3
        Me.ChBox_Corners.Text = "Скруглять повороты"
        '
        'LabelCorners
        '
        Me.LabelCorners.Location = New System.Drawing.Point(207, 57)
        Me.LabelCorners.Name = "LabelCorners"
        Me.LabelCorners.Size = New System.Drawing.Size(196, 17)
        Me.LabelCorners.TabIndex = 4
        Me.LabelCorners.Text = "Отрезков на 90°:"
        '
        'NUpDown_Corners
        '
        Me.NUpDown_Corners.Location = New System.Drawing.Point(416, 54)
        Me.NUpDown_Corners.Maximum = New Decimal(New Integer() {64, 0, 0, 0})
        Me.NUpDown_Corners.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NUpDown_Corners.Name = "NUpDown_Corners"
        Me.NUpDown_Corners.Size = New System.Drawing.Size(72, 20)
        Me.NUpDown_Corners.TabIndex = 5
        Me.NUpDown_Corners.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NUpDown_Corners.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        'btn_Cancel
        '
        Me.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_Cancel.Location = New System.Drawing.Point(10, 678)
        Me.btn_Cancel.Name = "btn_Cancel"
        Me.btn_Cancel.Size = New System.Drawing.Size(125, 28)
        Me.btn_Cancel.TabIndex = 4
        Me.btn_Cancel.Text = "Отмена"
        Me.btn_Cancel.UseVisualStyleBackColor = True
        '
        'Btn_OK
        '
        Me.Btn_OK.Location = New System.Drawing.Point(385, 678)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(125, 28)
        Me.Btn_OK.TabIndex = 5
        Me.Btn_OK.Text = "ОК"
        Me.Btn_OK.UseVisualStyleBackColor = True
        '
        'FormBufferZone
        '
        Me.AcceptButton = Me.Btn_OK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btn_Cancel
        Me.ClientSize = New System.Drawing.Size(520, 718)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.btn_Cancel)
        Me.Controls.Add(Me.Btn_OK)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormBufferZone"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Создание буферной зоны"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.DataGridView_PropertiesObject, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.NUpDown_Width, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.NUpDown_Caps, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_Corners, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CBox_TypeBuffer As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CBox_NamePipeLine As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents CBox_PipeLine As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents CBox_LineStyle As System.Windows.Forms.ComboBox
    Friend WithEvents DataGridView_PropertiesObject As System.Windows.Forms.DataGridView
    Friend WithEvents ColumnDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColumnValue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Width As System.Windows.Forms.NumericUpDown
    Friend WithEvents NUpDown_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents LabelLeft As System.Windows.Forms.Label
    Friend WithEvents LabelRight As System.Windows.Forms.Label
    Friend WithEvents Btn_Swap As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents RButton_All As System.Windows.Forms.RadioButton
    Friend WithEvents RButton_Part As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents ChBox_Caps As System.Windows.Forms.CheckBox
    Friend WithEvents LabelCaps As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Caps As System.Windows.Forms.NumericUpDown
    Friend WithEvents ChBox_Corners As System.Windows.Forms.CheckBox
    Friend WithEvents LabelCorners As System.Windows.Forms.Label
    Friend WithEvents NUpDown_Corners As System.Windows.Forms.NumericUpDown
    Friend WithEvents btn_Cancel As System.Windows.Forms.Button
    Friend WithEvents Btn_OK As System.Windows.Forms.Button
End Class