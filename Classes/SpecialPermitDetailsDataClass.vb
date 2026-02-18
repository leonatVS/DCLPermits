Namespace DCLData

    Public Class SpecialPermitDetailDataClass


        ' DNR Deep Creek Lake Permits
        ' Special Permit Details Table Data Class

        ' Private internal variables

        Private vSpecialPermitDetailKey As Integer = -1
        Private vSpecialPermitKey As Integer = -1
        Private vSpecialItemCode As String = ""
        Private vItemDescription As String = ""
        Private vFeeDue As Integer = 0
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
            vSpecialPermitDetailKey = -1
            vSpecialPermitKey = -1
            vFeeDue = 0
            vSpecialItemCode = ""
            vItemDescription = ""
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
            oCmdSQL.CommandText = "SELECT * FROM tblSpecialPermitDetail " _
                    & "WHERE SpecialPermitDetailKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.SpecialPermitDetailKey = oReaderSQL.Item("SpecialPermitDetailKey")
                Me.SpecialPermitKey = oReaderSQL.Item("SpecialPermitKey")
                Me.SpecialItemCode = oReaderSQL.Item("SpecialItemCode").ToString
                Me.ItemDescription = oReaderSQL.Item("ItemDescription").ToString
                Me.FeeDue = oReaderSQL.Item("FeeDue")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Me.LastModified = oReaderSQL.Item("LastModified")
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                Me.CreateID = oReaderSQL.Item("CreateID")
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Save data to table
        Public Sub SaveRecord(ByVal intKey As Integer)
            Me.SpecialPermitKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblSpecialPermitDetail " _
                    & "WHERE SpecialPermitDetailKey = " & Me.SpecialPermitDetailKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblSpecialPermitDetail")
            With dsSQL.Tables("tblSpecialPermitDetail").Rows(0)
                .Item("SpecialPermitDetailKey") = Me.SpecialPermitDetailKey
                .Item("SpecialPermitKey") = Me.SpecialPermitKey
                .Item("SpecialItemCode") = Me.SpecialItemCode
                .Item("ItemDescription") = Me.ItemDescription
                .Item("FeeDue") = Me.FeeDue
                .Item("UserID") = DNRUtil.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateDate") = Me.CreateDate
                .Item("CreateID") = Me.CreateID
            End With
            daSQL.Update(dsSQL, "tblSpecialPermitDetail")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblSpecialPermitDetail (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblSpecialPermitDetail WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.SpecialPermitDetailKey = oDSGetKey.Tables(0).Rows(0).Item("SpecialPermitDetailKey")
            Me.CreateDate = Date.Now
            Me.CreateID = DNRUtil.UserID
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return Me.SpecialPermitDetailKey
        End Function

        ' Exposed class fields

        Public Property SpecialPermitDetailKey() As Integer
            Get
                Return vSpecialPermitDetailKey
            End Get
            Set(ByVal Value As Integer)
                vSpecialPermitDetailKey = Value
            End Set
        End Property

        Public Property SpecialPermitKey() As Integer
            Get
                Return vSpecialPermitKey
            End Get
            Set(ByVal Value As Integer)
                vSpecialPermitKey = Value
            End Set
        End Property

        Public Property SpecialItemCode() As String
            Get
                Return vSpecialItemCode
            End Get
            Set(ByVal Value As String)
                vSpecialItemCode = Microsoft.VisualBasic.Left(Value.ToString.Trim, 1)
            End Set
        End Property

        Public Property ItemDescription() As String
            Get
                Return vItemDescription
            End Get
            Set(ByVal Value As String)
                vItemDescription = Value.ToString.Trim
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

        Public Property FeeDue() As Integer
            Get
                Return vFeeDue
            End Get
            Set(ByVal Value As Integer)
                vFeeDue = Value
            End Set
        End Property

    End Class

End Namespace