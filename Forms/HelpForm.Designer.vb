<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HelpForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HelpForm))
        Me.btnPrint = New System.Windows.Forms.Button
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.ClosePrintButton = New System.Windows.Forms.Button
        Me.rtfPrintHelpBox = New DCLPermits.RichTextBoxPrintCtrl.RichTextBoxPrintCtrl
        Me.CheckBoxWordWrap = New System.Windows.Forms.CheckBox
        Me.SuspendLayout()
        '
        'btnPrint
        '
        Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Location = New System.Drawing.Point(12, 12)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(75, 23)
        Me.btnPrint.TabIndex = 1
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'ClosePrintButton
        '
        Me.ClosePrintButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ClosePrintButton.Location = New System.Drawing.Point(105, 12)
        Me.ClosePrintButton.Name = "ClosePrintButton"
        Me.ClosePrintButton.Size = New System.Drawing.Size(75, 23)
        Me.ClosePrintButton.TabIndex = 3
        Me.ClosePrintButton.Text = "Close"
        Me.ClosePrintButton.UseVisualStyleBackColor = True
        '
        'rtfPrintHelpBox
        '
        Me.rtfPrintHelpBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rtfPrintHelpBox.Location = New System.Drawing.Point(12, 48)
        Me.rtfPrintHelpBox.Name = "rtfPrintHelpBox"
        Me.rtfPrintHelpBox.ShowSelectionMargin = True
        Me.rtfPrintHelpBox.Size = New System.Drawing.Size(692, 326)
        Me.rtfPrintHelpBox.TabIndex = 2
        Me.rtfPrintHelpBox.Text = ""
        Me.rtfPrintHelpBox.WordWrap = False
        '
        'CheckBoxWordWrap
        '
        Me.CheckBoxWordWrap.AutoSize = True
        Me.CheckBoxWordWrap.Checked = True
        Me.CheckBoxWordWrap.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBoxWordWrap.Location = New System.Drawing.Point(623, 18)
        Me.CheckBoxWordWrap.Name = "CheckBoxWordWrap"
        Me.CheckBoxWordWrap.Size = New System.Drawing.Size(81, 17)
        Me.CheckBoxWordWrap.TabIndex = 4
        Me.CheckBoxWordWrap.Text = "Word Wrap"
        Me.CheckBoxWordWrap.UseVisualStyleBackColor = True
        '
        'HelpForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(716, 386)
        Me.Controls.Add(Me.CheckBoxWordWrap)
        Me.Controls.Add(Me.ClosePrintButton)
        Me.Controls.Add(Me.rtfPrintHelpBox)
        Me.Controls.Add(Me.btnPrint)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "HelpForm"
        Me.Text = "DCL Help Window / User's Guide"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents rtfPrintHelpBox As DCLPermits.RichTextBoxPrintCtrl.RichTextBoxPrintCtrl
    Friend WithEvents ClosePrintButton As System.Windows.Forms.Button
    Friend WithEvents CheckBoxWordWrap As System.Windows.Forms.CheckBox
End Class
