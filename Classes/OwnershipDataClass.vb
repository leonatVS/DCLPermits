Namespace DCLData

    Public Class OwnershipData

        ' DNR Deep Creek Lake Permits
        ' Ownership Data Class Object

        ' Private variables used internally to the class
        ' These or normally named 'v' + database field name for easy reference

        Private vOwnKey As Integer = -1
        Private vPropKey As Integer = -1
        Private vCustKey As Integer = -1
        Private vOwnerRoleType As String = ""
        Private vMailTo As Boolean = False
        Private vOwnStartDate As Date = #1/1/1800#
        Private vOwnEndDate As Date = #1/1/1800#
        Private vOwnStatus As String = ""
        Private vCommercialUseIndicator As Boolean = False
        Private vCommercialDescription As String = ""
        Private vBuyDownIndicator As Boolean = False
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        Public HasData As Boolean = True

        ' Constructor with no arguments
        Public Sub New()
            Call InitOwnership()
        End Sub

        ' Constructor with record key field (ID) to load data
        Public Sub New(ByVal intKey As Integer)
            Call Me.LoadData(intKey)
        End Sub

        ' Blank / initialize property data fields
        Public Sub InitOwnership()
            HasData = False
            vOwnKey = -1
            vPropKey = -1
            vOwnerRoleType = ""
            vMailTo = False
            vOwnStartDate = #1/1/1800#
            vOwnEndDate = #1/1/1800#
            vOwnStatus = False
            vCommercialUseIndicator = False
            vCommercialDescription = ""
            vBuyDownIndicator = False
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
        End Sub

        ' Load ownership data fields based on key field
        Public Function LoadData(ByVal intKey As Integer) As Boolean
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblOwnership " _
                    & "WHERE OwnKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call InitOwnership()
                Return False
            Else
                oReaderSQL.Read()
                Me.OwnKey = oReaderSQL.Item("OwnKey")
                Me.PropKey = oReaderSQL.Item("PropKey")
                Me.CustKey = oReaderSQL.Item("CustKey")
                Try
                    Me.OwnStartDate = oReaderSQL.Item("OwnStartDate")
                Catch ex As Exception
                    Me.OwnStartDate = #1/1/1800#
                End Try
                Try
                    Me.OwnEndDate = oReaderSQL.Item("OwnEndDate")
                Catch ex As Exception
                    Me.OwnEndDate = #1/1/1800#
                End Try
                Me.OwnerRoleType = oReaderSQL.Item("OwnerRoleType").ToString
                Me.MailTo = oReaderSQL.Item("MailTo")
                Me.OwnStatus = oReaderSQL.Item("OwnStatus").ToString
                Me.CommercialUseIndicator = oReaderSQL.Item("CommercialUseIndicator")
                Me.CommercialDescription = oReaderSQL.Item("CommercialDescription").ToString.Trim
                Me.BuyDownIndicator = oReaderSQL.Item("BuyDownIndicator")
                Me.UserID = DNRUtil.UserID
                Me.LastModified = Date.Now
                Me.CreateID = oReaderSQL.Item("CreateID")
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                HasData = True
                Return True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Function

        Public Function LoadData(ByVal intPropKey As Integer, ByVal intCustKey As Integer) As Boolean
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblOwnership " _
                    & "WHERE PropKey = " & intPropKey.ToString _
                    & " AND CustKey = " & intCustKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call InitOwnership()
                Return False
            Else
                oReaderSQL.Read()
                Me.OwnKey = oReaderSQL.Item("OwnKey")
                Me.PropKey = oReaderSQL.Item("PropKey")
                Me.CustKey = oReaderSQL.Item("CustKey")
                Try
                    Me.OwnStartDate = oReaderSQL.Item("OwnStartDate")
                Catch ex As Exception
                    Me.OwnStartDate = #1/1/1800#
                End Try
                Try
                    Me.OwnEndDate = oReaderSQL.Item("OwnEndDate")
                Catch ex As Exception
                    Me.OwnEndDate = #1/1/1800#
                End Try
                Me.OwnerRoleType = oReaderSQL.Item("OwnerRoleType").ToString
                Me.MailTo = oReaderSQL.Item("MailTo")
                Me.OwnStatus = oReaderSQL.Item("OwnStatus").ToString
                Me.CommercialUseIndicator = oReaderSQL.Item("CommercialUseIndicator")
                Me.CommercialDescription = oReaderSQL.Item("CommercialDescription").ToString.Trim
                Me.BuyDownIndicator = oReaderSQL.Item("BuyDownIndicator")
                Me.UserID = DNRUtil.UserID
                Me.LastModified = Date.Now
                Me.CreateID = oReaderSQL.Item("CreateID")
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                HasData = True
                Return True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Function

        ' Save property record from current class field values
        Public Sub SaveRecord(ByVal intKey As Integer)
            Me.OwnKey = intKey
            Call SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblOwnership " _
                    & "WHERE OwnKey = " & Me.OwnKey.ToString, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblOwnership")
            With dsSQL.Tables("tblOwnership").Rows(0)
                .Item("OwnKey") = Me.OwnKey
                .Item("PropKey") = Me.PropKey
                .Item("CustKey") = Me.CustKey
                If Me.OwnerRoleType = "" Then
                    .Item("OwnerRoleType") = "P"
                Else
                    .Item("OwnerRoleType") = Me.OwnerRoleType
                End If
                .Item("MailTo") = Me.MailTo
                .Item("OwnStartDate") = Me.OwnStartDate
                .Item("OwnEndDate") = Me.OwnEndDate
                .Item("CommercialUseIndicator") = Me.CommercialUseIndicator
                .Item("CommercialDescription") = Me.CommercialDescription
                .Item("BuyDownIndicator") = Me.BuyDownIndicator
                .Item("UserID") = Me.UserID
                .Item("LastModified") = Me.LastModified
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
            End With
            daSQL.Update(dsSQL, "tblOwnership")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblOwnership (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim dsOwnership As New System.Data.DataSet
            dsOwnership = DNRUtil.GetDataset("SELECT * FROM tblOwnership WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.OwnKey = dsOwnership.Tables(0).Rows(0).Item("OwnKey")
            cmdSQL.Dispose()
            dsOwnership.Dispose()
            conDNR.Dispose()
            Me.CreateDate = Date.Now
            Me.CreateID = DNRUtil.UserID
            Me.OwnStartDate = Date.Now
            Me.OwnEndDate = #1/1/1800#
            Call Me.SaveRecord()
            Return Me.OwnKey
        End Function

        ' Exposed class properties
        ' Normally named the same as the database fields for easy reference

        Public Property OwnKey() As Integer
            Get
                Return vOwnKey
            End Get
            Set(ByVal Value As Integer)
                vOwnKey = Value
            End Set
        End Property

        Public Property PropKey() As Integer
            Get
                Return vPropKey
            End Get
            Set(ByVal Value As Integer)
                vPropKey = Value
            End Set
        End Property

        Public Property CustKey() As Integer
            Get
                Return vCustKey
            End Get
            Set(ByVal Value As Integer)
                vCustKey = Value
            End Set
        End Property


        Public Property OwnStartDate() As Date
            Get
                Return vOwnStartDate
            End Get
            Set(ByVal Value As Date)
                Try
                    vOwnStartDate = CType(Value, Date)
                Catch ex As Exception
                    vOwnStartDate = #1/1/1800#
                End Try
            End Set
        End Property

        Public Property OwnEndDate() As Date
            Get
                Return vOwnEndDate
            End Get
            Set(ByVal Value As Date)
                vOwnEndDate = Value
            End Set
        End Property

        Public Property OwnStatus() As String
            Get
                Return vOwnStatus
            End Get
            Set(ByVal Value As String)
                vOwnStatus = Value
            End Set
        End Property

        Public Property CommercialUseIndicator() As Boolean
            Get
                Return vCommercialUseIndicator
            End Get
            Set(ByVal Value As Boolean)
                vCommercialUseIndicator = Value
            End Set
        End Property

        Public Property CommercialDescription() As String
            Get
                Return vCommercialDescription
            End Get
            Set(ByVal Value As String)
                vCommercialDescription = DNRUtil.CleanUpString(Value).ToString
            End Set
        End Property

        Public Property BuyDownIndicator() As Boolean
            Get
                Return vBuyDownIndicator
            End Get
            Set(ByVal Value As Boolean)
                vBuyDownIndicator = Value
            End Set
        End Property

        Public Property UserID() As String
            Get
                Return vUserID
            End Get
            Set(ByVal Value As String)
                vUserID = Value
            End Set
        End Property

        Public Property LastModified() As Date
            Get
                Return vLastModified
            End Get
            Set(ByVal Value As Date)
                vLastModified = Value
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

        Public Property OwnerRoleType() As String
            Get
                Return vOwnerRoleType
            End Get
            Set(ByVal Value As String)
                vOwnerRoleType = Microsoft.VisualBasic.Left(Value, 1)
            End Set
        End Property

        Public Property MailTo() As Boolean
            Get
                Return vMailTo
            End Get
            Set(ByVal Value As Boolean)
                vMailTo = Value
            End Set
        End Property

        ' End of exposed class properties

    End Class


End Namespace
