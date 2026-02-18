Namespace DCLData

    Public Class RegPermitData

        Private vRegularPermitKey As Integer = -1
        Private vRegularPermitYear As Integer
        Private vDateIssued As Date = #1/1/1800#
        Private vPermitKey As Integer = -1
        Private vRegularClassCode As String = ""
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        Private vVoidPermit As Boolean = False
        Private vIsActive As Boolean = True
        Public HasData As Boolean = False

        Public Sub New()
            Call InitRegPerm()
        End Sub

        Public Sub New(ByVal intKey As Integer)
            Call LoadData(intKey)
        End Sub

        Public Sub InitRegPerm()
            vRegularPermitKey = -1
            vRegularPermitYear = 0
            vDateIssued = Date.MinValue
            vPermitKey = -1
            vRegularClassCode = ""
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
            vVoidPermit = False
            vIsActive = True
        End Sub

        Public Sub LoadData(ByVal intKey As Integer)
            Dim xConnSQL As New SqlClient.SqlConnection
            xConnSQL.ConnectionString = DNRUtil.DNRConn
            xConnSQL.Open()
            Dim xCmdSQL As New SqlClient.SqlCommand
            xCmdSQL.Connection = xConnSQL
            xCmdSQL.CommandText = "SELECT * FROM tblRegularPermit " _
                    & "WHERE RegularPermitKey = " & intKey.ToString
            Dim xReaderSQL As SqlClient.SqlDataReader
            xReaderSQL = xCmdSQL.ExecuteReader
            If xReaderSQL.HasRows = False Then
                Call InitRegPerm()
                MsgBox("No Data Available for Permit ID #" & intKey)
            Else
                xReaderSQL.Read()
                Me.RegularPermitKey = xReaderSQL.Item("RegularPermitKey").ToString
                Me.RegularPermitYear = xReaderSQL.Item("RegularPermitYear")
                Try
                    Me.DateIssued = CType(xReaderSQL.Item("DateIssued").ToString, Date)
                Catch ex As Exception
                    Me.DateIssued = #1/1/1800#
                End Try
                Me.PermitKey = xReaderSQL.Item("PermitKey")
                Me.RegularClassCode = xReaderSQL.Item("RegularClassCode").ToString
                Me.UserID = xReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = xReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Try
                    Me.CreateDate = xReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                Me.CreateID = xReaderSQL.Item("CreateID").ToString
                Me.IsVoid = CBool(xReaderSQL.Item("IsVoid"))
                Me.IsActive = CBool(xReaderSQL.Item("IsActive"))
            End If
            xCmdSQL.Dispose()
            xConnSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblRegularPermit (UserID, PermitKey) VALUES ('" & strRnd & "', " & Me.PermitKey & ")", conDNR)
            Try
                cmdSQL.ExecuteScalar()
            Catch ex As Exception
                MessageBox.Show(Err.Description)
            End Try
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblRegularPermit WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.RegularPermitKey = oDSGetKey.Tables(0).Rows(0).Item("RegularPermitKey")
            Me.CreateID = DNRUtil.UserID
            Me.CreateDate = Date.Now
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return Me.RegularPermitKey
        End Function

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblRegularPermit " _
                    & "WHERE RegularPermitKey = " & Me.RegularPermitKey.ToString.Trim, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblRegularPermit")
            daSQL.UpdateCommand = cbSQL.GetUpdateCommand
            daSQL.InsertCommand = cbSQL.GetInsertCommand
            daSQL.DeleteCommand = cbSQL.GetDeleteCommand
            With dsSQL.Tables("tblRegularPermit").Rows(0)
                .Item("RegularPermitKey") = Me.RegularPermitKey
                .Item("RegularPermitYear") = Me.RegularPermitYear
                .Item("DateIssued") = Me.DateIssued
                .Item("PermitKey") = Me.PermitKey
                .Item("RegularClassCode") = Me.RegularClassCode
                .Item("UserID") = Me.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
                .Item("IsVoid") = Me.IsVoid
                .Item("IsActive") = Me.IsActive
            End With
            Try
                daSQL.Update(dsSQL.Tables(0))
            Catch ex As Exception
                MessageBox.Show(Err.Description)
            End Try
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Sub SaveRecord(ByVal intKey As Integer)
            Me.RegularPermitKey = intKey
            Call SaveRecord()
        End Sub

        Public Property RegularPermitKey() As Integer
            Get
                Return vRegularPermitKey
            End Get
            Set(ByVal Value As Integer)
                vRegularPermitKey = Value
            End Set
        End Property

        Public Property RegularPermitYear() As Integer
            Get
                Return vRegularPermitYear
            End Get
            Set(ByVal Value As Integer)
                vRegularPermitYear = Value
            End Set
        End Property

        Public Property DateIssued() As Date
            Get
                Return vDateIssued
            End Get
            Set(ByVal Value As Date)
                Try
                    vDateIssued = Value
                Catch ex As Exception
                    vDateIssued = #1/1/1800#
                End Try
            End Set
        End Property

        Public Property PermitKey() As Integer
            Get
                Return vPermitKey
            End Get
            Set(ByVal Value As Integer)
                vPermitKey = Value
            End Set
        End Property

        Public Property RegularClassCode() As String
            Get
                Return vRegularClassCode
            End Get
            Set(ByVal Value As String)
                vRegularClassCode = Value
            End Set
        End Property

        Public Property UserID() As String
            Get
                Return vUserID
            End Get
            Set(ByVal Value As String)
                vUserID = Microsoft.VisualBasic.Left(Value.ToString.Trim, 20)
            End Set
        End Property

        Public Property LastModified() As Date
            Get
                Return vLastModified
            End Get
            Set(ByVal Value As Date)
                Try
                    vLastModified = Value
                Catch ex As Exception
                    vLastModified = Date.Now
                End Try
            End Set
        End Property

        Public Property CreateID() As String
            Get
                Return vCreateID
            End Get
            Set(ByVal Value As String)
                vCreateID = Value
            End Set
        End Property

        Public Property CreateDate() As Date
            Get
                Return vCreateDate
            End Get
            Set(ByVal Value As Date)
                vCreateDate = Value
            End Set
        End Property

        Public Property IsVoid() As Boolean
            Get
                Return vVoidPermit
            End Get
            Set(ByVal value As Boolean)
                vVoidPermit = value
            End Set
        End Property

        Public Property IsActive() As Boolean
            Get
                Return vIsActive
            End Get
            Set(ByVal value As Boolean)
                vIsActive = value
            End Set
        End Property

    End Class

End Namespace
