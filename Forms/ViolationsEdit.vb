Public Class ViolationsEdit

    Public objViolationsDS As New System.Data.DataSet


    Private Sub ViolationSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViolationSaveButton.Click
        If DNRUtil.PermitKey = -1 Then
            MessageBox.Show("A Regular Permit has not been selected.  Violation Data cannot be saved at this time", _
                    "Unable to Save", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        ' Why doesn't this code work??  
        Dim intRow As Integer = 0
        Try
            For intRow = 0 To Me.objViolationsDS.Tables(0).Rows.Count
                If CType(Me.ViolationDataGrid.Item(intRow, 4), Date) < #1/1/1800# Then
                    Me.ViolationDataGrid.Item(intRow, 4) = #1/1/1800#
                End If
                If CType(Me.ViolationDataGrid.Item(intRow, 5), Date) < #1/1/1800# Then
                    Me.ViolationDataGrid.Item(intRow, 5) = #1/1/1800#
                End If
                If CType(Me.ViolationDataGrid.Item(intRow, 5), Date) < CType(Me.ViolationDataGrid.Item(intRow, 4), Date) Then
                    MessageBox.Show("Review Date is prior to Violation date!", "Review Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Next
        Catch ex As Exception
        End Try
        Me.ViolationDataGrid.SetDataBinding(objViolationsDS, objViolationsDS.Tables(0).TableName)
        Dim ViolationDA As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim ViolationCB As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            ViolationDA = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblViolation", DNRUtil.DNRConn)
            ViolationCB = New System.Data.SqlClient.SqlCommandBuilder(ViolationDA)
            '            objViolationsDS.Tables(0).GetChanges()
            ViolationDA.UpdateCommand = ViolationCB.GetUpdateCommand
            ViolationDA.InsertCommand = ViolationCB.GetInsertCommand
            ViolationDA.DeleteCommand = ViolationCB.GetDeleteCommand
            ViolationDA.Update(objViolationsDS.Tables(0))
            objViolationsDS.Tables(0).AcceptChanges()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            ViolationDA = Nothing
            ViolationCB = Nothing
        End Try
        Me.Close()
    End Sub

    'populate the violation grid
    Private Sub FillViolationData(ByVal intKey As Integer)
        '        Dim objviolationsds As System.Data.DataSet = Nothing
        Dim objTS As DataGridTableStyle = Nothing
        Dim xViolationCombo As System.Windows.Forms.ComboBox = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objViolationsDS = DNRUtil.GetDataset("SELECT * FROM tblViolation " _
                    & "WHERE PermitKey = " & intKey, DNRUtil.DNRConn)
            objTS = New DataGridTableStyle
            xViolationCombo = New System.Windows.Forms.ComboBox
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT ViolationCode + '-' + ViolationDescription AS Violations FROM refViolationCodes ORDER BY ViolationCode ", objConn)
            'Fill grid control
            ' Set the DataGridTableStyle.MappingName property
            ' to the table in the data source to map to.
            Me.ViolationDataGrid.SetDataBinding(objViolationsDS, objViolationsDS.Tables(0).TableName)
            Me.ViolationDataGrid.TableStyles.Clear()
            objTS.MappingName = Me.ViolationDataGrid.DataMember
            xViolationCombo.Cursor = System.Windows.Forms.Cursors.Arrow
            xViolationCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xViolationCombo.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xViolationCombo.Items.Add(objReader.Item("Violations"))
            End While
            xViolationCombo.DropDownStyle = ComboBoxStyle.DropDownList
            Me.ViolationDataGrid.TableStyles.Add(objTS)
            objTS.GridColumnStyles(0).Width = 0
            objTS.GridColumnStyles(0).ReadOnly = True
            objTS.GridColumnStyles(1).Width = 0
            objTS.GridColumnStyles(1).ReadOnly = True
            objTS.GridColumnStyles(2).Width = 125
            objTS.GridColumnStyles(2).HeaderText = "Code"
            objTS.GridColumnStyles(2).ReadOnly = True
            objTS.GridColumnStyles(3).Width = 135
            objTS.GridColumnStyles(3).HeaderText = "Description"
            objTS.GridColumnStyles(3).ReadOnly = True
            objTS.GridColumnStyles(4).Width = 85
            objTS.GridColumnStyles(4).HeaderText = "Violation Date"
            objTS.GridColumnStyles(5).Width = 85
            objTS.GridColumnStyles(5).HeaderText = "Review Date"
            objTS.GridColumnStyles(6).Width = 0
            objTS.GridColumnStyles(6).ReadOnly = True
            objTS.GridColumnStyles(7).Width = 0
            objTS.GridColumnStyles(7).ReadOnly = True
            objTS.GridColumnStyles(8).Width = 0
            objTS.GridColumnStyles(8).ReadOnly = True
            objTS.GridColumnStyles(9).Width = 0
            objTS.GridColumnStyles(9).ReadOnly = True
            objviolationsds.Tables(0).Columns(1).DefaultValue = intKey
            objviolationsds.Tables(0).Columns(4).DefaultValue = Date.Now
            objviolationsds.Tables(0).Columns(5).DefaultValue = Microsoft.VisualBasic.DateAdd(DateInterval.Day, 14, Date.Now)
            objviolationsds.Tables(0).Columns(6).DefaultValue = DNRUtil.UserID
            objviolationsds.Tables(0).Columns(7).DefaultValue = Date.Now
            objviolationsds.Tables(0).Columns(8).DefaultValue = DNRUtil.UserID
            objviolationsds.Tables(0).Columns(9).DefaultValue = Date.Now
            Dim vColumn As DataGridTextBoxColumn = CType(objTS.GridColumnStyles(2), DataGridTextBoxColumn)
            vColumn.TextBox.Controls.Add(xViolationCombo)
            AddHandler xViolationCombo.DropDownClosed, New EventHandler(AddressOf xViolationcmboEventHandler)
            AddHandler xViolationCombo.Leave, New EventHandler(AddressOf xViolationcmboEventHandler)
            '        AddHandler objViolationsDS.Tables(0).ColumnChanged, New DataColumnChangeEventHandler(AddressOf ViolationEvent)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objTS = Nothing
            xViolationCombo = Nothing
            objReader = Nothing
            objConn = Nothing
            objCmd = Nothing
        End Try
    End Sub

    'handler for the survey combo.  needed to stuff the combo box value to the grid cell
    Private Sub xViolationcmboEventHandler(ByVal Sender As Object, ByVal e As System.EventArgs)
        If Sender.text = "" Then
            Exit Sub
        End If
        'Try
        Dim intRow As Integer = Me.ViolationDataGrid.CurrentCell.RowNumber
        Me.ViolationDataGrid.SetDataBinding(objViolationsDS, objViolationsDS.Tables(0).TableName)
        Me.ViolationDataGrid.Item(intRow, 2) = Microsoft.VisualBasic.Left(Sender.text, 1)
        Me.ViolationDataGrid.Item(intRow, 3) = Microsoft.VisualBasic.Right(Sender.text, Microsoft.VisualBasic.Len(Sender.text) - 2)
        'Catch ex As Exception
        '    Call DNRUtil.ErrorLogger(ex, True)
        'End Try
    End Sub

    'blank the violation grid by setting data source to nothing
    Private Sub BlankViolationData()
        Me.ViolationDataGrid.DataSource = Nothing
    End Sub

    Private Sub ViolationsEdit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Call Me.BlankViolationData()
        Me.Location = New Point(DCLPEdit.AnchorPanel.Location.X _
        + DCLPEdit.Left, _
        DCLPEdit.AnchorPanel.Location.Y _
        + DCLPEdit.Top + 30)
        If DNRUtil.PermitKey = "-1" Then
            Me.Close()
        Else
            Call Me.FillViolationData(CType(DNRUtil.PermitKey, Integer))
        End If
    End Sub

    Private Sub ViolationsCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViolationsCancelButton.Click
        Me.Close()
    End Sub

    ' why doesn't this code work??  
    Private Sub DeleteRowButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowButton.Click
        ViolationDataGrid.Focus()
        Me.ViolationDataGrid.Select(Me.ViolationDataGrid.CurrentRowIndex)
        System.Windows.Forms.SendKeys.Send("{DELETE}")
    End Sub
End Class