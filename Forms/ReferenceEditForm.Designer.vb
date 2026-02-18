<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReferenceEditForm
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
        Me.RefTableList = New System.Windows.Forms.ListBox
        Me.RefEditGrid = New System.Windows.Forms.DataGrid
        Me.SaveButton = New System.Windows.Forms.Button
        Me.CloseButton = New System.Windows.Forms.Button
        Me.TextBox1 = New System.Windows.Forms.TextBox
        CType(Me.RefEditGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RefTableList
        '
        Me.RefTableList.FormattingEnabled = True
        Me.RefTableList.Location = New System.Drawing.Point(12, 9)
        Me.RefTableList.Name = "RefTableList"
        Me.RefTableList.Size = New System.Drawing.Size(185, 69)
        Me.RefTableList.TabIndex = 2
        '
        'RefEditGrid
        '
        Me.RefEditGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RefEditGrid.DataMember = ""
        Me.RefEditGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.RefEditGrid.Location = New System.Drawing.Point(12, 84)
        Me.RefEditGrid.Name = "RefEditGrid"
        Me.RefEditGrid.PreferredColumnWidth = 150
        Me.RefEditGrid.RowHeaderWidth = 25
        Me.RefEditGrid.Size = New System.Drawing.Size(530, 227)
        Me.RefEditGrid.TabIndex = 3
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(416, 12)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(99, 26)
        Me.SaveButton.TabIndex = 4
        Me.SaveButton.Text = "Save Changes"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(416, 44)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(99, 25)
        Me.CloseButton.TabIndex = 5
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.SystemColors.Control
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.ForeColor = System.Drawing.Color.Navy
        Me.TextBox1.Location = New System.Drawing.Point(212, 12)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(186, 72)
        Me.TextBox1.TabIndex = 6
        Me.TextBox1.Text = "Highlight the table you would like to edit in the list to the left and make your " & _
            "changes in the grid below.  Make sure you click the [Save Changes] button to sav" & _
            "e your changes.  "
        '
        'ReferenceEditForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(554, 323)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.RefEditGrid)
        Me.Controls.Add(Me.RefTableList)
        Me.Name = "ReferenceEditForm"
        Me.Text = "ReferenceEditForm"
        CType(Me.RefEditGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RefTableList As System.Windows.Forms.ListBox
    Friend WithEvents RefEditGrid As System.Windows.Forms.DataGrid
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
End Class
