Public Class RegularPermitEdit

    Public objRegPermDS As New System.Data.DataSet
    Public intRegularPermitKey As Integer

    Private Sub RegularPermitEdit_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Me.txtRegPermBalance.Text = Format(DNRUtil.GetInvoiceBalance(DNRUtil.RegularPermitKey), "Currency")
    End Sub

    Private Sub RegularPermitEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call BlankRegularPermitData()
        Call FillPermitTypeCombo()
        DNRUtil.PermitType = "R"
        Me.Location = New Point(DCLPEdit.AnchorPanel.Location.X _
        + DCLPEdit.Left, _
        DCLPEdit.AnchorPanel.Location.Y _
        + DCLPEdit.Top + 30)
        If DNRUtil.RegularPermitKey = "-1" Then
            Me.NewPermitLabel.Visible = True
            Me.txtDateIssued.Text = Date.Now.ToShortDateString
            Me.txtPermitYear.Text = Date.Now.Year.ToString
            Dim objCust As New DCLData.CustomerData(DNRUtil.CustomerKey)
            If objCust.CustLName = "" Then
                Me.txtDockID.Text = GetDockID(objCust.CustOrganization)
            Else
                Me.txtDockID.Text = GetDockID(objCust.CustLName)
            End If

            Call GoNewPerm()
        Else
            Call Me.FillRegularPermitData(CType(DNRUtil.RegularPermitKey, Integer))
        End If
    End Sub

    Public Sub GoNewPerm()
        Dim xCombo1 As System.Windows.Forms.ComboBox = Nothing
        Dim objTS As DataGridTableStyle = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objRegPermDS = DNRUtil.GetDataset("SELECT * FROM tblRegularPermitDetail " _
                    & "WHERE RegularPermitKey = -1 ", DNRUtil.DNRConn)
            xCombo1 = New System.Windows.Forms.ComboBox
            objTS = New DataGridTableStyle
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT RegularItemKey + '-' + ItemDescription AS Item FROM refRegularItem ", objConn)
            Me.RegPermDetailsGrid.SetDataBinding(objRegPermDS, objRegPermDS.Tables(0).TableName)
            Me.RegPermDetailsGrid.TableStyles.Clear()
            objTS.MappingName = Me.RegPermDetailsGrid.DataMember
            xCombo1.Cursor = System.Windows.Forms.Cursors.Arrow
            xCombo1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xCombo1.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xCombo1.Items.Add(objReader.Item("Item"))
            End While
            xCombo1.DropDownStyle = ComboBoxStyle.DropDownList
            Me.RegPermDetailsGrid.TableStyles.Add(objTS)
            objTS.GridColumnStyles(0).Width = 0
            objTS.GridColumnStyles(0).ReadOnly = True
            objTS.GridColumnStyles(1).Width = 0
            objTS.GridColumnStyles(1).ReadOnly = False
            objTS.GridColumnStyles(2).Width = 65
            objTS.GridColumnStyles(2).HeaderText = "Item Count"
            objTS.GridColumnStyles(2).NullText = "0"
            objTS.GridColumnStyles(3).Width = 150
            objTS.GridColumnStyles(3).HeaderText = "Class Code"
            objTS.GridColumnStyles(3).ReadOnly = True
            objTS.GridColumnStyles(4).Width = 150
            objTS.GridColumnStyles(4).HeaderText = "Description"
            objTS.GridColumnStyles(4).ReadOnly = True
            objTS.GridColumnStyles(5).Width = 100
            objTS.GridColumnStyles(5).HeaderText = "Unit Price"
            objTS.GridColumnStyles(6).Width = 100
            objTS.GridColumnStyles(6).HeaderText = "Fee Due"
            objTS.GridColumnStyles(7).Width = 0
            objTS.GridColumnStyles(7).ReadOnly = True
            objTS.GridColumnStyles(8).Width = 0
            objTS.GridColumnStyles(8).ReadOnly = True
            objTS.GridColumnStyles(9).Width = 0
            objTS.GridColumnStyles(9).ReadOnly = True
            objTS.GridColumnStyles(10).Width = 0
            objTS.GridColumnStyles(10).ReadOnly = True
            objRegPermDS.Tables(0).Columns(1).DefaultValue = -1
            objRegPermDS.Tables(0).Columns(2).DefaultValue = 1
            objRegPermDS.Tables(0).Columns(5).DefaultValue = 0
            objRegPermDS.Tables(0).Columns(6).DefaultValue = 0
            objRegPermDS.Tables(0).Columns(7).DefaultValue = DNRUtil.UserID
            objRegPermDS.Tables(0).Columns(8).DefaultValue = Date.Now
            objRegPermDS.Tables(0).Columns(9).DefaultValue = DNRUtil.UserID
            objRegPermDS.Tables(0).Columns(10).DefaultValue = Date.Now
            Dim dgtbCol1 As DataGridTextBoxColumn = CType(objTS.GridColumnStyles(3), DataGridTextBoxColumn)
            dgtbCol1.TextBox.Controls.Add(xCombo1)
            AddHandler xCombo1.DropDownClosed, New EventHandler(AddressOf xcmbo1EventHandler)
            AddHandler xCombo1.Leave, New EventHandler(AddressOf xcmbo1EventHandler)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            xCombo1 = Nothing
            objTS = Nothing
            objCmd.Dispose()
            objReader = Nothing
            objConn.Dispose()
        End Try
        Me.InvoiceListBox.Enabled = False
    End Sub
    '*** Copy Reg Permit database values to text boxes for editing
    Public Sub FillRegularPermitData(ByVal intKey As Integer)
        Dim objRP As DCLData.RegPermitData = Nothing
        Try
            objRP = New DCLData.RegPermitData(intKey)
            Try
                Me.txtPermitYear.Text = objRP.RegularPermitYear.ToString
            Catch ex As Exception
            End Try
            intRegularPermitKey = objRP.RegularPermitKey
            DNRUtil.RegularPermitKey = objRP.RegularPermitKey.ToString
            Try
                Me.ComboRegClassCode.SelectedValue = objRP.RegularClassCode.ToString.Trim
            Catch ex As Exception
            End Try
            DNRUtil.PermitKey = objRP.PermitKey.ToString.Trim
            Try
                Me.txtRegPermBalance.Text = Format(DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey), "Currency")
            Catch ex As Exception
            End Try
            Try
                Me.txtDateIssued.Text = objRP.DateIssued.ToShortDateString
            Catch ex As Exception
                Me.txtDateIssued.Text = ""
            End Try
            If Val(Me.txtRegPermBalance.Text.Trim) <= 0 Then
                Me.txtRegPermBalance.ForeColor = Color.DarkBlue
            Else
                Me.txtRegPermBalance.ForeColor = Color.Red
            End If
            Try
                Me.chkVoidPermit.Checked = objRP.IsVoid
            Catch ex As Exception
            End Try
            Try
                Me.CheckBoxIsActive.Checked = objRP.IsActive
            Catch ex As Exception
            End Try
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objRP = Nothing
        End Try
        Dim objPermit As DCLData.PermitData = Nothing
        Try
            objPermit = New DCLData.PermitData(DNRUtil.PermitKey)
            Me.txtDockID.Text = objPermit.DockID.Trim
            Me.docknumber.Text = objPermit.vDockNumber
            DNRUtil.PermitNumber = objPermit.DockID.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        End Try
        'Fill Details grid control
        Dim xCombo1 As System.Windows.Forms.ComboBox = Nothing
        Dim objTS As DataGridTableStyle = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objRegPermDS = DNRUtil.GetDataset("SELECT * FROM tblRegularPermitDetail " _
                    & "WHERE RegularPermitKey = " & intKey, DNRUtil.DNRConn)
            xCombo1 = New System.Windows.Forms.ComboBox
            objTS = New DataGridTableStyle
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT RegularItemKey + '-' + ItemDescription AS Item FROM refRegularItem ", objConn)
            Me.RegPermDetailsGrid.SetDataBinding(objRegPermDS, objRegPermDS.Tables(0).TableName)
            Me.RegPermDetailsGrid.TableStyles.Clear()
            objTS.MappingName = Me.RegPermDetailsGrid.DataMember
            xCombo1.Cursor = System.Windows.Forms.Cursors.Arrow
            xCombo1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xCombo1.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xCombo1.Items.Add(objReader.Item("Item"))
            End While
            xCombo1.DropDownStyle = ComboBoxStyle.DropDownList
            Me.RegPermDetailsGrid.TableStyles.Add(objTS)
            objTS.GridColumnStyles(0).Width = 0
            objTS.GridColumnStyles(0).ReadOnly = True
            objTS.GridColumnStyles(1).Width = 0
            objTS.GridColumnStyles(1).ReadOnly = False
            objTS.GridColumnStyles(2).Width = 65
            objTS.GridColumnStyles(2).HeaderText = "Item Count"
            objTS.GridColumnStyles(3).Width = 150
            objTS.GridColumnStyles(3).HeaderText = "Class Code"
            objTS.GridColumnStyles(3).ReadOnly = True
            objTS.GridColumnStyles(4).Width = 150
            objTS.GridColumnStyles(4).HeaderText = "Description"
            objTS.GridColumnStyles(4).ReadOnly = True
            objTS.GridColumnStyles(5).Width = 100
            objTS.GridColumnStyles(5).HeaderText = "Unit Price"
            objTS.GridColumnStyles(6).Width = 100
            objTS.GridColumnStyles(6).HeaderText = "Fee Due"
            objTS.GridColumnStyles(7).Width = 0
            objTS.GridColumnStyles(7).ReadOnly = True
            objTS.GridColumnStyles(8).Width = 0
            objTS.GridColumnStyles(8).ReadOnly = True
            objTS.GridColumnStyles(9).Width = 0
            objTS.GridColumnStyles(9).ReadOnly = True
            objTS.GridColumnStyles(10).Width = 0
            objTS.GridColumnStyles(10).ReadOnly = True
            objRegPermDS.Tables(0).Columns(1).DefaultValue = intKey
            objRegPermDS.Tables(0).Columns(2).DefaultValue = 1
            objRegPermDS.Tables(0).Columns(5).DefaultValue = 0
            objRegPermDS.Tables(0).Columns(6).DefaultValue = 0
            objRegPermDS.Tables(0).Columns(7).DefaultValue = DNRUtil.UserID
            objRegPermDS.Tables(0).Columns(8).DefaultValue = Date.Now
            objRegPermDS.Tables(0).Columns(9).DefaultValue = DNRUtil.UserID
            objRegPermDS.Tables(0).Columns(10).DefaultValue = Date.Now
            Dim dgtbCol1 As DataGridTextBoxColumn = CType(objTS.GridColumnStyles(3), DataGridTextBoxColumn)
            dgtbCol1.TextBox.Controls.Add(xCombo1)
            AddHandler xCombo1.DropDownClosed, New EventHandler(AddressOf xcmbo1EventHandler)
            AddHandler xCombo1.Leave, New EventHandler(AddressOf xcmbo1EventHandler)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            xCombo1 = Nothing
            objTS = Nothing
            objCmd.Dispose()
            objReader = Nothing
            objConn.Dispose()
        End Try
        Dim dsRegInv As System.Data.DataSet = Nothing
        Try
            dsRegInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber " _
                    + "UNION SELECT InvoiceKey, InvoiceNumber " _
                    + "FROM tblInvoice WHERE RegularPermitKey = " + DNRUtil.RegularPermitKey.ToString.Trim _
                    + " AND PermitType = 'R' ", DNRUtil.DNRConn)
            Me.InvoiceListBox.DataSource = dsRegInv.Tables(0)
            Me.InvoiceListBox.ValueMember = dsRegInv.Tables(0).Columns(0).ColumnName.Trim
            Me.InvoiceListBox.DisplayMember = dsRegInv.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            dsRegInv.Dispose()
        End Try
        Me.InvoiceListBox.Enabled = True
    End Sub

    'event handler to copy combo value to grid cell and calculate fees
    Private Sub xcmbo1EventHandler(ByVal Sender As Object, ByVal e As System.EventArgs)
        Try
            Dim intRow As Integer = Me.RegPermDetailsGrid.CurrentCell.RowNumber
            Me.RegPermDetailsGrid.SetDataBinding(objRegPermDS, objRegPermDS.Tables(0).TableName)
            Me.RegPermDetailsGrid.Item(intRow, 3) = Microsoft.VisualBasic.Left(Sender.Text, 1)
            Me.RegPermDetailsGrid.Item(intRow, 4) = Sender.Text
        Catch ex As Exception
            DNRUtil.ErrorLogger(ex)
        End Try
    End Sub

    '*** Initialize Reg Permit text boxes to blank values
    Private Sub BlankRegularPermitData()
        Me.txtDateIssued.Text = ""
        Me.txtPermitYear.Text = ""
        Me.txtDockID.Text = ""
        Me.InvoiceListBox.DataSource = Nothing
        Me.RegPermDetailsGrid.DataSource = Nothing
        Me.NewPermitLabel.Visible = False
    End Sub

    Private Sub QuickPermSave()
        Dim objRegPerm As New DCLData.RegPermitData(CType(DNRUtil.RegularPermitKey, Integer))
        objRegPerm.IsActive = True
        objRegPerm.SaveRecord()
    End Sub

    '*** Save permit data
    Private Sub ButtonPermitSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPermitSave.Click
        If Len(Me.txtPermitYear.Text.Trim) = 0 Then
            MessageBox.Show("Please enter a Permit Year for this Permit Record!", "Missing Year", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim NewRec As Boolean = False
        NewRec = Me.NewPermitLabel.Visible
        Dim objRegPerm As DCLData.RegPermitData = Nothing
        Dim objBasePerm As DCLData.PermitData = Nothing
        Dim objOwnership As DCLData.OwnershipData = Nothing
        DNRUtil.DockID = Me.txtDockID.Text.Trim
        Try
            If DNRUtil.RegularPermitKey = "-1" Then
                objRegPerm = New DCLData.RegPermitData
            Else
                objRegPerm = New DCLData.RegPermitData(CType(DNRUtil.RegularPermitKey, Integer))
            End If
            objBasePerm = New DCLData.PermitData(CType(DNRUtil.PermitKey, Integer))
            objBasePerm.DockID = DNRUtil.DockID.Trim
            objBasePerm.LastModified = Date.Now
            objBasePerm.UserID = DNRUtil.UserID.Trim
            If objBasePerm.HasData = False Then
                objBasePerm.CreateDate = Date.Now
                objBasePerm.CreateID = DNRUtil.UserID
                objBasePerm.OwnKey = CType(DNRUtil.OwnershipKey, Integer)
                DNRUtil.PermitKey = objBasePerm.SaveNewRec
            Else
                objBasePerm.SaveRecord()
            End If
            Try
                objRegPerm.DateIssued = Me.txtDateIssued.Text
            Catch ex As Exception
                objRegPerm.DateIssued = #1/1/1800#
            End Try
            objRegPerm.PermitKey = DNRUtil.PermitKey.Trim
            objRegPerm.RegularPermitYear = Me.txtPermitYear.Text
            objRegPerm.RegularClassCode = Me.ComboRegClassCode.SelectedValue
            objRegPerm.LastModified = Date.Now
            objRegPerm.UserID = DNRUtil.UserID
            If NewRec = True Then
                objRegPerm.CreateDate = Date.Now()
                objRegPerm.CreateID = DNRUtil.UserID
                DNRUtil.RegularPermitKey = objRegPerm.SaveNewRec()
            End If
            objRegPerm.IsVoid = Me.chkVoidPermit.Checked
            objRegPerm.IsActive = Me.CheckBoxIsActive.Checked
            objRegPerm.SaveRecord()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objRegPerm = Nothing
            objBasePerm = Nothing
        End Try
        ' Now save the details grid data
        '        If NewRec = True Then
        Dim intRow As Integer = 0
        Try
            For intRow = 0 To Me.objRegPermDS.Tables(0).Rows.Count
                Me.RegPermDetailsGrid.Item(intRow, 1) = CType(DNRUtil.RegularPermitKey, Integer)
                If Me.RegPermDetailsGrid.Item(intRow, 2) < 1 Then
                    Me.RegPermDetailsGrid.Item(intRow, 2) = 1
                    MessageBox.Show("Negative Item Counts are not allowed!  Changing Item Count value to 1.", "Invalid Item Count!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                If Me.objRegPermDS.Tables(0).Rows(intRow).Item(2) < 1 Then
                    Me.objRegPermDS.Tables(0).Rows(intRow).Item(2) = 1
                    MessageBox.Show("Negative Item Counts are not allowed!  Changing Item Count value to 1.", "Invalid Item Count!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Next
        Catch ex As Exception
        End Try
        'For intRow = 0 To Me.RegPermDetailsGrid.VisibleRowCount - 2
        '    MessageBox.Show(Me.RegPermDetailsGrid.Item(intRow, 1).ToString)
        'Next
        'End If
        'Dim x As Integer = 0
        'Try
        '    For x = 0 To Me.RegPermDetailsGrid.VisibleRowCount - 1
        '        If Me.RegPermDetailsGrid.Item(x, 2) < 1 Then
        '            Me.RegPermDetailsGrid.Item(x, 2) = 1
        '        End If
        '    Next x
        'Catch ex As Exception
        'End Try
        'Dim introw2 As Integer = 0
        'For introw2 = 0 To Me.objRegPermDS.Tables(0).Rows.Count - 1
        '    If Me.objRegPermDS.Tables(0).Rows(introw2).Item(2) < 1 Then
        '        Me.objRegPermDS.Tables(0).Rows(introw2).Item(2) = 1
        '    End If
        'Next
        Dim objRegPermDA As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim objRegPermCB As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            objRegPermDA = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblRegularPermitDetail ", DNRUtil.DNRConn)
            objRegPermCB = New System.Data.SqlClient.SqlCommandBuilder(objRegPermDA)
            objRegPermDA.UpdateCommand = objRegPermCB.GetUpdateCommand
            objRegPermDA.InsertCommand = objRegPermCB.GetInsertCommand
            objRegPermDA.DeleteCommand = objRegPermCB.GetDeleteCommand
            objRegPermDA.Update(objRegPermDS.Tables(0))
            objRegPermDS.Tables(0).AcceptChanges()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objRegPermDA = Nothing
            objRegPermCB = Nothing
        End Try
        Me.NewPermitLabel.Visible = False
        MessageBox.Show("This Permit Record has been Saved.", "Permit Saved", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Me.Close()
    End Sub

    Public Sub InvoiceListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles InvoiceListBox.DoubleClick
        DNRUtil.InvoiceKey = Me.InvoiceListBox.SelectedValue
        '        Invoice.txtPermitKey.Text = DNRUtil.PermitKey
        '        Invoice.txtRegOrSpec.Text = "R"
        DNRUtil.PermitType = "R"
        '        DNRUtil.PermitKey = CType(Me.txtPermitKey.Text, Integer)
        '        DNRUtil.RegularPermitKey = CType(Me.txtRegPermKey.Text, Integer)
        '        objInvoiceForm.txtPermitNumber.Text = Me.txtDockID.Text
        If Me.InvoiceListBox.SelectedValue = -1 Then
            Me.CheckBoxIsActive.Checked = True
            Call QuickPermSave()
        End If
        Invoice.ShowDialog()
        Dim dsRegInv As System.Data.DataSet = Nothing
        Try
            dsRegInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber " _
                    + "UNION SELECT InvoiceKey, InvoiceNumber " _
                    + "FROM tblInvoice WHERE RegularPermitKey = " + DNRUtil.RegularPermitKey.ToString.Trim _
                    + " AND PermitType = 'R' ", DNRUtil.DNRConn)
            Me.InvoiceListBox.DataSource = dsRegInv.Tables(0)
            Me.InvoiceListBox.ValueMember = dsRegInv.Tables(0).Columns(0).ColumnName.Trim
            Me.InvoiceListBox.DisplayMember = dsRegInv.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            dsRegInv.Dispose()
        End Try

        'DNRUtil.InvoiceKey = Me.InvoiceListBox.SelectedValue
        'Dim objInvoiceForm As New Invoice
        'objInvoiceForm.txtPermitKey.Text = fPermitKey
        'objInvoiceForm.txtRegOrSpec.Text = "R"
        'DNRUtil.PermitType = "R"
        'DNRUtil.PermitKey = CType(Me.txtPermitKey.Text, Integer)
        'DNRUtil.RegularPermitKey = CType(Me.txtRegPermKey.Text, Integer)
        ''        objInvoiceForm.txtPermitNumber.Text = Me.txtDockID.Text
        'objInvoiceForm.txtPermitNumber.Text = DNRUtil.PermitNumber
        'Dim objRegPerm As New DCLData.RegPermitData(DNRUtil.RegularPermitKey)
        'objInvoiceForm.txtInvoiceAmount.Text = DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey).ToString.Trim
        'objInvoiceForm.txtInvoiceDate.Text = Date.Now.ToString.Trim
        'objInvoiceForm.txtInvoiceNumber.Text = Microsoft.VisualBasic.Right(Year(Date.Now).ToString.Trim, 2) + "-" + DCLPMain.GetMaxInv()
        'objInvoiceForm.ShowDialog()
    End Sub

    ' Validation event fills in the fee grid columns based on number and permity type
    Private Sub RegPermDetailsGrid_CurrentCelLChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RegPermDetailsGrid.CurrentCellChanged
        Dim xRow As DataRow
        Dim intFee As Decimal
        Try
            Dim intRow As Integer = Me.RegPermDetailsGrid.CurrentCell.RowNumber
            If Me.RegPermDetailsGrid.Item(intRow, 6) = 0 Then
                xRow = DNRUtil.GetARow("Select ItemFee FROM refRegularItem WHERE RegularItemKey = '" _
                        & Me.RegPermDetailsGrid.Item(intRow, 3).ToString & "'", DNRUtil.DNRConn)
                intFee = xRow.Item("ItemFee")
                Me.RegPermDetailsGrid.Item(intRow, 5) = System.Decimal.Round(intFee, 2)
                intFee = intFee * CType(Me.RegPermDetailsGrid.Item(intRow, 2), Integer)
                Me.RegPermDetailsGrid.Item(intRow, 6) = System.Decimal.Round(intFee, 2)
                Dim x As Integer = 0
                Try
                    For x = 0 To Me.RegPermDetailsGrid.VisibleRowCount
                        If sender.item(x, 2) < 1 Then
                            sender.item(x, 2) = 1
                            MessageBox.Show("Negative Item Counts are not allowed!  Changing Item Count value to 1.", "Invalid Item Count!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Next x
                Catch ex As Exception
                End Try
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            xRow = Nothing
        End Try
    End Sub

    '*** button click that prints the regular permit for the active regular permit edit form 
    Private Sub RegPrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegPrintButton.Click

        Dim objViewer As CrystalViewer = Nothing
        Dim objReport As RenewalPermit3 = Nothing
        Dim dsResultList As System.Data.DataSet = Nothing
        Dim dsResult2 As System.Data.DataSet = Nothing

        Dim objData As ReportingData.getRenewalPermitsReportDataTable
        Dim objDataSub As ReportingData.getRenewalPermitsDetailSubReportDataTable
        Dim objDataAdapter As ReportingDataTableAdapters.getRenewalPermitsReportTableAdapter
        Dim objDataSubAdapter As ReportingDataTableAdapters.getRenewalPermitsDetailSubReportTableAdapter


        Try
            objViewer = New CrystalViewer
            objReport = New RenewalPermit3

            objDataAdapter = New ReportingDataTableAdapters.getRenewalPermitsReportTableAdapter()
            objDataSubAdapter = New ReportingDataTableAdapters.getRenewalPermitsDetailSubReportTableAdapter()

            objData = objDataAdapter.GetData(Nothing, intRegularPermitKey)
            objDataSub = objDataSubAdapter.GetData(Nothing, intRegularPermitKey)

            objReport.SetDataSource(CType(objData, System.Data.DataTable))
            objReport.Subreports.Item(0).SetDataSource(CType(objDataSub, System.Data.DataTable))
            objReport.Subreports.Item(1).SetDataSource(CType(objDataSub, System.Data.DataTable))

            objViewer.CrystalReportViewer1.ReportSource = objReport
            'objViewer.CrystalReportViewer1.DisplayGroupTree = False
            objViewer.CrystalReportViewer1.ShowGotoPageButton = True
            objViewer.CrystalReportViewer1.ShowPageNavigateButtons = True
            objViewer.CrystalReportViewer1.ShowTextSearchButton = False
            objViewer.Show()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objViewer = Nothing
            objReport = Nothing
            dsResultList = Nothing
        End Try

        'Dim objReport As RegularPermit = Nothing
        'Dim xArrayList As ArrayList = Nothing
        'Dim xPDiscreteVal As CrystalDecisions.Shared.ParameterDiscreteValue = Nothing
        'Dim xParamVal As CrystalDecisions.Shared.ParameterValues = Nothing
        'Dim xPFieldDefs As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinitions = Nothing
        'Dim xPFieldDef As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinition = Nothing
        'Dim objViewer As CrystalViewer = Nothing
        'Try
        '    ' intantiate the report we want to invoke
        '    objReport = New RegularPermit
        '    ' create an arraylist to hold our paramater values(s) (remember to convert values to object type)
        '    xArrayList = New ArrayList
        '    xArrayList.Add(CType(DNRUtil.RegularPermitKey, Object))
        '    ' create the crystal parameterdiscretevalue object to house info about the paramater 
        '    xPDiscreteVal = New CrystalDecisions.Shared.ParameterDiscreteValue
        '    xPDiscreteVal.Value = xArrayList(0).ToString
        '    ' create the crystal parameter values collection and add the parameterdiscretevalue we just created 
        '    xParamVal = New CrystalDecisions.Shared.ParameterValues
        '    xParamVal.Add(xPDiscreteVal)
        '    ' create the crystal field definitions(s) and apply the values to them 
        '    xPFieldDefs = objReport.DataDefinition.ParameterFields
        '    xPFieldDef = xPFieldDefs(0)
        '    xPFieldDef.ApplyCurrentValues(xParamVal)
        '    ' instantiate the viewer, set the reportsource to our report object and show it 
        '    objViewer = New CrystalViewer
        '    objViewer.CrystalReportViewer1.ReportSource = objReport
        '    objViewer.CrystalReportViewer1.DisplayGroupTree = False
        '    objViewer.Show()
        'Catch ex As Exception
        '    Call DNRUtil.ErrorLogger(ex, True)
        'Finally
        '    objReport = Nothing
        '    xArrayList = Nothing
        '    xPDiscreteVal = Nothing
        '    xParamVal = Nothing
        '    xPFieldDefs = Nothing
        '    xPFieldDef = Nothing
        '    objViewer = Nothing
        'End Try
    End Sub

    'populate the permit type combo box
    Private Sub FillPermitTypeCombo()
        Dim objDataSet As New System.Data.DataSet
        Try
            objDataSet = DNRUtil.GetDataset("SELECT RegularClassKey, RegularClassDescription FROM refRegularClass ", DNRUtil.DNRConn)
            Me.ComboRegClassCode.DataSource = objDataSet.Tables(0)
            Me.ComboRegClassCode.ValueMember = objDataSet.Tables(0).Columns(0).ColumnName.Trim
            Me.ComboRegClassCode.DisplayMember = objDataSet.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            objDataSet.Dispose()
        End Try
    End Sub

    '*** Cancel Permit Edit
    Private Sub ButtonPermitCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonPermitCancel.Click
        Me.Close()
    End Sub

    'delete a regular permit record
    Private Sub ButtonDeleteRegPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonDeleteRegPerm.Click
        'Check if it has data and whether a payment has been made.  Don't delete if payments have been applied.  
        Dim objInv As New DCLData.InvoiceData(DNRUtil.RegularPermitKey, "R")
        If objInv.HasData = True Then
            Dim dsPay As DataSet = Nothing
            Try
                dsPay = DNRUtil.GetDataset("SELECT * FROM tblPayment WHERE InvoiceKey = " + objInv.InvoiceKey.ToString, DNRUtil.DNRConn)
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True)
            End Try
            If dsPay.Tables(0).Rows.Count > 0 Then
                MessageBox.Show("Payments have been made against this Permit.  Unable to Delete!", "Unable to Delete!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                dsPay.Dispose()
                Exit Sub
            End If
        End If
        Dim objSPDS As DataSet = Nothing
        Try
            objSPDS = DNRUtil.GetDataset("SELECT * FROM tblSpecialPermit WHERE PermitKey = " + DNRUtil.PermitKey, DNRUtil.DNRConn)
            If objSPDS.Tables(0).Rows.Count > 0 Then
                MessageBox.Show("This Permit cannot be deleted at this time because a Special Permit exists!", "Unable to Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objSPDS = Nothing
        End Try
        If DNRUtil.YesNo("Are you sure you really want to delete this Permit?") = False Then
            Exit Sub
        End If
        'delete child records as well as main permit record
        Dim conRegPerm As System.Data.SqlClient.SqlConnection = Nothing
        Dim cmdInvDel As System.Data.SqlClient.SqlCommand = Nothing
        Dim cmdDetailDel As System.Data.SqlClient.SqlCommand = Nothing
        Dim cmdRegPerm1 As System.Data.SqlClient.SqlCommand = Nothing
        Dim cmdRegPerm2 As System.Data.SqlClient.SqlCommand = Nothing
        Try
            conRegPerm = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            cmdInvDel = New System.Data.SqlClient.SqlCommand("DELETE FROM tblInvoice WHERE RegularPermitKey = " & DNRUtil.RegularPermitKey.Trim, conRegPerm)
            cmdDetailDel = New System.Data.SqlClient.SqlCommand("DELETE FROM tblRegularPermitDetail WHERE RegularPermitKey = " & DNRUtil.RegularPermitKey.Trim, conRegPerm)
            cmdRegPerm1 = New System.Data.SqlClient.SqlCommand("DELETE FROM tblRegularPermit WHERE RegularPermitKey = " & DNRUtil.RegularPermitKey.Trim, conRegPerm)
            cmdRegPerm2 = New System.Data.SqlClient.SqlCommand("DELETE FROM tblPermit WHERE PermitKey = " & DNRUtil.RegularPermitKey.Trim, conRegPerm)
            conRegPerm.Open()
            cmdInvDel.ExecuteNonQuery()
            cmdDetailDel.ExecuteNonQuery()
            cmdRegPerm1.ExecuteNonQuery()
            Try
                cmdRegPerm2.ExecuteNonQuery()
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex)
            End Try
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
        MessageBox.Show("Permit Deleted!", "Permit Deleted!", MessageBoxButtons.OK)
        Me.Close()
    End Sub

    'Private Sub ComboRegClassCode_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ComboRegClassCode.Validating
    '    If Len(Me.ComboRegClassCode.Text.Trim) = 0 Then
    '        MessageBox.Show("Class Code is required!  Please select a valid value for Class Code.", "Class Code Missing!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    'End Sub

    Private Sub txtPermitYear_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtPermitYear.Validating
        Try
            If CType(Me.txtPermitYear.Text, Integer) < Year(Now()) - 50 Or CType(Me.txtPermitYear.Text, Integer) > Year(Now()) + 10 Then
                e.Cancel = True
                Me.txtPermitYear.Select(0, Me.txtPermitYear.Text.Length)
                MessageBox.Show("Permit Year Appears to be Invalid! Please make sure you enter a valid permit year.", "Invalid Year!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            e.Cancel = True
            Me.txtPermitYear.Select(0, Me.txtPermitYear.Text.Length)
            MessageBox.Show("Permit Year Appears to be Invalid! Please make sure you enter a valid permit year.", "Invalid Year!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    'Private Sub txtDockID_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtDockID.Validating
    '    If Me.txtDockID.Text.Contains("-") = False Then
    '        MessageBox.Show("Dock ID Is required! Please make sure the Dock ID is valid." + vbCr + vbCr _
    '                + "The system will now try to assign the next valid Dock ID Number to this Permit.", "Invalid DockID", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Dim objCust As New DCLData.CustomerData(CType(DNRUtil.CustomerKey, Integer))
    '        Me.txtDockID.Text = GetDockID(objCust.CustLName.Trim)
    '        e.Cancel = True
    '        Me.txtDockID.Select(0, Me.txtDockID.Text.Length)
    '    End If
    'End Sub

    Private Function GetDockID(ByVal strLName As String) As String
        Dim rowDock As System.Data.DataRow = Nothing
        Try
            Dim intDI As Integer = Asc(strLName) - 64
            Dim strDI1 As String = intDI.ToString.Trim + "-"
            Dim strDI2 As String = ""
            rowDock = DNRUtil.GetARow("SELECT DockID AS Dock FROM tblPermit " _
                    + "WHERE DockIDNumber = " _
                    + "(SELECT MAX(DockIDNumber) FROM tblPermit WHERE " _
                    + "DockID LIKE '" + strDI1 + "%')", DNRUtil.DNRConn)
            strDI2 = rowDock.Item(0).ToString.Remove(0, Len(strDI1))
            intDI = CType(strDI2, Integer) + 1
            strDI2 = intDI.ToString.Trim
            DNRUtil.DockID = strDI1 + strDI2
            return dnrutil.DockID
        Catch ex As Exception
            Return DNRUtil.DockID
        Finally
            rowDock = Nothing
        End Try
    End Function

    Private Sub txtDockID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDockID.TextChanged
        Me.txtDockID.Text = Me.txtDockID.Text.Trim
        If Len(Me.txtDockID.Text) > 6 Then
            MessageBox.Show("Dock ID Length is limited to 6 characters.  Truncating!", "Illegal Dock ID Length", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.txtDockID.Text = Microsoft.VisualBasic.Left(Me.txtDockID.Text, 6).Trim
        End If
    End Sub

    Private Sub RegPermDetailsGrid_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles RegPermDetailsGrid.Validating
        Dim xRow As DataRow
        Dim intFee As Decimal
        Try
            Dim intRow As Integer = Me.RegPermDetailsGrid.CurrentCell.RowNumber
            If Me.RegPermDetailsGrid.Item(intRow, 6) = 0 Then
                xRow = DNRUtil.GetARow("Select ItemFee FROM refRegularItem WHERE RegularItemKey = '" _
                        & Me.RegPermDetailsGrid.Item(intRow, 3).ToString & "'", DNRUtil.DNRConn)
                intFee = xRow.Item("ItemFee")
                Me.RegPermDetailsGrid.Item(intRow, 5) = System.Decimal.Round(intFee, 2)
                intFee = intFee * CType(Me.RegPermDetailsGrid.Item(intRow, 2), Integer)
                Me.RegPermDetailsGrid.Item(intRow, 6) = System.Decimal.Round(intFee, 2)
                Dim x As Integer = 0
                Try
                    For x = 0 To Me.RegPermDetailsGrid.VisibleRowCount
                        If sender.item(x, 2) < 1 Then
                            sender.item(x, 2) = 1
                            MessageBox.Show("Negative Item Counts are not allowed!  Changing Item Count value to 1.", "Invalid Item Count!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Next x
                Catch ex As Exception
                End Try
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            xRow = Nothing
        End Try
    End Sub

End Class