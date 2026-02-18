Public Class DCLPEdit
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
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtHouseName As System.Windows.Forms.TextBox
    Friend WithEvents txtSubDivision As System.Windows.Forms.TextBox
    Friend WithEvents txtAddress As System.Windows.Forms.TextBox
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents CheckBoxBackLot As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBoxLakeFront As System.Windows.Forms.CheckBox
    Friend WithEvents txtParcel As System.Windows.Forms.TextBox
    Friend WithEvents txtMapNumber As System.Windows.Forms.TextBox
    Friend WithEvents txtLiberFolio As System.Windows.Forms.TextBox
    Friend WithEvents txtLotNumber As System.Windows.Forms.TextBox
    Friend WithEvents txtLakeSection As System.Windows.Forms.TextBox
    Friend WithEvents ButtonCancel As System.Windows.Forms.Button
    Friend WithEvents ButtonSave As System.Windows.Forms.Button
    Friend WithEvents txtLakeFrontFootage As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Public WithEvents PermitTree As System.Windows.Forms.TreeView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents PropertyPanel As System.Windows.Forms.Panel
    Friend WithEvents AddCustomerButton As System.Windows.Forms.Button
    Friend WithEvents AddPermitButton As System.Windows.Forms.Button
    Friend WithEvents AddSpecPermButton As System.Windows.Forms.Button
    Friend WithEvents EditViolationsButton As System.Windows.Forms.Button
    Friend WithEvents EditSurveyButton As System.Windows.Forms.Button
    Friend WithEvents EditSelectionButton As System.Windows.Forms.Button
    Friend WithEvents AnchorPanel As System.Windows.Forms.Panel
    Friend WithEvents MaskedTxtPhone As System.Windows.Forms.MaskedTextBox
    Friend WithEvents NewPropertyLabel As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DCLPEdit))
        Me.PropertyPanel = New System.Windows.Forms.Panel()
        Me.MaskedTxtPhone = New System.Windows.Forms.MaskedTextBox()
        Me.NewPropertyLabel = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtLakeFrontFootage = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ButtonCancel = New System.Windows.Forms.Button()
        Me.ButtonSave = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.CheckBoxBackLot = New System.Windows.Forms.CheckBox()
        Me.CheckBoxLakeFront = New System.Windows.Forms.CheckBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtParcel = New System.Windows.Forms.TextBox()
        Me.txtMapNumber = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtLiberFolio = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtLotNumber = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtLakeSection = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtHouseName = New System.Windows.Forms.TextBox()
        Me.txtSubDivision = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.PermitTree = New System.Windows.Forms.TreeView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.AddCustomerButton = New System.Windows.Forms.Button()
        Me.AddPermitButton = New System.Windows.Forms.Button()
        Me.AddSpecPermButton = New System.Windows.Forms.Button()
        Me.EditViolationsButton = New System.Windows.Forms.Button()
        Me.EditSurveyButton = New System.Windows.Forms.Button()
        Me.EditSelectionButton = New System.Windows.Forms.Button()
        Me.AnchorPanel = New System.Windows.Forms.Panel()
        Me.PropertyPanel.SuspendLayout()
        Me.AnchorPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'PropertyPanel
        '
        Me.PropertyPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PropertyPanel.BackColor = System.Drawing.Color.LightSteelBlue
        Me.PropertyPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PropertyPanel.Controls.Add(Me.MaskedTxtPhone)
        Me.PropertyPanel.Controls.Add(Me.NewPropertyLabel)
        Me.PropertyPanel.Controls.Add(Me.Label24)
        Me.PropertyPanel.Controls.Add(Me.txtLakeFrontFootage)
        Me.PropertyPanel.Controls.Add(Me.Label4)
        Me.PropertyPanel.Controls.Add(Me.ButtonCancel)
        Me.PropertyPanel.Controls.Add(Me.ButtonSave)
        Me.PropertyPanel.Controls.Add(Me.Label14)
        Me.PropertyPanel.Controls.Add(Me.txtDescription)
        Me.PropertyPanel.Controls.Add(Me.CheckBoxBackLot)
        Me.PropertyPanel.Controls.Add(Me.CheckBoxLakeFront)
        Me.PropertyPanel.Controls.Add(Me.Label13)
        Me.PropertyPanel.Controls.Add(Me.Label12)
        Me.PropertyPanel.Controls.Add(Me.txtParcel)
        Me.PropertyPanel.Controls.Add(Me.txtMapNumber)
        Me.PropertyPanel.Controls.Add(Me.Label11)
        Me.PropertyPanel.Controls.Add(Me.txtLiberFolio)
        Me.PropertyPanel.Controls.Add(Me.Label10)
        Me.PropertyPanel.Controls.Add(Me.txtLotNumber)
        Me.PropertyPanel.Controls.Add(Me.Label9)
        Me.PropertyPanel.Controls.Add(Me.Label8)
        Me.PropertyPanel.Controls.Add(Me.txtLakeSection)
        Me.PropertyPanel.Controls.Add(Me.Label7)
        Me.PropertyPanel.Controls.Add(Me.Label6)
        Me.PropertyPanel.Controls.Add(Me.Label5)
        Me.PropertyPanel.Controls.Add(Me.txtHouseName)
        Me.PropertyPanel.Controls.Add(Me.txtSubDivision)
        Me.PropertyPanel.Controls.Add(Me.txtAddress)
        Me.PropertyPanel.Location = New System.Drawing.Point(8, 12)
        Me.PropertyPanel.Name = "PropertyPanel"
        Me.PropertyPanel.Size = New System.Drawing.Size(675, 171)
        Me.PropertyPanel.TabIndex = 7
        '
        'MaskedTxtPhone
        '
        Me.MaskedTxtPhone.Location = New System.Drawing.Point(382, 8)
        Me.MaskedTxtPhone.Mask = "(999) 000-0000"
        Me.MaskedTxtPhone.Name = "MaskedTxtPhone"
        Me.MaskedTxtPhone.Size = New System.Drawing.Size(100, 20)
        Me.MaskedTxtPhone.TabIndex = 31
        '
        'NewPropertyLabel
        '
        Me.NewPropertyLabel.AutoSize = True
        Me.NewPropertyLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewPropertyLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.NewPropertyLabel.Location = New System.Drawing.Point(8, 6)
        Me.NewPropertyLabel.Name = "NewPropertyLabel"
        Me.NewPropertyLabel.Size = New System.Drawing.Size(83, 13)
        Me.NewPropertyLabel.TabIndex = 30
        Me.NewPropertyLabel.Text = "New Property"
        Me.NewPropertyLabel.Visible = False
        '
        'Label24
        '
        Me.Label24.Location = New System.Drawing.Point(264, 128)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(112, 16)
        Me.Label24.TabIndex = 29
        Me.Label24.Text = "Lake Front Footage:"
        Me.Label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtLakeFrontFootage
        '
        Me.txtLakeFrontFootage.Location = New System.Drawing.Point(384, 128)
        Me.txtLakeFrontFootage.Name = "txtLakeFrontFootage"
        Me.txtLakeFrontFootage.Size = New System.Drawing.Size(96, 20)
        Me.txtLakeFrontFootage.TabIndex = 10
        Me.txtLakeFrontFootage.Text = "txtLakeFrontFootage"
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Navy
        Me.Label4.Location = New System.Drawing.Point(112, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 24)
        Me.Label4.TabIndex = 27
        Me.Label4.Text = "Lake Property:  "
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ButtonCancel
        '
        Me.ButtonCancel.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCancel.Location = New System.Drawing.Point(600, 128)
        Me.ButtonCancel.Name = "ButtonCancel"
        Me.ButtonCancel.Size = New System.Drawing.Size(72, 24)
        Me.ButtonCancel.TabIndex = 13
        Me.ButtonCancel.Text = "Close"
        Me.ToolTip1.SetToolTip(Me.ButtonCancel, "Close the Edit Window")
        Me.ButtonCancel.UseVisualStyleBackColor = False
        '
        'ButtonSave
        '
        Me.ButtonSave.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonSave.Location = New System.Drawing.Point(520, 128)
        Me.ButtonSave.Name = "ButtonSave"
        Me.ButtonSave.Size = New System.Drawing.Size(72, 24)
        Me.ButtonSave.TabIndex = 12
        Me.ButtonSave.Text = "Save"
        Me.ToolTip1.SetToolTip(Me.ButtonSave, "Save Property changes")
        Me.ButtonSave.UseVisualStyleBackColor = False
        '
        'Label14
        '
        Me.Label14.Location = New System.Drawing.Point(520, 8)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(152, 16)
        Me.Label14.TabIndex = 24
        Me.Label14.Text = "Back Lot Description:"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(520, 24)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(152, 96)
        Me.txtDescription.TabIndex = 11
        Me.txtDescription.Text = "txtDescription"
        '
        'CheckBoxBackLot
        '
        Me.CheckBoxBackLot.Location = New System.Drawing.Point(176, 128)
        Me.CheckBoxBackLot.Name = "CheckBoxBackLot"
        Me.CheckBoxBackLot.Size = New System.Drawing.Size(88, 16)
        Me.CheckBoxBackLot.TabIndex = 22
        Me.CheckBoxBackLot.Text = "Back Lot?"
        '
        'CheckBoxLakeFront
        '
        Me.CheckBoxLakeFront.Location = New System.Drawing.Point(88, 128)
        Me.CheckBoxLakeFront.Name = "CheckBoxLakeFront"
        Me.CheckBoxLakeFront.Size = New System.Drawing.Size(88, 16)
        Me.CheckBoxLakeFront.TabIndex = 21
        Me.CheckBoxLakeFront.Text = "Lake Front?"
        '
        'Label13
        '
        Me.Label13.Location = New System.Drawing.Point(312, 104)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(64, 16)
        Me.Label13.TabIndex = 20
        Me.Label13.Text = "Parcel:"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label12
        '
        Me.Label12.Location = New System.Drawing.Point(312, 80)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(64, 16)
        Me.Label12.TabIndex = 19
        Me.Label12.Text = "Map #:"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtParcel
        '
        Me.txtParcel.Location = New System.Drawing.Point(384, 104)
        Me.txtParcel.MaxLength = 10
        Me.txtParcel.Name = "txtParcel"
        Me.txtParcel.Size = New System.Drawing.Size(96, 20)
        Me.txtParcel.TabIndex = 9
        Me.txtParcel.Text = "txtParcel"
        '
        'txtMapNumber
        '
        Me.txtMapNumber.Location = New System.Drawing.Point(384, 80)
        Me.txtMapNumber.MaxLength = 10
        Me.txtMapNumber.Name = "txtMapNumber"
        Me.txtMapNumber.Size = New System.Drawing.Size(96, 20)
        Me.txtMapNumber.TabIndex = 8
        Me.txtMapNumber.Text = "txtMapNumber"
        '
        'Label11
        '
        Me.Label11.Location = New System.Drawing.Point(312, 56)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 16)
        Me.Label11.TabIndex = 16
        Me.Label11.Text = "Liber Folio:"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtLiberFolio
        '
        Me.txtLiberFolio.Location = New System.Drawing.Point(384, 56)
        Me.txtLiberFolio.MaxLength = 10
        Me.txtLiberFolio.Name = "txtLiberFolio"
        Me.txtLiberFolio.Size = New System.Drawing.Size(96, 20)
        Me.txtLiberFolio.TabIndex = 7
        Me.txtLiberFolio.Text = "txtLiberFolio"
        '
        'Label10
        '
        Me.Label10.Location = New System.Drawing.Point(328, 32)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(48, 16)
        Me.Label10.TabIndex = 14
        Me.Label10.Text = "Lot #:"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtLotNumber
        '
        Me.txtLotNumber.Location = New System.Drawing.Point(384, 32)
        Me.txtLotNumber.MaxLength = 10
        Me.txtLotNumber.Name = "txtLotNumber"
        Me.txtLotNumber.Size = New System.Drawing.Size(96, 20)
        Me.txtLotNumber.TabIndex = 6
        Me.txtLotNumber.Text = "txtLotNumber"
        '
        'Label9
        '
        Me.Label9.Location = New System.Drawing.Point(328, 8)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(48, 16)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "Phone:"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.Location = New System.Drawing.Point(0, 96)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 16)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Lake Section:"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtLakeSection
        '
        Me.txtLakeSection.Location = New System.Drawing.Point(88, 96)
        Me.txtLakeSection.MaxLength = 30
        Me.txtLakeSection.Name = "txtLakeSection"
        Me.txtLakeSection.Size = New System.Drawing.Size(176, 20)
        Me.txtLakeSection.TabIndex = 4
        Me.txtLakeSection.Text = "txtLakeSection"
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(0, 72)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(80, 16)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Buydown:"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.Location = New System.Drawing.Point(8, 48)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 16)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Sub Division:"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label5
        '
        Me.Label5.Location = New System.Drawing.Point(8, 24)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 16)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Address:"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtHouseName
        '
        Me.txtHouseName.Location = New System.Drawing.Point(88, 72)
        Me.txtHouseName.MaxLength = 30
        Me.txtHouseName.Name = "txtHouseName"
        Me.txtHouseName.Size = New System.Drawing.Size(176, 20)
        Me.txtHouseName.TabIndex = 3
        Me.txtHouseName.Text = "txtHouseName"
        '
        'txtSubDivision
        '
        Me.txtSubDivision.Location = New System.Drawing.Point(88, 48)
        Me.txtSubDivision.MaxLength = 30
        Me.txtSubDivision.Name = "txtSubDivision"
        Me.txtSubDivision.Size = New System.Drawing.Size(176, 20)
        Me.txtSubDivision.TabIndex = 2
        Me.txtSubDivision.Text = "txtSubDivision"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(88, 24)
        Me.txtAddress.MaxLength = 30
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(176, 20)
        Me.txtAddress.TabIndex = 1
        Me.txtAddress.Text = "txtAddress"
        '
        'PermitTree
        '
        Me.PermitTree.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PermitTree.BackColor = System.Drawing.SystemColors.ControlText
        Me.PermitTree.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PermitTree.ForeColor = System.Drawing.Color.White
        Me.PermitTree.FullRowSelect = True
        Me.PermitTree.HideSelection = False
        Me.PermitTree.HotTracking = True
        Me.PermitTree.Location = New System.Drawing.Point(8, 220)
        Me.PermitTree.Name = "PermitTree"
        Me.PermitTree.Size = New System.Drawing.Size(152, 203)
        Me.PermitTree.TabIndex = 14
        Me.ToolTip1.SetToolTip(Me.PermitTree, "Click on an item in this list to edit the detail")
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlText
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.LightBlue
        Me.Label1.Location = New System.Drawing.Point(8, 417)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(152, 16)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "* - Customer(s)"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlText
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Thistle
        Me.Label2.Location = New System.Drawing.Point(8, 433)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(152, 16)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "* -  Regular Permit(s)"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlText
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.LemonChiffon
        Me.Label3.Location = New System.Drawing.Point(8, 449)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(152, 16)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "* -  Special Permit(s)"
        '
        'Label41
        '
        Me.Label41.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.Location = New System.Drawing.Point(8, 201)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(152, 16)
        Me.Label41.TabIndex = 12
        Me.Label41.Text = "Select a Record: "
        '
        'AddCustomerButton
        '
        Me.AddCustomerButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.AddCustomerButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddCustomerButton.ForeColor = System.Drawing.SystemColors.ControlText
        Me.AddCustomerButton.Location = New System.Drawing.Point(23, 53)
        Me.AddCustomerButton.Name = "AddCustomerButton"
        Me.AddCustomerButton.Size = New System.Drawing.Size(161, 29)
        Me.AddCustomerButton.TabIndex = 15
        Me.AddCustomerButton.Text = "Associate a Customer"
        Me.ToolTip1.SetToolTip(Me.AddCustomerButton, "Associate a customer to the property ")
        Me.AddCustomerButton.UseVisualStyleBackColor = False
        '
        'AddPermitButton
        '
        Me.AddPermitButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.AddPermitButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddPermitButton.ForeColor = System.Drawing.SystemColors.ControlText
        Me.AddPermitButton.Location = New System.Drawing.Point(23, 88)
        Me.AddPermitButton.Name = "AddPermitButton"
        Me.AddPermitButton.Size = New System.Drawing.Size(161, 29)
        Me.AddPermitButton.TabIndex = 16
        Me.AddPermitButton.Text = "Add a New Permit"
        Me.ToolTip1.SetToolTip(Me.AddPermitButton, "Add a regular permit to the system")
        Me.AddPermitButton.UseVisualStyleBackColor = False
        '
        'AddSpecPermButton
        '
        Me.AddSpecPermButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.AddSpecPermButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddSpecPermButton.ForeColor = System.Drawing.SystemColors.ControlText
        Me.AddSpecPermButton.Location = New System.Drawing.Point(23, 123)
        Me.AddSpecPermButton.Name = "AddSpecPermButton"
        Me.AddSpecPermButton.Size = New System.Drawing.Size(161, 29)
        Me.AddSpecPermButton.TabIndex = 17
        Me.AddSpecPermButton.Text = "Add a Special Permit"
        Me.ToolTip1.SetToolTip(Me.AddSpecPermButton, "Add a special permit to the system")
        Me.AddSpecPermButton.UseVisualStyleBackColor = False
        '
        'EditViolationsButton
        '
        Me.EditViolationsButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.EditViolationsButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EditViolationsButton.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EditViolationsButton.Location = New System.Drawing.Point(23, 158)
        Me.EditViolationsButton.Name = "EditViolationsButton"
        Me.EditViolationsButton.Size = New System.Drawing.Size(161, 29)
        Me.EditViolationsButton.TabIndex = 18
        Me.EditViolationsButton.Text = "Edit Violations"
        Me.ToolTip1.SetToolTip(Me.EditViolationsButton, "Open the violations edit window")
        Me.EditViolationsButton.UseVisualStyleBackColor = False
        '
        'EditSurveyButton
        '
        Me.EditSurveyButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.EditSurveyButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EditSurveyButton.ForeColor = System.Drawing.Color.Black
        Me.EditSurveyButton.Location = New System.Drawing.Point(23, 193)
        Me.EditSurveyButton.Name = "EditSurveyButton"
        Me.EditSurveyButton.Size = New System.Drawing.Size(161, 29)
        Me.EditSurveyButton.TabIndex = 19
        Me.EditSurveyButton.Text = "Edit Surveys"
        Me.ToolTip1.SetToolTip(Me.EditSurveyButton, "Open the surveys edit window")
        Me.EditSurveyButton.UseVisualStyleBackColor = False
        '
        'EditSelectionButton
        '
        Me.EditSelectionButton.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.EditSelectionButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EditSelectionButton.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EditSelectionButton.Location = New System.Drawing.Point(23, 18)
        Me.EditSelectionButton.Name = "EditSelectionButton"
        Me.EditSelectionButton.Size = New System.Drawing.Size(161, 29)
        Me.EditSelectionButton.TabIndex = 20
        Me.EditSelectionButton.Text = "Edit Current Selection"
        Me.ToolTip1.SetToolTip(Me.EditSelectionButton, "Edit the selected list item ")
        Me.EditSelectionButton.UseVisualStyleBackColor = False
        '
        'AnchorPanel
        '
        Me.AnchorPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.AnchorPanel.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.AnchorPanel.Controls.Add(Me.EditSelectionButton)
        Me.AnchorPanel.Controls.Add(Me.EditSurveyButton)
        Me.AnchorPanel.Controls.Add(Me.EditViolationsButton)
        Me.AnchorPanel.Controls.Add(Me.AddSpecPermButton)
        Me.AnchorPanel.Controls.Add(Me.AddPermitButton)
        Me.AnchorPanel.Controls.Add(Me.AddCustomerButton)
        Me.AnchorPanel.Location = New System.Drawing.Point(173, 201)
        Me.AnchorPanel.Name = "AnchorPanel"
        Me.AnchorPanel.Size = New System.Drawing.Size(213, 264)
        Me.AnchorPanel.TabIndex = 22
        '
        'DCLPEdit
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(707, 470)
        Me.Controls.Add(Me.AnchorPanel)
        Me.Controls.Add(Me.Label41)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PermitTree)
        Me.Controls.Add(Me.PropertyPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "DCLPEdit"
        Me.Text = "DCL Permit Edit Window"
        Me.TopMost = True
        Me.PropertyPanel.ResumeLayout(False)
        Me.PropertyPanel.PerformLayout()
        Me.AnchorPanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Public strNodePath As String = ""
    Private blnMadeChanges As Boolean = False

    Private Sub DCLPEdit_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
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
    End Sub


    '*** Edit form on-load event.  Initialize tabs and fill treeviews and combos
    Private Sub DCLPEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'use isloading variable to surpress certain events while loading to improve performance
        DNRUtil.IsLoading = True
        Call FillPropertyRecord()
        Call FillTree()
        DNRUtil.IsLoading = False
        Me.EditSelectionButton.Enabled = False
        Me.AddPermitButton.Enabled = False
        Me.AddSpecPermButton.Enabled = False
        Me.EditSurveyButton.Enabled = False
        Me.EditViolationsButton.Enabled = False
        If DNRUtil.PropertyKey = -1 Then
            Me.PermitTree.Enabled = False
            Call BlankPropertyData()
        End If
        blnMadeChanges = False
        If NewPropertyLabel.Visible = True Then
            Me.ButtonCancel.Text = "Cancel"
        Else
            Me.ButtonCancel.Text = "Close"
        End If
        '        Call GetPrimaryCust()
    End Sub

    Private Sub GetPrimaryCust()
        Dim xNode As TreeNode
        For Each xNode In Me.PermitTree.Nodes
            If xNode.ForeColor = Color.LightBlue Then
                Me.PermitTree.SelectedNode = xNode
                Exit Sub
            End If
        Next
    End Sub

    'Populate the main tree view control with customers --> regpermits -->  specpermits
    Private Sub FillTree()
        Me.PermitTree.SuspendLayout()
        Me.PermitTree.Nodes.Clear()
        Dim xCount As Integer = 0, xColumn As Integer = 0, xParent As Integer = -1
        Dim drTree1 As System.Data.SqlClient.SqlDataReader = Nothing
        Dim conTree As System.Data.SqlClient.SqlConnection = Nothing
        Dim comTree As System.Data.SqlClient.SqlCommand = Nothing
        Dim xNode1 As Windows.Forms.TreeNode = Nothing
        Dim xNode1a As Windows.Forms.TreeNode = Nothing
        Dim xNode2 As Windows.Forms.TreeNode = Nothing
        Dim xNode3 As Windows.Forms.TreeNode = Nothing
        Dim xNodePermYear As Windows.Forms.TreeNode = Nothing
        Dim drTree2 As System.Data.SqlClient.SqlDataReader = Nothing
        Dim conTree2 As System.Data.SqlClient.SqlConnection = Nothing
        Dim comTree2 As System.Data.SqlClient.SqlCommand = Nothing
        Dim drTreePermYear As System.Data.SqlClient.SqlDataReader = Nothing
        Dim conTreePermYear As System.Data.SqlClient.SqlConnection = Nothing
        Dim comTreePermYear As System.Data.SqlClient.SqlCommand = Nothing
        Dim drTree3 As System.Data.SqlClient.SqlDataReader = Nothing
        Dim conTree3 As System.Data.SqlClient.SqlConnection = Nothing
        Dim comTree3 As System.Data.SqlClient.SqlCommand = Nothing
        Dim intCount As Integer = 1
        Try
            conTree = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            comTree = New System.Data.SqlClient.SqlCommand("SELECT DISTINCT Customer, " _
                    & "CustKey, OwnerRoleType FROM vwCustPermitTree WHERE PropKey = " _
                    & DNRUtil.PropertyKey & " ", conTree)
            conTree.Open()
            drTree1 = comTree.ExecuteReader
            Me.PermitTree.Nodes.Add("Customers / Permits")
            Me.PermitTree.Nodes(0).Tag = "-1"
            Me.PermitTree.Nodes(0).ForeColor = Color.LightGray
            While drTree1.Read
                If drTree1.Item("OwnerRoleType").ToString.Trim = "P" Or intCount = 1 Then
                    xNode1 = New TreeNode(drTree1.Item(0))
                    xNode1.Tag = drTree1.Item(1)
                    xNode1.ForeColor = Color.LightBlue
                    intCount = intCount + 1
                Else
                    xNode1a = New TreeNode(drTree1.Item(0))
                    xNode1a.Tag = drTree1.Item(1)
                    xNode1a.ForeColor = Color.LightBlue
                End If
                conTree2 = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
                comTree2 = New System.Data.SqlClient.SqlCommand("SELECT DISTINCT RegularPermitNumber, " _
                        & "PermitKey FROM vwCustPermitTree WHERE PropKey = " _
                        & DNRUtil.PropertyKey & " AND CustKey = " & drTree1.Item(1) _
                        & " AND RegularPermitKey IS NOT NULL", conTree2)
                conTree2.Open()
                drTree2 = comTree2.ExecuteReader
                While drTree2.Read
                    xNode2 = New TreeNode(drTree2.Item(0))
                    xNode2.Tag = drTree2.Item(1)
                    xNode2.ForeColor = Color.Thistle
                    'Start of new Regular Permit year section
                    conTreePermYear = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
                    comTreePermYear = New System.Data.SqlClient.SqlCommand("SELECT RegularPermitKey, " _
                            & "RegularPermitYear FROM tblRegularPermit WHERE PermitKey = " _
                            & drTree2.Item(1), conTreePermYear)
                    conTreePermYear.Open()
                    drTreePermYear = comTreePermYear.ExecuteReader
                    While drTreePermYear.Read
                        xNodePermYear = New TreeNode(drTreePermYear.Item(1))
                        xNodePermYear.Tag = drTreePermYear.Item(0)
                        xNodePermYear.ForeColor = Color.Thistle
                        xNode2.Nodes.Add(xNodePermYear)
                    End While
                    conTreePermYear.Close()
                    drTreePermYear.Close()
                    ' End of new regular permit year section
                    conTree3 = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
                    comTree3 = New System.Data.SqlClient.SqlCommand("SELECT SpecialPermitNumber, " _
                            & "SpecialPermitKey FROM tblSpecialPermit " _
                            & "WHERE PermitKey = " & drTree2.Item(1), conTree3)
                    conTree3.Open()
                    drTree3 = comTree3.ExecuteReader
                    While drTree3.Read
                        xNode3 = New TreeNode(drTree3.Item(0))
                        xNode3.Tag = drTree3.Item(1)
                        xNode3.ForeColor = Color.LemonChiffon
                        xNode2.Nodes.Add(xNode3)
                    End While
                    Try
                        xNode1.Nodes.Add(xNode2)
                    Catch ex As Exception
                        xNode1a.Nodes.Add(xNode2)
                    End Try
                    conTree3.Close()
                    drTree3.Close()
                End While
                conTree2.Close()
                drTree2.Close()
                If xNode1a Is Nothing Then
                    Me.PermitTree.Nodes.Add(xNode1)
                Else
                    Try
                        xNode1.Nodes.Add(xNode1a)
                    Catch ex As Exception
                        Call DNRUtil.ErrorLogger(ex, False, DNRUtil.TRACE_SWITCH.TraceWarning, TraceCategory.WARNING)
                        Try
                            Me.PermitTree.Nodes.Add(xNode1a)
                        Catch ex2 As Exception
                            Call DNRUtil.ErrorLogger(ex, False, DNRUtil.TRACE_SWITCH.TraceWarning, TraceCategory.WARNING)
                        End Try
                    End Try
                End If
            End While
        Catch ex As Exception
            DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            drTree1 = Nothing
            conTree = Nothing
            comTree = Nothing
            xNode1 = Nothing
            xNode1a = Nothing
            xNode2 = Nothing
            xNode3 = Nothing
            xNodePermYear = Nothing
            drTree2 = Nothing
            conTree2 = Nothing
            comTree2 = Nothing
            drTreePermYear = Nothing
            conTreePermYear = Nothing
            comTreePermYear = Nothing
            drTree3 = Nothing
            conTree3 = Nothing
            comTree3 = Nothing
        End Try
        If Microsoft.VisualBasic.Len(Me.txtAddress.Text.ToString) > 0 Then
            Me.PermitTree.Nodes(0).Text = Me.txtAddress.Text.ToString.ToUpper
        Else
            Me.PermitTree.Nodes(0).Text = "Selected Lake Property".ToString.ToUpper
        End If
        Me.PermitTree.ExpandAll()
        Me.PermitTree.ResumeLayout()
    End Sub

    '*** Copy Property database values to text boxes for editing
    Private Sub FillPropertyRecord()
        If DNRUtil.PropertyKey = -1 Then
            Exit Sub
        End If
        Dim xRow As DataRow = Nothing
        Try
            Try
                xRow = DNRUtil.GetARow("Select * FROM tblProperty WHERE PropKey = " _
                        & DNRUtil.PropertyKey.ToString, DNRUtil.DNRConn)
            Catch ex As Exception
            End Try
            Try
                Me.txtAddress.Text = xRow.Item("PropAddress").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtDescription.Text = xRow.Item("PropBackLotDescription").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtLakeSection.Text = xRow.Item("PropLakeSection").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtHouseName.Text = xRow.Item("PropHouseName").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtLiberFolio.Text = xRow.Item("PropLiberFolio").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtLotNumber.Text = xRow.Item("PropLotNumber").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtMapNumber.Text = xRow.Item("PropMapNumber").ToString
            Catch
                Me.txtMapNumber.Text = ""
            End Try
            Try
                Me.txtParcel.Text = xRow.Item("PropParcelNumber").ToString
            Catch ex As Exception
            End Try
            Try
                Me.MaskedTxtPhone.Text = xRow.Item("PropPhone")
            Catch ex As Exception
            End Try
            Try
                Me.txtSubDivision.Text = xRow.Item("PropSubDivision").ToString
            Catch ex As Exception
            End Try
            Try
                Me.CheckBoxLakeFront.CheckState = IIf(xRow.Item("PropLakeFrontIndicator") = True, CheckState.Checked, CheckState.Unchecked)
            Catch ex As Exception
            End Try
            Try
                Me.CheckBoxBackLot.CheckState = IIf(xRow.Item("PropBackLotIndicator") = True, CheckState.Checked, CheckState.Unchecked)
            Catch ex As Exception
            End Try
            Try
                Me.txtLakeFrontFootage.Text = xRow.Item("PropLakeFrontFootage").ToString
            Catch ex As Exception
            End Try
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            xRow = Nothing
        End Try
    End Sub

    Private Sub BlankPropertyData()
        Me.txtAddress.Text = ""
        Me.txtSubDivision.Text = ""
        Me.txtHouseName.Text = ""
        Me.txtLakeSection.Text = ""
        Me.MaskedTxtPhone.Text = ""
        Me.txtLotNumber.Text = ""
        Me.txtLiberFolio.Text = ""
        Me.txtMapNumber.Text = ""
        Me.txtParcel.Text = ""
        Me.txtLakeFrontFootage.Text = ""
        Me.txtDescription.Text = ""
        Me.CheckBoxLakeFront.Checked = False
        Me.CheckBoxBackLot.Checked = False
    End Sub


    '*** Close the form on exit button click
    Private Sub ButtonCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCancel.Click
        If blnMadeChanges = True Then
            If DNRUtil.YesNo("Do you wish to discard the changes you made and close this form?") = True Then
                Me.Close()
            End If
        Else
            Me.Close()
        End If
    End Sub

    '*** Save Property record
    Private Sub ButtonSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonSave.Click
        If Len(Me.txtAddress.Text.Trim) = 0 Then
            MessageBox.Show("You must provide the Address of the Property so it can be identified later!", "Missing Address", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Me.NewPropertyLabel.Visible = True Then
            Me.NewPropertyLabel.Visible = False
            Dim objProp As DCLData.PropertyData = Nothing
            Try
                objProp = New DCLData.PropertyData()
                objProp.PropAddress = Microsoft.VisualBasic.Left(Me.txtAddress.Text, 30)
                objProp.PropPhone = Me.MaskedTxtPhone.Text.ToString
                objProp.PropSubDivision = Microsoft.VisualBasic.Left(Me.txtSubDivision.Text, 30)
                objProp.PropLakeSection = Microsoft.VisualBasic.Left(Me.txtLakeSection.Text, 30)
                objProp.PropHouseName = Microsoft.VisualBasic.Left(Me.txtHouseName.Text, 30)
                objProp.PropLotNumber = Microsoft.VisualBasic.Left(Me.txtLotNumber.Text, 10)
                objProp.PropLiberFolio = Microsoft.VisualBasic.Left(Me.txtLiberFolio.Text, 10)
                objProp.PropBackLotDescription = Me.txtDescription.Text
                objProp.PropMapNumber = Microsoft.VisualBasic.Left(Me.txtMapNumber.Text, 10)
                objProp.PropParcelNumber = Microsoft.VisualBasic.Left(Me.txtParcel.Text, 10)
                Try
                    objProp.PropLakeFrontFootage = CType(Me.txtLakeFrontFootage.Text, Double)
                Catch ex As Exception
                    objProp.PropLakeFrontFootage = 0
                End Try
                objProp.PropLakeFrontIndicator = Me.CheckBoxLakeFront.CheckState
                objProp.PropBackLotIndicator = Me.CheckBoxBackLot.CheckState
                DNRUtil.PropertyKey = objProp.SaveNewRec
                DNRUtil.PropertyKey = DNRUtil.PropertyKey
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            Finally
                objProp = Nothing
            End Try
        Else
            Dim daProp As System.Data.SqlClient.SqlDataAdapter = Nothing
            Dim dsProp As DataSet = Nothing
            Dim dcProp As System.Data.SqlClient.SqlCommandBuilder = Nothing
            Try
                daProp = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblProperty WHERE PropKey = " & DNRUtil.PropertyKey, DNRUtil.DNRConn)
                dsProp = New DataSet
                dcProp = New System.Data.SqlClient.SqlCommandBuilder(daProp)
                daProp.Fill(dsProp)
                With dsProp.Tables(0).Rows(0)
                    .Item("PropAddress") = Microsoft.VisualBasic.Left(Me.txtAddress.Text, 30)
                    .Item("PropPhone") = Me.MaskedTxtPhone.Text.ToString
                    .Item("PropSubDivision") = Microsoft.VisualBasic.Left(Me.txtSubDivision.Text, 30)
                    .Item("PropLakeSection") = Microsoft.VisualBasic.Left(Me.txtLakeSection.Text, 30)
                    .Item("PropHouseName") = Microsoft.VisualBasic.Left(Me.txtHouseName.Text, 30)
                    .Item("PropLotNumber") = Microsoft.VisualBasic.Left(Me.txtLotNumber.Text, 10)
                    .Item("PropLiberFolio") = Microsoft.VisualBasic.Left(Me.txtLiberFolio.Text, 10)
                    .Item("PropBackLotDescription") = Me.txtDescription.Text
                    .Item("PropMapNumber") = Microsoft.VisualBasic.Left(Me.txtMapNumber.Text, 10)
                    .Item("PropParcelNumber") = Microsoft.VisualBasic.Left(Me.txtParcel.Text, 10)
                    Try
                        .Item("PropLakeFrontFootage") = CType(Me.txtLakeFrontFootage.Text, Double)
                    Catch ex As Exception
                        Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
                        .Item("PropLakeFrontFootage") = 0
                    End Try
                    .Item("PropLakeFrontIndicator") = Me.CheckBoxLakeFront.CheckState
                    .Item("PropBackLotIndicator") = Me.CheckBoxBackLot.CheckState
                    daProp.Update(dsProp)
                End With
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            Finally
                daProp = Nothing
                dcProp = Nothing
                dsProp = Nothing
            End Try
        End If
        MessageBox.Show("Property Record Saved", "Saved", MessageBoxButtons.OK)
        DNRUtil.IsLoading = True
        Call FillPropertyRecord()
        Call FillTree()
        DNRUtil.IsLoading = False
        Me.PermitTree.Enabled = True
        blnMadeChanges = False
    End Sub

    Private Sub txtLakeFrontFootage_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLakeFrontFootage.Validated
        '        Me.txtLakeFrontFootage.Text = DNRUtil.String2Number(Me.txtLakeFrontFootage.Text).ToString
    End Sub

    '*** Main data navigation routine - record selection is based on current node of the tree view
    Private Sub PermitTree_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles PermitTree.AfterSelect
        If DNRUtil.IsLoading = True Then
            Exit Sub
        End If
        DNRUtil.CurrentDataType = ""
        'evaluate the type of node based on it's color
        Select Case e.Node.ForeColor.ToString
            'customer record
            Case Is = "Color [LightBlue]"
                DNRUtil.PermitKey = "-1"
                DNRUtil.RegularPermitKey = "-1"
                DNRUtil.SpecialPermitKey = "-1"
                Dim objOwn As New DCLData.OwnershipData
                objOwn.LoadData(CType(DNRUtil.PropertyKey, Integer), CType(e.Node.Tag, Integer))
                DNRUtil.OwnershipKey = objOwn.OwnKey.ToString
                objOwn = Nothing
                DNRUtil.CustomerKey = e.Node.Tag
                DNRUtil.CurrentDataType = "Customer"
                DNRUtil.PermitType = ""
                Me.EditSelectionButton.Enabled = True
                Me.AddCustomerButton.Enabled = True
                Me.AddPermitButton.Enabled = True
                Me.AddSpecPermButton.Enabled = False
                Me.EditSurveyButton.Enabled = False
                Me.EditViolationsButton.Enabled = False
            Case Is = "Color [Thistle]"
                DNRUtil.CurrentDataType = "Regular Permit"
                DNRUtil.PermitType = "R"
                DNRUtil.CustomerKey = "-1"
                If e.Node.Parent.ForeColor.ToString = "Color [LightBlue]" Then
                    DNRUtil.PermitKey = e.Node.Tag
                    Dim objOwn As New DCLData.OwnershipData
                    objOwn.LoadData(CType(DNRUtil.PropertyKey, Integer), CType(e.Node.Parent.Tag, Integer))
                    DNRUtil.OwnershipKey = objOwn.OwnKey.ToString
                    objOwn = Nothing
                    DNRUtil.CustomerKey = e.Node.Parent.Tag
                    DNRUtil.DockID = e.Node.Text
                    DNRUtil.PermitNumber = e.Node.Text
                    DNRUtil.RegularPermitKey = "-1"
                    Me.EditSelectionButton.Enabled = False
                    Me.EditSurveyButton.Enabled = False
                    Me.EditViolationsButton.Enabled = False
                Else
                    DNRUtil.RegularPermitKey = e.Node.Tag
                    DNRUtil.PermitKey = e.Node.Parent.Tag
                    Dim objOwn As New DCLData.OwnershipData
                    objOwn.LoadData(CType(DNRUtil.PropertyKey, Integer), CType(e.Node.Parent.Parent.Tag, Integer))
                    DNRUtil.OwnershipKey = objOwn.OwnKey.ToString
                    objOwn = Nothing
                    DNRUtil.CustomerKey = e.Node.Parent.Parent.Tag
                    DNRUtil.DockID = e.Node.Parent.Text
                    DNRUtil.PermitNumber = e.Node.Parent.Text
                    Me.EditSelectionButton.Enabled = True
                    Me.EditSurveyButton.Enabled = True
                    Me.EditViolationsButton.Enabled = True
                End If
                Me.AddCustomerButton.Enabled = True
                Me.AddPermitButton.Enabled = True
                Me.AddSpecPermButton.Enabled = True
                'special permit record
            Case Is = "Color [LemonChiffon]"
                DNRUtil.CurrentDataType = "Special Permit"
                DNRUtil.PermitType = "S"
                DNRUtil.SpecialPermitKey = e.Node.Tag
                DNRUtil.PermitKey = e.Node.Parent.Tag
                DNRUtil.DockID = e.Node.Parent.Text
                DNRUtil.PermitNumber = e.Node.Parent.Text
                Dim objOwn As New DCLData.OwnershipData
                objOwn.LoadData(CType(DNRUtil.PropertyKey, Integer), CType(e.Node.Parent.Parent.Tag, Integer))
                DNRUtil.OwnershipKey = objOwn.OwnKey.ToString
                objOwn = Nothing
                DNRUtil.CustomerKey = e.Node.Parent.Parent.Tag
                Me.EditSelectionButton.Enabled = True
                Me.AddCustomerButton.Enabled = True
                Me.AddPermitButton.Enabled = True
                Me.AddSpecPermButton.Enabled = True
                Me.EditSurveyButton.Enabled = False
                Me.EditViolationsButton.Enabled = False
            Case Is = "Color [LightGray]"
                DNRUtil.CurrentDataType = ""
                DNRUtil.PermitType = ""
                DNRUtil.CustomerKey = "-1"
                DNRUtil.RegularPermitKey = "-1"
                DNRUtil.SpecialPermitKey = "-1"
                DNRUtil.OwnershipKey = "-1"
                Me.EditSelectionButton.Enabled = False
                Me.AddCustomerButton.Enabled = True
                Me.AddPermitButton.Enabled = False
                Me.AddSpecPermButton.Enabled = False
                Me.EditSurveyButton.Enabled = False
                Me.EditViolationsButton.Enabled = False
            Case Else
        End Select
        Me.AnchorPanel.BackColor = e.Node.ForeColor
    End Sub

    Private Sub EditSelectionButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditSelectionButton.Click
        'Try
        Select Case Me.PermitTree.SelectedNode.ForeColor.ToString
            Case Is = "Color [LightBlue]"
                DNRUtil.CustomerKey = Me.PermitTree.SelectedNode.Tag
                CustomerEdit.ShowDialog()
            Case Is = "Color [Thistle]"
                If Me.PermitTree.SelectedNode.Parent.ForeColor <> Color.LightBlue Then
                    RegularPermitEdit.ShowDialog()
                End If
            Case Is = "Color [LemonChiffon]"
                SpecialPermitEdit.ShowDialog()
            Case Is = "Color [LightGray]"
            Case Else
        End Select
        Dim objEventArg As System.EventArgs = Nothing
        Me.OnLoad(objEventArg)
        'Catch ex As Exception
        'Call DNRUtil.ErrorLogger(ex, False)
        'End Try
    End Sub

    Private Sub CheckBoxLakeFront_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxLakeFront.CheckedChanged
        If Me.CheckBoxLakeFront.CheckState = CheckState.Checked Then
            Me.CheckBoxBackLot.CheckState = CheckState.Unchecked
        Else
            Me.CheckBoxBackLot.CheckState = CheckState.Checked
        End If
    End Sub

    Private Sub CheckBoxBackLot_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxBackLot.CheckedChanged
        If Me.CheckBoxBackLot.CheckState = CheckState.Checked Then
            Me.CheckBoxLakeFront.CheckState = CheckState.Unchecked
        Else
            Me.CheckBoxLakeFront.CheckState = CheckState.Checked
        End If
    End Sub

    Public Sub RefreshTree()
        Try
            Me.PermitTree.SelectedNode = Me.PermitTree.SelectedNode.PrevVisibleNode
            Me.PermitTree.SelectedNode = Me.PermitTree.SelectedNode.NextVisibleNode
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, False, DNRUtil.TRACE_SWITCH.TraceWarning, TraceCategory.WARNING)
        End Try
    End Sub

    Private Sub EditViolationsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditViolationsButton.Click
        ViolationsEdit.ShowDialog()
    End Sub

    Private Sub EditSurveyButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditSurveyButton.Click
        SurveysEdit.ShowDialog()
    End Sub

    Private Sub AddCustomerButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddCustomerButton.Click
        CustomerBrowse.ShowDialog(Me)
        Select Case DNRUtil.NewCustKey
            Case Is = ""
            Case Is = "-1"
                DNRUtil.CustomerKey = "-1"
                CustomerEdit.ShowDialog()
                Call DCLPEdit_Load(sender, e)
            Case Else
                DNRUtil.CustomerKey = DNRUtil.NewCustKey
                Dim objOwn As New DCLData.OwnershipData
                objOwn.OwnKey = -1
                objOwn.CustKey = DNRUtil.CustomerKey
                objOwn.PropKey = DNRUtil.PropertyKey
                objOwn.OwnStartDate = System.DateTime.Today
                Dim xDate As Date
                xDate = System.DateTime.Today
                objOwn.OwnEndDate = xDate.AddDays(360)
                objOwn.MailTo = False
                objOwn.CreateDate = Date.Now()
                objOwn.CreateID = DNRUtil.UserID
                objOwn.LastModified = Date.Now()
                objOwn.UserID = DNRUtil.UserID
                DNRUtil.OwnershipKey = objOwn.SaveNewRec
                objOwn = Nothing
                Call DCLPEdit_Load(sender, e)
        End Select
    End Sub

    Private Sub AddPermitButton_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddPermitButton.Click
        DNRUtil.RegularPermitKey = "-1"
        RegularPermitEdit.ShowDialog()
        Call DCLPEdit_Load(sender, e)
    End Sub

    Private Sub AddSpecPermButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddSpecPermButton.Click
        DNRUtil.SpecialPermitKey = "-1"
        SpecialPermitEdit.ShowDialog()
        Call DCLPEdit_Load(sender, e)
    End Sub

    Private Sub PermitTree_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PermitTree.DoubleClick
        Call Me.EditSelectionButton_Click(sender, e)
    End Sub

    Private Sub txtAddress_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAddress.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtSubDivision_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSubDivision.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtHouseName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtHouseName.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtLakeSection_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLakeSection.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtLotNumber_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLotNumber.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtLiberFolio_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLiberFolio.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtMapNumber_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMapNumber.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtParcel_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtParcel.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtDescription_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDescription.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub txtPhone_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        blnMadeChanges = True
    End Sub

    Private Sub txtLakeFrontFootage_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtLakeFrontFootage.KeyDown
        blnMadeChanges = True
    End Sub

    Private Sub DCLPEdit_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        blnMadeChanges = False
    End Sub

End Class
