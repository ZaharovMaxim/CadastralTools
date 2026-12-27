<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormImportPoint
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
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CBox_templateXML = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CBox_categoryZn = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CBox_tableZn = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CBox_deckriptionBlk = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.RBtn_insBlkAndPline = New System.Windows.Forms.RadioButton()
        Me.RBtn_insBlk = New System.Windows.Forms.RadioButton()
        Me.RBtn_drawPline = New System.Windows.Forms.RadioButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CBox_razdColumn = New System.Windows.Forms.ComboBox()
        Me.LabelHelp = New System.Windows.Forms.Label()
        Me.Btn_selectFile = New System.Windows.Forms.Button()
        Me.LabelFile = New System.Windows.Forms.Label()
        Me.DataGridView_Coordinates = New System.Windows.Forms.DataGridView()
        Me.LabelStats = New System.Windows.Forms.Label()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.Btn_Cancel = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGridView_Coordinates, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        'GroupBox1
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CBox_templateXML)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.CBox_categoryZn)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.CBox_tableZn)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CBox_deckriptionBlk)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(322, 225)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.Text = "Блок точки"
        'Label4
        Me.Label4.Location = New System.Drawing.Point(12, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(295, 16)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Шаблон XML"
        'CBox_templateXML
        Me.CBox_templateXML.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_templateXML.DropDownWidth = 440
        Me.CBox_templateXML.Location = New System.Drawing.Point(12, 39)
        Me.CBox_templateXML.Name = "CBox_templateXML"
        Me.CBox_templateXML.Size = New System.Drawing.Size(297, 21)
        Me.CBox_templateXML.TabIndex = 2
        'Label1
        Me.Label1.Location = New System.Drawing.Point(12, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(294, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Категория"
        'CBox_categoryZn
        Me.CBox_categoryZn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_categoryZn.DropDownWidth = 440
        Me.CBox_categoryZn.Location = New System.Drawing.Point(12, 87)
        Me.CBox_categoryZn.Name = "CBox_categoryZn"
        Me.CBox_categoryZn.Size = New System.Drawing.Size(297, 21)
        Me.CBox_categoryZn.TabIndex = 4
        'Label2
        Me.Label2.Location = New System.Drawing.Point(12, 118)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(295, 16)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Таблица"
        'CBox_tableZn
        Me.CBox_tableZn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_tableZn.DropDownWidth = 440
        Me.CBox_tableZn.Location = New System.Drawing.Point(12, 135)
        Me.CBox_tableZn.Name = "CBox_tableZn"
        Me.CBox_tableZn.Size = New System.Drawing.Size(297, 21)
        Me.CBox_tableZn.TabIndex = 6
        'Label3
        Me.Label3.Location = New System.Drawing.Point(12, 166)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(295, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Описание блока"
        'CBox_deckriptionBlk
        Me.CBox_deckriptionBlk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_deckriptionBlk.DropDownWidth = 440
        Me.CBox_deckriptionBlk.Location = New System.Drawing.Point(12, 183)
        Me.CBox_deckriptionBlk.Name = "CBox_deckriptionBlk"
        Me.CBox_deckriptionBlk.Size = New System.Drawing.Size(297, 21)
        Me.CBox_deckriptionBlk.TabIndex = 8
        'GroupBox2
        Me.GroupBox2.Controls.Add(Me.RBtn_insBlkAndPline)
        Me.GroupBox2.Controls.Add(Me.RBtn_insBlk)
        Me.GroupBox2.Controls.Add(Me.RBtn_drawPline)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 248)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(322, 117)
        Me.GroupBox2.TabIndex = 9
        Me.GroupBox2.Text = "Что построить"
        'RBtn_insBlkAndPline
        Me.RBtn_insBlkAndPline.Checked = True
        Me.RBtn_insBlkAndPline.Location = New System.Drawing.Point(12, 23)
        Me.RBtn_insBlkAndPline.Name = "RBtn_insBlkAndPline"
        Me.RBtn_insBlkAndPline.Size = New System.Drawing.Size(294, 22)
        Me.RBtn_insBlkAndPline.TabIndex = 10
        Me.RBtn_insBlkAndPline.Text = "Блоки и полилинии"
        'RBtn_insBlk
        Me.RBtn_insBlk.Location = New System.Drawing.Point(12, 51)
        Me.RBtn_insBlk.Name = "RBtn_insBlk"
        Me.RBtn_insBlk.Size = New System.Drawing.Size(294, 22)
        Me.RBtn_insBlk.TabIndex = 11
        Me.RBtn_insBlk.Text = "Только блоки"
        'RBtn_drawPline
        Me.RBtn_drawPline.Location = New System.Drawing.Point(12, 79)
        Me.RBtn_drawPline.Name = "RBtn_drawPline"
        Me.RBtn_drawPline.Size = New System.Drawing.Size(294, 22)
        Me.RBtn_drawPline.TabIndex = 12
        Me.RBtn_drawPline.Text = "Только полилинии"
        'Label5
        Me.Label5.Location = New System.Drawing.Point(12, 380)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(318, 17)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Разделитель столбцов TXT / CSV"
        'CBox_razdColumn
        Me.CBox_razdColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CBox_razdColumn.DropDownWidth = 440
        Me.CBox_razdColumn.Location = New System.Drawing.Point(12, 400)
        Me.CBox_razdColumn.Name = "CBox_razdColumn"
        Me.CBox_razdColumn.Size = New System.Drawing.Size(322, 21)
        Me.CBox_razdColumn.TabIndex = 14
        'LabelHelp
        Me.LabelHelp.Location = New System.Drawing.Point(12, 438)
        Me.LabelHelp.Name = "LabelHelp"
        Me.LabelHelp.Size = New System.Drawing.Size(322, 81)
        Me.LabelHelp.TabIndex = 15
        Me.LabelHelp.Text = "Первая строка — имена полей. Обязательны X и Y. Поля NUMBER и Z (или H) можно пропустить. Пустая строка разделяет линии. Для замыкания повторите координаты первой точки в конце."
        'Btn_selectFile
        Me.Btn_selectFile.Location = New System.Drawing.Point(350, 12)
        Me.Btn_selectFile.Name = "Btn_selectFile"
        Me.Btn_selectFile.Size = New System.Drawing.Size(136, 28)
        Me.Btn_selectFile.TabIndex = 16
        Me.Btn_selectFile.Text = "Выбрать файл…"
        'LabelFile
        Me.LabelFile.AutoEllipsis = True
        Me.LabelFile.UseMnemonic = False
        Me.LabelFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelFile.Location = New System.Drawing.Point(496, 18)
        Me.LabelFile.Name = "LabelFile"
        Me.LabelFile.Size = New System.Drawing.Size(503, 20)
        Me.LabelFile.TabIndex = 17
        Me.LabelFile.Text = "TXT, CSV, XLS или XLSX (первый лист)"
        'DataGridView_Coordinates
        Me.DataGridView_Coordinates.AllowUserToAddRows = False
        Me.DataGridView_Coordinates.AllowUserToDeleteRows = False
        Me.DataGridView_Coordinates.ReadOnly = True
        Me.DataGridView_Coordinates.RowHeadersVisible = False
        Me.DataGridView_Coordinates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.DataGridView_Coordinates.BackgroundColor = System.Drawing.SystemColors.Window
        Me.DataGridView_Coordinates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView_Coordinates.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView_Coordinates.Location = New System.Drawing.Point(350, 51)
        Me.DataGridView_Coordinates.Name = "DataGridView_Coordinates"
        Me.DataGridView_Coordinates.Size = New System.Drawing.Size(649, 468)
        Me.DataGridView_Coordinates.TabIndex = 18
        'LabelStats
        Me.LabelStats.AutoEllipsis = True
        Me.LabelStats.UseMnemonic = False
        Me.LabelStats.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelStats.Location = New System.Drawing.Point(12, 540)
        Me.LabelStats.Name = "LabelStats"
        Me.LabelStats.Size = New System.Drawing.Size(705, 25)
        Me.LabelStats.TabIndex = 19
        Me.LabelStats.Text = "Выберите файл для предварительного просмотра."
        'Btn_OK
        Me.Btn_OK.Enabled = False
        Me.Btn_OK.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_OK.Location = New System.Drawing.Point(751, 532)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(125, 30)
        Me.Btn_OK.TabIndex = 20
        Me.Btn_OK.Text = "Импортировать"
        'Btn_Cancel
        Me.Btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Btn_Cancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Cancel.Location = New System.Drawing.Point(886, 532)
        Me.Btn_Cancel.Name = "Btn_Cancel"
        Me.Btn_Cancel.Size = New System.Drawing.Size(113, 30)
        Me.Btn_Cancel.TabIndex = 21
        Me.Btn_Cancel.Text = "Отмена"
        'FormImportPoint
        Me.AcceptButton = Me.Btn_OK
        Me.CancelButton = Me.Btn_Cancel
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1011, 574)
        Me.MinimumSize = New System.Drawing.Size(850, 613)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.CBox_razdColumn)
        Me.Controls.Add(Me.LabelHelp)
        Me.Controls.Add(Me.Btn_selectFile)
        Me.Controls.Add(Me.LabelFile)
        Me.Controls.Add(Me.DataGridView_Coordinates)
        Me.Controls.Add(Me.LabelStats)
        Me.Controls.Add(Me.Btn_OK)
        Me.Controls.Add(Me.Btn_Cancel)
        Me.Name = "FormImportPoint"
        Me.Text = "Импорт координат точек"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.DataGridView_Coordinates, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents CBox_templateXML As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CBox_categoryZn As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CBox_tableZn As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents CBox_deckriptionBlk As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents RBtn_insBlkAndPline As System.Windows.Forms.RadioButton
    Friend WithEvents RBtn_insBlk As System.Windows.Forms.RadioButton
    Friend WithEvents RBtn_drawPline As System.Windows.Forms.RadioButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CBox_razdColumn As System.Windows.Forms.ComboBox
    Friend WithEvents LabelHelp As System.Windows.Forms.Label
    Friend WithEvents Btn_selectFile As System.Windows.Forms.Button
    Friend WithEvents LabelFile As System.Windows.Forms.Label
    Friend WithEvents DataGridView_Coordinates As System.Windows.Forms.DataGridView
    Friend WithEvents LabelStats As System.Windows.Forms.Label
    Friend WithEvents Btn_OK As System.Windows.Forms.Button
    Friend WithEvents Btn_Cancel As System.Windows.Forms.Button
End Class
