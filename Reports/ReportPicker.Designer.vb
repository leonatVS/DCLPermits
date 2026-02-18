<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReportPicker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReportPicker))
        Me.ReportList = New System.Windows.Forms.ListBox()
        Me.PrintButton = New System.Windows.Forms.Button()
        Me.CncelButton = New System.Windows.Forms.Button()
        Me.InstructionsLabelBox = New System.Windows.Forms.TextBox()
        Me.ButtonExportSpreadsheet = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ReportList
        '
        Me.ReportList.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportList.FormattingEnabled = True
        Me.ReportList.ItemHeight = 16
        Me.ReportList.Items.AddRange(New Object() {"CD Reprint", "DOC#, Map#, Parcel", "Sticker Letters for CD _____", "Fee Schedule", "Mailing Labels", "Payments", "Property Listing", "Late Notice", "Launch Ramp And Service Notice", "Lake Address - Dock ID", "Lake Address - Dock ID (Active and Inactive)", "Type 'A' Report", "Mooring Bouys"})
        Me.ReportList.Location = New System.Drawing.Point(12, 60)
        Me.ReportList.Name = "ReportList"
        Me.ReportList.Size = New System.Drawing.Size(410, 244)
        Me.ReportList.TabIndex = 0
        '
        'PrintButton
        '
        Me.PrintButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrintButton.Location = New System.Drawing.Point(16, 323)
        Me.PrintButton.Name = "PrintButton"
        Me.PrintButton.Size = New System.Drawing.Size(75, 23)
        Me.PrintButton.TabIndex = 1
        Me.PrintButton.Text = "Print"
        Me.PrintButton.UseVisualStyleBackColor = True
        '
        'CncelButton
        '
        Me.CncelButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CncelButton.Location = New System.Drawing.Point(97, 323)
        Me.CncelButton.Name = "CncelButton"
        Me.CncelButton.Size = New System.Drawing.Size(75, 23)
        Me.CncelButton.TabIndex = 2
        Me.CncelButton.Text = "Cancel"
        Me.CncelButton.UseVisualStyleBackColor = True
        '
        'InstructionsLabelBox
        '
        Me.InstructionsLabelBox.BackColor = System.Drawing.SystemColors.Control
        Me.InstructionsLabelBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.InstructionsLabelBox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.InstructionsLabelBox.Location = New System.Drawing.Point(39, 13)
        Me.InstructionsLabelBox.Multiline = True
        Me.InstructionsLabelBox.Name = "InstructionsLabelBox"
        Me.InstructionsLabelBox.Size = New System.Drawing.Size(339, 36)
        Me.InstructionsLabelBox.TabIndex = 3
        Me.InstructionsLabelBox.Text = "Select a report from the list and click the [Print] button to display it.  Click " &
    "[Cancel] to return.  "
        '
        'ButtonExportSpreadsheet
        '
        Me.ButtonExportSpreadsheet.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonExportSpreadsheet.Location = New System.Drawing.Point(178, 323)
        Me.ButtonExportSpreadsheet.Name = "ButtonExportSpreadsheet"
        Me.ButtonExportSpreadsheet.Size = New System.Drawing.Size(139, 23)
        Me.ButtonExportSpreadsheet.TabIndex = 4
        Me.ButtonExportSpreadsheet.Text = "Export Spreadsheet"
        Me.ButtonExportSpreadsheet.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(323, 323)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(101, 23)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Backup DB"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ReportPicker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(442, 358)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ButtonExportSpreadsheet)
        Me.Controls.Add(Me.InstructionsLabelBox)
        Me.Controls.Add(Me.CncelButton)
        Me.Controls.Add(Me.PrintButton)
        Me.Controls.Add(Me.ReportList)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ReportPicker"
        Me.Text = "DCLP Report Selection Window"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ReportList As System.Windows.Forms.ListBox
    Friend WithEvents PrintButton As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents CncelButton As System.Windows.Forms.Button
    Friend WithEvents InstructionsLabelBox As System.Windows.Forms.TextBox
    Friend WithEvents ButtonExportSpreadsheet As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
