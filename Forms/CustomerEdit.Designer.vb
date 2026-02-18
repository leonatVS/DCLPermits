<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerEdit))
        Me.Label43 = New System.Windows.Forms.Label()
        Me.comCustType = New System.Windows.Forms.ComboBox()
        Me.CustKeyLabel = New System.Windows.Forms.Label()
        Me.ButtonCustDelete = New System.Windows.Forms.Button()
        Me.NewCustLabel = New System.Windows.Forms.Label()
        Me.cbBuyDown = New System.Windows.Forms.CheckBox()
        Me.txtCommercialUse = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.txtEndDate = New System.Windows.Forms.TextBox()
        Me.txtStartDate = New System.Windows.Forms.TextBox()
        Me.cbCommercial = New System.Windows.Forms.CheckBox()
        Me.cbMailTo = New System.Windows.Forms.CheckBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.ComOwnerRole = New System.Windows.Forms.ComboBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtZIPCode = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.comState = New System.Windows.Forms.ComboBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtCustCity = New System.Windows.Forms.TextBox()
        Me.ButtonCustCancel = New System.Windows.Forms.Button()
        Me.ButtonCustSave = New System.Windows.Forms.Button()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtAddress2 = New System.Windows.Forms.TextBox()
        Me.txtAddress1 = New System.Windows.Forms.TextBox()
        Me.txtOrganization = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.MaskedTxtCustPhone = New System.Windows.Forms.MaskedTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCustomerEmail = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label43
        '
        Me.Label43.BackColor = System.Drawing.Color.Transparent
        Me.Label43.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label43.Location = New System.Drawing.Point(273, 40)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(96, 16)
        Me.Label43.TabIndex = 57
        Me.Label43.Text = "Customer Type: "
        Me.Label43.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'comCustType
        '
        Me.comCustType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comCustType.Location = New System.Drawing.Point(273, 56)
        Me.comCustType.Name = "comCustType"
        Me.comCustType.Size = New System.Drawing.Size(112, 21)
        Me.comCustType.TabIndex = 58
        '
        'CustKeyLabel
        '
        Me.CustKeyLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CustKeyLabel.AutoSize = True
        Me.CustKeyLabel.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustKeyLabel.ForeColor = System.Drawing.Color.Teal
        Me.CustKeyLabel.Location = New System.Drawing.Point(355, 188)
        Me.CustKeyLabel.Name = "CustKeyLabel"
        Me.CustKeyLabel.Size = New System.Drawing.Size(10, 14)
        Me.CustKeyLabel.TabIndex = 75
        Me.CustKeyLabel.Text = "."
        '
        'ButtonCustDelete
        '
        Me.ButtonCustDelete.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonCustDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCustDelete.Location = New System.Drawing.Point(417, 72)
        Me.ButtonCustDelete.Name = "ButtonCustDelete"
        Me.ButtonCustDelete.Size = New System.Drawing.Size(88, 24)
        Me.ButtonCustDelete.TabIndex = 71
        Me.ButtonCustDelete.Text = "Delete"
        Me.ButtonCustDelete.UseVisualStyleBackColor = False
        '
        'NewCustLabel
        '
        Me.NewCustLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewCustLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.NewCustLabel.Location = New System.Drawing.Point(9, 265)
        Me.NewCustLabel.Name = "NewCustLabel"
        Me.NewCustLabel.Size = New System.Drawing.Size(96, 16)
        Me.NewCustLabel.TabIndex = 72
        Me.NewCustLabel.Text = "New Customer"
        Me.NewCustLabel.Visible = False
        '
        'cbBuyDown
        '
        Me.cbBuyDown.Location = New System.Drawing.Point(161, 216)
        Me.cbBuyDown.Name = "cbBuyDown"
        Me.cbBuyDown.Size = New System.Drawing.Size(88, 16)
        Me.cbBuyDown.TabIndex = 53
        Me.cbBuyDown.Text = "Buy Down?"
        '
        'txtCommercialUse
        '
        Me.txtCommercialUse.Location = New System.Drawing.Point(273, 176)
        Me.txtCommercialUse.Multiline = True
        Me.txtCommercialUse.Name = "txtCommercialUse"
        Me.txtCommercialUse.Size = New System.Drawing.Size(112, 56)
        Me.txtCommercialUse.TabIndex = 66
        Me.txtCommercialUse.Text = "txtCommercialUse"
        '
        'Label31
        '
        Me.Label31.BackColor = System.Drawing.Color.Transparent
        Me.Label31.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label31.Location = New System.Drawing.Point(273, 120)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(72, 16)
        Me.Label31.TabIndex = 62
        Me.Label31.Text = "End Date:"
        Me.Label31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label30
        '
        Me.Label30.BackColor = System.Drawing.Color.Transparent
        Me.Label30.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label30.Location = New System.Drawing.Point(273, 80)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(72, 16)
        Me.Label30.TabIndex = 59
        Me.Label30.Text = "Start Date:"
        Me.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtEndDate
        '
        Me.txtEndDate.Location = New System.Drawing.Point(273, 136)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(112, 20)
        Me.txtEndDate.TabIndex = 63
        Me.txtEndDate.Text = "txtEndDate"
        '
        'txtStartDate
        '
        Me.txtStartDate.Location = New System.Drawing.Point(273, 96)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(112, 20)
        Me.txtStartDate.TabIndex = 61
        Me.txtStartDate.Text = "txtStartDate"
        '
        'cbCommercial
        '
        Me.cbCommercial.Location = New System.Drawing.Point(273, 162)
        Me.cbCommercial.Name = "cbCommercial"
        Me.cbCommercial.Size = New System.Drawing.Size(120, 16)
        Me.cbCommercial.TabIndex = 64
        Me.cbCommercial.Text = "Commercial Use?"
        '
        'cbMailTo
        '
        Me.cbMailTo.Location = New System.Drawing.Point(89, 216)
        Me.cbMailTo.Name = "cbMailTo"
        Me.cbMailTo.Size = New System.Drawing.Size(64, 16)
        Me.cbMailTo.TabIndex = 52
        Me.cbMailTo.Text = "Mail to? "
        '
        'Label29
        '
        Me.Label29.BackColor = System.Drawing.Color.Transparent
        Me.Label29.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label29.Location = New System.Drawing.Point(273, 6)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(96, 16)
        Me.Label29.TabIndex = 54
        Me.Label29.Text = "Customer Role: "
        Me.Label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComOwnerRole
        '
        Me.ComOwnerRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComOwnerRole.Location = New System.Drawing.Point(273, 22)
        Me.ComOwnerRole.Name = "ComOwnerRole"
        Me.ComOwnerRole.Size = New System.Drawing.Size(112, 21)
        Me.ComOwnerRole.TabIndex = 55
        '
        'Label28
        '
        Me.Label28.BackColor = System.Drawing.Color.Transparent
        Me.Label28.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label28.Location = New System.Drawing.Point(9, 192)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(72, 16)
        Me.Label28.TabIndex = 65
        Me.Label28.Text = "Phone:"
        Me.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label27
        '
        Me.Label27.BackColor = System.Drawing.Color.Transparent
        Me.Label27.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label27.Location = New System.Drawing.Point(137, 168)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(64, 16)
        Me.Label27.TabIndex = 46
        Me.Label27.Text = "ZIP Code:"
        Me.Label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtZIPCode
        '
        Me.txtZIPCode.Location = New System.Drawing.Point(201, 168)
        Me.txtZIPCode.Name = "txtZIPCode"
        Me.txtZIPCode.Size = New System.Drawing.Size(48, 20)
        Me.txtZIPCode.TabIndex = 48
        Me.txtZIPCode.Text = "txtZIPCode"
        '
        'Label26
        '
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.Label26.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label26.Location = New System.Drawing.Point(9, 168)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(72, 16)
        Me.Label26.TabIndex = 60
        Me.Label26.Text = "State:"
        Me.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'comState
        '
        Me.comState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comState.Location = New System.Drawing.Point(89, 168)
        Me.comState.Name = "comState"
        Me.comState.Size = New System.Drawing.Size(48, 21)
        Me.comState.TabIndex = 45
        '
        'Label25
        '
        Me.Label25.BackColor = System.Drawing.Color.Transparent
        Me.Label25.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label25.Location = New System.Drawing.Point(9, 144)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(72, 16)
        Me.Label25.TabIndex = 56
        Me.Label25.Text = "City:"
        Me.Label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtCustCity
        '
        Me.txtCustCity.Location = New System.Drawing.Point(89, 144)
        Me.txtCustCity.Name = "txtCustCity"
        Me.txtCustCity.Size = New System.Drawing.Size(160, 20)
        Me.txtCustCity.TabIndex = 42
        Me.txtCustCity.Text = "txtCustCity"
        '
        'ButtonCustCancel
        '
        Me.ButtonCustCancel.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonCustCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonCustCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCustCancel.Location = New System.Drawing.Point(417, 44)
        Me.ButtonCustCancel.Name = "ButtonCustCancel"
        Me.ButtonCustCancel.Size = New System.Drawing.Size(88, 24)
        Me.ButtonCustCancel.TabIndex = 68
        Me.ButtonCustCancel.Text = "Cancel"
        Me.ButtonCustCancel.UseVisualStyleBackColor = False
        '
        'ButtonCustSave
        '
        Me.ButtonCustSave.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonCustSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCustSave.Location = New System.Drawing.Point(417, 16)
        Me.ButtonCustSave.Name = "ButtonCustSave"
        Me.ButtonCustSave.Size = New System.Drawing.Size(88, 24)
        Me.ButtonCustSave.TabIndex = 67
        Me.ButtonCustSave.Text = "Save"
        Me.ButtonCustSave.UseVisualStyleBackColor = False
        '
        'Label19
        '
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label19.Location = New System.Drawing.Point(9, 120)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(72, 16)
        Me.Label19.TabIndex = 51
        Me.Label19.Text = "Address 2:"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label18
        '
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label18.Location = New System.Drawing.Point(9, 96)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(72, 16)
        Me.Label18.TabIndex = 49
        Me.Label18.Text = "Address 1:"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label17
        '
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label17.Location = New System.Drawing.Point(9, 72)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(72, 16)
        Me.Label17.TabIndex = 47
        Me.Label17.Text = "Organization:"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label16
        '
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label16.Location = New System.Drawing.Point(9, 48)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(72, 16)
        Me.Label16.TabIndex = 44
        Me.Label16.Text = "First Name"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label15
        '
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label15.Location = New System.Drawing.Point(9, 24)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(72, 16)
        Me.Label15.TabIndex = 43
        Me.Label15.Text = "Last Name:"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtAddress2
        '
        Me.txtAddress2.Location = New System.Drawing.Point(89, 120)
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Size = New System.Drawing.Size(160, 20)
        Me.txtAddress2.TabIndex = 41
        Me.txtAddress2.Text = "TextBoxAddress2"
        '
        'txtAddress1
        '
        Me.txtAddress1.Location = New System.Drawing.Point(89, 96)
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.Size = New System.Drawing.Size(160, 20)
        Me.txtAddress1.TabIndex = 40
        Me.txtAddress1.Text = "TextBoxAddress1"
        '
        'txtOrganization
        '
        Me.txtOrganization.Location = New System.Drawing.Point(89, 72)
        Me.txtOrganization.Name = "txtOrganization"
        Me.txtOrganization.Size = New System.Drawing.Size(160, 20)
        Me.txtOrganization.TabIndex = 39
        Me.txtOrganization.Text = "TextBoxOrganization"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(89, 48)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(160, 20)
        Me.txtFirstName.TabIndex = 38
        Me.txtFirstName.Text = "TextBoxFirstName"
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(89, 24)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(160, 20)
        Me.txtLastName.TabIndex = 37
        Me.txtLastName.Text = "TextBoxLastName"
        '
        'MaskedTxtCustPhone
        '
        Me.MaskedTxtCustPhone.Location = New System.Drawing.Point(89, 191)
        Me.MaskedTxtCustPhone.Mask = "(999) 000-0000"
        Me.MaskedTxtCustPhone.Name = "MaskedTxtCustPhone"
        Me.MaskedTxtCustPhone.Size = New System.Drawing.Size(160, 20)
        Me.MaskedTxtCustPhone.TabIndex = 76
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(9, 238)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 16)
        Me.Label1.TabIndex = 78
        Me.Label1.Text = "Email:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtCustomerEmail
        '
        Me.txtCustomerEmail.Location = New System.Drawing.Point(89, 238)
        Me.txtCustomerEmail.Name = "txtCustomerEmail"
        Me.txtCustomerEmail.Size = New System.Drawing.Size(160, 20)
        Me.txtCustomerEmail.TabIndex = 77
        Me.txtCustomerEmail.Text = "TextBoxEmail"
        '
        'CustomerEdit
        '
        Me.AcceptButton = Me.ButtonCustSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.LightBlue
        Me.CancelButton = Me.ButtonCustCancel
        Me.ClientSize = New System.Drawing.Size(512, 273)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCustomerEmail)
        Me.Controls.Add(Me.MaskedTxtCustPhone)
        Me.Controls.Add(Me.Label43)
        Me.Controls.Add(Me.comCustType)
        Me.Controls.Add(Me.CustKeyLabel)
        Me.Controls.Add(Me.ButtonCustDelete)
        Me.Controls.Add(Me.NewCustLabel)
        Me.Controls.Add(Me.cbBuyDown)
        Me.Controls.Add(Me.txtCommercialUse)
        Me.Controls.Add(Me.Label31)
        Me.Controls.Add(Me.Label30)
        Me.Controls.Add(Me.txtEndDate)
        Me.Controls.Add(Me.txtStartDate)
        Me.Controls.Add(Me.cbCommercial)
        Me.Controls.Add(Me.cbMailTo)
        Me.Controls.Add(Me.Label29)
        Me.Controls.Add(Me.ComOwnerRole)
        Me.Controls.Add(Me.Label28)
        Me.Controls.Add(Me.Label27)
        Me.Controls.Add(Me.txtZIPCode)
        Me.Controls.Add(Me.Label26)
        Me.Controls.Add(Me.comState)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.txtCustCity)
        Me.Controls.Add(Me.ButtonCustCancel)
        Me.Controls.Add(Me.ButtonCustSave)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtAddress2)
        Me.Controls.Add(Me.txtAddress1)
        Me.Controls.Add(Me.txtOrganization)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.txtLastName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(175, 220)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(528, 312)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(528, 312)
        Me.Name = "CustomerEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Customer Edit Form"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents comCustType As System.Windows.Forms.ComboBox
    Friend WithEvents CustKeyLabel As System.Windows.Forms.Label
    Friend WithEvents ButtonCustDelete As System.Windows.Forms.Button
    Friend WithEvents NewCustLabel As System.Windows.Forms.Label
    Friend WithEvents cbBuyDown As System.Windows.Forms.CheckBox
    Friend WithEvents txtCommercialUse As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.TextBox
    Friend WithEvents txtStartDate As System.Windows.Forms.TextBox
    Friend WithEvents cbCommercial As System.Windows.Forms.CheckBox
    Friend WithEvents cbMailTo As System.Windows.Forms.CheckBox
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents ComOwnerRole As System.Windows.Forms.ComboBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents txtZIPCode As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents comState As System.Windows.Forms.ComboBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents txtCustCity As System.Windows.Forms.TextBox
    Friend WithEvents ButtonCustCancel As System.Windows.Forms.Button
    Friend WithEvents ButtonCustSave As System.Windows.Forms.Button
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtAddress2 As System.Windows.Forms.TextBox
    Friend WithEvents txtAddress1 As System.Windows.Forms.TextBox
    Friend WithEvents txtOrganization As System.Windows.Forms.TextBox
    Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
    Friend WithEvents txtLastName As System.Windows.Forms.TextBox
    Friend WithEvents MaskedTxtCustPhone As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCustomerEmail As System.Windows.Forms.TextBox
End Class
