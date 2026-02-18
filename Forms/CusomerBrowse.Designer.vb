<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerBrowse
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerBrowse))
        Me.CustDataGrid = New System.Windows.Forms.DataGrid
        Me.SelectCustButton = New System.Windows.Forms.Button
        Me.AddCustButton = New System.Windows.Forms.Button
        Me.CustCancelButton = New System.Windows.Forms.Button
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.txtCustFormDescrip = New System.Windows.Forms.TextBox
        Me.txtCustSearch = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        CType(Me.CustDataGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CustDataGrid
        '
        Me.CustDataGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CustDataGrid.DataMember = ""
        Me.CustDataGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.CustDataGrid.Location = New System.Drawing.Point(12, 96)
        Me.CustDataGrid.Name = "CustDataGrid"
        Me.CustDataGrid.ReadOnly = True
        Me.CustDataGrid.Size = New System.Drawing.Size(504, 237)
        Me.CustDataGrid.TabIndex = 0
        '
        'SelectCustButton
        '
        Me.SelectCustButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SelectCustButton.Location = New System.Drawing.Point(150, 67)
        Me.SelectCustButton.Name = "SelectCustButton"
        Me.SelectCustButton.Size = New System.Drawing.Size(118, 23)
        Me.SelectCustButton.TabIndex = 1
        Me.SelectCustButton.Text = "Select from Grid"
        Me.ToolTip1.SetToolTip(Me.SelectCustButton, "Select a customer from the grid to associate with the property")
        Me.SelectCustButton.UseVisualStyleBackColor = True
        '
        'AddCustButton
        '
        Me.AddCustButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddCustButton.Location = New System.Drawing.Point(274, 67)
        Me.AddCustButton.Name = "AddCustButton"
        Me.AddCustButton.Size = New System.Drawing.Size(118, 23)
        Me.AddCustButton.TabIndex = 2
        Me.AddCustButton.Text = "Add Customer"
        Me.ToolTip1.SetToolTip(Me.AddCustButton, "Add a brand-new customer to the system and associate it with the property")
        Me.AddCustButton.UseVisualStyleBackColor = True
        '
        'CustCancelButton
        '
        Me.CustCancelButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CustCancelButton.Location = New System.Drawing.Point(398, 67)
        Me.CustCancelButton.Name = "CustCancelButton"
        Me.CustCancelButton.Size = New System.Drawing.Size(118, 23)
        Me.CustCancelButton.TabIndex = 3
        Me.CustCancelButton.Text = "Cancel"
        Me.ToolTip1.SetToolTip(Me.CustCancelButton, "Exit the form without associating a customer to the property")
        Me.CustCancelButton.UseVisualStyleBackColor = True
        '
        'txtCustFormDescrip
        '
        Me.txtCustFormDescrip.BackColor = System.Drawing.SystemColors.Control
        Me.txtCustFormDescrip.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustFormDescrip.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtCustFormDescrip.Location = New System.Drawing.Point(12, 12)
        Me.txtCustFormDescrip.Multiline = True
        Me.txtCustFormDescrip.Name = "txtCustFormDescrip"
        Me.txtCustFormDescrip.ReadOnly = True
        Me.txtCustFormDescrip.Size = New System.Drawing.Size(504, 49)
        Me.txtCustFormDescrip.TabIndex = 4
        Me.txtCustFormDescrip.Text = resources.GetString("txtCustFormDescrip.Text")
        '
        'txtCustSearch
        '
        Me.txtCustSearch.Location = New System.Drawing.Point(61, 67)
        Me.txtCustSearch.Name = "txtCustSearch"
        Me.txtCustSearch.Size = New System.Drawing.Size(83, 20)
        Me.txtCustSearch.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(23, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(32, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Filter:"
        '
        'CustomerBrowse
        '
        Me.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(528, 345)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCustSearch)
        Me.Controls.Add(Me.txtCustFormDescrip)
        Me.Controls.Add(Me.CustCancelButton)
        Me.Controls.Add(Me.AddCustButton)
        Me.Controls.Add(Me.SelectCustButton)
        Me.Controls.Add(Me.CustDataGrid)
        Me.Name = "CustomerBrowse"
        Me.Text = "CusomerBrowse"
        CType(Me.CustDataGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CustDataGrid As System.Windows.Forms.DataGrid
    Friend WithEvents SelectCustButton As System.Windows.Forms.Button
    Friend WithEvents AddCustButton As System.Windows.Forms.Button
    Friend WithEvents CustCancelButton As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents txtCustFormDescrip As System.Windows.Forms.TextBox
    Friend WithEvents txtCustSearch As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
