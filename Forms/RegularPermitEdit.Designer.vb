<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegularPermitEdit
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RegularPermitEdit))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CheckBoxIsActive = New System.Windows.Forms.CheckBox()
        Me.chkVoidPermit = New System.Windows.Forms.CheckBox()
        Me.RegPrintButton = New System.Windows.Forms.Button()
        Me.txtRegPermBalance = New System.Windows.Forms.TextBox()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.docknumber = New System.Windows.Forms.TextBox()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.txtPermitYear = New System.Windows.Forms.TextBox()
        Me.ComboRegClassCode = New System.Windows.Forms.ComboBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtDateIssued = New System.Windows.Forms.TextBox()
        Me.txtDockID = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.InvoiceListBox = New System.Windows.Forms.ListBox()
        Me.ButtonDeleteRegPerm = New System.Windows.Forms.Button()
        Me.NewPermitLabel = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.RegPermDetailsGrid = New System.Windows.Forms.DataGrid()
        Me.ButtonPermitCancel = New System.Windows.Forms.Button()
        Me.ButtonPermitSave = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.RegPermDetailsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CheckBoxIsActive)
        Me.GroupBox1.Controls.Add(Me.chkVoidPermit)
        Me.GroupBox1.Controls.Add(Me.RegPrintButton)
        Me.GroupBox1.Controls.Add(Me.txtRegPermBalance)
        Me.GroupBox1.Controls.Add(Me.Label34)
        Me.GroupBox1.Controls.Add(Me.docknumber)
        Me.GroupBox1.Controls.Add(Me.Label33)
        Me.GroupBox1.Controls.Add(Me.txtPermitYear)
        Me.GroupBox1.Controls.Add(Me.ComboRegClassCode)
        Me.GroupBox1.Controls.Add(Me.Label22)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.txtDateIssued)
        Me.GroupBox1.Controls.Add(Me.txtDockID)
        Me.GroupBox1.Location = New System.Drawing.Point(20, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(392, 125)
        Me.GroupBox1.TabIndex = 48
        Me.GroupBox1.TabStop = False
        '
        'CheckBoxIsActive
        '
        Me.CheckBoxIsActive.AutoSize = True
        Me.CheckBoxIsActive.Location = New System.Drawing.Point(105, 105)
        Me.CheckBoxIsActive.Name = "CheckBoxIsActive"
        Me.CheckBoxIsActive.Size = New System.Drawing.Size(88, 17)
        Me.CheckBoxIsActive.TabIndex = 55
        Me.CheckBoxIsActive.Text = "Active Permit"
        Me.CheckBoxIsActive.UseVisualStyleBackColor = True
        '
        'chkVoidPermit
        '
        Me.chkVoidPermit.AutoSize = True
        Me.chkVoidPermit.Location = New System.Drawing.Point(20, 105)
        Me.chkVoidPermit.Name = "chkVoidPermit"
        Me.chkVoidPermit.Size = New System.Drawing.Size(79, 17)
        Me.chkVoidPermit.TabIndex = 54
        Me.chkVoidPermit.Text = "Void Permit"
        Me.chkVoidPermit.UseVisualStyleBackColor = True
        '
        'RegPrintButton
        '
        Me.RegPrintButton.Image = CType(resources.GetObject("RegPrintButton.Image"), System.Drawing.Image)
        Me.RegPrintButton.Location = New System.Drawing.Point(310, 48)
        Me.RegPrintButton.Name = "RegPrintButton"
        Me.RegPrintButton.Size = New System.Drawing.Size(42, 40)
        Me.RegPrintButton.TabIndex = 53
        Me.RegPrintButton.UseVisualStyleBackColor = True
        '
        'txtRegPermBalance
        '
        Me.txtRegPermBalance.Location = New System.Drawing.Point(211, 80)
        Me.txtRegPermBalance.Name = "txtRegPermBalance"
        Me.txtRegPermBalance.ReadOnly = True
        Me.txtRegPermBalance.Size = New System.Drawing.Size(69, 20)
        Me.txtRegPermBalance.TabIndex = 4
        '
        'Label34
        '
        Me.Label34.Location = New System.Drawing.Point(150, 80)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(56, 16)
        Me.Label34.TabIndex = 36
        Me.Label34.Text = "Balance: "
        Me.Label34.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'docknumber
        '
        Me.docknumber.ForeColor = System.Drawing.Color.Maroon
        Me.docknumber.Location = New System.Drawing.Point(280, 98)
        Me.docknumber.Name = "docknumber"
        Me.docknumber.Size = New System.Drawing.Size(93, 20)
        Me.docknumber.TabIndex = 33
        Me.docknumber.TabStop = False
        Me.docknumber.Text = "DockNumber"
        Me.docknumber.Visible = False
        '
        'Label33
        '
        Me.Label33.Location = New System.Drawing.Point(8, 80)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(72, 16)
        Me.Label33.TabIndex = 32
        Me.Label33.Text = "Permit Year: "
        Me.Label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtPermitYear
        '
        Me.txtPermitYear.Location = New System.Drawing.Point(88, 80)
        Me.txtPermitYear.Name = "txtPermitYear"
        Me.txtPermitYear.Size = New System.Drawing.Size(60, 20)
        Me.txtPermitYear.TabIndex = 3
        '
        'ComboRegClassCode
        '
        Me.ComboRegClassCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboRegClassCode.Location = New System.Drawing.Point(88, 48)
        Me.ComboRegClassCode.Name = "ComboRegClassCode"
        Me.ComboRegClassCode.Size = New System.Drawing.Size(192, 21)
        Me.ComboRegClassCode.TabIndex = 2
        '
        'Label22
        '
        Me.Label22.Location = New System.Drawing.Point(8, 48)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(72, 16)
        Me.Label22.TabIndex = 6
        Me.Label22.Text = "Class Code: "
        Me.Label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label21
        '
        Me.Label21.Location = New System.Drawing.Point(200, 16)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(72, 16)
        Me.Label21.TabIndex = 5
        Me.Label21.Text = "Date Issued:"
        Me.Label21.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label20
        '
        Me.Label20.Location = New System.Drawing.Point(24, 16)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(56, 16)
        Me.Label20.TabIndex = 4
        Me.Label20.Text = "Dock ID: "
        Me.Label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtDateIssued
        '
        Me.txtDateIssued.Location = New System.Drawing.Point(280, 16)
        Me.txtDateIssued.Name = "txtDateIssued"
        Me.txtDateIssued.Size = New System.Drawing.Size(96, 20)
        Me.txtDateIssued.TabIndex = 1
        '
        'txtDockID
        '
        Me.txtDockID.Location = New System.Drawing.Point(88, 16)
        Me.txtDockID.Name = "txtDockID"
        Me.txtDockID.Size = New System.Drawing.Size(96, 20)
        Me.txtDockID.TabIndex = 0
        '
        'Label23
        '
        Me.Label23.Location = New System.Drawing.Point(414, 134)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(80, 16)
        Me.Label23.TabIndex = 47
        Me.Label23.Text = "Invoices: "
        '
        'InvoiceListBox
        '
        Me.InvoiceListBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InvoiceListBox.Location = New System.Drawing.Point(412, 150)
        Me.InvoiceListBox.Name = "InvoiceListBox"
        Me.InvoiceListBox.Size = New System.Drawing.Size(104, 121)
        Me.InvoiceListBox.TabIndex = 44
        '
        'ButtonDeleteRegPerm
        '
        Me.ButtonDeleteRegPerm.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonDeleteRegPerm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonDeleteRegPerm.Location = New System.Drawing.Point(420, 76)
        Me.ButtonDeleteRegPerm.Name = "ButtonDeleteRegPerm"
        Me.ButtonDeleteRegPerm.Size = New System.Drawing.Size(88, 24)
        Me.ButtonDeleteRegPerm.TabIndex = 42
        Me.ButtonDeleteRegPerm.Text = "Delete"
        Me.ButtonDeleteRegPerm.UseVisualStyleBackColor = False
        '
        'NewPermitLabel
        '
        Me.NewPermitLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewPermitLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.NewPermitLabel.Location = New System.Drawing.Point(420, 6)
        Me.NewPermitLabel.Name = "NewPermitLabel"
        Me.NewPermitLabel.Size = New System.Drawing.Size(88, 16)
        Me.NewPermitLabel.TabIndex = 46
        Me.NewPermitLabel.Text = "New Permit"
        Me.NewPermitLabel.Visible = False
        '
        'Label36
        '
        Me.Label36.Location = New System.Drawing.Point(12, 134)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(64, 16)
        Me.Label36.TabIndex = 45
        Me.Label36.Text = "Details:"
        Me.Label36.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RegPermDetailsGrid
        '
        Me.RegPermDetailsGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RegPermDetailsGrid.DataMember = ""
        Me.RegPermDetailsGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.RegPermDetailsGrid.Location = New System.Drawing.Point(12, 150)
        Me.RegPermDetailsGrid.Name = "RegPermDetailsGrid"
        Me.RegPermDetailsGrid.Size = New System.Drawing.Size(392, 128)
        Me.RegPermDetailsGrid.TabIndex = 43
        '
        'ButtonPermitCancel
        '
        Me.ButtonPermitCancel.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonPermitCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonPermitCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonPermitCancel.Location = New System.Drawing.Point(420, 49)
        Me.ButtonPermitCancel.Name = "ButtonPermitCancel"
        Me.ButtonPermitCancel.Size = New System.Drawing.Size(88, 24)
        Me.ButtonPermitCancel.TabIndex = 40
        Me.ButtonPermitCancel.Text = "Cancel"
        Me.ButtonPermitCancel.UseVisualStyleBackColor = False
        '
        'ButtonPermitSave
        '
        Me.ButtonPermitSave.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonPermitSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonPermitSave.Location = New System.Drawing.Point(420, 22)
        Me.ButtonPermitSave.Name = "ButtonPermitSave"
        Me.ButtonPermitSave.Size = New System.Drawing.Size(88, 24)
        Me.ButtonPermitSave.TabIndex = 39
        Me.ButtonPermitSave.Text = "Save"
        Me.ButtonPermitSave.UseVisualStyleBackColor = False
        '
        'RegularPermitEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.Thistle
        Me.CancelButton = Me.ButtonPermitCancel
        Me.ClientSize = New System.Drawing.Size(522, 280)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.InvoiceListBox)
        Me.Controls.Add(Me.ButtonDeleteRegPerm)
        Me.Controls.Add(Me.NewPermitLabel)
        Me.Controls.Add(Me.Label36)
        Me.Controls.Add(Me.RegPermDetailsGrid)
        Me.Controls.Add(Me.ButtonPermitCancel)
        Me.Controls.Add(Me.ButtonPermitSave)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(175, 220)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "RegularPermitEdit"
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Regular Permit Edit Window"
        Me.TopMost = True
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.RegPermDetailsGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents RegPrintButton As System.Windows.Forms.Button
    Friend WithEvents txtRegPermBalance As System.Windows.Forms.TextBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents docknumber As System.Windows.Forms.TextBox
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents txtPermitYear As System.Windows.Forms.TextBox
    Friend WithEvents ComboRegClassCode As System.Windows.Forms.ComboBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtDateIssued As System.Windows.Forms.TextBox
    Public WithEvents txtDockID As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents InvoiceListBox As System.Windows.Forms.ListBox
    Friend WithEvents ButtonDeleteRegPerm As System.Windows.Forms.Button
    Friend WithEvents NewPermitLabel As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents RegPermDetailsGrid As System.Windows.Forms.DataGrid
    Friend WithEvents ButtonPermitCancel As System.Windows.Forms.Button
    Friend WithEvents ButtonPermitSave As System.Windows.Forms.Button
    Friend WithEvents chkVoidPermit As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxIsActive As System.Windows.Forms.CheckBox
End Class
