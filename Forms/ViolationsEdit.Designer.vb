<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ViolationsEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ViolationsEdit))
        Me.ViolationSaveButton = New System.Windows.Forms.Button
        Me.ViolationDataGrid = New System.Windows.Forms.DataGrid
        Me.ViolationsCancelButton = New System.Windows.Forms.Button
        Me.DeleteRowButton = New System.Windows.Forms.Button
        CType(Me.ViolationDataGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ViolationSaveButton
        '
        Me.ViolationSaveButton.BackColor = System.Drawing.SystemColors.Control
        Me.ViolationSaveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViolationSaveButton.Location = New System.Drawing.Point(232, 8)
        Me.ViolationSaveButton.Name = "ViolationSaveButton"
        Me.ViolationSaveButton.Size = New System.Drawing.Size(88, 24)
        Me.ViolationSaveButton.TabIndex = 3
        Me.ViolationSaveButton.Text = "Save"
        Me.ViolationSaveButton.UseVisualStyleBackColor = False
        '
        'ViolationDataGrid
        '
        Me.ViolationDataGrid.DataMember = ""
        Me.ViolationDataGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.ViolationDataGrid.Location = New System.Drawing.Point(12, 38)
        Me.ViolationDataGrid.Name = "ViolationDataGrid"
        Me.ViolationDataGrid.Size = New System.Drawing.Size(496, 224)
        Me.ViolationDataGrid.TabIndex = 2
        '
        'ViolationsCancelButton
        '
        Me.ViolationsCancelButton.BackColor = System.Drawing.SystemColors.Control
        Me.ViolationsCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ViolationsCancelButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViolationsCancelButton.Location = New System.Drawing.Point(326, 8)
        Me.ViolationsCancelButton.Name = "ViolationsCancelButton"
        Me.ViolationsCancelButton.Size = New System.Drawing.Size(88, 24)
        Me.ViolationsCancelButton.TabIndex = 4
        Me.ViolationsCancelButton.Text = "Cancel"
        Me.ViolationsCancelButton.UseVisualStyleBackColor = False
        '
        'DeleteRowButton
        '
        Me.DeleteRowButton.BackColor = System.Drawing.SystemColors.Control
        Me.DeleteRowButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DeleteRowButton.Location = New System.Drawing.Point(420, 8)
        Me.DeleteRowButton.Name = "DeleteRowButton"
        Me.DeleteRowButton.Size = New System.Drawing.Size(88, 24)
        Me.DeleteRowButton.TabIndex = 5
        Me.DeleteRowButton.Text = "Del Row"
        Me.DeleteRowButton.UseVisualStyleBackColor = False
        '
        'ViolationsEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Bisque
        Me.ClientSize = New System.Drawing.Size(520, 278)
        Me.Controls.Add(Me.DeleteRowButton)
        Me.Controls.Add(Me.ViolationsCancelButton)
        Me.Controls.Add(Me.ViolationSaveButton)
        Me.Controls.Add(Me.ViolationDataGrid)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(175, 220)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ViolationsEdit"
        Me.ShowInTaskbar = False
        Me.Text = "Violation Edit Window"
        Me.TopMost = True
        CType(Me.ViolationDataGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ViolationSaveButton As System.Windows.Forms.Button
    Friend WithEvents ViolationDataGrid As System.Windows.Forms.DataGrid
    Friend WithEvents ViolationsCancelButton As System.Windows.Forms.Button
    Friend WithEvents DeleteRowButton As System.Windows.Forms.Button
End Class
