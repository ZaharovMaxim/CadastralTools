<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormProjectFence
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CBox_materialPg = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.NUpDown_heightPg = New System.Windows.Forms.NumericUpDown()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CBox_materiaFund = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.NUpDown_depthFund = New System.Windows.Forms.NumericUpDown()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.NUpDown_diametrFund = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.NUpDown_tichnessPillar = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.CBox_materialPillar = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.NUpDown_widthPillar = New System.Windows.Forms.NumericUpDown()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.NUpDown_diameterPillar = New System.Windows.Forms.NumericUpDown()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.NUpDown_heightPillar = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.NUpDown_widthPanel = New System.Windows.Forms.NumericUpDown()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.NUpDown_offsetUpPillar = New System.Windows.Forms.NumericUpDown()
        Me.NUpDown_panelEdgeClearance = New System.Windows.Forms.NumericUpDown()
        Me.LabelEdgeClearance = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.NUpDown_sizeBox = New System.Windows.Forms.NumericUpDown()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.NUpDown_diametrPr = New System.Windows.Forms.NumericUpDown()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.CBox_typePanel = New System.Windows.Forms.ComboBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CBox_egSurface = New System.Windows.Forms.ComboBox()
        Me.CBox_ProjectSurface = New System.Windows.Forms.ComboBox()
        Me.btn_Cancel = New System.Windows.Forms.Button()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.NUpDown_heightPg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_depthFund, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_diametrFund, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_tichnessPillar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.NUpDown_widthPillar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_diameterPillar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_heightPillar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.NUpDown_widthPanel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_offsetUpPillar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_sizeBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUpDown_diametrPr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.CBox_materialPg)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.NUpDown_heightPg)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CBox_materiaFund)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.NUpDown_depthFund)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.NUpDown_diametrFund)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(352, 162)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Фундамент под стойку"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(191, 131)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(120, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Материал заполнения"
        '
        'CBox_materialPg
        '
        Me.CBox_materialPg.FormattingEnabled = True
        Me.CBox_materialPg.Location = New System.Drawing.Point(10, 128)
        Me.CBox_materialPg.Name = "CBox_materialPg"
        Me.CBox_materialPg.Size = New System.Drawing.Size(175, 21)
        Me.CBox_materialPg.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(106, 104)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(128, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Толщина подготовки, м"
        '
        'NUpDown_heightPg
        '
        Me.NUpDown_heightPg.DecimalPlaces = 2
        Me.NUpDown_heightPg.Location = New System.Drawing.Point(10, 102)
        Me.NUpDown_heightPg.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_heightPg.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_heightPg.Name = "NUpDown_heightPg"
        Me.NUpDown_heightPg.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_heightPg.TabIndex = 6
        Me.NUpDown_heightPg.Value = New Decimal(New Integer() {1, 0, 0, 65536})
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(191, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(120, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Материал заполнения"
        '
        'CBox_materiaFund
        '
        Me.CBox_materiaFund.FormattingEnabled = True
        Me.CBox_materiaFund.Location = New System.Drawing.Point(10, 75)
        Me.CBox_materiaFund.Name = "CBox_materiaFund"
        Me.CBox_materiaFund.Size = New System.Drawing.Size(175, 21)
        Me.CBox_materiaFund.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(106, 50)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Глубина скважины, м"
        '
        'NUpDown_depthFund
        '
        Me.NUpDown_depthFund.DecimalPlaces = 2
        Me.NUpDown_depthFund.Location = New System.Drawing.Point(10, 49)
        Me.NUpDown_depthFund.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_depthFund.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_depthFund.Name = "NUpDown_depthFund"
        Me.NUpDown_depthFund.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_depthFund.TabIndex = 2
        Me.NUpDown_depthFund.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(106, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(122, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Диаметр скважины, м"
        '
        'NUpDown_diametrFund
        '
        Me.NUpDown_diametrFund.DecimalPlaces = 2
        Me.NUpDown_diametrFund.Location = New System.Drawing.Point(10, 23)
        Me.NUpDown_diametrFund.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_diametrFund.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_diametrFund.Name = "NUpDown_diametrFund"
        Me.NUpDown_diametrFund.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_diametrFund.TabIndex = 0
        Me.NUpDown_diametrFund.Value = New Decimal(New Integer() {2, 0, 0, 65536})
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(106, 103)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(113, 13)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "Толщина стенки, мм"
        '
        'NUpDown_tichnessPillar
        '
        Me.NUpDown_tichnessPillar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NUpDown_tichnessPillar.Location = New System.Drawing.Point(10, 101)
        Me.NUpDown_tichnessPillar.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_tichnessPillar.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_tichnessPillar.Name = "NUpDown_tichnessPillar"
        Me.NUpDown_tichnessPillar.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_tichnessPillar.TabIndex = 10
        Me.NUpDown_tichnessPillar.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.CBox_materialPillar)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.NUpDown_widthPillar)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.NUpDown_diameterPillar)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.NUpDown_tichnessPillar)
        Me.GroupBox2.Controls.Add(Me.NUpDown_heightPillar)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 180)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(352, 162)
        Me.GroupBox2.TabIndex = 14
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Стойки ограждения"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(191, 130)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(95, 13)
        Me.Label8.TabIndex = 9
        Me.Label8.Text = "Материал стойки"
        '
        'CBox_materialPillar
        '
        Me.CBox_materialPillar.FormattingEnabled = True
        Me.CBox_materialPillar.Location = New System.Drawing.Point(10, 127)
        Me.CBox_materialPillar.Name = "CBox_materialPillar"
        Me.CBox_materialPillar.Size = New System.Drawing.Size(175, 21)
        Me.CBox_materialPillar.TabIndex = 8
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(106, 77)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(60, 13)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "Ширина, м"
        '
        'NUpDown_widthPillar
        '
        Me.NUpDown_widthPillar.DecimalPlaces = 2
        Me.NUpDown_widthPillar.Location = New System.Drawing.Point(10, 75)
        Me.NUpDown_widthPillar.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_widthPillar.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_widthPillar.Name = "NUpDown_widthPillar"
        Me.NUpDown_widthPillar.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_widthPillar.TabIndex = 6
        Me.NUpDown_widthPillar.Value = New Decimal(New Integer() {6, 0, 0, 131072})
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(106, 50)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 13)
        Me.Label11.TabIndex = 3
        Me.Label11.Text = "Диаметр/длина, м"
        '
        'NUpDown_diameterPillar
        '
        Me.NUpDown_diameterPillar.DecimalPlaces = 2
        Me.NUpDown_diameterPillar.Location = New System.Drawing.Point(10, 49)
        Me.NUpDown_diameterPillar.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_diameterPillar.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_diameterPillar.Name = "NUpDown_diameterPillar"
        Me.NUpDown_diameterPillar.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_diameterPillar.TabIndex = 2
        Me.NUpDown_diameterPillar.Value = New Decimal(New Integer() {6, 0, 0, 131072})
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(106, 24)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(232, 13)
        Me.Label12.TabIndex = 1
        Me.Label12.Text = "Минимальная высота стойки над землей, м"
        '
        'NUpDown_heightPillar
        '
        Me.NUpDown_heightPillar.DecimalPlaces = 2
        Me.NUpDown_heightPillar.Location = New System.Drawing.Point(10, 23)
        Me.NUpDown_heightPillar.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_heightPillar.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_heightPillar.Name = "NUpDown_heightPillar"
        Me.NUpDown_heightPillar.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_heightPillar.TabIndex = 0
        Me.NUpDown_heightPillar.Value = New Decimal(New Integer() {25, 0, 0, 65536})
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label17)
        Me.GroupBox3.Controls.Add(Me.LabelEdgeClearance)
        Me.GroupBox3.Controls.Add(Me.NUpDown_panelEdgeClearance)
        Me.LabelEdgeClearance.AutoSize = True
        Me.LabelEdgeClearance.Location = New System.Drawing.Point(98, 151)
        Me.LabelEdgeClearance.Text = "Отступ панели от грани стойки, м"
        Me.NUpDown_panelEdgeClearance.Name = "NUpDown_panelEdgeClearance"
        Me.NUpDown_panelEdgeClearance.Location = New System.Drawing.Point(8, 149)
        Me.NUpDown_panelEdgeClearance.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_panelEdgeClearance.DecimalPlaces = 3
        Me.NUpDown_panelEdgeClearance.Increment = 0.001D
        Me.NUpDown_panelEdgeClearance.Value = 0.02D
        Me.GroupBox3.Controls.Add(Me.NUpDown_widthPanel)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.NUpDown_offsetUpPillar)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.NUpDown_sizeBox)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.NUpDown_diametrPr)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.CBox_typePanel)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 349)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(352, 176)
        Me.GroupBox3.TabIndex = 15
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Сетка"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(96, 47)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(107, 13)
        Me.Label17.TabIndex = 19
        Me.Label17.Text = "Стандартная ширина панели, м"
        '
        'NUpDown_widthPanel
        '
        Me.NUpDown_widthPanel.DecimalPlaces = 3
        Me.NUpDown_widthPanel.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NUpDown_widthPanel.Location = New System.Drawing.Point(8, 45)
        Me.NUpDown_widthPanel.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_widthPanel.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_widthPanel.Name = "NUpDown_widthPanel"
        Me.NUpDown_widthPanel.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_widthPanel.TabIndex = 18
        Me.NUpDown_widthPanel.Value = New Decimal(New Integer() {24, 0, 0, 65536})
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(98, 125)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(159, 13)
        Me.Label16.TabIndex = 17
        Me.Label16.Text = "Смещение от верха стойки, м"
        '
        'NUpDown_offsetUpPillar
        '
        Me.NUpDown_offsetUpPillar.DecimalPlaces = 2
        Me.NUpDown_offsetUpPillar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NUpDown_offsetUpPillar.Location = New System.Drawing.Point(8, 123)
        Me.NUpDown_offsetUpPillar.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_offsetUpPillar.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_offsetUpPillar.Name = "NUpDown_offsetUpPillar"
        Me.NUpDown_offsetUpPillar.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_offsetUpPillar.TabIndex = 16
        Me.NUpDown_offsetUpPillar.Value = New Decimal(New Integer() {2, 0, 0, 131072})
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(98, 99)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(106, 13)
        Me.Label15.TabIndex = 15
        Me.Label15.Text = "Размер ячейки, мм"
        '
        'NUpDown_sizeBox
        '
        Me.NUpDown_sizeBox.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NUpDown_sizeBox.Location = New System.Drawing.Point(8, 97)
        Me.NUpDown_sizeBox.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_sizeBox.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_sizeBox.Name = "NUpDown_sizeBox"
        Me.NUpDown_sizeBox.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_sizeBox.TabIndex = 14
        Me.NUpDown_sizeBox.Value = New Decimal(New Integer() {150, 0, 0, 0})
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(96, 73)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(112, 13)
        Me.Label14.TabIndex = 13
        Me.Label14.Text = "Диаметр прутка, мм"
        '
        'NUpDown_diametrPr
        '
        Me.NUpDown_diametrPr.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NUpDown_diametrPr.Location = New System.Drawing.Point(8, 71)
        Me.NUpDown_diametrPr.Maximum = New Decimal(New Integer() {1000000000, 0, 0, 0})
        Me.NUpDown_diametrPr.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.NUpDown_diametrPr.Name = "NUpDown_diametrPr"
        Me.NUpDown_diametrPr.Size = New System.Drawing.Size(80, 20)
        Me.NUpDown_diametrPr.TabIndex = 12
        Me.NUpDown_diametrPr.Value = New Decimal(New Integer() {4, 0, 0, 0})
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(191, 21)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(65, 13)
        Me.Label13.TabIndex = 1
        Me.Label13.Text = "Тип панели"
        '
        'CBox_typePanel
        '
        Me.CBox_typePanel.FormattingEnabled = True
        Me.CBox_typePanel.Location = New System.Drawing.Point(8, 18)
        Me.CBox_typePanel.Name = "CBox_typePanel"
        Me.CBox_typePanel.Size = New System.Drawing.Size(176, 21)
        Me.CBox_typePanel.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label10)
        Me.GroupBox4.Controls.Add(Me.Label6)
        Me.GroupBox4.Controls.Add(Me.CBox_egSurface)
        Me.GroupBox4.Controls.Add(Me.CBox_ProjectSurface)
        Me.GroupBox4.Location = New System.Drawing.Point(13, 531)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(351, 84)
        Me.GroupBox4.TabIndex = 16
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Настройки"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(171, 50)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(143, 13)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "Фактическая поверхность"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(170, 23)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(129, 13)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Проектная поверхность"
        '
        'CBox_egSurface
        '
        Me.CBox_egSurface.FormattingEnabled = True
        Me.CBox_egSurface.Location = New System.Drawing.Point(9, 47)
        Me.CBox_egSurface.Name = "CBox_egSurface"
        Me.CBox_egSurface.Size = New System.Drawing.Size(156, 21)
        Me.CBox_egSurface.TabIndex = 1
        '
        'CBox_ProjectSurface
        '
        Me.CBox_ProjectSurface.FormattingEnabled = True
        Me.CBox_ProjectSurface.Location = New System.Drawing.Point(8, 20)
        Me.CBox_ProjectSurface.Name = "CBox_ProjectSurface"
        Me.CBox_ProjectSurface.Size = New System.Drawing.Size(156, 21)
        Me.CBox_ProjectSurface.TabIndex = 0
        '
        'btn_Cancel
        '
        Me.btn_Cancel.Location = New System.Drawing.Point(13, 621)
        Me.btn_Cancel.Name = "btn_Cancel"
        Me.btn_Cancel.Size = New System.Drawing.Size(125, 30)
        Me.btn_Cancel.TabIndex = 17
        Me.btn_Cancel.TabStop = False
        Me.btn_Cancel.Text = "Отмена"
        Me.btn_Cancel.UseVisualStyleBackColor = True
        '
        'Btn_OK
        '
        Me.Btn_OK.Location = New System.Drawing.Point(239, 621)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(125, 30)
        Me.Btn_OK.TabIndex = 18
        Me.Btn_OK.TabStop = False
        Me.Btn_OK.Text = "ОК"
        Me.Btn_OK.UseVisualStyleBackColor = True
        '
        'FormProjectFence
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(376, 658)
        Me.Controls.Add(Me.Btn_OK)
        Me.Controls.Add(Me.btn_Cancel)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FormProjectFence"
        Me.Text = "Создать сетку 3D"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.NUpDown_heightPg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_depthFund, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_diametrFund, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_tichnessPillar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.NUpDown_widthPillar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_diameterPillar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_heightPillar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.NUpDown_widthPanel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_offsetUpPillar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_sizeBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUpDown_diametrPr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents Label3 As Windows.Forms.Label
    Friend WithEvents CBox_materiaFund As Windows.Forms.ComboBox
    Friend WithEvents Label2 As Windows.Forms.Label
    Friend WithEvents NUpDown_depthFund As Windows.Forms.NumericUpDown
    Friend WithEvents Label1 As Windows.Forms.Label
    Friend WithEvents NUpDown_diametrFund As Windows.Forms.NumericUpDown
    Friend WithEvents Label5 As Windows.Forms.Label
    Friend WithEvents CBox_materialPg As Windows.Forms.ComboBox
    Friend WithEvents Label4 As Windows.Forms.Label
    Friend WithEvents NUpDown_heightPg As Windows.Forms.NumericUpDown
    Friend WithEvents Label7 As Windows.Forms.Label
    Friend WithEvents NUpDown_tichnessPillar As Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents Label8 As Windows.Forms.Label
    Friend WithEvents CBox_materialPillar As Windows.Forms.ComboBox
    Friend WithEvents Label9 As Windows.Forms.Label
    Friend WithEvents NUpDown_widthPillar As Windows.Forms.NumericUpDown
    Friend WithEvents Label11 As Windows.Forms.Label
    Friend WithEvents NUpDown_diameterPillar As Windows.Forms.NumericUpDown
    Friend WithEvents Label12 As Windows.Forms.Label
    Friend WithEvents NUpDown_heightPillar As Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox3 As Windows.Forms.GroupBox
    Friend WithEvents Label14 As Windows.Forms.Label
    Friend WithEvents NUpDown_diametrPr As Windows.Forms.NumericUpDown
    Friend WithEvents Label13 As Windows.Forms.Label
    Friend WithEvents CBox_typePanel As Windows.Forms.ComboBox
    Friend WithEvents GroupBox4 As Windows.Forms.GroupBox
    Friend WithEvents Label10 As Windows.Forms.Label
    Friend WithEvents Label6 As Windows.Forms.Label
    Friend WithEvents CBox_egSurface As Windows.Forms.ComboBox
    Friend WithEvents CBox_ProjectSurface As Windows.Forms.ComboBox
    Friend WithEvents btn_Cancel As Windows.Forms.Button
    Friend WithEvents Btn_OK As Windows.Forms.Button
    Friend WithEvents Label16 As Windows.Forms.Label
    Friend WithEvents NUpDown_offsetUpPillar As Windows.Forms.NumericUpDown
    Friend WithEvents NUpDown_panelEdgeClearance As Windows.Forms.NumericUpDown
    Friend WithEvents LabelEdgeClearance As Windows.Forms.Label
    Friend WithEvents Label15 As Windows.Forms.Label
    Friend WithEvents NUpDown_sizeBox As Windows.Forms.NumericUpDown
    Friend WithEvents Label17 As Windows.Forms.Label
    Friend WithEvents NUpDown_widthPanel As Windows.Forms.NumericUpDown
End Class
