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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CBox_deckriptionBlk = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CBox_tableZn = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CBox_categoryZn = New System.Windows.Forms.ComboBox()
        Me.Btn_Cancel = New System.Windows.Forms.Button()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.CBox_dataFormat = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CBox_razdDecimal = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CBox_razdColumn = New System.Windows.Forms.ComboBox()
        Me.RBtn_drawPline = New System.Windows.Forms.RadioButton()
        Me.RBtn_insBlkAndPline = New System.Windows.Forms.RadioButton()
        Me.DataGridView_Coordinates = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RBtn_insBlk = New System.Windows.Forms.RadioButton()
        Me.Btn_selectFile = New System.Windows.Forms.Button()
        Me.ChBox_DeskParam = New System.Windows.Forms.CheckBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGridView_Coordinates, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CBox_templateXML)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CBox_deckriptionBlk)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.CBox_tableZn)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.CBox_categoryZn)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(293, 185)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(115, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Шаблон"
        '
        'CBox_templateXML
        '
        Me.CBox_templateXML.FormattingEnabled = True
        Me.CBox_templateXML.Location = New System.Drawing.Point(5, 32)
        Me.CBox_templateXML.Name = "CBox_templateXML"
        Me.CBox_templateXML.Size = New System.Drawing.Size(274, 21)
        Me.CBox_templateXML.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(91, 132)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(136, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Имя блока по умолчанию"
        '
        'CBox_deckriptionBlk
        '
        Me.CBox_deckriptionBlk.FormattingEnabled = True
        Me.CBox_deckriptionBlk.Location = New System.Drawing.Point(4, 148)
        Me.CBox_deckriptionBlk.Name = "CBox_deckriptionBlk"
        Me.CBox_deckriptionBlk.Size = New System.Drawing.Size(274, 21)
        Me.CBox_deckriptionBlk.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(115, 93)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Таблица"
        '
        'CBox_tableZn
        '
        Me.CBox_tableZn.FormattingEnabled = True
        Me.CBox_tableZn.Location = New System.Drawing.Point(5, 108)
        Me.CBox_tableZn.Name = "CBox_tableZn"
        Me.CBox_tableZn.Size = New System.Drawing.Size(274, 21)
        Me.CBox_tableZn.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(115, 55)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Категория"
        '
        'CBox_categoryZn
        '
        Me.CBox_categoryZn.FormattingEnabled = True
        Me.CBox_categoryZn.Location = New System.Drawing.Point(5, 70)
        Me.CBox_categoryZn.Name = "CBox_categoryZn"
        Me.CBox_categoryZn.Size = New System.Drawing.Size(274, 21)
        Me.CBox_categoryZn.TabIndex = 0
        '
        'Btn_Cancel
        '
        Me.Btn_Cancel.Location = New System.Drawing.Point(12, 570)
        Me.Btn_Cancel.Name = "Btn_Cancel"
        Me.Btn_Cancel.Size = New System.Drawing.Size(107, 22)
        Me.Btn_Cancel.TabIndex = 1
        Me.Btn_Cancel.Text = "Отмена"
        Me.Btn_Cancel.UseVisualStyleBackColor = True
        '
        'Btn_OK
        '
        Me.Btn_OK.Location = New System.Drawing.Point(192, 570)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(103, 22)
        Me.Btn_OK.TabIndex = 2
        Me.Btn_OK.Text = "ОК"
        Me.Btn_OK.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ChBox_DeskParam)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.CBox_dataFormat)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.CBox_razdDecimal)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.CBox_razdColumn)
        Me.GroupBox2.Controls.Add(Me.RBtn_drawPline)
        Me.GroupBox2.Controls.Add(Me.RBtn_insBlkAndPline)
        Me.GroupBox2.Controls.Add(Me.DataGridView_Coordinates)
        Me.GroupBox2.Controls.Add(Me.RBtn_insBlk)
        Me.GroupBox2.Controls.Add(Me.Btn_selectFile)
        Me.GroupBox2.Location = New System.Drawing.Point(2, 201)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(293, 363)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "GroupBox2"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(7, 173)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(149, 13)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Разделитель дробной части"
        '
        'CBox_dataFormat
        '
        Me.CBox_dataFormat.FormattingEnabled = True
        Me.CBox_dataFormat.Location = New System.Drawing.Point(4, 189)
        Me.CBox_dataFormat.Name = "CBox_dataFormat"
        Me.CBox_dataFormat.Size = New System.Drawing.Size(274, 21)
        Me.CBox_dataFormat.TabIndex = 15
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(2, 129)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(149, 13)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "Разделитель дробной части"
        '
        'CBox_razdDecimal
        '
        Me.CBox_razdDecimal.FormattingEnabled = True
        Me.CBox_razdDecimal.Location = New System.Drawing.Point(5, 149)
        Me.CBox_razdDecimal.Name = "CBox_razdDecimal"
        Me.CBox_razdDecimal.Size = New System.Drawing.Size(107, 21)
        Me.CBox_razdDecimal.TabIndex = 13
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(2, 86)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(163, 13)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Разделитель столбцов данных"
        '
        'CBox_razdColumn
        '
        Me.CBox_razdColumn.FormattingEnabled = True
        Me.CBox_razdColumn.Location = New System.Drawing.Point(5, 102)
        Me.CBox_razdColumn.Name = "CBox_razdColumn"
        Me.CBox_razdColumn.Size = New System.Drawing.Size(107, 21)
        Me.CBox_razdColumn.TabIndex = 11
        '
        'RBtn_drawPline
        '
        Me.RBtn_drawPline.AutoSize = True
        Me.RBtn_drawPline.Location = New System.Drawing.Point(10, 66)
        Me.RBtn_drawPline.Name = "RBtn_drawPline"
        Me.RBtn_drawPline.Size = New System.Drawing.Size(132, 17)
        Me.RBtn_drawPline.TabIndex = 10
        Me.RBtn_drawPline.Text = "Рисовать полилинию"
        Me.RBtn_drawPline.UseVisualStyleBackColor = True
        '
        'RBtn_insBlkAndPline
        '
        Me.RBtn_insBlkAndPline.AutoSize = True
        Me.RBtn_insBlkAndPline.Location = New System.Drawing.Point(10, 43)
        Me.RBtn_insBlkAndPline.Name = "RBtn_insBlkAndPline"
        Me.RBtn_insBlkAndPline.Size = New System.Drawing.Size(217, 17)
        Me.RBtn_insBlkAndPline.TabIndex = 9
        Me.RBtn_insBlkAndPline.Text = "Вставить блок и рисовать полилинию"
        Me.RBtn_insBlkAndPline.UseVisualStyleBackColor = True
        '
        'DataGridView_Coordinates
        '
        Me.DataGridView_Coordinates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_Coordinates.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1})
        Me.DataGridView_Coordinates.Location = New System.Drawing.Point(4, 229)
        Me.DataGridView_Coordinates.Name = "DataGridView_Coordinates"
        Me.DataGridView_Coordinates.RowTemplate.Height = 25
        Me.DataGridView_Coordinates.Size = New System.Drawing.Size(282, 128)
        Me.DataGridView_Coordinates.TabIndex = 1
        '
        'Column1
        '
        Me.Column1.HeaderText = "Column1"
        Me.Column1.Name = "Column1"
        '
        'RBtn_insBlk
        '
        Me.RBtn_insBlk.AutoSize = True
        Me.RBtn_insBlk.Checked = True
        Me.RBtn_insBlk.Location = New System.Drawing.Point(10, 20)
        Me.RBtn_insBlk.Name = "RBtn_insBlk"
        Me.RBtn_insBlk.Size = New System.Drawing.Size(143, 17)
        Me.RBtn_insBlk.TabIndex = 8
        Me.RBtn_insBlk.TabStop = True
        Me.RBtn_insBlk.Text = "Вставить только блоки"
        Me.RBtn_insBlk.UseVisualStyleBackColor = True
        '
        'Btn_selectFile
        '
        Me.Btn_selectFile.Location = New System.Drawing.Point(177, 16)
        Me.Btn_selectFile.Name = "Btn_selectFile"
        Me.Btn_selectFile.Size = New System.Drawing.Size(101, 21)
        Me.Btn_selectFile.TabIndex = 0
        Me.Btn_selectFile.Text = "Выбрать файл"
        Me.Btn_selectFile.UseVisualStyleBackColor = True
        '
        'ChBox_DeskParam
        '
        Me.ChBox_DeskParam.AutoSize = True
        Me.ChBox_DeskParam.Location = New System.Drawing.Point(138, 151)
        Me.ChBox_DeskParam.Name = "ChBox_DeskParam"
        Me.ChBox_DeskParam.Size = New System.Drawing.Size(148, 17)
        Me.ChBox_DeskParam.TabIndex = 17
        Me.ChBox_DeskParam.Text = "Дескриптор в кавычках"
        Me.ChBox_DeskParam.UseVisualStyleBackColor = True
        '
        'FormImportPoint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(307, 604)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Btn_OK)
        Me.Controls.Add(Me.Btn_Cancel)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FormImportPoint"
        Me.Text = "Импорт точек"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.DataGridView_Coordinates, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents Label3 As Windows.Forms.Label
    Friend WithEvents CBox_deckriptionBlk As Windows.Forms.ComboBox
    Friend WithEvents Label2 As Windows.Forms.Label
    Friend WithEvents CBox_tableZn As Windows.Forms.ComboBox
    Friend WithEvents Label1 As Windows.Forms.Label
    Friend WithEvents CBox_categoryZn As Windows.Forms.ComboBox
    Friend WithEvents Btn_Cancel As Windows.Forms.Button
    Friend WithEvents Btn_OK As Windows.Forms.Button
    Friend WithEvents Label4 As Windows.Forms.Label
    Friend WithEvents CBox_templateXML As Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents DataGridView_Coordinates As Windows.Forms.DataGridView
    Friend WithEvents Btn_selectFile As Windows.Forms.Button
    Friend WithEvents Column1 As Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RBtn_drawPline As Windows.Forms.RadioButton
    Friend WithEvents RBtn_insBlkAndPline As Windows.Forms.RadioButton
    Friend WithEvents RBtn_insBlk As Windows.Forms.RadioButton
    Friend WithEvents Label7 As Windows.Forms.Label
    Friend WithEvents CBox_dataFormat As Windows.Forms.ComboBox
    Friend WithEvents Label6 As Windows.Forms.Label
    Friend WithEvents CBox_razdDecimal As Windows.Forms.ComboBox
    Friend WithEvents Label5 As Windows.Forms.Label
    Friend WithEvents CBox_razdColumn As Windows.Forms.ComboBox
    Friend WithEvents ChBox_DeskParam As Windows.Forms.CheckBox
End Class
