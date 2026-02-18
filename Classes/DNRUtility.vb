Imports System.Diagnostics
Imports System.Configuration

Public NotInheritable Class DNRUtil

    '*** DNR Utility Class
    '*** This is a work in Progress
    '*** Contains various commonly used routines
    '*** Application Services Team

    ' 10/7/2005 - Added the IsUserInGrp Function to facilitate Active Directory Security
    ' 10/12/2005 - Changed all methods and properties to "shared" for ease of use
    ' 09/01/2006 - Enabled default .NET System.Diagnostics Tracing in app.config and alterd ErrLogger method. - Dana Riley

    Friend Shared TRACE_SWITCH As TraceSwitch
    Private Shared TRACE_SWITCH_NAME As String = "DCLPermits.TraceSwitch"
    Private Shared TRACE_SWITCH_DESCRIPTION As String = "Generic TraceSwitch for DCLPermits Code"


    Shared Sub New()

        Try
            TRACE_SWITCH = New TraceSwitch(TRACE_SWITCH_NAME, TRACE_SWITCH_DESCRIPTION)

            'Relative Path ...
            '           STRING_ACCESS_MODULE_PATH = ConfigurationManager.AppSettings(STRING_ACCESS_MODULE_APP_SETTINGS_KEY)

            'If (STRING_ACCESS_MODULE_PATH Is Nothing) Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_ACCESS_MODULE_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf STRING_ACCESS_MODULE_PATH.Equals("") Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_ACCESS_MODULE_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf (Not (STRING_ACCESS_MODULE_PATH.StartsWith("/") Or STRING_ACCESS_MODULE_PATH.StartsWith("\\"))) Then
            '    STRING_ACCESS_MODULE_PATH = "\\" + STRING_ACCESS_MODULE_PATH
            'End If

            'Relative Path ...
            'STRING_ACCESS_ADMIN_MODULE_PATH = ConfigurationManager.AppSettings(STRING_ACCESS_ADMIN_MODULE_APP_SETTINGS_KEY)

            'If (STRING_ACCESS_ADMIN_MODULE_PATH Is Nothing) Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_ACCESS_ADMIN_MODULE_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf STRING_ACCESS_ADMIN_MODULE_PATH.Equals("") Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_ACCESS_ADMIN_MODULE_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf (Not (STRING_ACCESS_ADMIN_MODULE_PATH.StartsWith("/") Or STRING_ACCESS_MODULE_PATH.StartsWith("\\"))) Then
            '    STRING_ACCESS_ADMIN_MODULE_PATH = "\\" + STRING_ACCESS_ADMIN_MODULE_PATH
            'End If

            'Relative Path ...
            'STRING_HELP_DOCUMENT_PATH = ConfigurationManager.AppSettings(STRING_HELP_DOCUMENT_PATH_APP_SETTINGS_KEY)

            'If (STRING_HELP_DOCUMENT_PATH Is Nothing) Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_HELP_DOCUMENT_PATH_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf STRING_HELP_DOCUMENT_PATH.Equals("") Then
            '    DNRUtil.ErrorLogger(New System.ApplicationException("The appSetting: [" + STRING_HELP_DOCUMENT_PATH_APP_SETTINGS_KEY + "] was either absent or empty."), _
            '    False, DNRUtil.TRACE_SWITCH.TraceError, TraceCategory.ERROR)
            'ElseIf (Not (STRING_HELP_DOCUMENT_PATH.StartsWith("/") Or STRING_HELP_DOCUMENT_PATH.StartsWith("\\"))) Then
            '    STRING_HELP_DOCUMENT_PATH = "\\" + STRING_HELP_DOCUMENT_PATH
            'End If
        Catch ex As Exception
            Try
                EventLog.WriteEntry("DCLPermits Application", ex.ToString())
            Catch objException As Exception
                'End of quiet catch logic, toss ex to user call it a day ...
                MessageBox.Show(ex.ToString(), "Unknown Error Occured", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Try

    End Sub

    '*** Returns the value portion of a key/value pair from the application's config file
    '*** when you send it a key.  Returns an empty string if the key doesn't exist
    Public Shared Function GetConfig(ByVal strKey As String) As String
        Dim ConfigReader As New System.Configuration.AppSettingsReader
        Dim strVal As String
        Try
            strVal = ConfigReader.GetValue(strKey, GetType(String))
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            strVal = ""
        End Try
        Return Trim(strVal)
    End Function

    '*** Return boolean Y/N response from a user
    '*** Usage: If YesNo("Do you wish to continue?") = True Then
    Public Shared Function YesNo(Optional ByVal ynText As String = "Are you sure you really want to " _
            & "perform the requested operation?") As Boolean
        Dim Result As DialogResult
        Try
            Result = MessageBox.Show(ynText, "Please Select Yes or No as Appropriate:", MessageBoxButtons.YesNo)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            Result = DialogResult.No
        End Try
        If Result = DialogResult.Yes Then
            Return True
        Else
            Return False
        End If
    End Function

    '*** This function trims the passed variable and removes single and double quotes from the string
    '*** and replaces them with the "alternate" quote character (unshifted tilde character)
    '*** Overload #1
    Public Shared Function CleanUpString(ByVal SearchString As String) As String
        Try
            SearchString = SearchString.Replace("'", "`").Trim.ToString
            SearchString = SearchString.Replace(Chr(34), "`").Trim.ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            SearchString = ""
        End Try
        Return SearchString
    End Function

    '*** This function trims the passed variable and removes single and double quotes from the string
    '*** Overload #2
    Public Shared Function CleanUpString(ByVal SearchString As String, ByVal CharString As String) As String
        Try
            SearchString = SearchString.Replace("'", "").Trim.ToString
            SearchString = SearchString.Replace(Chr(34), "").Trim.ToString
            SearchString = SearchString.Replace(CharString, "").Trim.ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            SearchString = ""
        End Try
        Return SearchString
    End Function

    '*** Changes a single quote character to a shift-tilde character so it doesn't effect 
    '*** field to string manipulations
    Public Shared Function ChangeQuote(ByVal SrchStr As String) As String
        Try
            SrchStr = SrchStr.Replace("'", "`").Trim.ToString
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            SrchStr = ""
        End Try
        Return SrchStr
    End Function

    '*** This will strip out all alphabetical characters, leaving only numerics
    Public Shared Function String2Number(ByVal xString As String) As String
        Dim strNewString As String = ""
        Try
            Dim str1Char As Char
            For Each str1Char In xString
                If Microsoft.VisualBasic.IsNumeric(str1Char) = True Then
                    strNewString = strNewString + str1Char.ToString.Trim
                End If
            Next
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex)
            strNewString = ""
        End Try
        Return strNewString
    End Function

    '*** Contains the current Network User Logon ID, empty string on error
    Public Shared ReadOnly Property UserID() As String
        Get
            Dim strUID As String
            Try
                strUID = System.Security.Principal.WindowsIdentity.GetCurrent.Name.ToString
                strUID = Right(strUID, Len(strUID) - InStr(strUID, "\"))
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex)
                strUID = ""
            End Try
            Return Trim(strUID)
        End Get
    End Property

    '*** Contains the current Machine Name, empty string on error
    Shared ReadOnly Property MachineID() As String
        Get
            Dim strMachID As String
            Try
                strMachID = System.Environment.MachineName.ToString
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex)
                strMachID = ""
            End Try
            Return Trim(strMachID)
        End Get
    End Property

    '*** Contains the current application directory, empty string on error
    Shared ReadOnly Property CurDir() As String
        Get
            Dim strDir As String
            Try
                strDir = System.Windows.Forms.Application.ExecutablePath().ToString
                strDir = Left(strDir, InStrRev(strDir, "\"))
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex)
                strDir = ""
            End Try
            Return Trim(strDir)
        End Get
    End Property

    '*** Creates a quick, single table data set
    Public Shared Function GetDataset(ByVal strView As String, ByVal strConnection As String) As System.Data.DataSet
        If strView.ToUpper.StartsWith("SELECT") = False Then
            strView = "SELECT * FROM " & strView
        End If
        Dim daSQL As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim dsSQL As New System.Data.DataSet
        Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            daSQL = New System.Data.SqlClient.SqlDataAdapter(strView, strConnection)
            cbSQL = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.MissingSchemaAction = MissingSchemaAction.AddWithKey
            daSQL.Fill(dsSQL)
        Catch ex As Data.SqlClient.SqlException
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            daSQL.Dispose()
            dsSQL.Dispose()
            cbSQL.Dispose()
        End Try
        Return dsSQL
    End Function

    '*** Create a quick, single row object
    Public Shared Function GetARow(ByVal strSQL As String, ByVal strConn As String) As System.Data.DataRow
        Dim daSQL As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim dsSQL As New System.Data.DataSet
        Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            daSQL = New System.Data.SqlClient.SqlDataAdapter(strSQL, strConn)
            cbSQL = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL)
            Return dsSQL.Tables(0).Rows(0)
        Catch ex As Exception
            Return Nothing
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            daSQL = Nothing
            dsSQL = Nothing
            cbSQL = Nothing
        End Try
    End Function

    '*** Returns a quick Data Adapter Object
    Public Shared Function GetADataAdapter(ByVal strSQLStatement As String, ByVal strConnection As String) As System.Data.SqlClient.SqlDataAdapter
        Dim daSQL As System.Data.SqlClient.SqlDataAdapter = Nothing
        Dim dsSQL As New System.Data.DataSet
        Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = Nothing
        Try
            daSQL = New System.Data.SqlClient.SqlDataAdapter(strSQLStatement, strConnection)
            cbSQL = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL)
        Catch ex As Exception
            Call DNRUtil.ErrorLogger(ex, True)
        Finally
            daSQL.Dispose()
            dsSQL.Dispose()
            cbSQL.Dispose()
        End Try
        Return daSQL
    End Function

    '*** uses common dialog to return a file path string
    Public Shared Function GetFilePath() As String
        Dim xDiag As New OpenFileDialog
        xDiag.ShowDialog()
        If xDiag.ShowDialog = DialogResult.OK Then
            Return xDiag.FileName.ToString
        Else
            Return ""
        End If
        xDiag.Dispose()
    End Function

    '*** Application specific and other variables can go here
    '*** These are variables that do not need get/set processing

    ' DNRConn = DNR Connection String.  Can be populated via "getconfig"
    Public Shared DNRConn As String

    ' Deep Creek Lake Permit system specific.  Not normally needed
    Public Shared CustomerKey As String = "-1"
    Public Shared PropertyKey As String = "-1"
    Public Shared PermitKey As String = "-1"
    Public Shared RegularPermitKey As String = "-1"
    Public Shared SpecialPermitKey As String = "-1"
    Public Shared InvoiceKey As String = "-1"
    Public Shared SurveyKey As String = "-1"
    Public Shared ViolationKey As String = "-1"
    Public Shared CurrentDataType As String = ""
    Public Shared PermitNumber As String = ""
    Public Shared PermitType As String = ""
    Public Shared SpecPermFee As Decimal = 0
    Public Shared NewCustKey As String = "-1"
    Public Shared DockID As String = ""
    Public Shared OwnershipKey As String = "-1"

    Public Shared Sub ClearKeys()
        DNRUtil.PropertyKey = "-1"
        DNRUtil.PermitKey = "-1"
        DNRUtil.RegularPermitKey = "-1"
        DNRUtil.SpecialPermitKey = "-1"
        DNRUtil.InvoiceKey = "-1"
        DNRUtil.SurveyKey = "-1"
        DNRUtil.ViolationKey = "-1"
        DNRUtil.OwnershipKey = "-1"
        DNRUtil.CurrentDataType = ""
    End Sub


    ' IsLoading = Used to surpress certain bound object behavior when a form loads
    Public Shared IsLoading As Boolean

    '*** Function to return [True] or [False] based on whether a User appears in a network security 
    '*** group.  The function uses Microsoft Active Directory to perform the search.  
    '*** Two paramaters are required:  [User Network Logon ID] and [Network Group] to be searched.  
    '*** Usage:  blnUserAccessFlag = IsUserInGrp("TJones", "FAS")
    '*** Note:  The function also evaluates Outlook Groups, if needed; but these should not be used 
    '*** for security purposes since they are not tied to folder, share level or SQL security.  
    Public Shared Function IsUserInGrp(ByVal xUserID As String, ByVal xActDirGrp As String) As Boolean
        'Create the Active Directory Services objects and initialize them for LANGROUP
        Dim oDir As New System.DirectoryServices.DirectoryEntry("LDAP://LANGROUP")
        Dim oSearch As New System.DirectoryServices.DirectorySearcher(oDir)
        'Set the search options (scope and filter)
        oSearch.SearchScope = DirectoryServices.SearchScope.Subtree
        oSearch.Filter = "(&(objectClass=user)(samaccountname=" & xUserID.Trim & "))"
        Dim oResult As System.DirectoryServices.SearchResult
        'Create a boolian value to store the search results and set it to false
        Dim blnIsUserInGrp As Boolean = False
        'Invoke the search via the Findall method and loop through the LogonID results
        For Each oResult In oSearch.FindAll()
            Dim xInt As Integer = 0
            Dim xStr As String = ""
            'loop through the LogonID's groups (memberOf) collection and see if it matches
            For xInt = 0 To oResult.Properties("memberOf").Count - 1
                'put the group name in a string to evaluate and trim some extra chars from it
                xStr = oResult.Properties("memberOf").Item(xInt).ToString.Trim.ToUpper
                'Note: There's bug in TrimStart - won't recognize "=", so use Remove instead
                If xStr.StartsWith("CN=") = True Then
                    xStr = xStr.Remove(0, 3)
                End If
                xStr = xStr.TrimStart("\")
                'only return true if it is an exact match - we assume it's an exact match if 
                'it matches all the way to the first comma in the comma-delimited result string 
                If xStr.StartsWith(xActDirGrp.ToUpper & ",") = True Then
                    blnIsUserInGrp = True
                End If
            Next xInt
        Next
        Return blnIsUserInGrp
        oSearch.Dispose()
        oDir.Dispose()
    End Function

    Public Shared Function GetInvoiceBalance(ByVal intPermKey As Integer) As Integer
        Dim intInvSum As Integer
        Dim intPaySum As Integer
        Dim conBal As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        'Dim cmdBal As New System.Data.SqlClient.SqlCommand("SELECT SUM(InvoiceAmount) AS Amount FROM tblInvoice " _
        '        & "WHERE PermitKey = " + intPermKey.ToString.Trim, conBal)
        '*** Below statement rem'd out by MDickie 1/6/2010
        'Dim cmdBal As New System.Data.SqlClient.SqlCommand("SELECT SUM(InvoiceAmount) AS Amount FROM tblInvoice " _
        '        & "WHERE RegularPermitKey = " + DNRUtil.RegularPermitKey.Trim _
        '        & " AND InvoiceDate > '1/1/" + Year(Now()).ToString.Trim + "' ", conBal)
        '*** following statement modified by MDickie 1/6/2010 to make invoice balances span years
        Dim cmdBal As New System.Data.SqlClient.SqlCommand("SELECT SUM(FeeDue) AS Amount FROM tblRegularPermitDetail " _
                & "WHERE RegularPermitKey = " + DNRUtil.RegularPermitKey.Trim, conBal)
        cmdBal.CommandType = CommandType.Text
        conBal.Open()
        Dim drbal As System.Data.SqlClient.SqlDataReader = cmdBal.ExecuteReader(System.Data.CommandBehavior.SingleRow)
        'drbal = cmdBal.ExecuteReader
        drbal.Read()

        '*** most of the lines below should not be needed since MDIckie 1/6/2010 changes above
        'If drbal.HasRows Then
        '    While drbal.Read
        '        Try
        '            If TypeOf (drbal.Item("Amount")) Is DBNull Then
        '                intInvSum = 0
        '            Else
        Try
            intInvSum = drbal.Item("Amount")
        Catch ex As Exception
            intInvSum = 0
        End Try
        '            End If

        '        Catch ex As Exception
        '            Call DNRUtil.ErrorLogger(ex)
        '            intInvSum = 0
        '        End Try
        '    End While
        'Else
        '    MessageBox.Show("There are no invoices present for this permit.", "Get Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'End If

        conBal.Close()
        drbal.Close()
        cmdBal.CommandText = "SELECT SUM(AmountPaid) AS AmtPaid FROM tblInvoice INNER JOIN tblPayment " _
                + "ON tblPayment.InvoiceKey = tblInvoice.InvoiceKey WHERE tblInvoice.RegularPermitKey = " + DNRUtil.RegularPermitKey.Trim
        conBal.Open()
        drbal = cmdBal.ExecuteReader
        drbal.Read()

        '*** Same deal as above, stuffing the value should be enough.  MDickie 1/6/2010
        'If drbal.HasRows Then
        '    While drbal.Read
        '        Try
        '            If TypeOf (drbal.Item("AmtPaid")) Is DBNull Then
        '                intPaySum = 0
        '            Else
        Try
            intPaySum = drbal.Item("AmtPaid")
        Catch ex As Exception
            intPaySum = 0
        End Try
        'End If

        '        Catch ex As Exception
        '    intPaySum = 0
        'End Try
        '    End While
        'Else
        'MessageBox.Show("There are no invoices present for this permit.", "Get Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'End If

        conBal.Close()
        drbal.Close()
        cmdBal.Dispose()
        conBal.Dispose()
        Return intInvSum - intPaySum
    End Function

    Public Shared Sub ErrorLogger(ByVal objEx As Exception, Optional ByVal blnNotifyUser As Boolean = False, Optional ByVal blnTraceSwitchLevel As Boolean = True, Optional ByVal strTraceCategory As String = "ERROR")
        If Err.Number = 13 Then
            Exit Sub
        End If
        Dim strErr As String = ""
        Try
            strErr = "[" + strTraceCategory + "]" + "[" + Now() + "] " + Err.Number.ToString _
                + vbCrLf + "Description: " + objEx.Message _
                + vbCrLf + "Occured in: " + objEx.Source _
                + vbCrLf + "By User: " + DNRUtil.UserID _
                + vbCrLf + "Current Data Type: '" + DNRUtil.CurrentDataType + "'" _
                + vbCrLf + "(PropertyKey " + DNRUtil.PropertyKey _
                + ", CustomerKey " + DNRUtil.CustomerKey _
                + ", PermitKey " + DNRUtil.PermitKey _
                + ", SpecPermitKey " + DNRUtil.SpecialPermitKey + ")" _
                + vbCrLf + "---------------"
            Trace.WriteLineIf(blnTraceSwitchLevel, strErr)
            If blnNotifyUser = True Then
                MessageBox.Show("An Error has occurred in the DCLPermits application! " _
                        + "Please try to correct this error, if possible, and retry the operation. " _
                        + "A description of the error follows:  " _
                        + vbCrLf + vbCrLf + strErr, "DCLPemit Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            Try
                EventLog.WriteEntry("DCLPermits Application", (New Exception(strErr, ex).ToString()))
            Catch objException As Exception
                'End of quiet catch logic, toss ex to user call it a day ...
                MessageBox.Show(ex.ToString(), "Unknown Error Occured", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Try
    End Sub

    Public Shared Sub DoBackup()
        Dim objCommand As System.Data.SqlClient.SqlCommand = Nothing
        Dim objConnection As System.Data.SqlClient.SqlConnection = Nothing
        Dim strFileName As String = "DCLPBak_" + Now().Year.ToString.Trim + Now().Month.ToString.Trim.PadLeft(2, "0"c) + Now().Day.ToString.Trim.PadLeft(2, "0"c)
        'Dim strSource As String = "\\prk0070359\DNRApps\DCLPermits\" + strFileName + ".bak"
        'Dim strDest As String = "\\DNRApps\DCLPermits\" + strFileName + ".bak"

        Dim strSource As String = DNRUtil.GetConfig("BackupSource") + strFileName + ".bak"
        Dim strDest As String = DNRUtil.GetConfig("BackupDest") + strFileName + ".bak"
  
        'Try
        objConnection = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        objCommand = New System.Data.SqlClient.SqlCommand
        objConnection.Open()
        objCommand.Connection = objConnection
        objCommand.CommandText = "uspPerformBackup "
        objCommand.CommandType = CommandType.StoredProcedure
        objCommand.Parameters.Clear()
        objCommand.Parameters.AddWithValue("@FileName", strFileName)
        Dim intUpdate As Integer
        intUpdate = objCommand.ExecuteNonQuery
        'Catch ex As Exception
        'MessageBox.Show("There was a problem backing up the data.  Please exit out of the system and try again.", "Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly, False)
        'Exit Sub
        'Finally
        objCommand = Nothing
        objConnection.Close()
        objConnection = Nothing
        'End Try
        Try
            My.Computer.FileSystem.CopyFile(strSource, strDest, Microsoft.VisualBasic.FileIO.UIOption.AllDialogs, FileIO.UICancelOption.ThrowException)
        Catch ocex As OperationCanceledException
            'cancel pressed!		
            If IO.File.Exists(strDest) Then
                IO.File.Delete(strDest)
            End If
        End Try
        'System.IO.File.Copy(strSource, strDest, True)
        'Shell("XCopy \\Prk0088323\DNRApps\DCLPermits\Archive\" + strFileName + ".bak \\dnrapps\DCLPermits\", AppWinStyle.NormalFocus)
    End Sub

    Public Shared Function GetRenewalPermitsReportTable(ByVal permitYear As Integer) As DataTable

        Const strProcedure As String = "getRenewalPermitsReport"
        Const strParameter1 As String = "@PermitYear"

        Dim objCommand As SqlClient.SqlCommand = Nothing
        Dim objConnection As SqlClient.SqlConnection = Nothing
        Dim objResultData As DataTable
        Dim objResultDataSet As DataSet
        Dim objResultDataAdaptor As SqlClient.SqlDataAdapter


        Try
            objConnection = New SqlClient.SqlConnection(My.Settings.DCLPermitsConnectionString)
            objCommand = New SqlClient.SqlCommand(strProcedure, objConnection)
            objCommand.CommandType = CommandType.StoredProcedure
            objResultDataAdaptor = New SqlClient.SqlDataAdapter(objCommand)
            objResultDataSet = New DataSet(strProcedure)

            objCommand.Parameters.Add(New SqlClient.SqlParameter(strParameter1, permitYear))
            objConnection.Open()
            objResultDataAdaptor.Fill(objResultDataSet)
            objResultData = objResultDataSet.Tables(0)

            If (objResultData.Rows.Count = 0) Then
                Throw New DataException("No data found for stored procedure: '" + strProcedure + "'")
            End If

            Return objResultData
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "Error Occured", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return New DataTable()
        Finally
            If (Not (objConnection Is Nothing)) Then
                If objConnection.State <> ConnectionState.Closed Then
                    objConnection.Close()
                    objConnection.Dispose()
                End If

                objConnection = Nothing
            End If

            If (Not (objCommand Is Nothing)) Then
                objCommand.Dispose()
                objCommand = Nothing
            End If
        End Try
    End Function


    'Shared ReadOnly Property AccessPath() As String
    '    Get
    '        Return STRING_ACCESS_MODULE_PATH
    '    End Get
    'End Property

    'Shared ReadOnly Property AdminAccessPath() As String
    '    Get
    '        Return STRING_ACCESS_ADMIN_MODULE_PATH
    '    End Get
    'End Property

    'Shared ReadOnly Property HelpDocumentPath() As String
    '    Get
    '        Return STRING_HELP_DOCUMENT_PATH
    '    End Get
    'End Property
End Class

