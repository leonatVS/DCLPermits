Public Class CustomerBrowse

    Public Sub LoadGrid()
        Dim dsRef As DataSet = Nothing
        Try
            dsRef = DNRUtil.GetDataset("SELECT * FROM tblCustomer ORDER BY CustOrganization, CustLName, CustFName ", DNRUtil.DNRConn)
            Me.CustDataGrid.SetDataBinding(dsRef, dsRef.Tables(0).TableName)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    Private Sub CusomerBrowse_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DNRUtil.NewCustKey = ""
        Me.txtCustSearch.Text = ""
        Call LoadGrid()
    End Sub

    Private Sub CustCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustCancelButton.Click
        DNRUtil.NewCustKey = ""
        Me.Close()
    End Sub

    Private Sub AddCustButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddCustButton.Click
        DNRUtil.NewCustKey = "-1"
        Me.Close()
    End Sub

    Private Sub SelectCustButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectCustButton.Click
        Try
            DNRUtil.NewCustKey = Me.CustDataGrid.Item(Me.CustDataGrid.CurrentRowIndex, 0).ToString
        Catch ex As Exception
            MessageBox.Show("Please click on a row from the grid to select a customer before clicking the [Select Customer] Button!", "No Row Selected!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        Me.Close()
    End Sub

    Private Sub txtCustSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustSearch.TextChanged
        Dim dsRef As DataSet = Nothing
        Try
            dsRef = DNRUtil.GetDataset("SELECT * FROM tblCustomer WHERE custLname LIKE '" + Me.txtCustSearch.Text.Trim + "%' " _
                    + "OR custOrganization LIKE '" + Me.txtCustSearch.Text.Trim + "%' ORDER BY CustOrganization, CustLName, CustFName ", DNRUtil.DNRConn)
            Me.CustDataGrid.SetDataBinding(dsRef, dsRef.Tables(0).TableName)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub
End Class