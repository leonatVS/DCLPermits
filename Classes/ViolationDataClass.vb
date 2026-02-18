
Namespace DCLData

    Public Class ViolationDataClass

        ' DNR Deep Creek Lake Permits
        ' Violation Table Data Class

        ' Private internal variables
        Private TableName As String = "tblViolation"
        Private KeyName As String = "ViolationKey"
        Private vViolationKey As Integer = -1
        Private vPermitKey As Integer = -1
        Private vViolationCode As String = ""
        Private vViolationDescription As String = ""
        Private vViolationDate As Date
        Private vReviewDate As Date
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        Public HasData As Boolean = False

        Private Property ObjKey() As Integer
            Get
                Return Me.ViolationKey
            End Get
            Set(ByVal Value As Integer)
                Me.ViolationKey = Value
            End Set
        End Property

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
            vViolationKey = -1
            vPermitKey = -1
            vViolationCode = ""
            vViolationDescription = ""
            vViolationDate = #1/1/1800#
            vReviewDate = #1/1/1800#
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
        End Sub

        ' Load data fields from table
        Public Function LoadData(ByVal intKey As Integer) As Boolean
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM " & TableName.ToString.Trim _
                    & " WHERE " & KeyName.ToString.Trim & " = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.ViolationKey = oReaderSQL.Item("ViolationKey")
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Me.ViolationCode = oReaderSQL.Item("ViolationCode")
                Me.ViolationDescription = oReaderSQL.Item("ViolationDescription")
                Me.ViolationDate = oReaderSQL.Item("ViolationDate")
                Me.ReviewDate = oReaderSQL.Item("ReviewDate")
                Me.UserID = oReaderSQL.Item("UserID")
                Me.LastModified = oReaderSQL.Item("LastModified")
                Me.CreateID = oReaderSQL.Item("CreateID")
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                HasData = True
            End If
            Return HasData
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Function

        ' Save data to table
        Public Sub SaveRecord(ByVal intKey As Integer)
            ObjKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM " & TableName.ToString.Trim _
                    & " WHERE " & KeyName.ToString.Trim & " = " & ObjKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, TableName)
            With dsSQL.Tables(TableName).Rows(0)
                .Item("ViolationKey") = Me.ViolationKey
                .Item("PermitKey") = Me.PermitKey
                .Item("ViolationCode") = Me.ViolationCode
                .Item("ViolationDescription") = Me.ViolationDescription
                .Item("ViolationDate") = Me.ViolationDate
                .Item("ReviewDate") = Me.ReviewDate
                .Item("UserID") = Me.UserID
                .Item("LastModified") = Me.LastModified
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
            End With
            daSQL.Update(dsSQL, TableName)
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO " & TableName.ToString.Trim & " (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim dsCust As New System.Data.DataSet
            dsCust = DNRUtil.GetDataset("SELECT * FROM " & TableName & " WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.ViolationKey = dsCust.Tables(0).Rows(0).Item(KeyName)
            Me.CreateID = DNRUtil.UserID
            Me.CreateDate = Date.Now
            cmdSQL.Dispose()
            dsCust.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return ObjKey
        End Function

        ' Exposed class fields

        Public Property ViolationKey() As Integer
            Get
                Return vViolationKey
            End Get
            Set(ByVal Value As Integer)
                vViolationKey = Value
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

        Public Property ViolationCode() As String
            Get
                Return vViolationCode
            End Get
            Set(ByVal Value As String)
                vViolationCode = Value
            End Set
        End Property

        Public Property ViolationDescription() As String
            Get
                Return vViolationDescription
            End Get
            Set(ByVal Value As String)
                vViolationDescription = Value
            End Set
        End Property

        Public Property ViolationDate() As Date
            Get
                Return vViolationDate
            End Get
            Set(ByVal Value As Date)
                vViolationDate = Value
            End Set
        End Property

        Public Property ReviewDate() As Date
            Get
                Return vReviewDate
            End Get
            Set(ByVal Value As Date)
                vReviewDate = Value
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
                vCreateID = Microsoft.VisualBasic.Left(Value.ToString.Trim, 20)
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



