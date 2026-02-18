Namespace DCLData

    Public Class RegularPermitDetailData


        ' DNR Deep Creek Lake Permits
        ' Regular Permit Details Table Data Class

        ' Private internal variables

        Private vRegularPermitDetailKey As Integer = -1
        Private vRegularPermitKey As Integer = -1
        Private vItemCount As Integer = 0
        Private vRegularItemCode As String = ""
        Private vItemDescription As String = ""
        Private vUnitPrice As Integer = 0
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
            vRegularPermitDetailKey = -1
            vRegularPermitKey = -1
            vRegularItemCode = ""
            vItemCount = 0
            vItemDescription = ""
            vUnitPrice = 0
            vFeeDue = 0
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
            oCmdSQL.CommandText = "SELECT * FROM tblRegularPermitDetail " _
                    & "WHERE RegularPermitDetailKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.RegularPermitDetailKey = oReaderSQL.Item("Regularpermitdetailkey")
                Me.RegularPermitKey = oReaderSQL.Item("RegularPermitKey")
                Me.ItemCount = oReaderSQL.Item("ItemCount")
                Me.RegularItemCode = oReaderSQL.Item("RegularItemCode").ToString
                Me.ItemDescription = oReaderSQL.Item("ItemDescription").ToString
                Me.UnitPrice = oReaderSQL.Item("UnitPrice")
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
            Me.RegularPermitDetailKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblRegularPermitDetail " _
                    & "WHERE SpecialPermitDetailKey = " & Me.RegularPermitDetailKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblRegularPermitDetail")
            With dsSQL.Tables("tblRegularPermitDetail").Rows(0)
                .Item("Regularpermitdetailkey") = Me.RegularPermitDetailKey
                .Item("RegularPermitKey") = Me.RegularPermitKey
                .Item("ItemCount") = Me.ItemCount
                .Item("RegularItemCode") = Me.RegularItemCode
                .Item("ItemDescription") = Me.ItemDescription
                .Item("UnitPrice") = Me.UnitPrice
                .Item("FeeDue") = Me.FeeDue
                .Item("UserID") = DNRUtil.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
            End With
            daSQL.Update(dsSQL, "tblRegularPermitDetail")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblRegularPermitDetail (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblRegularPermitDetail WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.RegularPermitDetailKey = oDSGetKey.Tables(0).Rows(0).Item("RegularPermitDetailKey")
            Me.CreateDate = Date.Now
            Me.CreateID = DNRUtil.UserID
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return Me.RegularPermitDetailKey
        End Function

        ' Exposed class fields

        Public Property RegularPermitDetailKey() As Integer
            Get
                Return vRegularPermitDetailKey
            End Get
            Set(ByVal Value As Integer)
                vRegularPermitDetailKey = Value
            End Set
        End Property

        Public Property RegularPermitKey() As Integer
            Get
                Return vRegularPermitKey
            End Get
            Set(ByVal Value As Integer)
                vRegularPermitKey = Value
            End Set
        End Property

        Public Property ItemCount() As Integer
            Get
                Return vItemCount
            End Get
            Set(ByVal Value As Integer)
                vItemCount = Value
            End Set
        End Property

        Public Property RegularItemCode() As String
            Get
                Return vRegularItemCode
            End Get
            Set(ByVal Value As String)
                vRegularItemCode = Microsoft.VisualBasic.Left(Value.ToString.Trim, 1)
            End Set
        End Property

        Public Property ItemDescription() As String
            Get
                Return vItemDescription
            End Get
            Set(ByVal Value As String)
                vItemDescription = DNRUtil.CleanUpString(Value).ToString.Trim
            End Set
        End Property

        Public Property UnitPrice() As Integer
            Get
                Return vUnitPrice
            End Get
            Set(ByVal Value As Integer)
                vUnitPrice = Value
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

    End Class

End Namespace