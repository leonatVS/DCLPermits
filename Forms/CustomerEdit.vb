Public Class CustomerEdit

    Private Sub CustomerEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        DNRUtil.IsLoading = True
        Call BlankCustomerData()
        Call FillStateCombo()
        Call FillOwnerRoleCombo()
        Call FillOwnerTypeCombo()
        Me.Location = New Point(DCLPEdit.AnchorPanel.Location.X _
                + DCLPEdit.Left, _
                DCLPEdit.AnchorPanel.Location.Y _
                + DCLPEdit.Top + 30)
        If DNRUtil.CustomerKey = "-1" Then
            Me.NewCustLabel.Visible = True
            Me.comCustType.SelectedValue = "P"
            Me.ComOwnerRole.SelectedValue = "P"
        Else
            Call FillCustomerData(CType(DNRUtil.CustomerKey, Integer))
        End If
        DNRUtil.IsLoading = False
    End Sub

    '*** Copy Customer database values to text boxes for editing
    Private Sub FillCustomerData(ByVal intKey As Integer)
        Dim strOwnKey As String
        Dim xRowCust As DataRow = Nothing
        Dim xRowOwnership As DataRow = Nothing
        Dim objOwnership As New DCLData.OwnershipData
        Try
            xRowCust = DNRUtil.GetARow("Select * FROM tblCustomer WHERE CustKey = " _
                    & DNRUtil.CustomerKey, DNRUtil.DNRConn)
            Try
                Me.txtLastName.Text = xRowCust.Item("CustLName").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtFirstName.Text = xRowCust.Item("CustFName").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtOrganization.Text = xRowCust.Item("CustOrganization").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtAddress1.Text = xRowCust.Item("CustAddress1").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtAddress2.Text = xRowCust.Item("CustAddress2").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtCustCity.Text = xRowCust.Item("CustCity").ToString
            Catch ex As Exception
            End Try
            Try
                Me.txtZIPCode.Text = xRowCust.Item("CustZip").ToString
            Catch ex As Exception
            End Try
            Try
                Me.comState.Text = xRowCust.Item("CustState").ToString.Trim
            Catch ex As Exception
            End Try
            Try
                Me.MaskedTxtCustPhone.Text = xRowCust.Item("CustPhone")
            Catch ex As Exception
            End Try
            Try
                Me.txtCustomerEmail.Text = xRowCust.Item("CustEmail")
            Catch ex As Exception
            End Try
            DNRUtil.CustomerKey = xRowCust.Item("CustKey").ToString
            Me.comCustType.SelectedValue = xRowCust.Item("CustType").ToString
            If DNRUtil.OwnershipKey <> -1 Then
                objOwnership.LoadData(DNRUtil.PropertyKey, intKey)
                strOwnKey = objOwnership.OwnKey.ToString
            Else
                strOwnKey = objOwnership.SaveNewRec
                objOwnership.CustKey = DNRUtil.CustomerKey
                objOwnership.PropKey = DNRUtil.PropertyKey
                objOwnership.OwnKey = CType(strOwnKey, Integer)
                objOwnership.SaveRecord()
            End If
            xRowOwnership = DNRUtil.GetARow("SELECT * FROM tblOwnership WHERE OwnKey = " & strOwnKey, DNRUtil.DNRConn)
            Try
                Me.ComOwnerRole.SelectedValue = xRowOwnership.Item("OwnerRoleType").ToString
            Catch ex As Exception
            End Try
            Try
                Me.cbMailTo.Checked = xRowOwnership.Item("MailTo")
            Catch ex As Exception
            End Try
            strOwnKey = xRowOwnership.Item("OwnKey")
            DNRUtil.OwnershipKey = strOwnKey.ToString
            Try
                Me.txtStartDate.Text = Format(xRowOwnership.Item("OwnStartDate"), "Short Date").ToString
            Catch ex As Exception
                Me.txtStartDate.Text = ""
            End Try
            If Me.txtStartDate.Text = "1/1/1800" Then txtStartDate.Text = ""
            Try
                Me.txtEndDate.Text = Format(xRowOwnership.Item("OwnEndDate"), "Short Date").ToString
            Catch ex As Exception
                Me.txtEndDate.Text = ""
            End Try
            If Me.txtEndDate.Text = "1/1/1800" Then txtEndDate.Text = ""
            Try
                Me.cbCommercial.CheckState = IIf(xRowOwnership.Item("CommercialUseIndicator") = True, CheckState.Checked, CheckState.Unchecked)
            Catch ex As Exception
            End Try
            Try
                Me.cbBuyDown.CheckState = IIf(xRowOwnership.Item("BuyDownIndicator") = True, CheckState.Checked, CheckState.Unchecked)
            Catch ex As Exception
            End Try
            Try
                Me.txtCommercialUse.Text = xRowOwnership.Item("CommercialDescription").ToString
            Catch ex As Exception
            End Try
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            xRowCust = Nothing
            xRowOwnership = Nothing
            objOwnership = Nothing
        End Try
    End Sub

    '*** Initialize Customer textboxes to blank values
    Private Sub BlankCustomerData()
        Me.txtLastName.Text = ""
        Me.txtFirstName.Text = ""
        Me.txtOrganization.Text = ""
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtCustCity.Text = ""
        Me.txtZIPCode.Text = ""
        Me.comState.Text = ""
        Me.comState.SelectedValue = ""
        Me.ComOwnerRole.SelectedValue = ""
        Me.MaskedTxtCustPhone.Text = ""
        Me.cbMailTo.Checked = False
        Me.txtStartDate.Text = ""
        Me.txtEndDate.Text = ""
        Me.cbCommercial.CheckState = False
        Me.cbBuyDown.CheckState = False
        Me.txtCommercialUse.Text = ""
        Me.txtCustomerEmail.Text = ""
        Me.NewCustLabel.Visible = False
        Me.comCustType.SelectedValue = "P"
    End Sub

    '*** Save customer data
    Private Sub ButtonCustSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCustSave.Click
        If Len(Me.txtLastName.Text.Trim) = 0 And Len(Me.txtOrganization.Text.Trim) = 0 Then
            MessageBox.Show("You must enter either a Name or Organization for this Customer! ", "Missing Customer Identifier", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim NewRec As Boolean = Me.NewCustLabel.Visible
        '*** Customer 
        Dim objCust As DCLData.CustomerData = Nothing
        Try
            objCust = New DCLData.CustomerData
            If NewRec <> True Then
                objCust.LoadData(CType(DNRUtil.CustomerKey, Integer))
            End If
            objCust.CustAddress1 = Me.txtAddress1.Text
            objCust.CustAddress2 = Me.txtAddress2.Text
            objCust.CustCity = Me.txtCustCity.Text
            objCust.CustFName = Me.txtFirstName.Text
            objCust.CustLName = Me.txtLastName.Text
            objCust.CustOrganization() = Me.txtOrganization.Text
            objCust.CustPhone = Me.MaskedTxtCustPhone.Text
            objCust.CustState = Me.comState.Text.ToCharArray
            objCust.CustZip = Me.txtZIPCode.Text
            objCust.CustEmail = Me.txtCustomerEmail.Text
            objCust.CustType = Me.comCustType.SelectedValue.ToString.Trim
            If NewRec = True Then
                DNRUtil.CustomerKey = objCust.SaveNewRec().ToString
            Else
                objCust.SaveRecord()
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        End Try
        '*** Ownership
        Dim objOwnership As DCLData.OwnershipData = Nothing
        Try
            objOwnership = New DCLData.OwnershipData
            '            If NewRec <> True Then
            objOwnership.LoadData(CType(DNRUtil.PropertyKey, Integer), CType(DNRUtil.CustomerKey, Integer))
            '            End If
            If objOwnership.HasData = False Then NewRec = True
            objOwnership.CommercialUseIndicator = Me.cbCommercial.CheckState
            objOwnership.CommercialDescription = Me.txtCommercialUse.Text
            objOwnership.BuyDownIndicator = Me.cbBuyDown.CheckState
            objOwnership.PropKey = DNRUtil.PropertyKey
            objOwnership.CustKey = objCust.CustKey
            objOwnership.OwnerRoleType = Me.ComOwnerRole.SelectedValue.ToString.Trim
            '' Only allow a single Primary Owner / Current Status combination 
            '' If current record is Primary / Current, set others to Primary / Historical 
            'Dim dsOwn As DataSet
            'Dim strORole As String = Me.ComOwnerRole.SelectedValue.ToString.Trim
            'dsOwn = DNRUtil.GetDataset("SELECT * FROM tblOwnership WHERE PropKey = " + DNRUtil.PropertyKey.Trim _
            '        + " AND OwnKey <> " + objOwnership.OwnKey.ToString.Trim, DNRUtil.DNRConn)
            'Dim P As Integer
            'For P = 0 To dsOwn.Tables(0).Rows.Count - 1
            '    If strORole = "P" And dsOwn.Tables(0).Rows(P).Item("OwnerRoleType").ToString = "P" Then
            '        dsOwn.Tables(0).Rows(P).Item("OwnStatus") = "H"
            '        If dsOwn.Tables(0).Rows(P).Item("OwnEndDate") Is System.DBNull.Value _
            '                Or dsOwn.Tables(0).Rows(P).Item("OwnEndDate") = #1/1/1800# Then
            '            dsOwn.Tables(0).Rows(P).Item("OwnEndDate") = CType(Me.txtStartDate.Text, Date)
            '        End If
            '    End If
            'Next
            'dsOwn.Dispose()
            objOwnership.MailTo = Me.cbMailTo.Checked
            Try
                objOwnership.OwnStartDate = CType(Me.txtStartDate.Text, Date)
            Catch ex As Exception
                objOwnership.OwnStartDate = #1/1/1800#
            End Try
            Try
                objOwnership.OwnEndDate = CType(Me.txtEndDate.Text, Date)
            Catch ex As Exception
                objOwnership.OwnEndDate = #1/1/1800#
            End Try
            If NewRec = True Then
                DNRUtil.OwnershipKey = objOwnership.SaveNewRec().ToString
            Else
                objOwnership.SaveRecord()
                DNRUtil.OwnershipKey = objOwnership.OwnKey
            End If
            If Me.cbMailTo.Checked = True Then
                Dim dsOwn2 As DataSet
                dsOwn2 = DNRUtil.GetDataset("SELECT * FROM tblOwnership WHERE PropKey = " + DNRUtil.PropertyKey.Trim _
                        + " AND CustKey <> " + objCust.CustKey.ToString, DNRUtil.DNRConn)
                Dim x As Integer
                For x = 0 To dsOwn2.Tables(0).Rows.Count - 1
                    dsOwn2.Tables(0).Rows(x).Item("MailTo") = False
                    If dsOwn2.Tables(0).Rows(x).Item("OwnerRoleType") = "P" Then
                        dsOwn2.Tables(0).Rows(x).Item("OwnStatus") = "H"
                    End If
                Next
                Dim daOwn2 As New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblOwnership ", DNRUtil.DNRConn)
                Dim cbOwn2 As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daOwn2)
                daOwn2.UpdateCommand = cbOwn2.GetUpdateCommand
                daOwn2.InsertCommand = cbOwn2.GetInsertCommand
                daOwn2.DeleteCommand = cbOwn2.GetDeleteCommand
                Try
                    daOwn2.Update(dsOwn2)
                Catch ex As Exception
                    Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
                End Try
                cbOwn2 = Nothing
                daOwn2 = Nothing
                dsOwn2 = Nothing
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        End Try
        MessageBox.Show("This Customer Record has been Saved.", "Record Saved", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Me.Close()
    End Sub

    'Populate the State combo box
    Private Sub FillStateCombo()
        Dim EntConn As String = "Server=" & DNRUtil.GetConfig("EnterpriseServer") & ";" & _
            "Trusted_Connection=True;" & _
            "Database=" & DNRUtil.GetConfig("EnterpriseDB") & ";"
        Dim xDS As System.Data.DataSet = Nothing
        Try
            xDS = DNRUtil.GetDataset("SELECT * FROM tblUSAStates UNION SELECT '' AS Abbreviation, '' AS Description ORDER BY Abbreviation ", EntConn)
            Me.comState.DataSource = xDS.Tables(0)
            Me.comState.DisplayMember = xDS.Tables(0).Columns(0).ToString.Trim
            Me.comState.ValueMember = xDS.Tables(0).Columns(0).ToString.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            xDS = Nothing
        End Try
    End Sub

    'Private Sub CustKeyLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustKeyLabel.Click
    '    Me.txtCustKey.Visible = (Not Me.txtCustKey.Visible)
    'End Sub

    Private Sub comCustType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comCustType.SelectedIndexChanged
        If Me.comCustType.SelectedValue Is Nothing Then
            Exit Sub
        End If
        Me.txtOrganization.Enabled = True
        Me.txtLastName.Enabled = True
        Me.txtFirstName.Enabled = True
        Try
            If UCase(Me.comCustType.SelectedValue) = "P" Then
                Me.txtOrganization.Text = ""
                Me.txtOrganization.Enabled = False
            Else
                Me.txtLastName.Text = ""
                Me.txtFirstName.Text = ""
                Me.txtLastName.Enabled = False
                Me.txtFirstName.Enabled = False
            End If
        Catch ex As Exception
        End Try
    End Sub

    'populate the owner role combo box
    Private Sub FillOwnerRoleCombo()
        Dim xDS As System.Data.DataSet = Nothing
        Try
            xDS = DNRUtil.GetDataset("SELECT OwnerRoleKey, OwnerRoleDescription FROM refOwnerRole ", DNRUtil.DNRConn)
            Me.ComOwnerRole.DataSource = xDS.Tables(0)
            Me.ComOwnerRole.DisplayMember = xDS.Tables(0).Columns(1).ToString.Trim
            Me.ComOwnerRole.ValueMember = xDS.Tables(0).Columns(0).ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            xDS = Nothing
        End Try
    End Sub

    Private Sub FillOwnerTypeCombo()
        Dim xDS As System.Data.DataSet = Nothing
        Try
            xDS = DNRUtil.GetDataset("SELECT CustTypeCode, CustTypeDescription FROM refCustomerType ", DNRUtil.DNRConn)
            Me.comCustType.DataSource = xDS.Tables(0)
            Me.comCustType.DisplayMember = xDS.Tables(0).Columns(1).ToString.Trim
            Me.comCustType.ValueMember = xDS.Tables(0).Columns(0).ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
        Finally
            xDS = Nothing
        End Try
    End Sub

    '*** Cancel customer edit
    Private Sub ButtonCustCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCustCancel.Click
        Me.Close()
    End Sub

    Private Sub ButtonCustDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCustDelete.Click
        If DNRUtil.YesNo("Are you sure you really want to delete this Customer from this Property?") = False Then
            Exit Sub
        End If
        Dim conCust As System.Data.SqlClient.SqlConnection = Nothing
        Dim cmdCust As System.Data.SqlClient.SqlCommand = Nothing
        Try
            conCust = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            '            cmdCust = New System.Data.SqlClient.SqlCommand("DELETE FROM tblOwnership WHERE CustKey = " & DNRUtil.CustomerKey.Trim _
            '                    + " AND PropKey = " + DNRUtil.PropertyKey.Trim, conCust)
            cmdCust = New System.Data.SqlClient.SqlCommand("DELETE FROM tblPermit WHERE OwnKey = " & DNRUtil.OwnershipKey.Trim, conCust)
            conCust.Open()
            Try
                cmdCust.ExecuteNonQuery()
            Catch ex As Exception
            End Try
            cmdCust.CommandText = "DELETE FROM tblOwnership WHERE CustKey = " + DNRUtil.CustomerKey.Trim + "AND PropKey = " + DNRUtil.PropertyKey.Trim
            cmdCust.ExecuteNonQuery()
        Catch ex As Exception
            'Call DNRUtil.ErrorLogger(ex, True, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            MessageBox.Show("This customer has permit records attached - Unable to delete.", "Delete Failed!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            conCust = Nothing
            cmdCust = Nothing
        End Try
            Me.Close()
    End Sub


    Private Sub txtStartDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtStartDate.Validated
        Dim DteString As String = Me.txtStartDate.Text
        Try
            Me.txtStartDate.Text = CType(Me.txtStartDate.Text, Date).Date.ToShortDateString
        Catch ex As Exception
            MessageBox.Show("Invalid Date entered!  Please enter a valid date for date fields!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.txtStartDate.Text = DteString
        End Try
    End Sub


    Private Sub txtEndDate_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEndDate.Validated
        Dim DteString As String = Me.txtEndDate.Text
        Try
            Me.txtEndDate.Text = CType(Me.txtEndDate.Text, Date).Date.ToShortDateString
        Catch ex As Exception
            MessageBox.Show("Invalid Date entered!  Please enter a valid date for date fields!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.txtEndDate.Text = DteString
        End Try
    End Sub

End Class