<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SpecialPermitEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SpecialPermitEdit))
        Me.SpecPrintButton = New System.Windows.Forms.Button
        Me.Label42 = New System.Windows.Forms.Label
        Me.txtDateExpires = New System.Windows.Forms.TextBox
        Me.txtSpecPermBalance = New System.Windows.Forms.TextBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label32 = New System.Windows.Forms.Label
        Me.SpecInvoiceBox = New System.Windows.Forms.ListBox
        Me.ButtonDelSpecPerm = New System.Windows.Forms.Button
        Me.NewSpecLabel = New System.Windows.Forms.Label
        Me.Label40 = New System.Windows.Forms.Label
        Me.SpecPermDetailsGrid = New System.Windows.Forms.DataGrid
        Me.Label39 = New System.Windows.Forms.Label
        Me.TextDescription = New System.Windows.Forms.TextBox
        Me.cbZoning = New System.Windows.Forms.CheckBox
        Me.cbExclusive = New System.Windows.Forms.CheckBox
        Me.cbBelow2462 = New System.Windows.Forms.CheckBox
        Me.Label38 = New System.Windows.Forms.Label
        Me.ButtonCancSpecPerm = New System.Windows.Forms.Button
        Me.ButtonSaveSpecPerm = New System.Windows.Forms.Button
        Me.Label37 = New System.Windows.Forms.Label
        Me.txtSpecPermDateIssued = New System.Windows.Forms.TextBox
        Me.txtSpecPermNumber = New System.Windows.Forms.TextBox
        CType(Me.SpecPermDetailsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SpecPrintButton
        '
        Me.SpecPrintButton.Image = CType(resources.GetObject("SpecPrintButton.Image"), System.Drawing.Image)
        Me.SpecPrintButton.Location = New System.Drawing.Point(354, 79)
        Me.SpecPrintButton.Name = "SpecPrintButton"
        Me.SpecPrintButton.Size = New System.Drawing.Size(42, 40)
        Me.SpecPrintButton.TabIndex = 77
        Me.SpecPrintButton.UseVisualStyleBackColor = True
        '
        'Label42
        '
        Me.Label42.Location = New System.Drawing.Point(212, 49)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(80, 16)
        Me.Label42.TabIndex = 76
        Me.Label42.Text = "Date Expires:"
        Me.Label42.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtDateExpires
        '
        Me.txtDateExpires.Location = New System.Drawing.Point(300, 49)
        Me.txtDateExpires.Name = "txtDateExpires"
        Me.txtDateExpires.Size = New System.Drawing.Size(96, 20)
        Me.txtDateExpires.TabIndex = 56
        '
        'txtSpecPermBalance
        '
        Me.txtSpecPermBalance.Location = New System.Drawing.Point(109, 48)
        Me.txtSpecPermBalance.Name = "txtSpecPermBalance"
        Me.txtSpecPermBalance.ReadOnly = True
        Me.txtSpecPermBalance.Size = New System.Drawing.Size(69, 20)
        Me.txtSpecPermBalance.TabIndex = 55
        '
        'Label35
        '
        Me.Label35.Location = New System.Drawing.Point(47, 49)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(56, 16)
        Me.Label35.TabIndex = 75
        Me.Label35.Text = "Balance: "
        Me.Label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label32
        '
        Me.Label32.Location = New System.Drawing.Point(412, 135)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(64, 16)
        Me.Label32.TabIndex = 74
        Me.Label32.Text = "Invoices: "
        '
        'SpecInvoiceBox
        '
        Me.SpecInvoiceBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SpecInvoiceBox.Location = New System.Drawing.Point(412, 151)
        Me.SpecInvoiceBox.Name = "SpecInvoiceBox"
        Me.SpecInvoiceBox.Size = New System.Drawing.Size(104, 121)
        Me.SpecInvoiceBox.TabIndex = 66
        '
        'ButtonDelSpecPerm
        '
        Me.ButtonDelSpecPerm.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonDelSpecPerm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonDelSpecPerm.Location = New System.Drawing.Point(420, 79)
        Me.ButtonDelSpecPerm.Name = "ButtonDelSpecPerm"
        Me.ButtonDelSpecPerm.Size = New System.Drawing.Size(88, 24)
        Me.ButtonDelSpecPerm.TabIndex = 64
        Me.ButtonDelSpecPerm.Text = "Delete"
        Me.ButtonDelSpecPerm.UseVisualStyleBackColor = False
        '
        'NewSpecLabel
        '
        Me.NewSpecLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewSpecLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.NewSpecLabel.Location = New System.Drawing.Point(420, 7)
        Me.NewSpecLabel.Name = "NewSpecLabel"
        Me.NewSpecLabel.Size = New System.Drawing.Size(88, 16)
        Me.NewSpecLabel.TabIndex = 73
        Me.NewSpecLabel.Text = "New Permit"
        Me.NewSpecLabel.Visible = False
        '
        'Label40
        '
        Me.Label40.Location = New System.Drawing.Point(12, 135)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(72, 16)
        Me.Label40.TabIndex = 70
        Me.Label40.Text = "Details:"
        Me.Label40.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SpecPermDetailsGrid
        '
        Me.SpecPermDetailsGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SpecPermDetailsGrid.DataMember = ""
        Me.SpecPermDetailsGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.SpecPermDetailsGrid.Location = New System.Drawing.Point(12, 151)
        Me.SpecPermDetailsGrid.Name = "SpecPermDetailsGrid"
        Me.SpecPermDetailsGrid.Size = New System.Drawing.Size(392, 128)
        Me.SpecPermDetailsGrid.TabIndex = 65
        Me.SpecPermDetailsGrid.TabStop = False
        '
        'Label39
        '
        Me.Label39.Location = New System.Drawing.Point(28, 79)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(72, 16)
        Me.Label39.TabIndex = 69
        Me.Label39.Text = "Description:"
        Me.Label39.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TextDescription
        '
        Me.TextDescription.Location = New System.Drawing.Point(108, 79)
        Me.TextDescription.Multiline = True
        Me.TextDescription.Name = "TextDescription"
        Me.TextDescription.Size = New System.Drawing.Size(238, 44)
        Me.TextDescription.TabIndex = 57
        Me.TextDescription.Text = "TextBox3"
        '
        'cbZoning
        '
        Me.cbZoning.Location = New System.Drawing.Point(304, 129)
        Me.cbZoning.Name = "cbZoning"
        Me.cbZoning.Size = New System.Drawing.Size(64, 16)
        Me.cbZoning.TabIndex = 60
        Me.cbZoning.Text = "Zoning? "
        '
        'cbExclusive
        '
        Me.cbExclusive.Location = New System.Drawing.Point(210, 129)
        Me.cbExclusive.Name = "cbExclusive"
        Me.cbExclusive.Size = New System.Drawing.Size(88, 16)
        Me.cbExclusive.TabIndex = 59
        Me.cbExclusive.Text = "Exclusive? "
        '
        'cbBelow2462
        '
        Me.cbBelow2462.Location = New System.Drawing.Point(108, 129)
        Me.cbBelow2462.Name = "cbBelow2462"
        Me.cbBelow2462.Size = New System.Drawing.Size(96, 16)
        Me.cbBelow2462.TabIndex = 58
        Me.cbBelow2462.Text = "Below 2462? "
        '
        'Label38
        '
        Me.Label38.Location = New System.Drawing.Point(212, 23)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(80, 16)
        Me.Label38.TabIndex = 68
        Me.Label38.Text = "Date Issued:"
        Me.Label38.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ButtonCancSpecPerm
        '
        Me.ButtonCancSpecPerm.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonCancSpecPerm.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonCancSpecPerm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCancSpecPerm.Location = New System.Drawing.Point(420, 51)
        Me.ButtonCancSpecPerm.Name = "ButtonCancSpecPerm"
        Me.ButtonCancSpecPerm.Size = New System.Drawing.Size(88, 24)
        Me.ButtonCancSpecPerm.TabIndex = 62
        Me.ButtonCancSpecPerm.Text = "Cancel"
        Me.ButtonCancSpecPerm.UseVisualStyleBackColor = False
        '
        'ButtonSaveSpecPerm
        '
        Me.ButtonSaveSpecPerm.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonSaveSpecPerm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonSaveSpecPerm.Location = New System.Drawing.Point(420, 23)
        Me.ButtonSaveSpecPerm.Name = "ButtonSaveSpecPerm"
        Me.ButtonSaveSpecPerm.Size = New System.Drawing.Size(88, 24)
        Me.ButtonSaveSpecPerm.TabIndex = 61
        Me.ButtonSaveSpecPerm.Text = "Save"
        Me.ButtonSaveSpecPerm.UseVisualStyleBackColor = False
        '
        'Label37
        '
        Me.Label37.Location = New System.Drawing.Point(12, 23)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(88, 16)
        Me.Label37.TabIndex = 67
        Me.Label37.Text = "Permit Number:"
        Me.Label37.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtSpecPermDateIssued
        '
        Me.txtSpecPermDateIssued.Location = New System.Drawing.Point(300, 23)
        Me.txtSpecPermDateIssued.Name = "txtSpecPermDateIssued"
        Me.txtSpecPermDateIssued.Size = New System.Drawing.Size(96, 20)
        Me.txtSpecPermDateIssued.TabIndex = 54
        '
        'txtSpecPermNumber
        '
        Me.txtSpecPermNumber.Location = New System.Drawing.Point(108, 23)
        Me.txtSpecPermNumber.Name = "txtSpecPermNumber"
        Me.txtSpecPermNumber.Size = New System.Drawing.Size(96, 20)
        Me.txtSpecPermNumber.TabIndex = 53
        '
        'SpecialPermitEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(527, 293)
        Me.Controls.Add(Me.SpecPrintButton)
        Me.Controls.Add(Me.Label42)
        Me.Controls.Add(Me.txtDateExpires)
        Me.Controls.Add(Me.txtSpecPermBalance)
        Me.Controls.Add(Me.Label35)
        Me.Controls.Add(Me.Label32)
        Me.Controls.Add(Me.SpecInvoiceBox)
        Me.Controls.Add(Me.ButtonDelSpecPerm)
        Me.Controls.Add(Me.NewSpecLabel)
        Me.Controls.Add(Me.Label40)
        Me.Controls.Add(Me.SpecPermDetailsGrid)
        Me.Controls.Add(Me.Label39)
        Me.Controls.Add(Me.TextDescription)
        Me.Controls.Add(Me.cbZoning)
        Me.Controls.Add(Me.cbExclusive)
        Me.Controls.Add(Me.cbBelow2462)
        Me.Controls.Add(Me.Label38)
        Me.Controls.Add(Me.ButtonCancSpecPerm)
        Me.Controls.Add(Me.ButtonSaveSpecPerm)
        Me.Controls.Add(Me.Label37)
        Me.Controls.Add(Me.txtSpecPermDateIssued)
        Me.Controls.Add(Me.txtSpecPermNumber)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(175, 220)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SpecialPermitEdit"
        Me.ShowInTaskbar = False
        Me.Text = "Special Permit Edit Window"
        CType(Me.SpecPermDetailsGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SpecPrintButton As System.Windows.Forms.Button
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents txtDateExpires As System.Windows.Forms.TextBox
    Friend WithEvents txtSpecPermBalance As System.Windows.Forms.TextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents SpecInvoiceBox As System.Windows.Forms.ListBox
    Friend WithEvents ButtonDelSpecPerm As System.Windows.Forms.Button
    Friend WithEvents NewSpecLabel As System.Windows.Forms.Label
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents SpecPermDetailsGrid As System.Windows.Forms.DataGrid
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents TextDescription As System.Windows.Forms.TextBox
    Friend WithEvents cbZoning As System.Windows.Forms.CheckBox
    Friend WithEvents cbExclusive As System.Windows.Forms.CheckBox
    Friend WithEvents cbBelow2462 As System.Windows.Forms.CheckBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents ButtonCancSpecPerm As System.Windows.Forms.Button
    Friend WithEvents ButtonSaveSpecPerm As System.Windows.Forms.Button
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents txtSpecPermDateIssued As System.Windows.Forms.TextBox
    Friend WithEvents txtSpecPermNumber As System.Windows.Forms.TextBox
End Class
