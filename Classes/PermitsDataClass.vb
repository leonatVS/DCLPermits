Namespace DCLData

    Public Class PermitData

        ' DNR Deep Creek Lake Permits
        ' Permits Table Data Class

        ' Private internal variables

        Private vPermitKey As Integer = -1
        Private vOwnKey As Integer = -1
        Private vDockID As String = ""
        Public vDockNumber As Integer = -1
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        Public HasData As Boolean = False

        ' Constructor with no arguments
        Public Sub New()
            Call Initialize()
        End Sub

        ' Constructor with Key value passed 
        Public Sub New(ByVal intKey As Integer)
            Call LoadData(intKey)
        End Sub

        ' Initialize blank record
        Public Sub Initialize()
            HasData = False
            vPermitKey = -1
            vOwnKey = -1
            vDockID = ""
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
        End Sub

        ' Load data fields from table using table key
        Public Sub LoadData(ByVal intKey As Integer)
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblPermit " _
                    & "WHERE PermitKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Me.OwnKey = oReaderSQL.Item("OwnKey")
                Me.DockID = oReaderSQL.Item("DockID").ToString
                '                Me.PermitType = oReaderSQL.Item("PermitType").ToString
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = oReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Me.CreateID = oReaderSQL.Item("CreateID")
                Try
                    Me.CreateDate = oReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Load data fields from table using table key
        Public Sub LoadData(ByVal strDockID As String)
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblPermit " _
                    & "WHERE DockID = '" & strDockID.Trim & "' "
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Me.OwnKey = oReaderSQL.Item("OwnKey")
                Me.DockID = oReaderSQL.Item("DockID").ToString
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = oReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Me.CreateID = oReaderSQL.Item("CreateID")
                Try
                    Me.CreateDate = oReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Save data to table
        Public Sub SaveRecord(ByVal intKey As Integer)
            Me.PermitKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblPermit " _
                    & "WHERE PermitKey = " & Me.PermitKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblPermit")
            With dsSQL.Tables("tblPermit").Rows(0)
                .Item("PermitKey") = Me.PermitKey
                .Item("OwnKey") = Me.OwnKey
                .Item("DockID") = Me.DockID
                .Item("DockIDNumber") = GetDockNumber(Me.DockID)
                .Item("UserID") = DNRUtil.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
            End With
            daSQL.Update(dsSQL, "tblPermit")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As System.Data.SqlClient.SqlConnection = Nothing
            Dim cmdSQL As System.Data.SqlClient.SqlCommand = Nothing
            Try
                conDNR = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
                conDNR.Open()
                cmdSQL = New System.Data.SqlClient.SqlCommand("INSERT INTO tblPermit (UserID, OwnKey) VALUES (" & strRnd & ", " & Me.OwnKey & ")", conDNR)
                cmdSQL.ExecuteScalar()
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True)
            Finally
            End Try
            Dim oDSGetKey As System.Data.DataSet = Nothing
            Try
                oDSGetKey = New System.Data.DataSet
                oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblPermit WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
                Me.PermitKey = oDSGetKey.Tables(0).Rows(0).Item("PermitKey")
                Me.CreateID = DNRUtil.UserID
                Me.CreateDate = Date.Now
                'Catch ex As Exception
                '   Call DNRUtil.ErrorLogger(ex, True)
            Finally
                cmdSQL = Nothing
                oDSGetKey = Nothing
                conDNR = Nothing
            End Try
            Call Me.SaveRecord()
            Return Me.PermitKey
        End Function

        ' Exposed class fields

        Public Property PermitKey() As Integer
            Get
                Return vPermitKey
            End Get
            Set(ByVal Value As Integer)
                vPermitKey = Value
            End Set
        End Property

        Public Property OwnKey() As Integer
            Get
                Return vOwnKey
            End Get
            Set(ByVal Value As Integer)
                vOwnKey = Value
            End Set
        End Property

        '        Public Property PermitType() As String
        '            Get
        '                Return vPermitType
        '            End Get
        '            Set(ByVal Value As String)
        '                vPermitType = Microsoft.VisualBasic.Left(Value.ToString.Trim, 1)
        '            End Set
        '        End Property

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

        Public Property DockID() As String
            Get
                Return vDockID.Trim
            End Get
            Set(ByVal Value As String)
                vDockID = Value.Trim
                vDockNumber = GetDockNumber(Value.Trim)
            End Set
        End Property

        Private Function GetDockNumber(ByVal strDockID As String) As Integer
            If strDockID.Contains("-") = False Then
                strDockID = strDockID.Trim + "-" + strDockID.Trim
            End If
            Dim strDock1 As String
            Dim strDock2 As String
            strDock1 = Microsoft.VisualBasic.Left(strDockID, InStr(strDockID, "-") - 1).Trim
            strDock2 = Microsoft.VisualBasic.Right(strDockID, InStr(strDockID, "-")).Trim
            Return Val(strDock1) * 1000 + Val(strDock2)
        End Function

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


    End Class

End Namespace