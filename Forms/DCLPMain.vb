'*** Department of Natural Resources
'*** Deep Creek Lake Permits
'*** Programmer: MDickie 2005/2006
'*** DCLPMain. Startup form and data filter tools 
Imports System.Configuration
Imports System.Diagnostics


Public Class DCLPMain
    Inherits System.Windows.Forms.Form


#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call
      

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents DNRLogo As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ComboPermit As System.Windows.Forms.ComboBox
    Friend WithEvents ComboOwner As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ComboSubDivision As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ComboOrganization As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ComboStreet As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ListResults As System.Windows.Forms.DataGrid
    Friend WithEvents RefreshButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents ExitButton As System.Windows.Forms.Button
    Friend WithEvents ButtonReports As System.Windows.Forms.Button
    Friend WithEvents ButtonAdmin As System.Windows.Forms.Button
    Friend WithEvents ButtonHelp As System.Windows.Forms.Button
    Friend WithEvents ButtonEdit As System.Windows.Forms.Button
    Friend WithEvents ComboLakeSection As System.Windows.Forms.ComboBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents txtJump2Invoice As System.Windows.Forms.TextBox
    Friend WithEvents JumpButton As System.Windows.Forms.Button
    Friend WithEvents ComboYear As System.Windows.Forms.ComboBox
    Friend WithEvents PrintRenewalButton As System.Windows.Forms.Button
    Friend WithEvents DCLLblButton As System.Windows.Forms.Button
    Friend WithEvents CDReportButton As System.Windows.Forms.Button
    Friend WithEvents LabelVersion As System.Windows.Forms.Label
    Friend WithEvents AddPropertyButton As System.Windows.Forms.Button
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStripProgressBar1 As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents RenewalButton As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DCLPMain))
        Me.DNRLogo = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.ComboPermit = New System.Windows.Forms.ComboBox
        Me.ComboOwner = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.ComboYear = New System.Windows.Forms.ComboBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.ComboSubDivision = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.ComboOrganization = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.ComboStreet = New System.Windows.Forms.ComboBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.ListResults = New System.Windows.Forms.DataGrid
        Me.RefreshButton = New System.Windows.Forms.Button
        Me.ResetButton = New System.Windows.Forms.Button
        Me.ExitButton = New System.Windows.Forms.Button
        Me.ButtonReports = New System.Windows.Forms.Button
        Me.ButtonAdmin = New System.Windows.Forms.Button
        Me.ButtonHelp = New System.Windows.Forms.Button
        Me.ButtonEdit = New System.Windows.Forms.Button
        Me.ComboLakeSection = New System.Windows.Forms.ComboBox
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.RenewalButton = New System.Windows.Forms.Button
        Me.PrintRenewalButton = New System.Windows.Forms.Button
        Me.CDReportButton = New System.Windows.Forms.Button
        Me.AddPropertyButton = New System.Windows.Forms.Button
        Me.txtJump2Invoice = New System.Windows.Forms.TextBox
        Me.JumpButton = New System.Windows.Forms.Button
        Me.DCLLblButton = New System.Windows.Forms.Button
        Me.LabelVersion = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ToolStripProgressBar1 = New System.Windows.Forms.ToolStripProgressBar
        CType(Me.DNRLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ListResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DNRLogo
        '
        Me.DNRLogo.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.DNRLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.DNRLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DNRLogo.Image = CType(resources.GetObject("DNRLogo.Image"), System.Drawing.Image)
        Me.DNRLogo.Location = New System.Drawing.Point(8, 0)
        Me.DNRLogo.Name = "DNRLogo"
        Me.DNRLogo.Size = New System.Drawing.Size(208, 49)
        Me.DNRLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.DNRLogo.TabIndex = 4
        Me.DNRLogo.TabStop = False
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(232, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 16)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Permit Number: "
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboPermit
        '
        Me.ComboPermit.BackColor = System.Drawing.SystemColors.Info
        Me.ComboPermit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboPermit.IntegralHeight = False
        Me.ComboPermit.Location = New System.Drawing.Point(232, 16)
        Me.ComboPermit.Name = "ComboPermit"
        Me.ComboPermit.Size = New System.Drawing.Size(96, 72)
        Me.ComboPermit.Sorted = True
        Me.ComboPermit.TabIndex = 0
        Me.ToolTip1.SetToolTip(Me.ComboPermit, "Filter the Results list by Permit")
        Me.ComboPermit.Visible = False
        '
        'ComboOwner
        '
        Me.ComboOwner.BackColor = System.Drawing.SystemColors.Info
        Me.ComboOwner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboOwner.IntegralHeight = False
        Me.ComboOwner.Location = New System.Drawing.Point(328, 16)
        Me.ComboOwner.Name = "ComboOwner"
        Me.ComboOwner.Size = New System.Drawing.Size(104, 72)
        Me.ComboOwner.Sorted = True
        Me.ComboOwner.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.ComboOwner, "Filter the Results list by Customer")
        Me.ComboOwner.Visible = False
        '
        'Label6
        '
        Me.Label6.Location = New System.Drawing.Point(336, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(88, 16)
        Me.Label6.TabIndex = 27
        Me.Label6.Text = "Customer: "
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboYear
        '
        Me.ComboYear.BackColor = System.Drawing.SystemColors.Info
        Me.ComboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboYear.IntegralHeight = False
        Me.ComboYear.Location = New System.Drawing.Point(432, 104)
        Me.ComboYear.Name = "ComboYear"
        Me.ComboYear.Size = New System.Drawing.Size(104, 72)
        Me.ComboYear.Sorted = True
        Me.ComboYear.TabIndex = 6
        Me.ToolTip1.SetToolTip(Me.ComboYear, "Filter by Permit Year")
        Me.ComboYear.Visible = False
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(440, 88)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(88, 16)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = "Permit Year: "
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboSubDivision
        '
        Me.ComboSubDivision.BackColor = System.Drawing.SystemColors.Info
        Me.ComboSubDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboSubDivision.IntegralHeight = False
        Me.ComboSubDivision.Location = New System.Drawing.Point(328, 104)
        Me.ComboSubDivision.Name = "ComboSubDivision"
        Me.ComboSubDivision.Size = New System.Drawing.Size(104, 72)
        Me.ComboSubDivision.Sorted = True
        Me.ComboSubDivision.TabIndex = 5
        Me.ToolTip1.SetToolTip(Me.ComboSubDivision, "Filter by Sub Division")
        Me.ComboSubDivision.Visible = False
        '
        'Label8
        '
        Me.Label8.Location = New System.Drawing.Point(336, 88)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(88, 16)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "Sub Division: "
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboOrganization
        '
        Me.ComboOrganization.BackColor = System.Drawing.SystemColors.Info
        Me.ComboOrganization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboOrganization.IntegralHeight = False
        Me.ComboOrganization.Location = New System.Drawing.Point(232, 104)
        Me.ComboOrganization.Name = "ComboOrganization"
        Me.ComboOrganization.Size = New System.Drawing.Size(96, 72)
        Me.ComboOrganization.Sorted = True
        Me.ComboOrganization.TabIndex = 4
        Me.ToolTip1.SetToolTip(Me.ComboOrganization, "Filter by Organization")
        Me.ComboOrganization.Visible = False
        '
        'Label9
        '
        Me.Label9.Location = New System.Drawing.Point(232, 88)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(88, 16)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "Organization:"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label10
        '
        Me.Label10.Location = New System.Drawing.Point(544, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(88, 16)
        Me.Label10.TabIndex = 35
        Me.Label10.Text = "Lake Section: "
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboStreet
        '
        Me.ComboStreet.BackColor = System.Drawing.SystemColors.Info
        Me.ComboStreet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboStreet.IntegralHeight = False
        Me.ComboStreet.Location = New System.Drawing.Point(432, 16)
        Me.ComboStreet.Name = "ComboStreet"
        Me.ComboStreet.Size = New System.Drawing.Size(104, 72)
        Me.ComboStreet.Sorted = True
        Me.ComboStreet.TabIndex = 2
        Me.ToolTip1.SetToolTip(Me.ComboStreet, "Filter by Street")
        Me.ComboStreet.Visible = False
        '
        'Label11
        '
        Me.Label11.Location = New System.Drawing.Point(440, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(88, 16)
        Me.Label11.TabIndex = 37
        Me.Label11.Text = "Lake Street: "
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label12
        '
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(544, 114)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(96, 16)
        Me.Label12.TabIndex = 39
        Me.Label12.Text = "Jump to Inv: "
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ListResults
        '
        Me.ListResults.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListResults.CaptionForeColor = System.Drawing.SystemColors.Info
        Me.ListResults.CaptionText = "Results:"
        Me.ListResults.DataMember = ""
        Me.ListResults.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListResults.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.ListResults.Location = New System.Drawing.Point(8, 200)
        Me.ListResults.Name = "ListResults"
        Me.ListResults.ReadOnly = True
        Me.ListResults.Size = New System.Drawing.Size(648, 252)
        Me.ListResults.TabIndex = 12
        Me.ListResults.TabStop = False
        Me.ToolTip1.SetToolTip(Me.ListResults, "Click on column headers to sort.  Double click row selector to edit.  ")
        '
        'RefreshButton
        '
        Me.RefreshButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RefreshButton.ForeColor = System.Drawing.Color.Navy
        Me.RefreshButton.Location = New System.Drawing.Point(328, 176)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(104, 24)
        Me.RefreshButton.TabIndex = 9
        Me.RefreshButton.Text = "Refresh"
        Me.ToolTip1.SetToolTip(Me.RefreshButton, "Apply all filter and sort criteria")
        '
        'ResetButton
        '
        Me.ResetButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ResetButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ResetButton.ForeColor = System.Drawing.Color.Navy
        Me.ResetButton.Location = New System.Drawing.Point(432, 176)
        Me.ResetButton.Name = "ResetButton"
        Me.ResetButton.Size = New System.Drawing.Size(104, 24)
        Me.ResetButton.TabIndex = 10
        Me.ResetButton.Text = "Reset"
        Me.ToolTip1.SetToolTip(Me.ResetButton, "Reset all filter and sort criteria")
        '
        'ExitButton
        '
        Me.ExitButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExitButton.ForeColor = System.Drawing.Color.Navy
        Me.ExitButton.Location = New System.Drawing.Point(536, 176)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(104, 24)
        Me.ExitButton.TabIndex = 11
        Me.ExitButton.Text = "Exit"
        Me.ToolTip1.SetToolTip(Me.ExitButton, "Exit the system")
        '
        'ButtonReports
        '
        Me.ButtonReports.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonReports.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButtonReports.Location = New System.Drawing.Point(8, 92)
        Me.ButtonReports.Name = "ButtonReports"
        Me.ButtonReports.Size = New System.Drawing.Size(68, 24)
        Me.ButtonReports.TabIndex = 40
        Me.ButtonReports.TabStop = False
        Me.ButtonReports.Text = "Reports"
        Me.ToolTip1.SetToolTip(Me.ButtonReports, "Run the Reports module")
        '
        'ButtonAdmin
        '
        Me.ButtonAdmin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonAdmin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButtonAdmin.Location = New System.Drawing.Point(76, 92)
        Me.ButtonAdmin.Name = "ButtonAdmin"
        Me.ButtonAdmin.Size = New System.Drawing.Size(72, 24)
        Me.ButtonAdmin.TabIndex = 41
        Me.ButtonAdmin.TabStop = False
        Me.ButtonAdmin.Text = "Admin"
        Me.ToolTip1.SetToolTip(Me.ButtonAdmin, "Modify Admin tables")
        '
        'ButtonHelp
        '
        Me.ButtonHelp.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonHelp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ButtonHelp.Location = New System.Drawing.Point(148, 92)
        Me.ButtonHelp.Name = "ButtonHelp"
        Me.ButtonHelp.Size = New System.Drawing.Size(68, 24)
        Me.ButtonHelp.TabIndex = 42
        Me.ButtonHelp.TabStop = False
        Me.ButtonHelp.Text = "Help"
        Me.ToolTip1.SetToolTip(Me.ButtonHelp, "View the User Guide")
        '
        'ButtonEdit
        '
        Me.ButtonEdit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonEdit.ForeColor = System.Drawing.Color.Navy
        Me.ButtonEdit.Location = New System.Drawing.Point(232, 176)
        Me.ButtonEdit.Name = "ButtonEdit"
        Me.ButtonEdit.Size = New System.Drawing.Size(96, 24)
        Me.ButtonEdit.TabIndex = 8
        Me.ButtonEdit.Text = "Edit"
        Me.ToolTip1.SetToolTip(Me.ButtonEdit, "Edit the currently selected row")
        '
        'ComboLakeSection
        '
        Me.ComboLakeSection.BackColor = System.Drawing.SystemColors.Info
        Me.ComboLakeSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ComboLakeSection.IntegralHeight = False
        Me.ComboLakeSection.Location = New System.Drawing.Point(536, 16)
        Me.ComboLakeSection.Name = "ComboLakeSection"
        Me.ComboLakeSection.Size = New System.Drawing.Size(104, 72)
        Me.ComboLakeSection.Sorted = True
        Me.ComboLakeSection.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.ComboLakeSection, "Filter by Lake Section")
        Me.ComboLakeSection.Visible = False
        '
        'RenewalButton
        '
        Me.RenewalButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RenewalButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.RenewalButton.Location = New System.Drawing.Point(8, 116)
        Me.RenewalButton.Name = "RenewalButton"
        Me.RenewalButton.Size = New System.Drawing.Size(208, 24)
        Me.RenewalButton.TabIndex = 48
        Me.RenewalButton.Text = "Generate Renewals"
        Me.ToolTip1.SetToolTip(Me.RenewalButton, "Creates Permit Renewals based on the current Result Grid contents.  ")
        '
        'PrintRenewalButton
        '
        Me.PrintRenewalButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrintRenewalButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.PrintRenewalButton.Location = New System.Drawing.Point(8, 140)
        Me.PrintRenewalButton.Name = "PrintRenewalButton"
        Me.PrintRenewalButton.Size = New System.Drawing.Size(208, 24)
        Me.PrintRenewalButton.TabIndex = 49
        Me.PrintRenewalButton.Text = "Print Renewals"
        Me.ToolTip1.SetToolTip(Me.PrintRenewalButton, "Prints Permit Renewals based on the current Result Grid contents.  ")
        Me.PrintRenewalButton.UseVisualStyleBackColor = True
        '
        'CDReportButton
        '
        Me.CDReportButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CDReportButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.CDReportButton.Location = New System.Drawing.Point(8, 164)
        Me.CDReportButton.Name = "CDReportButton"
        Me.CDReportButton.Size = New System.Drawing.Size(208, 24)
        Me.CDReportButton.TabIndex = 51
        Me.CDReportButton.Text = "Daily CD Report"
        Me.ToolTip1.SetToolTip(Me.CDReportButton, "Prints Permit Renewals based on the current Result Grid contents.  ")
        Me.CDReportButton.UseVisualStyleBackColor = True
        '
        'AddPropertyButton
        '
        Me.AddPropertyButton.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddPropertyButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.AddPropertyButton.Location = New System.Drawing.Point(536, 88)
        Me.AddPropertyButton.Name = "AddPropertyButton"
        Me.AddPropertyButton.Size = New System.Drawing.Size(102, 24)
        Me.AddPropertyButton.TabIndex = 53
        Me.AddPropertyButton.Text = "Add Property"
        Me.ToolTip1.SetToolTip(Me.AddPropertyButton, "Add a new property to the system")
        '
        'txtJump2Invoice
        '
        Me.txtJump2Invoice.BackColor = System.Drawing.SystemColors.Info
        Me.txtJump2Invoice.Location = New System.Drawing.Point(542, 130)
        Me.txtJump2Invoice.Name = "txtJump2Invoice"
        Me.txtJump2Invoice.Size = New System.Drawing.Size(96, 20)
        Me.txtJump2Invoice.TabIndex = 46
        '
        'JumpButton
        '
        Me.JumpButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.JumpButton.Location = New System.Drawing.Point(606, 150)
        Me.JumpButton.Name = "JumpButton"
        Me.JumpButton.Size = New System.Drawing.Size(32, 20)
        Me.JumpButton.TabIndex = 47
        Me.JumpButton.Text = "Go"
        '
        'DCLLblButton
        '
        Me.DCLLblButton.BackColor = System.Drawing.Color.FloralWhite
        Me.DCLLblButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DCLLblButton.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DCLLblButton.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.DCLLblButton.Location = New System.Drawing.Point(8, 46)
        Me.DCLLblButton.Name = "DCLLblButton"
        Me.DCLLblButton.Size = New System.Drawing.Size(208, 26)
        Me.DCLLblButton.TabIndex = 50
        Me.DCLLblButton.Text = "Deep Creek Lake Buffer Strip Permits"
        Me.DCLLblButton.UseVisualStyleBackColor = False
        '
        'LabelVersion
        '
        Me.LabelVersion.AutoSize = True
        Me.LabelVersion.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelVersion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelVersion.Location = New System.Drawing.Point(144, 75)
        Me.LabelVersion.Name = "LabelVersion"
        Me.LabelVersion.Size = New System.Drawing.Size(10, 13)
        Me.LabelVersion.TabIndex = 52
        Me.LabelVersion.Text = " "
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripProgressBar1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 455)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(656, 22)
        Me.StatusStrip1.TabIndex = 54
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripProgressBar1
        '
        Me.ToolStripProgressBar1.Name = "ToolStripProgressBar1"
        Me.ToolStripProgressBar1.Size = New System.Drawing.Size(300, 16)
        Me.ToolStripProgressBar1.Visible = False
        '
        'DCLPMain
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(656, 477)
        Me.Controls.Add(Me.AddPropertyButton)
        Me.Controls.Add(Me.LabelVersion)
        Me.Controls.Add(Me.CDReportButton)
        Me.Controls.Add(Me.DCLLblButton)
        Me.Controls.Add(Me.PrintRenewalButton)
        Me.Controls.Add(Me.RenewalButton)
        Me.Controls.Add(Me.JumpButton)
        Me.Controls.Add(Me.txtJump2Invoice)
        Me.Controls.Add(Me.ButtonHelp)
        Me.Controls.Add(Me.ButtonAdmin)
        Me.Controls.Add(Me.ButtonReports)
        Me.Controls.Add(Me.ListResults)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.ComboStreet)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.ComboLakeSection)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.ComboOrganization)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ComboSubDivision)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.ComboYear)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ComboOwner)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ComboPermit)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.DNRLogo)
        Me.Controls.Add(Me.ButtonEdit)
        Me.Controls.Add(Me.ExitButton)
        Me.Controls.Add(Me.ResetButton)
        Me.Controls.Add(Me.RefreshButton)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(335, 315)
        Me.Name = "DCLPMain"
        Me.Text = "Deep Creek Lake Permits Record Selection Window"
        Me.ToolTip1.SetToolTip(Me, "Record Selection Window")
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DNRLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ListResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private Sub DCLPMain_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        'Prompt for a backup if more than 6 days have passed 
        'Dim objDirInfo As System.IO.DirectoryInfo = My.Computer.FileSystem.GetDirectoryInfo("\\Prk0088323\DNRApps\DCLPermits\archive\")
        'If Date.Compare(Now(), objDirInfo.LastWriteTime) > 6 Then
        '    If DNRUtil.YesNo("It appears to be over a week since you've performed a backup.  " _
        '        + "Would you like to backup your DCLP Data before the sytem shuts down? (It is recommended that you do so or risk losing data.") = True Then
        '        Call DNRUtil.DoBackup()
        '    End If
        'End If
    End Sub

    ' Main form load event.  Fill the various controls with data.  Set the connection information 
    Private Sub DCLPMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DNRUtil.DNRConn = Global.DCLPermits.My.MySettings.Default.DCLPermitsConnectionString
        Me.LabelVersion.Text = "Version: " + My.Application.Info.Version.ToString
        ' Set isloading variable to true to surpress time wasters in the subs being called while initializing
        ' The system places quite a few useful variables in the DNRUtil class for convenience 
        ' Note that "DNRUtil" class is shared and does NOT need to be "dimmed" before using it 
        DNRUtil.IsLoading = True
        Call FillPermitCtrl()
        Call FillOwnerCtrl()
        Call FillStreetCtrl()
        Call FillLakeSectionCtrl()
        Call FillOrganizationCtrl()
        Call FillSubDivision()
        Call FillYearCtrl()
        DNRUtil.IsLoading = False
        Me.ComboPermit.Visible = True
        Me.ComboOwner.Visible = True
        Me.ComboStreet.Visible = True
        Me.ComboLakeSection.Visible = True
        Me.ComboOrganization.Visible = True
        Me.ComboSubDivision.Visible = True
        Me.ComboYear.Visible = True
        Call FillResult()
        Me.RenewalButton.Text = "Create " + Year(Date.Now()).ToString.Trim + " Permits"
        Me.PrintRenewalButton.Text = "Print " + Year(Date.Now()).ToString.Trim + " Renewals"
        Me.txtJump2Invoice.Focus()
    End Sub

    ' Fill the results grid with data based on the contents of the filter controls
    Private Sub FillResult()
        If DNRUtil.IsLoading = True Then
            Exit Sub
        End If
        Dim dsResultList As New System.Data.DataSet
        Try
            dsResultList = DNRUtil.GetDataset(GetResultSQL(), DNRUtil.DNRConn)
            Me.ListResults.DataSource = dsResultList.Tables(0)
            Me.ListResults.SetDataBinding(dsResultList, dsResultList.Tables(0).TableName)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            dsResultList.Dispose()
        End Try
        Me.ListResults.TableStyles.Clear()
        Dim tsList As New DataGridTableStyle
        tsList.MappingName = Me.ListResults.DataMember
        Me.ListResults.TableStyles.Add(tsList)
        tsList.GridColumnStyles(1).Width = 135
        tsList.GridColumnStyles(2).Width = 135
        tsList.GridColumnStyles(3).Width = 135
        tsList.GridColumnStyles(3).HeaderText = "Lake Address"
        tsList.GridColumnStyles(7).Width = 0
        tsList.GridColumnStyles(8).Width = 0
        tsList.GridColumnStyles(9).Width = 0
        tsList.GridColumnStyles(10).Width = 0
        tsList.GridColumnStyles(11).Width = 0
        tsList.GridColumnStyles(12).Width = 0
    End Sub

    '*** Function to build the grid/result SQL string filtered based on the main form controls
    Private Function GetResultSQL() As String
        Dim strSQL As String
        strSQL = "SELECT * FROM vwUnionPermResult "
        If Me.ComboOwner.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " Customer LIKE '" & DNRUtil.CleanUpString(Me.ComboOwner.Text.ToString.Trim) & "%'"
        End If
        If Me.ComboPermit.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " PermitNumber LIKE '" & Me.ComboPermit.Text.ToString.Trim & "%'" _
                & " OR OldDockID LIKE '" & Me.ComboPermit.Text.ToString.Trim & "%'"
        End If
        If Me.ComboStreet.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " Street LIKE '" & DNRUtil.CleanUpString(Me.ComboStreet.Text.ToString.Trim) & "%'"
        End If
        If Me.ComboSubDivision.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " Subdivision LIKE '" & Me.ComboSubDivision.Text.ToString.Trim & "%'"
        End If
        If Me.ComboLakeSection.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " LakeSection LIKE '" & Me.ComboLakeSection.Text.ToString.Trim & "%'"
        End If
        If Me.ComboOrganization.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " Organization LIKE '" & Me.ComboOrganization.Text.ToString.Trim & "%'"
        End If
        If Me.ComboYear.Text <> Nothing Then
            strSQL = GetWhereOrAnd(strSQL) & " Year LIKE '" & Me.ComboYear.Text.ToString.Trim & "%'"
        End If
        Return strSQL.Trim & " ORDER BY DockIDNumber, PermitNumber "
    End Function

    ''*** Function to build the renewal process SQL statement filtered based on the main form controls
    'Private Function GetRenewSQL(ByVal intYear As Integer) As String
    '    Dim strSQL As String
    '    strSQL = "SELECT * FROM vwPermitRenewal "
    '    If Me.ComboOwner.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " Customer LIKE '" & DNRUtil.CleanUpString(Me.ComboOwner.Text.ToString.Trim) & "%'"
    '    End If
    '    If Me.ComboPermit.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " PermitNumber LIKE '" & Me.ComboPermit.Text.ToString.Trim & "%'"
    '    End If
    '    If Me.ComboStreet.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " Street LIKE '" & DNRUtil.CleanUpString(Me.ComboStreet.Text.ToString.Trim) & "%'"
    '    End If
    '    If Me.ComboSubDivision.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " Subdivision LIKE '" & Me.ComboSubDivision.Text.ToString.Trim & "%'"
    '    End If
    '    If Me.ComboLakeSection.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " LakeSection LIKE '" & Me.ComboLakeSection.Text.ToString.Trim & "%'"
    '    End If
    '    If Me.ComboOrganization.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " Organization LIKE '" & Me.ComboOrganization.Text.ToString.Trim & "%'"
    '    End If
    '    If Me.ComboYear.Text <> Nothing Then
    '        strSQL = GetWhereOrAnd(strSQL) & " Year = '" & Me.ComboYear.Text.ToString.Trim & "' "
    '    End If
    '    strSQL = GetWhereOrAnd(strSQL) + " Year = " + intYear.ToString.Trim
    '    Return strSQL.Trim & " ORDER BY DockIDNumber, PermitNumber "
    'End Function

    '*** Function to build the Print Renewal SQL "WHERE clause" string filtered based on the main form controls 
    '*** The string is used in the Filter property of the report itself
    Private Function GetRenewPrintSQL(ByVal intYear As Integer) As String
        Dim strSQL As String
        strSQL = ""
        If Me.ComboOwner.Text <> Nothing Then
            strSQL = "AND Customer LIKE '" & DNRUtil.CleanUpString(Me.ComboOwner.Text.ToString.Trim) & "%'"
        End If
        If Me.ComboPermit.Text <> Nothing Then
            strSQL = strSQL & "AND PermitNumber LIKE '" & Me.ComboPermit.Text.ToString.Trim & "%'"
        End If
        If Me.ComboStreet.Text <> Nothing Then
            strSQL = strSQL & "AND Street LIKE '" & DNRUtil.CleanUpString(Me.ComboStreet.Text.ToString.Trim) & "%'"
        End If
        If Me.ComboSubDivision.Text <> Nothing Then
            strSQL = strSQL & "AND Subdivision LIKE '" & Me.ComboSubDivision.Text.ToString.Trim & "%'"
        End If
        If Me.ComboLakeSection.Text <> Nothing Then
            strSQL = strSQL & "AND LakeSection LIKE '" & Me.ComboLakeSection.Text.ToString.Trim & "%'"
        End If
        If Me.ComboOrganization.Text <> Nothing Then
            strSQL = strSQL & "AND Organization LIKE '" & Me.ComboOrganization.Text.ToString.Trim & "%'"
        End If
        If Me.ComboYear.Text <> Nothing Then
            strSQL = strSQL & "AND Year LIKE '" & Me.ComboYear.Text.ToString.Trim & "%'"
        End If
        strSQL = strSQL + "AND Year = " + intYear.ToString.Trim
        strSQL = strSQL.Trim
        If Microsoft.VisualBasic.Left(strSQL, 4) = "AND " Then
            strSQL = Microsoft.VisualBasic.Right(strSQL, Len(strSQL) - 4)
        End If
        Return strSQL.Trim
    End Function

    '*** Determines whether a SQL string already has a WHERE clause or not
    Private Function GetWhereOrAnd(ByVal strSQL As String) As String
        If InStr(strSQL, "WHERE") = 0 Then
            strSQL = strSQL & " WHERE"
        Else
            strSQL = strSQL & " AND"
        End If
        Return strSQL
    End Function

    '*** Populates the street control combobox used for filtering the grid
    Private Sub FillStreetCtrl()
        Me.ComboStreet.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            '            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlStreet ", objConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspStreetNames ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboStreet.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboStreet.Items(0).ToString)) > 0 Then
                Me.ComboStreet.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboStreet.EndUpdate()
    End Sub

    '*** Populates the subdivision control combobox used for filtering the grid
    Private Sub FillSubDivision()
        Me.ComboSubDivision.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlSubdivision ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboSubDivision.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboSubDivision.Items(0).ToString)) > 0 Then
                Me.ComboSubDivision.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboSubDivision.EndUpdate()
    End Sub

    '*** Populates the owner control combobox used for filtering the grid
    Private Sub FillOwnerCtrl()
        Me.ComboOwner.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        ' dim a DataReader with the same records as our grid
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlOwner ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboOwner.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboOwner.Items(0).ToString)) > 0 Then
                Me.ComboOwner.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboOwner.EndUpdate()
    End Sub

    '*** Populates the Permit control combobox used for filtering the grid
    Private Sub FillPermitCtrl()
        Me.ComboPermit.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlPermit ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboPermit.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboPermit.Items(0).ToString)) > 0 Then
                Me.ComboPermit.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboPermit.EndUpdate()
    End Sub

    '*** Populates the lake section control combobox used for filtering the grid
    Private Sub FillLakeSectionCtrl()
        Me.ComboLakeSection.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlLakeSection ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboLakeSection.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboLakeSection.Items(0).ToString)) > 0 Then
                Me.ComboLakeSection.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboLakeSection.EndUpdate()
    End Sub

    '*** Populates the Organization control combobox used for filtering the grid
    Private Sub FillOrganizationCtrl()
        Me.ComboOrganization.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlOrganization ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboOrganization.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboOrganization.Items(0).ToString)) > 0 Then
                Me.ComboOrganization.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboOrganization.EndUpdate()
    End Sub

    '*** Populates the Year control combobox used for filtering the grid
    Private Sub FillYearCtrl()
        Me.ComboYear.BeginUpdate()
        Me.Cursor = Cursors.WaitCursor
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspFilterControlPermitYear ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.ComboYear.Items.Add(objReader.Item(0))
            End While
            If Len(Trim(Me.ComboYear.Items(0).ToString)) > 0 Then
                Me.ComboYear.Items.Add("")
            End If
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objReader.Close()
            objConn.Dispose()
            objcmd.Dispose()
            objReader = Nothing
        End Try
        Me.ComboPermit.Text = ""
        Me.Cursor = Cursors.Default
        Me.ComboYear.EndUpdate()
    End Sub

    '*** edit the record on a double click of the results grid control
    Private Sub ListResults_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListResults.DoubleClick
        Call ButtonEdit_Click(sender, e)
    End Sub

    '*** re-fill (refresh) the result grid with defaults when clicked
    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click
        Call FillResult()
        Call RefreshCombos()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboOwner_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboOwner.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboOwner_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ComboOwner.Validating
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboPermit_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboPermit.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboPermit_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboPermit.Validated
        Call FillResult()
    End Sub

    '*** Reset the result list to default all records
    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click
        Call ResetResultList()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboSubdivision_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboSubDivision.Validated
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboSubdivision_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboSubDivision.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboStreet_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboStreet.Validated
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboStreet_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboStreet.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboLakeSection_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboLakeSection.Validated
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboLakeSection_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboLakeSection.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboOrganization_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboOrganization.Validated
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboOrganization_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComboOrganization.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on contents of this combo, trigger on the change event
    Private Sub ComboYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboYear.SelectedIndexChanged
        Call FillResult()
    End Sub

    '*** Filter the result list based on text contents of this combo, trigger on validation
    Private Sub ComboYear_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboYear.Validated
        Call FillResult()
    End Sub

    '*** Reset all filter controls to default and re-run the fillresult routine to return all recs
    Private Sub ResetResultList()
        DNRUtil.IsLoading = True
        Me.ComboPermit.Text = Nothing
        Me.ComboOwner.Text = Nothing
        Me.ComboStreet.Text = Nothing
        Me.ComboLakeSection.Text = Nothing
        Me.ComboOrganization.Text = Nothing
        Me.ComboSubDivision.Text = Nothing
        Me.ComboYear.Text = Nothing
        Me.ComboPermit.SelectedItem = Nothing
        Me.ComboOwner.SelectedItem = Nothing
        Me.ComboStreet.SelectedItem = Nothing
        Me.ComboLakeSection.SelectedItem = Nothing
        Me.ComboOrganization.SelectedItem = Nothing
        Me.ComboSubDivision.SelectedItem = Nothing
        Me.ComboYear.SelectedItem = Nothing
        DNRUtil.IsLoading = False
        Call FillResult()
    End Sub

    '*** Exit closes the form
    Private Sub ExitButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitButton.Click
        Me.Close()
    End Sub

    '*** Help opens the Word Help document / user guide 
    Private Sub ButtonHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonHelp.Click
        HelpForm.ShowDialog()
    End Sub

    '*** Admin click event to modify ref tables
    Private Sub ButtonAdmin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAdmin.Click
        ReferenceEditForm.ShowDialog()
    End Sub


    '*** Open the MSAccess reports database on click
    Private Sub ButtonReports_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonReports.Click
        ReportPicker.ShowDialog()
    End Sub

    '*** Invoke the edit form on click
    '*** The edit form knows the correct property by the contents of the DNRUtil Key variables
    Private Sub ButtonEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonEdit.Click
        DNRUtil.PropertyKey = Me.ListResults.Item(Me.ListResults.CurrentRowIndex, 9).ToString
        DCLPEdit.WindowState = Me.WindowState
        DCLPEdit.ShowDialog()
    End Sub

    '*** This is needed to stop the current listresult row from scrolling outside the viewable area
    Private Sub ListResults_Scroll(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListResults.Scroll
        Me.ListResults.Focus()
    End Sub

    '*** Jump to the correct invoice (and associated) record 
    Private Sub JumpButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles JumpButton.Click
        'Clear the keys
        DNRUtil.PermitKey = "-1"
        DNRUtil.RegularPermitKey = "-1"
        DNRUtil.SpecialPermitKey = "-1"
        DNRUtil.PropertyKey = "-1"
        DNRUtil.CustomerKey = "-1"
        DNRUtil.OwnershipKey = "-1"
        DNRUtil.PermitType = ""
        DNRUtil.InvoiceKey = "-1"
        DNRUtil.DockID = ""
        DNRUtil.PermitNumber = ""
        'Fill a new invoice data object based on user input and see if it has data
        Dim objInvoice As New DCLData.InvoiceData(Me.txtJump2Invoice.Text.Trim)
        If objInvoice.HasData = False Then
            MessageBox.Show("Invoice Number " + Me.txtJump2Invoice.Text.Trim + " was not found!", "Unknown Invoice Number", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            objInvoice = Nothing
            Exit Sub
        End If
        DNRUtil.InvoiceKey = objInvoice.InvoiceKey.ToString
        'If we got the invoice, find it's parent permit
        DNRUtil.PermitType = objInvoice.PermitType
        DNRUtil.PermitKey = objInvoice.PermitKey.ToString
        ' find reg or spec permit key
        DNRUtil.SpecialPermitKey = objInvoice.SpecialPermitKey.ToString
        DNRUtil.RegularPermitKey = objInvoice.RegularPermitKey.ToString
        'Try
        '    Dim strrow As String = "SELECT RegularPermitKey FROM tblRegularPermit " _
        '        + "WHERE PermitKey = (SELECT PermitKey FROM tblInvoice WHERE InvoiceNumber = '" + Me.txtJump2Invoice.Text + "') "
        '    Dim xRow As DataRow = DNRUtil.GetARow(strrow, DNRUtil.DNRConn)
        '    If Not xRow Is Nothing Then
        '        DNRUtil.RegularPermitKey = xRow.Item(0).ToString
        '    End If
        'Catch ex As Exception
        'End Try
        Dim objPermit As New DCLData.PermitData(CType(DNRUtil.PermitKey, Integer))
        If objPermit.HasData = False Then
            MessageBox.Show("Cannot associate a Property with invoice " + Me.txtJump2Invoice.Text.Trim + "!", "Missing Property Record", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            objPermit = Nothing
            objInvoice = Nothing
            Exit Sub
        End If
        DNRUtil.DockID = objPermit.DockID.Trim
        DNRUtil.PermitNumber = objPermit.DockID.Trim
        'Get the ownership record (so we can get to the property)
        Dim objOwnership As New DCLData.OwnershipData(CType(objPermit.OwnKey.ToString, Integer))
        If objOwnership.HasData = False Then
            MessageBox.Show("Cannot associate a Property with invoice " + Me.txtJump2Invoice.Text.Trim + "!", "Missing Property Record", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            objPermit = Nothing
            objInvoice = Nothing
            objOwnership = Nothing
            Exit Sub
        End If
        'Finally, get the property 
        DNRUtil.OwnershipKey = objOwnership.OwnKey
        DNRUtil.PropertyKey = objOwnership.PropKey
        Invoice.ShowDialog()
        Invoice.BringToFront()
    End Sub

    '*** Kick off the renewal process
    Private Sub RenewalButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RenewalButton.Click
        Dim intYear As Integer, intYearMin1 As Integer, intYearPlus1 As Integer
        intYear = Year(Date.Now())
        intYearMin1 = intYear - 1
        intYearPlus1 = intYear + 1
        Dim dteIssueDate As Date
        Dim intNumberOfRows As Integer
        If DNRUtil.YesNo("This routine will generate " + intYear.ToString.Trim + " Permits for the " _
                + "Customers who had a valid one last year (" + intYearMin1.ToString.Trim + "). " _
                + " It will NOT create duplicates should " + intYear.ToString.Trim + " Permits already exist.  " + vbCr + vbCr _
                + "Is this really what you want to do?") = True Then
            intYear = InputBox("Please select the year you wish to create Renewals for: ", "Renewal Year", Year(Date.Now()).ToString.Trim)
            'dteIssueDate = InputBox("Please enter the issue date for these permits. ", "Issue Date", "2/1/" + intYear.ToString.Trim)
            dteIssueDate = InputBox("Please enter the issue date for these permits. Format: mm/dd/yyyy", "Issue Date", "")
            If Not IsDate(dteIssueDate) Then
                MessageBox.Show("Invalid Issue Date Entered.  Aborting process.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Me.Cursor = Cursors.WaitCursor
            Try
                intNumberOfRows = GenerateRenewals(intYear, dteIssueDate)
                MessageBox.Show("Renewal Generation Process is Complete!  ")
            Catch ex As Exception
                MessageBox.Show("An Error has occured!" + vbCrLf + vbCrLf + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Me.Cursor = Cursors.Default
            End Try
        End If
    End Sub

    Private Function GenerateRenewals(ByVal PermitYear As Integer, ByVal DateExpires As Date) As Integer
        Dim objCommand As System.Data.SqlClient.SqlCommand = Nothing
        Dim objConnection As System.Data.SqlClient.SqlConnection = Nothing
        'Try
        objConnection = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        objCommand = New System.Data.SqlClient.SqlCommand
        objConnection.Open()
        objCommand.Connection = objConnection
        objCommand.CommandText = "uspCreateRenewalPermits"
        objCommand.CommandType = CommandType.StoredProcedure
        objCommand.Parameters.Clear()
        objCommand.Parameters.AddWithValue("@NewPermitYear", PermitYear)
        objCommand.Parameters.AddWithValue("@NewDateIssued", DateExpires)
        Dim intUpdate As Integer
        intUpdate = objCommand.ExecuteNonQuery
        Return intUpdate
        'Catch ex As Exception
        'Finally
        objCommand = Nothing
        objConnection.Close()
        objConnection = Nothing
        'End Try

    End Function


    ''*** Actually do the renewal process
    'Private Sub GenerateRenewals(ByVal intYR As Integer)
    '    Me.Cursor = Cursors.WaitCursor
    '    Me.ToolStripProgressBar1.Visible = True
    '    Me.ToolStripProgressBar1.Enabled = True
    '    ' dim a DataReader with the same records as our grid
    '    Dim objReader As System.Data.SqlClient.SqlDataReader
    '    Dim objReadCount As System.Data.SqlClient.SqlDataReader
    '    Dim objConn As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
    '    Dim objConn2 As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
    '    Dim objCmd As New System.Data.SqlClient.SqlCommand(GetRenewSQL(intYR - 1), objConn)
    '    ' dim the regular permit and regperm detail data objects 
    '    Dim objRegPerm As New DCLData.RegPermitData
    '    Dim objRegPermDet As New DCLData.RegularPermitDetailData
    '    Dim dsCheckYear As System.Data.DataSet
    '    Dim intRPKey As Integer = -1
    '    Dim InsCommand As New System.Data.SqlClient.SqlCommand
    '    Dim strSQL As String
    '    objConn.Open()
    '    objReadCount = objCmd.ExecuteReader
    '    ' loop through it and process the objects 
    '    Me.ToolStripProgressBar1.Maximum = 1
    '    While objReadCount.Read
    '        Me.ToolStripProgressBar1.Maximum = Me.ToolStripProgressBar1.Maximum + 1
    '    End While
    '    objReadCount.Close()
    '    objReader = objCmd.ExecuteReader
    '    While objReader.Read
    '        Me.ToolStripProgressBar1.Increment(1)
    '        ' check to see if a current year permit already exists
    '        dsCheckYear = DNRUtil.GetDataset("SELECT * FROM tblRegularPermit " _
    '                + "WHERE (IsVoid = 0 and IsActive = 1) and PermitKey = " + objReader.Item("PermitKey").ToString.Trim _
    '                + " AND RegularPermitYear = " + CType(intYR, String), DNRUtil.DNRConn)
    '        If dsCheckYear.Tables(0).Rows.Count = 0 Then
    '            dsCheckYear.Dispose()
    '            ' check to see if a new permit has already been created 
    '            dsCheckYear = DNRUtil.GetDataset("SELECT * FROM tblRegularPermit " _
    '                    + "WHERE (IsVoid = 0 and IsActive = 1) AND PermitKey = " + objReader.Item("PermitKey").ToString.Trim _
    '                    + " AND RegularPermitYear = " + CType(intYR, String), DNRUtil.DNRConn)
    '            DNRUtil.PermitKey = objReader.Item("PermitKey")
    '            If dsCheckYear.Tables(0).Rows.Count < 1 Then
    '                objRegPerm.LoadData(objReader.Item("RegularPermitKey"))
    '                If DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey) <= 0 Then
    '                    objRegPerm.CreateDate = Date.Now()
    '                    objRegPerm.CreateID = DNRUtil.UserID
    '                    objRegPerm.DateIssued = CDate("2/1/" + Str(Year(Date.Now)))
    '                    objRegPerm.LastModified = Date.Now()
    '                    objRegPerm.RegularPermitYear = intYR
    '                    objRegPerm.UserID = DNRUtil.UserID
    '                    intRPKey = objRegPerm.SaveNewRec()
    '                    strSQL = "INSERT INTO tblRegularPermitDetail " _
    '                            + "(CreateDate, CreateID, FeeDue, ItemCount, ItemDescription, LastModified, " _
    '                            + "RegularItemCode, RegularPermitKey, UnitPrice, UserID) SELECT GETDATE() AS " _
    '                            + "CreateDate, '" + DNRUtil.UserID.Trim + "' AS CreateID, FeeDue, ItemCount, ItemDescription, " _
    '                            + "GETDATE() AS LastModified, RegularItemCode, " + intRPKey.ToString.Trim + " AS RegularPermitKey, " _
    '                            + "UnitPrice, '" + DNRUtil.UserID.Trim + "' AS UserID FROM vwRegPermDet " _
    '                            + "WHERE RegularPermitYear = " + CType(intYR - 1, String) + " AND RegularPermitKey = " _
    '                            + objReader.Item("RegularPermitKey").ToString.Trim + " "
    '                    InsCommand.CommandText = strSQL
    '                    InsCommand.Connection = objConn2
    '                    objConn2.Open()
    '                    InsCommand.ExecuteNonQuery()
    '                    objConn2.Close()
    '                    '*** MakeInv call (below) removed.  Creating renewals no longer automatically creates invoice records
    '                    '*** (only permits).  Printing is what actually creates invoice records
    '                    'Call MakeInv(intRPKey, objReader.Item("PermitKey"))
    '                End If
    '            End If
    '            dsCheckYear.Dispose()
    '        End If
    '        dsCheckYear.Dispose()
    '    End While
    '    objReader.Close()
    '    objConn.Dispose()
    '    Me.ToolStripProgressBar1.Enabled = False
    '    Me.ToolStripProgressBar1.Visible = False
    '    MessageBox.Show("Finished generating renewals.  Click [OK] now to refresh the Result Listing.  ", "Done!", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    Me.Cursor = Cursors.Default
    '    Me.RefreshButton.PerformClick()
    'End Sub

    ''*** Create an invoice record
    'Private Sub MakeInv(ByVal intRegPermKey As Integer, ByVal intPermKey As Integer)
    '    ' First, get the invoice amount with a data reader and save to a variable
    '    Dim intAmtDue As Integer = 0
    '    Dim drInv As System.Data.SqlClient.SqlDataReader
    '    Dim conInv As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
    '    Dim cmdInv As New System.Data.SqlClient.SqlCommand("SELECT SUM(FeeDue) AS Amount " _
    '            + "FROM tblRegularPermitDetail WHERE RegularPermitKey = " & intRegPermKey.ToString.Trim, conInv)
    '    conInv.Open()
    '    drInv = cmdInv.ExecuteReader
    '    While drInv.Read
    '        intAmtDue = drInv.Item("Amount")
    '    End While
    '    drInv.Close()
    '    conInv.Close()
    '    conInv.Dispose()
    '    ' Now create an invoice data object to create an invoice 
    '    Dim objInv As New DCLData.InvoiceData
    '    objInv.InvoiceNumber = Microsoft.VisualBasic.Right(Year(Date.Now).ToString.Trim, 2) + "-" + GetMaxInv()
    '    objInv.PermitKey = intPermKey
    '    objInv.SpecialPermitKey = -1
    '    objInv.RegularPermitKey = intRegPermKey
    '    objInv.InvoiceDate = Date.Now
    '    objInv.InvoiceAmount = intAmtDue
    '    objInv.UserID = DNRUtil.UserID
    '    objInv.CreateID = DNRUtil.UserID
    '    objInv.LastModified = Date.Now
    '    objInv.CreateDate = Date.Now
    '    objInv.SaveNewRec()
    'End Sub

    '*** Update an invoice record
    Private Function UpdateInv(ByVal intRegPermKey As Integer) As Integer
        ' First, get the invoice amount with a data reader and save to a variable
        Dim intAmtDue As Integer = 0
        Dim drInv As System.Data.SqlClient.SqlDataReader
        Dim conInv As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        Dim cmdInv As New System.Data.SqlClient.SqlCommand("SELECT SUM(FeeDue) AS Amount " _
                + "FROM tblRegularPermitDetail WHERE RegularPermitKey = " & intRegPermKey.ToString.Trim, conInv)
        conInv.Open()
        drInv = cmdInv.ExecuteReader
        While drInv.Read
            intAmtDue = drInv.Item("Amount")
        End While
        Return intAmtDue
        drInv.Close()
        conInv.Close()
        conInv.Dispose()
    End Function

    '*** Get the maximum invoice number 
    Public Shared Function GetMaxInv() As String
        Dim intInvNo As Integer
        Dim drInvNo As System.Data.SqlClient.SqlDataReader
        Dim conInvNo As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        Dim cmdInvNo As New System.Data.SqlClient.SqlCommand("SELECT MAX(CAST(RIGHT(InvoiceNumber, LEN(InvoiceNumber) -3) AS INT)) AS SeqNumb " _
                + "FROM tblInvoice WHERE LEFT(InvoiceNumber, 2) = '" + Microsoft.VisualBasic.Right(Year(Date.Now).ToString.Trim, 2) + "' ", conInvNo)
        conInvNo.Open()
        drInvNo = cmdInvNo.ExecuteReader
        Try
            While drInvNo.Read
                intInvNo = drInvNo.Item("SeqNumb") + 1
            End While
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            intInvNo = 1
        End Try
        Return intInvNo.ToString.Trim.PadLeft(4, "0")
        drInvNo.Close()
        conInvNo.Close()
        conInvNo.Dispose()
    End Function

    '*** Kick off the print renewal process
    Private Sub PrintRenewalButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintRenewalButton.Click
        Dim intYear As Integer, intYearMin1 As Integer
        intYear = Year(Date.Now())
        intYearMin1 = intYear - 1
        If DNRUtil.YesNo("This routine will print all " + intYear.ToString.Trim + " Buffer Strip Permit Renewals. " _
            + vbCr + vbCr + "Is this really what you want to do?") = True Then
            Call PrintRenewals(intYear)
        End If
    End Sub

    '*** Print renewals based on filter selection(s)
    Private Sub PrintRenewals(ByVal intYR As Integer)

        Me.Cursor = Cursors.WaitCursor
        ' dim a DataReader with the same records as our grid

        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        Dim objCmd As New System.Data.SqlClient.SqlCommand("GetRenewalPermitsReport " + intYR.ToString, objConn)

        Me.Cursor = Cursors.Default
        ' Now print using crystal reports (data source is getresult function, same as list grid)
        Dim objViewer As CrystalViewer = Nothing
        Dim objReport As RenewalPermit3 = Nothing
        'Dim dsResultList As DataSetReports.getRenewalPermitsReportDataTable
        Dim dsResultList As DataTable
        Dim dsResult2 As DataSetReports.getRenewalPermitsDetailSubReportDataTable
        Dim dsResultListAdapter As DataSetReportsTableAdapters.getRenewalPermitsReportTableAdapter
        Dim dsResult2Adapter As DataSetReportsTableAdapters.getRenewalPermitsDetailSubReportTableAdapter
        'Try
        objViewer = New CrystalViewer
        objReport = New RenewalPermit3
        dsResultListAdapter = New DataSetReportsTableAdapters.getRenewalPermitsReportTableAdapter
        dsResult2Adapter = New DataSetReportsTableAdapters.getRenewalPermitsDetailSubReportTableAdapter
        'dsResultList = dsResultListAdapter.GetData(Convert.ToInt32(Me.ComboYear.Text))
        '*** Two following lines rem'd out by MDickie 1/5/2010
        'dsResultList = DNRUtil.GetRenewalPermitsReportTable(Convert.ToInt32(Me.ComboYear.Text))
        'dsResult2 = dsResult2Adapter.GetData(Convert.ToInt32(Me.ComboYear.Text))
        '*** two above lines above replaced by MDickie 1/5/2010 to not use combobox: comboyear 
        dsResultList = DNRUtil.GetRenewalPermitsReportTable(intYR)
        dsResult2 = dsResult2Adapter.GetData(intYR, -1)

        'dsResult2 = New System.Data.DataSet
        'dsResultList = DNRUtil.GetDataset("SELECT * FROM vwPermitRenewalReport WHERE " & GetRenewPrintSQL(intYR), DNRUtil.DNRConn)
        'dsResult2 = DNRUtil.GetDataset("SELECT * FROM tblRegularPermitDetail ", DNRUtil.DNRConn)
        'objReport.SetDataSource(CType(dsResultList, System.Data.DataTable))
        objReport.SetDataSource(dsResultList)
        objReport.Subreports.Item(0).SetDataSource(CType(dsResult2, System.Data.DataTable))
        objReport.Subreports.Item(1).SetDataSource(CType(dsResult2, System.Data.DataTable))
        objViewer.CrystalReportViewer1.ReportSource = objReport
        'objViewer.CrystalReportViewer1.DisplayGroupTree = False
        objViewer.Show()
        'Catch ex As Exception
        'Call DNRUtil.ErrorLogger(ex, True)
        'Finally
        objViewer = Nothing
        objReport = Nothing
        dsResultList = Nothing
        'End Try


        '' Now print using crystal reports (data source is getresult function, same as list grid)
        'Dim objViewer As CrystalViewer = Nothing
        'Dim objReport As RenewalPermit = Nothing
        'Dim dsResultList As System.Data.DataSet = Nothing
        'Try
        '    objViewer = New CrystalViewer
        '    objReport = New RenewalPermit
        '    dsResultList = New System.Data.DataSet
        '    dsResultList = DNRUtil.GetDataset("SELECT * FROM vwPermitRenewalReport WHERE " & GetRenewPrintSQL(intYR), DNRUtil.DNRConn)
        '    objReport.SetDataSource(dsResultList.Tables(0))

        '    objViewer.CrystalReportViewer1.ReportSource = objReport
        '    objViewer.CrystalReportViewer1.DisplayGroupTree = False
        '    objViewer.Show()
        'Catch ex As Exception
        '    Call DNRUtil.ErrorLogger(ex, True)
        'Finally
        '    objViewer = Nothing
        '    objReport = Nothing
        '    dsResultList = Nothing
        'End Try

    End Sub

    '*** Print the Certificate of Deposit Report
    Private Sub CDReportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CDReportButton.Click
        Dim strCDNumber As String = ""
        Dim strCDFY As String = Year(Date.Now()).ToString.Trim
        If Month(Date.Now()) > 6 Then
            strCDFY = CType(Year(Date.Now()) + 1, String).Trim
        End If
        'Get the CD Number from the user
        strCDNumber = InputBox("Please enter a CD Number for today's Payments: ", "CD Number", "")
        strCDNumber = Microsoft.VisualBasic.Left(strCDNumber, 10)
        If Microsoft.VisualBasic.Len(strCDNumber) < 1 Then
            Exit Sub
        End If
        'Get the Fiscal Year
        strCDFY = InputBox("Please enter a Fiscal Year for these Payments to be charged to: ", "Fiscal Year", strCDFY)
        Dim dsCD As New DataSet
        Try
            dsCD = DNRUtil.GetDataset("SELECT * FROM tblPayment WHERE CD = '" + strCDNumber.Trim + "' " _
                    + "AND CDFiscalYear = '" + strCDFY + "' ", DNRUtil.DNRConn)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
        If dsCD.Tables(0).Rows.Count > 0 Then
            MessageBox.Show("CD Number " + strCDNumber + " has already been used!  No further action taken. ", "Duplicate CD", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            dsCD.Dispose()
            Exit Sub
        End If
        'if the CD Number / FY combo hasn't been used, update the payments 
        Dim connCD As System.Data.SqlClient.SqlConnection = Nothing
        Dim cmdCD As System.Data.SqlClient.SqlCommand = Nothing
        Try
            connCD = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            cmdCD = New System.Data.SqlClient.SqlCommand("UPDATE tblPayment SET CD = '" + strCDNumber + "',  " _
                    + "CDFiscalYear = '" + strCDFY + "' WHERE (CD IS NULL OR CD = '')", connCD)
            connCD.Open()
            cmdCD.ExecuteNonQuery()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            cmdCD = Nothing
            connCD = Nothing
        End Try

        Dim objReport As CDReprint = Nothing
        Dim xArrayList As ArrayList = Nothing
        Dim xPDiscreteVal As CrystalDecisions.Shared.ParameterDiscreteValue = Nothing
        Dim xParamVal As CrystalDecisions.Shared.ParameterValues = Nothing
        Dim xPFieldDefs As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinitions = Nothing
        Dim xPFieldDef As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinition = Nothing
        Dim objViewer As CrystalViewer = Nothing
        Try
            ' intantiate the report we want to invoke
            objReport = New CDReprint
            ' create an arraylist to hold our paramater values(s) (remember to convert values to object type)
            xArrayList = New ArrayList
            xArrayList.Add(CType(strCDNumber.Trim, Object))
            ' create the crystal parameterdiscretevalue object to house info about the paramater 
            xPDiscreteVal = New CrystalDecisions.Shared.ParameterDiscreteValue
            xPDiscreteVal.Value = xArrayList(0).ToString
            ' create the crystal parameter values collection and add the parameterdiscretevalue we just created 
            xParamVal = New CrystalDecisions.Shared.ParameterValues
            xParamVal.Add(xPDiscreteVal)
            ' create the crystal field definitions(s) and apply the values to them 
            xPFieldDefs = objReport.DataDefinition.ParameterFields
            xPFieldDef = xPFieldDefs(0)
            xPFieldDef.ApplyCurrentValues(xParamVal)
            ' instantiate the viewer, set the reportsource to our report object and show it 
            objViewer = New CrystalViewer
            objViewer.CrystalReportViewer1.ReportSource = objReport
            'objViewer.CrystalReportViewer1.DisplayGroupTree = False
            objViewer.Show()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objReport = Nothing
            xArrayList = Nothing
            xPDiscreteVal = Nothing
            xParamVal = Nothing
            xPFieldDefs = Nothing
            xPFieldDef = Nothing
            objViewer = Nothing
        End Try
    End Sub

    Private Sub AddPropertyButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddPropertyButton.Click
        DNRUtil.PropertyKey = -1
        DCLPEdit.WindowState = Me.WindowState
        DCLPEdit.NewPropertyLabel.Visible = True
        DCLPEdit.ShowDialog()
    End Sub

    Private Sub RefreshCombos()
        Me.ComboLakeSection.DataSource = Nothing
        Me.ComboOrganization.DataSource = Nothing
        Me.ComboOwner.DataSource = Nothing
        Me.ComboPermit.DataSource = Nothing
        Me.ComboStreet.DataSource = Nothing
        Me.ComboSubDivision.DataSource = Nothing
        Me.ComboYear.DataSource = Nothing
        Me.ComboLakeSection.Items.Clear()
        Me.ComboOrganization.Items.Clear()
        Me.ComboOwner.Items.Clear()
        Me.ComboPermit.Items.Clear()
        Me.ComboStreet.Items.Clear()
        Me.ComboSubDivision.Items.Clear()
        Me.ComboYear.Items.Clear()
        DNRUtil.IsLoading = True
        Call FillPermitCtrl()
        Call FillOwnerCtrl()
        Call FillStreetCtrl()
        Call FillLakeSectionCtrl()
        Call FillOrganizationCtrl()
        Call FillSubDivision()
        Call FillYearCtrl()
        DNRUtil.IsLoading = False
        Me.ComboPermit.Visible = True
        Me.ComboOwner.Visible = True
        Me.ComboStreet.Visible = True
        Me.ComboLakeSection.Visible = True
        Me.ComboOrganization.Visible = True
        Me.ComboSubDivision.Visible = True
        Me.ComboYear.Visible = True
        Call FillResult()
        Me.RenewalButton.Text = "Create " + Year(Date.Now()).ToString.Trim + " Permits"
        Me.PrintRenewalButton.Text = "Print " + Year(Date.Now()).ToString.Trim + " Renewals"
        Me.txtJump2Invoice.Focus()
    End Sub

End Class

