Public Class SurveysEdit

    Public objSurveyDS As New System.Data.DataSet

    Private Sub SaveSurveyButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveSurveyButton.Click
        If DNRUtil.PermitKey = -1 Then
            MessageBox.Show("A Regular Permit has not been selected.  Survey Data cannot be saved at this time", _
                    "Unable to Save", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim SurveyDA As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim SurveyCB As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            SurveyDA = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblSurvey ", DNRUtil.DNRConn)
            SurveyCB = New System.Data.SqlClient.SqlCommandBuilder(SurveyDA)
            '            objSurveyDS.Tables(0).GetChanges()
            SurveyDA.UpdateCommand = SurveyCB.GetUpdateCommand
            SurveyDA.InsertCommand = SurveyCB.GetInsertCommand
            SurveyDA.DeleteCommand = SurveyCB.GetDeleteCommand
            SurveyDA.Update(objSurveyDS.Tables(0))
            objSurveyDS.Tables(0).AcceptChanges()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            SurveyDA = Nothing
            SurveyCB = Nothing
        End Try
        Me.Close()
    End Sub

    'populate the survey grid
    Private Sub FillSurveyData(ByVal intKey As Integer)
        Dim objTS As DataGridTableStyle = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objTS = New DataGridTableStyle
            objSurveyDS = DNRUtil.GetDataset("SELECT * FROM tblSurvey WHERE PermitKey = " & intKey, DNRUtil.DNRConn)
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT SurveyItems FROM refSurveyItems ORDER BY SurveyItems ", objConn)
            ' Set the DataGridTableStyle.MappingName property
            ' to the table in the data source to map to.
            Me.SurveyDataGrid.SetDataBinding(objSurveyDS, objSurveyDS.Tables(0).TableName)
            Me.SurveyDataGrid.TableStyles.Clear()
            objTS.MappingName = Me.SurveyDataGrid.DataMember
            Dim xSurveyCombo As New System.Windows.Forms.ComboBox
            xSurveyCombo.Cursor = System.Windows.Forms.Cursors.Arrow
            xSurveyCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xSurveyCombo.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xSurveyCombo.Items.Add(objReader.Item("SurveyItems"))
            End While
            xSurveyCombo.DropDownStyle = ComboBoxStyle.DropDownList
            Me.SurveyDataGrid.TableStyles.Add(objTS)
            objTS.GridColumnStyles(0).Width = 0
            objTS.GridColumnStyles(0).ReadOnly = True
            objTS.GridColumnStyles(1).Width = 85
            objTS.GridColumnStyles(1).HeaderText = "Year"
            objTS.GridColumnStyles(2).Width = 0
            objTS.GridColumnStyles(2).ReadOnly = True
            objTS.GridColumnStyles(3).Width = 135
            objTS.GridColumnStyles(3).HeaderText = "Survey Item"
            objTS.GridColumnStyles(3).ReadOnly = True
            objTS.GridColumnStyles(4).Width = 85
            objTS.GridColumnStyles(4).HeaderText = "Item Count"
            objTS.GridColumnStyles(5).Width = 0
            objTS.GridColumnStyles(5).ReadOnly = True
            objTS.GridColumnStyles(6).Width = 0
            objTS.GridColumnStyles(6).ReadOnly = True
            objTS.GridColumnStyles(7).Width = 0
            objTS.GridColumnStyles(7).ReadOnly = True
            objTS.GridColumnStyles(8).Width = 0
            objTS.GridColumnStyles(8).ReadOnly = True
            objSurveyDS.Tables(0).Columns(1).DefaultValue = Year(Date.Now)
            objSurveyDS.Tables(0).Columns(2).DefaultValue = intKey
            '            objSurveyDS.Tables(0).Columns(3).DefaultValue = "Boat Slips"
            objSurveyDS.Tables(0).Columns(4).DefaultValue = 0
            objSurveyDS.Tables(0).Columns(5).DefaultValue = DNRUtil.UserID
            objSurveyDS.Tables(0).Columns(6).DefaultValue = Date.Now
            objSurveyDS.Tables(0).Columns(7).DefaultValue = DNRUtil.UserID
            objSurveyDS.Tables(0).Columns(8).DefaultValue = Date.Now
            Dim sColumn As DataGridTextBoxColumn = CType(objTS.GridColumnStyles(3), DataGridTextBoxColumn)
            sColumn.TextBox.Controls.Add(xSurveyCombo)
            '        AddHandler objSurveyDS.Tables(0).ColumnChanged, New DataColumnChangeEventHandler(AddressOf SurveyTblEvent)
            AddHandler xSurveyCombo.DropDownClosed, New EventHandler(AddressOf xsurveycmboEventHandler)
            AddHandler xSurveyCombo.Leave, New EventHandler(AddressOf xsurveycmboEventHandler)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objTS = Nothing
            objReader = Nothing
            objConn = Nothing
            objCmd = Nothing
        End Try
    End Sub

    'blank the survey grid by setting data source to nothing
    Private Sub BlankSurveyData()
        Me.SurveyDataGrid.DataSource = Nothing
    End Sub

    'handler for the survey combo.  needed to stuff the combo box value to the grid cell
    Private Sub xsurveycmboEventHandler(ByVal Sender As Object, ByVal e As System.EventArgs)
        Try
            Dim intRow As Integer = Me.SurveyDataGrid.CurrentCell.RowNumber
            Me.SurveyDataGrid.SetDataBinding(objSurveyDS, objSurveyDS.Tables(0).TableName)
            Me.SurveyDataGrid.Item(intRow, 3) = Sender.Text.ToString.Trim
            '            Me.SurveyDataGrid.Item(intRow, 4) = 1
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    Private Sub SurveysEdit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Call Me.BlankSurveyData()
        Me.Location = New Point(DCLPEdit.AnchorPanel.Location.X _
        + DCLPEdit.Left, _
        DCLPEdit.AnchorPanel.Location.Y _
        + DCLPEdit.Top + 30)
        If DNRUtil.PermitKey = "-1" Then
            Me.Close()
        Else
            Call Me.FillSurveyData(CType(DNRUtil.PermitKey, Integer))
        End If
    End Sub

    Private Sub SurveyCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurveyCancelButton.Click
        Me.Close()
    End Sub

    Private Sub SurveyDataGrid_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SurveyDataGrid.Validating
        Dim introw As Integer = 0
        For introw = 0 To Me.SurveyDataGrid.VisibleRowCount - 2
            If CType(Me.SurveyDataGrid.Item(introw, 4), Integer) < 1 Then
                MessageBox.Show("Invalid Item Counts exist!  Please make sure that Item Counts are greater than or equal to 1.", "Invalid Item Counts", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.SurveyDataGrid.Item(introw, 4) = 1
                e.Cancel = True
            End If
        Next
    End Sub

    Private Sub DeleteRowButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowButton.Click
        SurveyDataGrid.Focus()
        Me.SurveyDataGrid.Select(Me.SurveyDataGrid.CurrentRowIndex)
        System.Windows.Forms.SendKeys.Send("{DEL}")
    End Sub
End Class