'*** This for is for the re-use of customer data 
'*** DCLPermits, 2006, DNR, MDickie

Public Class SelectCustomer

    'Private Sub SelectCustomer_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    '    DNRUtil.NewCustKey = "-1"
    'End Sub

    Private Sub SelectCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DNRUtil.NewCustKey = "-1"
        Dim dsCust As System.Data.DataSet = Nothing
        Try
            dsCust = DNRUtil.GetDataset("SELECT * FROM vwCustNames ", DNRUtil.DNRConn)
            Me.ListBoxCust.DataSource = dsCust.Tables(0)
            Me.ListBoxCust.DisplayMember = dsCust.Tables(0).Columns(0).ToString
            Me.ListBoxCust.ValueMember = dsCust.Tables(0).Columns(2).ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            dsCust = Nothing
        End Try
    End Sub

    Private Sub OkButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OkButton.Click
        DNRUtil.NewCustKey = Me.ListBoxCust.SelectedValue
        '        DNRUtil.CustomerKey = DNRUtil.NewCustKey
        Me.Close()
    End Sub

    Private Sub ListBoxCust_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListBoxCust.DoubleClick
        Call OkButton_Click(sender, e)
    End Sub

End Class