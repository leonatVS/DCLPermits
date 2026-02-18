<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SurveysEdit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SurveysEdit))
        Me.SurveyDataGrid = New System.Windows.Forms.DataGrid
        Me.SaveSurveyButton = New System.Windows.Forms.Button
        Me.SurveyCancelButton = New System.Windows.Forms.Button
        Me.DeleteRowButton = New System.Windows.Forms.Button
        CType(Me.SurveyDataGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SurveyDataGrid
        '
        Me.SurveyDataGrid.DataMember = ""
        Me.SurveyDataGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.SurveyDataGrid.Location = New System.Drawing.Point(12, 37)
        Me.SurveyDataGrid.Name = "SurveyDataGrid"
        Me.SurveyDataGrid.Size = New System.Drawing.Size(496, 224)
        Me.SurveyDataGrid.TabIndex = 3
        '
        'SaveSurveyButton
        '
        Me.SaveSurveyButton.BackColor = System.Drawing.SystemColors.Control
        Me.SaveSurveyButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveSurveyButton.Location = New System.Drawing.Point(232, 7)
        Me.SaveSurveyButton.Name = "SaveSurveyButton"
        Me.SaveSurveyButton.Size = New System.Drawing.Size(88, 24)
        Me.SaveSurveyButton.TabIndex = 2
        Me.SaveSurveyButton.Text = "Save"
        Me.SaveSurveyButton.UseVisualStyleBackColor = False
        '
        'SurveyCancelButton
        '
        Me.SurveyCancelButton.BackColor = System.Drawing.SystemColors.Control
        Me.SurveyCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SurveyCancelButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SurveyCancelButton.Location = New System.Drawing.Point(326, 7)
        Me.SurveyCancelButton.Name = "SurveyCancelButton"
        Me.SurveyCancelButton.Size = New System.Drawing.Size(88, 24)
        Me.SurveyCancelButton.TabIndex = 5
        Me.SurveyCancelButton.Text = "Cancel"
        Me.SurveyCancelButton.UseVisualStyleBackColor = False
        '
        'DeleteRowButton
        '
        Me.DeleteRowButton.BackColor = System.Drawing.SystemColors.Control
        Me.DeleteRowButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DeleteRowButton.Location = New System.Drawing.Point(420, 7)
        Me.DeleteRowButton.Name = "DeleteRowButton"
        Me.DeleteRowButton.Size = New System.Drawing.Size(88, 24)
        Me.DeleteRowButton.TabIndex = 6
        Me.DeleteRowButton.Text = "Del Row"
        Me.DeleteRowButton.UseVisualStyleBackColor = False
        '
        'SurveysEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Honeydew
        Me.ClientSize = New System.Drawing.Size(520, 278)
        Me.Controls.Add(Me.DeleteRowButton)
        Me.Controls.Add(Me.SurveyCancelButton)
        Me.Controls.Add(Me.SurveyDataGrid)
        Me.Controls.Add(Me.SaveSurveyButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(175, 220)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SurveysEdit"
        Me.ShowInTaskbar = False
        Me.Text = "Survey Edit Window"
        CType(Me.SurveyDataGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SurveyDataGrid As System.Windows.Forms.DataGrid
    Friend WithEvents SaveSurveyButton As System.Windows.Forms.Button
    Friend WithEvents SurveyCancelButton As System.Windows.Forms.Button
    Friend WithEvents DeleteRowButton As System.Windows.Forms.Button
End Class
