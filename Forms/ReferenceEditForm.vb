Public Class ReferenceEditForm

    ' Set a dataset to hold our reference tables when the form opens
    Dim dsRef As System.Data.DataSet = Nothing
    Dim strSelectedItem As String = ""
    Dim strOldItem As String = ""
    '    Dim blnGridChanged As Boolean = False

    ' Set the dataset to nothing when the form is closed 
    Private Sub ReferenceEditForm_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        dsRef = Nothing
    End Sub

    ' Load the reference table listbox when the form loads
    Private Sub ReferenceEditForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call LoadRefTableList()
    End Sub

    ' Do the work to load the reference table listbox.  USe a data reader 
    Private Sub LoadRefTableList()
        Me.RefTableList.BeginUpdate()
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objcmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objcmd = New System.Data.SqlClient.SqlCommand("EXEC uspRefTableNames ", objConn)
            objConn.Open()
            objReader = objcmd.ExecuteReader
            While objReader.Read
                Me.RefTableList.Items.Add(objReader.Item(0))
            End While
        Catch ex As System.Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            objConn = Nothing
            objcmd = Nothing
            objReader = Nothing
        End Try
        Me.RefTableList.EndUpdate()
    End Sub

    ' Load a new ref table into the grid when it's name is selected from the list box
    Private Sub RefTableList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefTableList.SelectedIndexChanged
        'If Me.RefEditGrid.DataSource Is Nothing Or (strSelectedItem = Me.RefTableList.SelectedItem.ToString Or GotChanges() = False) Then
        If GotChanges() = False Then
            If strSelectedItem <> Me.RefTableList.SelectedItem.ToString Then
                Call LoadRefGrid(Me.RefTableList.SelectedItem.ToString)
            End If
            strSelectedItem = Me.RefTableList.SelectedItem.ToString
        Else
            If strSelectedItem <> Me.RefTableList.SelectedItem.ToString Then
                If DNRUtil.YesNo("Move to a new table without saving changes?") = True Then
                    Call LoadRefGrid(Me.RefTableList.SelectedItem.ToString)
                    strSelectedItem = Me.RefTableList.SelectedItem.ToString
                Else
                    Me.RefTableList.SelectedItem = strOldItem
                End If
            End If
        End If
        Me.RefEditGrid.CaptionText = strSelectedItem
        If Me.RefEditGrid.DataSource Is Nothing Then
            Call LoadRefGrid(Me.RefTableList.SelectedItem.ToString)
        End If
    End Sub

    Private Function GotChanges() As Boolean
        Try
            Return dsRef.HasChanges
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Called from the listbox.  This sets the dataset to the new ref table and binds it to the grid.  
    Private Sub LoadRefGrid(ByVal strReFTbl As String)
        If strReFTbl = Nothing Or strReFTbl = "" Then
            Exit Sub
        End If
        Try
            dsRef = DNRUtil.GetDataset("SELECT * FROM " + strReFTbl, DNRUtil.DNRConn)
            Me.RefEditGrid.SetDataBinding(dsRef, dsRef.Tables(0).TableName)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    ' The save button uses a data adapter to save changes to the dataset 
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        If Me.RefEditGrid.DataSource Is Nothing Then
            Exit Sub
        End If
        '        If blnGridChanged = False Then
        If dsRef.HasChanges = False Then
            Exit Sub
        End If
        Dim daRef As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim cbRef As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            Dim x As Integer = 0
            Try
                For x = 0 To CType(Me.RefEditGrid.DataSource, DataSet).Tables(0).Rows.Count
                    If Len(Me.RefEditGrid.Item(x, 0).ToString.Trim) = 1 Then
                        Me.RefEditGrid.Item(x, 0) = UCase(Me.RefEditGrid.Item(x, 0).ToString)
                    End If
                Next
            Catch ex As Exception
            End Try
            daRef = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM " + strSelectedItem, DNRUtil.DNRConn)
            cbRef = New System.Data.SqlClient.SqlCommandBuilder(daRef)
            daRef.UpdateCommand = cbRef.GetUpdateCommand
            daRef.InsertCommand = cbRef.GetInsertCommand
            daRef.DeleteCommand = cbRef.GetDeleteCommand
            daRef.Update(dsRef.Tables(0))
            dsRef.Tables(0).AcceptChanges()
            MessageBox.Show("Changes to " + strSelectedItem + " Saved", "Saved", MessageBoxButtons.OK)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            daRef = Nothing
            cbRef = Nothing
        End Try
        Me.RefTableList.SelectedItem = strSelectedItem
        '        blnGridChanged = False
    End Sub

    ' Close the form 
    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Try
            If dsRef.HasChanges = True Then
                If DNRUtil.YesNo("Exit without saving changes?") = False Then
                    Exit Sub
                End If
            End If
            Me.RefEditGrid.DataSource = Nothing
            Me.RefEditGrid.CaptionText = ""
            Me.Close()
        Catch ex As Exception
            Me.Close()
        End Try
    End Sub

    'Private Sub RefEditGrid_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles RefEditGrid.Validated
    '    blnGridChanged = True
    'End Sub

    Private Sub RefTableList_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles RefTableList.Validating
        Try
            strOldItem = Me.RefTableList.SelectedItem.ToString
        Catch ex As Exception
            strOldItem = ""
        End Try
    End Sub

End Class