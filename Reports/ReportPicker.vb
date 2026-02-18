Imports system.Data.SqlClient

Public Class ReportPicker

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click
        Call RunReport()
    End Sub

    Private Sub RunReport()
        'Trace.WriteLineIf(DNRUtil.TRACE_SWITCH.TraceVerbose, "Debug of Crystal Reports")
        Dim blnShowTree As Boolean = False
        Dim objReport As CrystalDecisions.CrystalReports.Engine.ReportDocument = Nothing
        Dim myadapter As System.ComponentModel.Component = Nothing
        Dim objResult As System.Data.DataTable
        Dim objDataSet As DCLPermits.CDReport
        Dim strCD As String

        Dim connection As System.Data.SqlClient.SqlConnection = Nothing
        Dim command As System.Data.SqlClient.SqlCommand
        Dim dataAdapter As System.Data.SqlClient.SqlDataAdapter
        Dim myData As New DataSet

        Try
            Select Case Me.ReportList.SelectedItem.ToString

                Case Is = "Fee Schedule"
                    objReport = New FeeSchedule

                Case Is = "Launch Ramp And Service Notice"
                    objReport = New rptLaunchRampAndService
                    blnShowTree = True
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.vwPropertyOwners4RptTableAdapter
                    objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.vwPropertyOwners4RptTableAdapter).GetData()
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Late Notice"
                    objReport = New LateNoticeReport
                    blnShowTree = True
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspLatePaymentsTableAdapter
                    Dim strEffDate As String
                    strEffDate = Microsoft.VisualBasic.InputBox("Please enter an Effective Date:" + vbCrLf + vbCrLf + "(Only records created prior to the Effective Date will appear)", "Effective Date", Format(DateTime.Now, "Short Date").ToString)
                    objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspLatePaymentsTableAdapter).GetData(CType(strEffDate, Date))
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Property Listing"
                    objReport = New PropertyListing
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspCustomerYearTableAdapter
                    Dim strYear As String = DateTime.Now.Year.ToString
                    strYear = Microsoft.VisualBasic.InputBox("Please enter a Year to report on: ", "Year", DateTime.Now.Year.ToString)



                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.uspCustomerYear", connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.Add("@PermitYear", SqlDbType.Int).Value = CType(strYear, Int32)
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    'objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspCustomerYearTableAdapter).GetData(CType(strYear, Integer))
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Payments"
                    objReport = New Payments
                    blnShowTree = True
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.vwPaymentsTableAdapter
                    objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.vwPaymentsTableAdapter).GetData()
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Mailing Labels"
                    objReport = New MailingLabels
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspCustomerYearTableAdapter
                    strCD = Microsoft.VisualBasic.InputBox("Please enter a Year: ", "Year", "")
                    objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspCustomerYearTableAdapter).GetData(Int32.Parse(strCD))
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "CD Reprint"
                    Dim strFY As String = ""
                    objReport = New CDReprint
                    myadapter = New DCLPermits.CDReportTableAdapters.uspCDReprintTableAdapter
                    strCD = Microsoft.VisualBasic.InputBox("Please enter a CD Number: ", "CD Number", "")
                    strFY = Microsoft.VisualBasic.InputBox("Please enter a Fiscal Year: ", "Fiscal Year", DateTime.Now.Year.ToString)
                    objDataSet = New DCLPermits.CDReport()
                    objDataSet.EnforceConstraints = False
                    CType(myadapter, CDReportTableAdapters.uspCDReprintTableAdapter).Fill(objDataSet.uspCDReprint, CType(strCD, System.Nullable(Of Integer)), CType(strFY, System.Nullable(Of Integer)))
                    objReport.SetDataSource(CType(objDataSet.uspCDReprint, System.Data.DataTable))

                Case Is = "Sticker Letters for CD _____"
                    Dim strFY As String = ""
                    objReport = New StickerLetter
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspStickerLetterTableAdapter
                    strCD = Microsoft.VisualBasic.InputBox("Please enter a CD Number: ", "CD Number", "")
                    strFY = Microsoft.VisualBasic.InputBox("Please enter a Fiscal Year: ", "Fiscal Year", DateTime.Now.Year.ToString)
                    objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspStickerLetterTableAdapter).GetData(strCD, strFY)
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Lake Address - Dock ID"
                    'Dim strFY As String = ""
                    'Dim strSortBy As String = "DOCKID"
                    'objReport = New LakeAddress
                    'myadapter = New DCLPermits.DataSetReportsTableAdapters.uspLakeAddressTableAdapter
                    'strFY = Microsoft.VisualBasic.InputBox("Please enter a Fiscal Year: ", "Fiscal Year", DateTime.Now.Year.ToString)
                    'strSortBy = Microsoft.VisualBasic.InputBox("Please enter a Sort Order (Either DOCKID or NAME): ", "Sort Order", "DOCKID")
                    'objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspLakeAddressTableAdapter).GetData(strFY, strSortBy)
                    'objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                    objReport = New LakeAddress
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspLakeAddressTableAdapter
                    Dim strYear As String = DateTime.Now.Year.ToString
                    strYear = Microsoft.VisualBasic.InputBox("Please enter a Year to report on: ", "Year", DateTime.Now.Year.ToString)
                    Dim strSortBy As String = "DOCKID"
                    strSortBy = Microsoft.VisualBasic.InputBox("Sort By DOCKID or NAME: ", "NAME", "DOCKID")

                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.uspLakeAddress", connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.Add("@PermitYear", SqlDbType.Int).Value = CType(strYear, Int32)
                    command.Parameters.Add("@SortBy", SqlDbType.Char).Value = strSortBy
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    'objResult = CType(myadapter, DCLPermits.DataSetReportsTableAdapters.uspCustomerYearTableAdapter).GetData(CType(strYear, Integer))
                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Lake Address - Dock ID (Active and Inactive)"

                    objReport = New LakeAddress_ActiveInactive
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspLakeAddress_ActiveInactiveTableAdapter
                    Dim strYear As String = DateTime.Now.Year.ToString
                    strYear = Microsoft.VisualBasic.InputBox("Please enter a Year to report on (or ALL): ", "Year", DateTime.Now.Year.ToString)
                    If Trim(UCase(strYear)) = "ALL" Then
                        strYear = "-1"
                    End If

                    Dim strStyle As String = "1. Both Active and Inactive" & vbCrLf & "2. Active Only" & vbCrLf & "3. Inactive Only"
                    strStyle = Microsoft.VisualBasic.InputBox(strStyle, "Which Permits", "1")

                    Dim strSortBy As String = "DOCKID"
                    strSortBy = Microsoft.VisualBasic.InputBox("Sort By DOCKID or NAME: ", "NAME", "DOCKID")

                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.uspLakeAddress_ActiveInactive", connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.Add("@PermitYear", SqlDbType.Int).Value = CType(strYear, Int32)
                    command.Parameters.Add("@SortBy", SqlDbType.Char).Value = strSortBy
                    command.Parameters.Add("@Style", SqlDbType.Char).Value = strStyle
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Type 'A' Report"

                    objReport = New TypeA
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspTypeAReportTableAdapter
                    Dim strYear As String = DateTime.Now.Year.ToString
                    strYear = Microsoft.VisualBasic.InputBox("Please enter a Permit Year to report on: ", "Permit Year", DateTime.Now.Year.ToString)
                    Dim strReportList As String = "A. Type A  (private)" & vbCrLf & "D. Misc (private)" & vbCrLf & "E. Type A (rental)" & vbCrLf & "F. Common" & vbCrLf & "I. Commercial Slips" & vbCrLf & "L. Rental Boat Fleet (Motorized)"
                    strReportList = UCase(Microsoft.VisualBasic.InputBox(strReportList, "Type A Report", "A"))

                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.uspTypeAReport", connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.Add("@PermitYear", SqlDbType.Int).Value = CType(strYear, Int32)
                    command.Parameters.Add("@Style", SqlDbType.Char).Value = strReportList
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "DOC#, Map#, Parcel"

                    objReport = New PropMapParcelDoc
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.getVwPropMapParcelDocReportTableAdapter

                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.getVwPropMapParcelDocReport", connection)
                    command.CommandType = CommandType.StoredProcedure
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Is = "Mooring Bouys"

                    objReport = New Bouys
                    myadapter = New DCLPermits.DataSetReportsTableAdapters.uspBouysReportTableAdapter
                    Dim strYear As String = DateTime.Now.Year.ToString
                    strYear = Microsoft.VisualBasic.InputBox("Please enter a Permit Year to report on: ", "Permit Year", DateTime.Now.Year.ToString)
                    Dim strReportList As String = "C. Private" & vbCrLf & "G. Rental"
                    strReportList = UCase(Microsoft.VisualBasic.InputBox(strReportList, "Private", "C"))

                    connection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
                    command = New SqlClient.SqlCommand("dbo.uspBouysReport", connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.Add("@PermitYear", SqlDbType.Int).Value = CType(strYear, Int32)
                    command.Parameters.Add("@Style", SqlDbType.Char).Value = strReportList
                    dataAdapter = New SqlClient.SqlDataAdapter(command)
                    dataAdapter.Fill(myData)
                    objResult = myData.Tables(0)

                    objReport.SetDataSource(CType(objResult, System.Data.DataTable))

                Case Else

            End Select
            '            Dim objRptDataSet As System.Data.DataSet
            '            objRptDataSet = DNRUtil.GetDataset("SELECT * FROM refRegularItem ", DNRUtil.DNRConn)
            'objReport.DataSourceConnections.Clear()
            '            objReport.SetDataSource(objRptDataSet)

            'objExamInfoCollection = ReportsDataHelper.getExamInfoCollection();
            'CrystalDecisions.CrystalReports.Engine.ReportDocument objEXAMInfoReport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
            'objEXAMInfoReport.Load(Server.MapPath(strCrystalReportName));
            'objEXAMInfoReport.SetDataSource(objExamInfoCollection);
            'objEXAMInfoReport.SetDatabaseLogon(strCrystalReportDBLogin, strCrystalReportDBPassword);
            '((CrystalDecisions.Web.CrystalReportViewer)this.FindControl("CrystalReportViewer1")).ReportSource = objEXAMInfoReport;


            'objReport.Database.Tables(0).LogOnInfo.ConnectionInfo.IntegratedSecurity = True
            'objReport.Database.Tables(0).LogOnInfo.ConnectionInfo.UserID = DNRUtil.UserID
            'objReport.Database.Tables(0).LogOnInfo.ConnectionInfo.DatabaseName = "DNRDCLPermits"
            'objReport.Database.Tables(0).LogOnInfo.ConnectionInfo.Type = CrystalDecisions.Shared.ConnectionInfoType.SQL
            'objReport.Database.Tables(0).LogOnInfo.ConnectionInfo.ServerName = "DNRSQLT1"

            Dim objViewer As New CrystalViewer
            objViewer.CrystalReportViewer1.ReportSource = objReport
            'objViewer.CrystalReportViewer1.DisplayGroupTree = blnShowTree
            objViewer.Show()

        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            If (Not connection Is Nothing) Then
                If connection.State <> ConnectionState.Closed Then
                    connection.Close()
                End If
            End If

            connection = Nothing
        End Try
    End Sub


    Private Sub CncelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CncelButton.Click
        Me.Close()
    End Sub

    Private Sub ReportList_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ReportList.DoubleClick
        'Trace.WriteLineIf(DNRUtil.TRACE_SWITCH.TraceVerbose, DNRUtil.UserID + "is clicking the print report button")
        Call RunReport()
    End Sub

    Private Sub ButtonExportSpreadsheet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonExportSpreadsheet.Click
        Dim objSaveFile As New SaveFileDialog
        Dim strFile2Save As String = ""
        Dim strDataLine As String = ""
        Dim objReader As SqlDataReader = Nothing
        Dim objCommand As SqlCommand = Nothing
        Dim objConnection As SqlConnection = Nothing
        Dim objStreamer As System.IO.StreamWriter = Nothing
        Dim strColumn As String = ""
        objSaveFile.AddExtension = True
        objSaveFile.CreatePrompt = False
        objSaveFile.DefaultExt = "csv"
        objSaveFile.Filter = "Comma Separated Value Files (*.csv)|*.csv"
        objSaveFile.OverwritePrompt = False
        objSaveFile.Title = "Export Comma Delimited File As:"
        objSaveFile.ValidateNames = True
        If objSaveFile.ShowDialog = Windows.Forms.DialogResult.OK Then
            strFile2Save = objSaveFile.FileName.ToString.Trim
        Else
            strFile2Save = ""
            Exit Sub
        End If
        objStreamer = New System.IO.StreamWriter(strFile2Save, False)
        objSaveFile = Nothing
        Try
            objCommand = New SqlCommand("uspGetAddresses ")
            objCommand.CommandType = CommandType.StoredProcedure
            objCommand.Parameters.Clear()
            objConnection = New SqlConnection(DNRUtil.DNRConn.ToString)
            objCommand.Connection = objConnection
            objCommand.Connection.Open()
            objReader = objCommand.ExecuteReader
            If objReader.HasRows = False Then
                Throw New Exception("Operation Failed.  There was a problem retrieving Address information.")
            Else
                'Write the header out as first row in the file
                Dim x As Integer = 0
                For x = 0 To objReader.FieldCount - 1
                    strDataLine = strDataLine + objReader.GetName(x).ToString.Trim + ", "
                Next
                strDataLine = strDataLine.Trim
                strDataLine = Microsoft.VisualBasic.Left(strDataLine, Microsoft.VisualBasic.Len(strDataLine) - 1)
                objStreamer.WriteLine(strDataLine)
                strDataLine = ""
                While objReader.Read()
                    For x = 0 To objReader.FieldCount - 1
                        If objReader.Item(x).ToString.Contains("-") Then
                            strDataLine = strDataLine + " " + objReader.Item(x).ToString.Replace(",", ";").Trim + ","
                        Else
                            strDataLine = strDataLine + objReader.Item(x).ToString.Replace(",", ";").Trim + ","
                        End If
                    Next
                    strDataLine = Microsoft.VisualBasic.Left(strDataLine, Microsoft.VisualBasic.Len(strDataLine) - 1)
                    objStreamer.WriteLine(strDataLine)
                    strDataLine = ""
                End While
            End If
            objReader.Close()
            objConnection.Close()
        Catch ex As Exception
            Trace.WriteLine(ex.ToString, "[ERROR : " + Date.Now.ToString("MM/dd/yyyy HH:mm:ss") + "]")
            MessageBox.Show(ex.ToString, "[ERROR : " + Date.Now.ToString("MM/dd/yyyy HH:mm:ss") + "]", MessageBoxButtons.OKCancel)
        Finally
            objConnection.Close()
            objConnection.Dispose()
            objCommand.Dispose()
            objReader = Nothing
        End Try
        MessageBox.Show("Finished Creating Address Spreadsheet. ", "Done!", MessageBoxButtons.OK)
        Me.Close()
        objStreamer.Flush()
        objStreamer.Close()
        objStreamer = Nothing
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Call DNRUtil.DoBackup()
    End Sub

End Class