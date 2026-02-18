
Public Class HelpForm

    ' int variable to determine number of pages needed
    Public checkprint As Integer = 0

    ' Load the .rtf text from file.  Possibly change this later to load .rtf from the project
    Private Sub HelpForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.rtfPrintHelpBox.LoadFile("\\dnrapps\DCLPermits\AuxMods\DCLPermHelp.rtf")
        Catch ex As Exception
            DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    ' Print button click event.  Note that it creates the print page event 
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Try
            Dim objPrint As New System.Drawing.Printing.PrintDocument
            objPrint.OriginAtMargins = True
            objPrint.DefaultPageSettings.Margins.Left = 50
            objPrint.DefaultPageSettings.Margins.Right = 50
            objPrint.DefaultPageSettings.Margins.Top = 50
            objPrint.DefaultPageSettings.Margins.Bottom = 50
            AddHandler objPrint.PrintPage, New System.Drawing.Printing.PrintPageEventHandler(AddressOf objPrint_PrintPage)
            objPrint.Print()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    ' print page event handler
    Private Sub objPrint_PrintPage(ByVal Sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Try
            checkprint = Me.rtfPrintHelpBox.Print(checkprint, Me.rtfPrintHelpBox.TextLength, e)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
        If checkprint < Me.rtfPrintHelpBox.TextLength Then
            e.HasMorePages = True
        Else
            e.HasMorePages = False
        End If
    End Sub

    ' close
    Private Sub ClosePrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClosePrintButton.Click
        Me.Close()
    End Sub

    ' checkbox event to toggle word wrap 
    Private Sub CheckBoxWordWrap_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBoxWordWrap.CheckedChanged
        If CheckBoxWordWrap.CheckState = CheckState.Checked Then
            Me.rtfPrintHelpBox.WordWrap = True
        Else
            Me.rtfPrintHelpBox.WordWrap = False
        End If
    End Sub
End Class