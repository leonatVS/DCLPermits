Public Class SpecialPermitEdit

    Public objSpecPermDS As New System.Data.DataSet

    Private Sub SpecialPermitEdit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Call Me.BlankSpecPermData()
        DNRUtil.PermitType = "S"
        Me.Location = New Point(DCLPEdit.AnchorPanel.Location.X _
        + DCLPEdit.Left, _
        DCLPEdit.AnchorPanel.Location.Y _
        + DCLPEdit.Top + 30)
        If DNRUtil.SpecialPermitKey = "-1" Then
            Me.NewSpecLabel.Visible = True
            Me.txtSpecPermDateIssued.Text = Date.Now.ToShortDateString
            Me.txtSpecPermNumber.Text = DNRUtil.PermitNumber + "-" + GetMaxSpec(DNRUtil.PermitNumber)
            Call GoNewPerm()
        Else
            Call Me.FillSpecialPermitData(CType(DNRUtil.SpecialPermitKey, Integer))
        End If
    End Sub

    Public Sub GoNewPerm()
        Dim objTS2 As DataGridTableStyle = Nothing
        Dim xComboSP As System.Windows.Forms.ComboBox = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objSpecPermDS = DNRUtil.GetDataset("SELECT * FROM tblSpecialPermitDetail " _
                    & "WHERE SpecialPermitKey = -1 ", DNRUtil.DNRConn)
            xComboSP = New System.Windows.Forms.ComboBox
            objTS2 = New DataGridTableStyle
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT SpecialItemKey + '-' + SpecialItemDescription AS SCode FROM refSpecialItem ", objConn)
            ' Set the DataGridTableStyle.MappingName property
            ' to the table in the data source to map to.
            Me.SpecPermDetailsGrid.SetDataBinding(objSpecPermDS, objSpecPermDS.Tables(0).TableName)
            Me.SpecPermDetailsGrid.TableStyles.Clear()
            objTS2.MappingName = Me.SpecPermDetailsGrid.DataMember
            xComboSP.Cursor = System.Windows.Forms.Cursors.Arrow
            xComboSP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xComboSP.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xComboSP.Items.Add(objReader.Item("SCode"))
            End While
            xComboSP.DropDownStyle = ComboBoxStyle.DropDownList
            Me.SpecPermDetailsGrid.TableStyles.Add(objTS2)
            objTS2.GridColumnStyles(0).Width = 0
            objTS2.GridColumnStyles(0).ReadOnly = True
            objTS2.GridColumnStyles(1).Width = 0
            objTS2.GridColumnStyles(1).ReadOnly = False
            objTS2.GridColumnStyles(2).Width = 150
            objTS2.GridColumnStyles(3).Width = 150
            objTS2.GridColumnStyles(4).Width = 0
            objTS2.GridColumnStyles(2).HeaderText = "Item Code"
            objTS2.GridColumnStyles(2).ReadOnly = True
            objTS2.GridColumnStyles(3).HeaderText = "Item Description"
            objTS2.GridColumnStyles(3).ReadOnly = True
            objTS2.GridColumnStyles(5).Width = 0
            objTS2.GridColumnStyles(5).ReadOnly = True
            objTS2.GridColumnStyles(6).Width = 0
            objTS2.GridColumnStyles(6).ReadOnly = True
            objTS2.GridColumnStyles(7).Width = 0
            objTS2.GridColumnStyles(7).ReadOnly = True
            objTS2.GridColumnStyles(8).Width = 0
            objTS2.GridColumnStyles(8).ReadOnly = True
            objSpecPermDS.Tables(0).Columns(1).DefaultValue = -1
            objSpecPermDS.Tables(0).Columns(4).DefaultValue = 0
            objSpecPermDS.Tables(0).Columns(5).DefaultValue = DNRUtil.UserID
            objSpecPermDS.Tables(0).Columns(6).DefaultValue = Date.Now
            objSpecPermDS.Tables(0).Columns(7).DefaultValue = DNRUtil.UserID
            objSpecPermDS.Tables(0).Columns(8).DefaultValue = Date.Now
            Dim dgtbCol1 As DataGridTextBoxColumn = CType(objTS2.GridColumnStyles(2), DataGridTextBoxColumn)
            dgtbCol1.TextBox.Controls.Add(xComboSP)
            AddHandler xComboSP.DropDownClosed, New EventHandler(AddressOf xcmbo2EventHandler)
            AddHandler xComboSP.Leave, New EventHandler(AddressOf xcmbo2EventHandler)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objTS2 = Nothing
            objReader = Nothing
            objConn = Nothing
            objCmd = Nothing
        End Try
        Dim dsSpecInv As System.Data.DataSet = Nothing
        Try
            'Populate the Invoice Listbox Control
            dsSpecInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber ", DNRUtil.DNRConn)
            Me.SpecInvoiceBox.DataSource = dsSpecInv.Tables(0)
            Me.SpecInvoiceBox.ValueMember = dsSpecInv.Tables(0).Columns(0).ColumnName.Trim
            Me.SpecInvoiceBox.DisplayMember = dsSpecInv.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            dsSpecInv = Nothing
        End Try
    End Sub

    'populate special permit tab controls
    Public Sub FillSpecialPermitData(ByVal intKey As Integer)
        Dim objSP As DCLData.SpecialPermitData = Nothing
        Try
            objSP = New DCLData.SpecialPermitData(intKey)
            Me.txtSpecPermDateIssued.Text = Format(objSP.DateIssued, "Short Date").ToString
            If objSP.DateExpires <> #1/1/1800# Then
                Me.txtDateExpires.Text = Format(objSP.DateExpires, "Short Date").ToString
            End If
            If Me.txtDateExpires.Text = "1/1/1800" Then Me.txtDateExpires.Text = ""
            Me.txtSpecPermNumber.Text = objSP.SpecialPermitNumber
            Me.cbBelow2462.Checked = CType(objSP.Below2462Indicator, Boolean)
            Me.cbExclusive.Checked = CType(objSP.ExclusiveIndicator, Boolean)
            Me.cbZoning.Checked = CType(objSP.ZoningIndicator, Boolean)
            Me.TextDescription.Text = objSP.Description.ToString
            Me.txtSpecPermBalance.Text = DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey).ToString.Trim
            If Val(Me.txtSpecPermBalance.Text.Trim) <= 0 Then
                Me.txtSpecPermBalance.ForeColor = Color.DarkBlue
            Else
                Me.txtSpecPermBalance.ForeColor = Color.Red
            End If
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objSP = Nothing
        End Try
        'Fill Details grid control
        Dim objTS2 As DataGridTableStyle = Nothing
        Dim xComboSP As System.Windows.Forms.ComboBox = Nothing
        Dim objReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim objCmd As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objSpecPermDS = DNRUtil.GetDataset("SELECT * FROM tblSpecialPermitDetail " _
                    & "WHERE SpecialPermitKey = " & intKey, DNRUtil.DNRConn)
            xComboSP = New System.Windows.Forms.ComboBox
            objTS2 = New DataGridTableStyle
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            objCmd = New System.Data.SqlClient.SqlCommand("SELECT SpecialItemKey + '-' + SpecialItemDescription AS SCode FROM refSpecialItem ", objConn)
            ' Set the DataGridTableStyle.MappingName property
            ' to the table in the data source to map to.
            Me.SpecPermDetailsGrid.SetDataBinding(objSpecPermDS, objSpecPermDS.Tables(0).TableName)
            Me.SpecPermDetailsGrid.TableStyles.Clear()
            objTS2.MappingName = Me.SpecPermDetailsGrid.DataMember
            xComboSP.Cursor = System.Windows.Forms.Cursors.Arrow
            xComboSP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
            xComboSP.Dock = DockStyle.Fill
            objConn.Open()
            objReader = objCmd.ExecuteReader
            While objReader.Read
                xComboSP.Items.Add(objReader.Item("SCode"))
            End While
            xComboSP.DropDownStyle = ComboBoxStyle.DropDownList
            Me.SpecPermDetailsGrid.TableStyles.Add(objTS2)
            objTS2.GridColumnStyles(0).Width = 0
            objTS2.GridColumnStyles(0).ReadOnly = True
            objTS2.GridColumnStyles(1).Width = 0
            objTS2.GridColumnStyles(1).ReadOnly = True
            objTS2.GridColumnStyles(2).Width = 150
            objTS2.GridColumnStyles(3).Width = 150
            objTS2.GridColumnStyles(4).Width = 0
            objTS2.GridColumnStyles(2).HeaderText = "Item Code"
            objTS2.GridColumnStyles(3).HeaderText = "Item Description"
            objTS2.GridColumnStyles(2).ReadOnly = True
            objTS2.GridColumnStyles(3).ReadOnly = True
            objTS2.GridColumnStyles(5).Width = 0
            objTS2.GridColumnStyles(5).ReadOnly = True
            objTS2.GridColumnStyles(6).Width = 0
            objTS2.GridColumnStyles(6).ReadOnly = True
            objTS2.GridColumnStyles(7).Width = 0
            objTS2.GridColumnStyles(7).ReadOnly = True
            objTS2.GridColumnStyles(8).Width = 0
            objTS2.GridColumnStyles(8).ReadOnly = True
            objSpecPermDS.Tables(0).Columns(1).DefaultValue = intKey
            objSpecPermDS.Tables(0).Columns(4).DefaultValue = 0
            objSpecPermDS.Tables(0).Columns(5).DefaultValue = DNRUtil.UserID
            objSpecPermDS.Tables(0).Columns(6).DefaultValue = Date.Now
            objSpecPermDS.Tables(0).Columns(7).DefaultValue = DNRUtil.UserID
            objSpecPermDS.Tables(0).Columns(8).DefaultValue = Date.Now
            Dim dgtbCol1 As DataGridTextBoxColumn = CType(objTS2.GridColumnStyles(2), DataGridTextBoxColumn)
            dgtbCol1.TextBox.Controls.Add(xComboSP)
            AddHandler xComboSP.DropDownClosed, New EventHandler(AddressOf xcmbo2EventHandler)
            AddHandler xComboSP.Leave, New EventHandler(AddressOf xcmbo2EventHandler)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objTS2 = Nothing
            objReader = Nothing
            objConn = Nothing
            objCmd = Nothing
        End Try
        '        Me.SpecInvoiceBox.Enabled = False
        Dim dsSpecInv As System.Data.DataSet = Nothing
        Try
            'Populate the Invoice Listbox Control
            If DNRUtil.SpecialPermitKey.Trim <> "-1" Then
                dsSpecInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber " _
                        + "UNION SELECT InvoiceKey, InvoiceNumber " _
                        + "FROM tblInvoice WHERE SpecialPermitKey = " + DNRUtil.SpecialPermitKey.Trim, DNRUtil.DNRConn)
            Else
                dsSpecInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber ", DNRUtil.DNRConn)
            End If
            Me.SpecInvoiceBox.DataSource = dsSpecInv.Tables(0)
            Me.SpecInvoiceBox.ValueMember = dsSpecInv.Tables(0).Columns(0).ColumnName.Trim
            Me.SpecInvoiceBox.DisplayMember = dsSpecInv.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            dsSpecInv = Nothing
        End Try
    End Sub

    'evant handler for the special perm combo.  needed to stuff the cell with combo box contents
    Private Sub xcmbo2EventHandler(ByVal Sender As Object, ByVal e As System.EventArgs)
        Try
            Dim intRow As Integer = Me.SpecPermDetailsGrid.CurrentCell.RowNumber
            Me.SpecPermDetailsGrid.SetDataBinding(objSpecPermDS, objSpecPermDS.Tables(0).TableName)
            Me.SpecPermDetailsGrid.Item(intRow, 2) = Microsoft.VisualBasic.Left(Sender.text, 1)
            Me.SpecPermDetailsGrid.Item(intRow, 3) = Microsoft.VisualBasic.Right(Sender.text, Len(Sender.text) - 2)
        Catch ex As Exception
            DNRUtil.ErrorLogger(ex, True)
        End Try
    End Sub

    Private Sub ButtonSaveSpecPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonSaveSpecPerm.Click
        Dim NewRec As Boolean = False
        NewRec = Me.NewSpecLabel.Visible
        Dim objSpecPerm As DCLData.SpecialPermitData = Nothing
        Try
            objSpecPerm = New DCLData.SpecialPermitData
            objSpecPerm.PermitKey = CType(DNRUtil.PermitKey.Trim, Integer)
            If NewRec = True Then
                DNRUtil.SpecialPermitKey = objSpecPerm.SaveNewRec.ToString
            Else
                objSpecPerm.LoadData(CType(DNRUtil.SpecialPermitKey.Trim, Integer))
            End If
            objSpecPerm.Below2462Indicator = Me.cbBelow2462.Checked
            Try
                objSpecPerm.DateIssued = Me.txtSpecPermDateIssued.Text
            Catch ex As Exception
                objSpecPerm.DateIssued = #1/1/1800#
            End Try
            Try
                objSpecPerm.DateExpires = Me.txtDateExpires.Text
            Catch ex As Exception
                objSpecPerm.DateExpires = #1/1/1800#
            End Try
            objSpecPerm.ExclusiveIndicator = Me.cbExclusive.Checked
            objSpecPerm.SpecialPermitNumber = Me.txtSpecPermNumber.Text.ToString
            objSpecPerm.ZoningIndicator = Me.cbZoning.Checked
            objSpecPerm.SpecialPermitKey = CType(DNRUtil.SpecialPermitKey, Integer)
            objSpecPerm.Description = Me.TextDescription.Text.ToString
            objSpecPerm.SaveRecord()
            ' Now save the details grid data
            If NewRec = True Then
                Dim introw As Integer = 0
                Try
                    For introw = 0 To Me.objSpecPermDS.Tables(0).Rows.Count
                        Me.SpecPermDetailsGrid.Item(introw, 1) = CType(DNRUtil.SpecialPermitKey, Integer)
                    Next
                Catch ex As Exception
                End Try
            End If
            Dim objSpecPermDA As System.Data.SqlClient.SqlDataAdapter = Nothing
            Dim objSpecPermCB As System.Data.SqlClient.SqlCommandBuilder = Nothing
            Try
                objSpecPermDA = New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblSpecialPermitDetail", DNRUtil.DNRConn)
                objSpecPermCB = New System.Data.SqlClient.SqlCommandBuilder(objSpecPermDA)
                objSpecPermDA.UpdateCommand = objSpecPermCB.GetUpdateCommand
                objSpecPermDA.InsertCommand = objSpecPermCB.GetInsertCommand
                objSpecPermDA.DeleteCommand = objSpecPermCB.GetDeleteCommand
                objSpecPermDA.Update(objSpecPermDS.Tables(0))
                objSpecPermDS.Tables(0).AcceptChanges()
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True)
            Finally
                objSpecPermDA = Nothing
                objSpecPermCB = Nothing
            End Try

        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objSpecPerm = Nothing
        End Try
        Me.NewSpecLabel.Visible = False
        MessageBox.Show("This Permit Record has been Saved.", "Permit Saved", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        Me.Close()
    End Sub

    Private Sub ButtonDelSpecPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonDelSpecPerm.Click
        If DNRUtil.YesNo("Are you sure you really want to delete this Permit?") = False Then
            Exit Sub
        End If
        Dim conSpecPerm As System.Data.SqlClient.SqlConnection = Nothing
        Dim cmdSpecPerm1 As System.Data.SqlClient.SqlCommand = Nothing
        Dim cmdSpecPerm2 As System.Data.SqlClient.SqlCommand = Nothing
        Try
            conSpecPerm = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            cmdSpecPerm1 = New System.Data.SqlClient.SqlCommand("DELETE FROM tblSpecialPermit WHERE SpecialPermitKey = " & DNRUtil.SpecialPermitKey.Trim, conSpecPerm)
            cmdSpecPerm2 = New System.Data.SqlClient.SqlCommand("DELETE FROM tblPermit WHERE PermitKey = " & DNRUtil.PermitKey.Trim, conSpecPerm)
            conSpecPerm.Open()
            cmdSpecPerm1.ExecuteNonQuery()
            Try
                cmdSpecPerm2.ExecuteNonQuery()
            Catch ex As Exception
            End Try
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            conSpecPerm = Nothing
            cmdSpecPerm1 = Nothing
            cmdSpecPerm2 = Nothing
        End Try
        Me.Close()
    End Sub

    Private Sub SpecInvoiceBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SpecInvoiceBox.DoubleClick
        DNRUtil.InvoiceKey = Me.SpecInvoiceBox.SelectedValue
        Try
            DNRUtil.PermitType = "S"
            If DNRUtil.SpecPermFee = 0 Then
                DNRUtil.SpecPermFee = Me.GetSpecPermitFee
            End If
            '            Invoice.txtInvoiceAmount.Text = DNRUtil.SpecPermFee.ToString
            '            Invoice.txtInvoiceNumber.Text = ""
            '            Invoice.txtInvoiceDate.Text = Format(Date.Now, "Short Date").Trim
            '            Invoice.txtInvoiceNumber.Text = Microsoft.VisualBasic.Right(Year(Date.Now).ToString.Trim, 2) + "-" + DCLPMain.GetMaxInv()
            Invoice.ShowDialog()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        End Try
        Dim dsSpecInv As System.Data.DataSet = Nothing
        Try
            'Populate the Invoice Listbox Control
            dsSpecInv = DNRUtil.GetDataset("SELECT -1 AS InvoiceKey, 'Add a New Invoice' AS InvoiceNumber " _
                    + "UNION SELECT InvoiceKey, InvoiceNumber " _
                    + "FROM tblInvoice WHERE SpecialPermitKey = " + DNRUtil.SpecialPermitKey.ToString.Trim, DNRUtil.DNRConn)
            Me.SpecInvoiceBox.DataSource = dsSpecInv.Tables(0)
            Me.SpecInvoiceBox.ValueMember = dsSpecInv.Tables(0).Columns(0).ColumnName.Trim
            Me.SpecInvoiceBox.DisplayMember = dsSpecInv.Tables(0).Columns(1).ColumnName.Trim
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            dsSpecInv = Nothing
        End Try
    End Sub

    Private Function GetSpecPermitFee() As Decimal
        Dim numSpecFee As Decimal = 0
        Dim drSpecFee As System.Data.SqlClient.SqlDataReader = Nothing
        Dim ConSpecFee As System.Data.SqlClient.SqlConnection = Nothing
        Dim CmdSpecFee As System.Data.SqlClient.SqlCommand = Nothing
        Try
            ConSpecFee = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            CmdSpecFee = New System.Data.SqlClient.SqlCommand("SELECT SpecialPermitFee FROM refSpecialPermitFee ", ConSpecFee)
            ConSpecFee.Open()
            drSpecFee = CmdSpecFee.ExecuteReader
            While drSpecFee.Read
                numSpecFee = drSpecFee.Item("SpecialPermitFee")
            End While
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            drSpecFee = Nothing
            ConSpecFee = Nothing
            CmdSpecFee = Nothing
        End Try
        Return numSpecFee
    End Function

    Private Sub SpecPrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SpecPrintButton.Click
        Dim objReport As SpecialPermit = Nothing
        Dim xArrayList As ArrayList = Nothing
        Dim xPDiscreteVal As CrystalDecisions.Shared.ParameterDiscreteValue = Nothing
        Dim xParamVal As CrystalDecisions.Shared.ParameterValues = Nothing
        Dim xPFieldDefs As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinitions = Nothing
        Dim xPFieldDef As CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinition = Nothing
        Dim objViewer As CrystalViewer = Nothing
        Try
            ' intantiate the report we want to invoke
            objReport = New SpecialPermit
            ' create an arraylist to hold our paramater values(s) (remember to convert values to object type)
            xArrayList = New ArrayList
            xArrayList.Add(CType(DNRUtil.SpecialPermitKey, Object))
            ' create the crystal parameterdiscretevalue object to house info about the paramater 
            xPDiscreteVal = New CrystalDecisions.Shared.ParameterDiscreteValue
            xPDiscreteVal.Value = xArrayList(0).ToString
            ' create the crystal parameter values collection and add the parameterdiscretevalue we just created 
            xParamVal = New CrystalDecisions.Shared.ParameterValues
            xParamVal.Add(xPDiscreteVal)
            ' create the crystal field definitions(s) and apply the values to them 
            xPFieldDefs = objReport.DataDefinition.ParameterFields
            xPFieldDef = xPFieldDefs(0)
            xPFieldDef.ApplyCurrentValues(xParamVal)
            ' instantiate the viewer, set the reportsource to our report object and show it 
            objViewer = New CrystalViewer
            objViewer.CrystalReportViewer1.ReportSource = objReport
            'objViewer.CrystalReportViewer1.DisplayGroupTree = False
            objViewer.Show()
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            objReport = Nothing
            xArrayList = Nothing
            xPDiscreteVal = Nothing
            xParamVal = Nothing
            xPFieldDefs = Nothing
            xPFieldDef = Nothing
            objViewer = Nothing
        End Try
    End Sub

    ' function to return the maximum special permit number
    Private Function GetMaxSpec(ByVal strDockID As String) As String
        Dim intMax As Integer = 0
        Dim xReader As System.Data.SqlClient.SqlDataReader = Nothing
        Dim xCon As System.Data.SqlClient.SqlConnection = Nothing
        Dim xCommand As Data.SqlClient.SqlCommand = Nothing
        Try
            xCon = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            xCommand = New System.Data.SqlClient.SqlCommand("SELECT " _
                        + "MAX(CAST(RIGHT(SpecialPermitNumber, 3) AS INT)) " _
                        + "AS MaxSpec FROM tblSpecialPermit WHERE SpecialPermitNumber LIKE '%" + strDockID + "%' ", xCon)
            xCon.Open()
            xReader = xCommand.ExecuteReader
            Try
                While xReader.Read
                    intMax = CType(xReader.Item("MaxSpec"), Integer)
                End While
            Catch ex As Exception
                intMax = 0
            End Try
            intMax = intMax + 1
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
        Finally
            xReader = Nothing
            xCon = Nothing
            xCommand = Nothing
        End Try
        Return intMax.ToString.Trim.PadLeft(4, "0")
    End Function

    'blank fields on the specified tab
    Private Sub BlankSpecPermData()
        Me.txtSpecPermNumber.Text = ""
        Me.txtSpecPermDateIssued.Text = ""
        Me.cbBelow2462.Checked = False
        Me.cbExclusive.Checked = False
        Me.cbZoning.Checked = False
        Me.TextDescription.Text = ""
        '        Me.txtSpecialPermitKey.Text = ""
        '        Me.txtPermKey.Text = ""
        Me.txtDateExpires.Text = ""
        Me.SpecInvoiceBox.DataSource = Nothing
        Me.NewSpecLabel.Visible = False
    End Sub

    ' cancel button
    Private Sub ButtonCancSpecPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCancSpecPerm.Click
        Me.Close()
    End Sub

    Private Sub txtDateExpires_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtDateExpires.Validating
        If Me.txtSpecPermDateIssued.Text <> "" Then
            Try
                If CType(sender.text, Date) < CType(Me.txtSpecPermDateIssued.Text, Date) Then
                    MessageBox.Show("Warning:  Expiration Date occurs before Issue Date!  Please fix!", "Illegal Expiration Date!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Warning:  Expiration Date does not appear to be a valid date format!  Please fix!", "Illegal Date Format!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub
End Class