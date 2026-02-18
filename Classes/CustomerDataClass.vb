Namespace DCLData

    Public Class CustomerData

        ' DNR Deep Creek Lake Permits
        ' Customer Table Data Class

        ' Private internal variables
        Private TableName As String = "tblCustomer"
        Private KeyName As String = "CustKey"
        Private vCustKey As Integer = -1
        Private vCustOrganization As String = ""
        Private vCustFName As String = ""
        Private vCustLName As String = ""
        Private vCustType As String = ""
        Private vCustAddress1 As String = ""
        Private vCustAddress2 As String = ""
        Private vCustCity As String = ""
        Private vCustState As String = ""
        Private vCustZip As String = ""
        Private vCustPhone As String = ""
        Private vCustEmail As String = ""
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        '        Private vMailTo As Boolean = False
        Public HasData As Boolean = False

        Private Property ObjKey() As Integer
            Get
                Return Me.CustKey
            End Get
            Set(ByVal Value As Integer)
                Me.CustKey = Value
            End Set
        End Property

        ' Constructor with no arguments
        Public Sub New()
            Call Initialize()
        End Sub

        ' Constructor with Key value passed 
        Public Sub New(ByVal CustomerKey As Integer)
            Call LoadData(CustomerKey)
        End Sub

        ' Initialize blank record
        Public Sub Initialize()
            HasData = False
            vCustKey = -1
            vCustOrganization = ""
            vCustFName = ""
            vCustLName = ""
            vCustType = ""
            vCustAddress1 = ""
            vCustAddress2 = ""
            vCustCity = ""
            vCustState = ""
            vCustZip = ""
            vCustPhone = ""
            vUserID = ""
            vUserID = DNRUtil.UserID
            '            vMailTo = False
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
                Me.CustKey = oReaderSQL.Item("CustKey")
                Me.CustOrganization = oReaderSQL.Item("CustOrganization").ToString
                Me.CustFName = oReaderSQL.Item("CustFName").ToString
                Me.CustLName = oReaderSQL.Item("CustLName").ToString
                Me.CustType = oReaderSQL.Item("CustType").ToString
                Me.CustAddress1 = oReaderSQL.Item("CustAddress1").ToString
                Me.CustAddress2 = oReaderSQL.Item("CustAddress2").ToString
                Me.CustCity = oReaderSQL.Item("CustCity").ToString
                Me.CustState = oReaderSQL.Item("CustState").ToString
                Me.CustZip = oReaderSQL.Item("CustZip").ToString
                Me.CustPhone = oReaderSQL.Item("CustPhone").ToString
                '                Me.MailTo = oReaderSQL.Item("MailTo")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Me.UserID = DNRUtil.UserID
                Me.LastModified = Date.Now
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                Me.CreateID = oReaderSQL.Item("CreateID").ToString
                HasData = True
            End If
            Return HasData
            oCmdSQL = Nothing
            oConnSQL = Nothing
        End Function


        ' Save data to table
        Public Sub SaveRecord(ByVal intKey As Integer)
            '            Me.CustKey = intKey
            ObjKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            If ObjKey = -1 Then
                ObjKey = SaveNewRec()
            End If
            Dim daSQL As New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM " & TableName.ToString.Trim _
                    & " WHERE " & KeyName.ToString.Trim & " = " & ObjKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, TableName)
            With dsSQL.Tables(TableName).Rows(0)
                .Item("CustOrganization") = Me.CustOrganization
                .Item("CustFName") = Me.CustFName
                .Item("CustLName") = Me.CustLName
                .Item("CustType") = Me.CustType
                .Item("CustAddress1") = Me.CustAddress1
                .Item("CustAddress2") = Me.CustAddress2
                .Item("CustCity") = Me.CustCity
                .Item("CustState") = Me.CustState
                .Item("CustZip") = Me.CustZip
                .Item("CustPhone") = Me.CustPhone
                .Item("CustEmail") = Me.CustEmail
                '                .Item("MailTo") = Me.MailTo
                .Item("UserID") = DNRUtil.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateID") = vCreateID
                .Item("CreateDate") = vCreateDate
            End With
            daSQL.Update(dsSQL, TableName)
            daSQL = Nothing
            dsSQL = Nothing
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
            Me.CustKey = dsCust.Tables(0).Rows(0).Item(KeyName)
            cmdSQL = Nothing
            dsCust = Nothing
            conDNR = Nothing
            vCreateID = DNRUtil.UserID
            vCreateDate = Date.Now
            Call Me.SaveRecord()
            '            Return Me.CustKey
            Return ObjKey
        End Function

        ' Exposed class fields

        Public Property CustKey() As Integer
            Get
                Return vCustKey
            End Get
            Set(ByVal Value As Integer)
                vCustKey = Value
            End Set
        End Property

        Public Property CustOrganization() As String
            Get
                Return vCustOrganization
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.CleanUpString(Value).Trim, 30)
                vCustOrganization = Value
            End Set
        End Property

        Public Property CustFName() As String
            Get
                Return vCustFName
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.CleanUpString(Value.ToString.Trim), 20)
                '                vCustFName = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.ProperCase).Trim
                vCustFName = Value
            End Set
        End Property

        Public Property CustLName() As String
            Get
                Return vCustLName
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
                '                vCustLName = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.ProperCase).Trim
                vCustLName = Value
            End Set
        End Property

        Public Property CustType() As String
            Get
                Return vCustType
            End Get
            Set(ByVal Value As String)
                vCustType = Microsoft.VisualBasic.Left(Value.Trim, 1)
            End Set
        End Property

        Public Property CustAddress1() As String
            Get
                Return vCustAddress1
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
                '                vCustAddress1 = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.ProperCase).Trim
                vCustAddress1 = Value
            End Set
        End Property

        Public Property CustAddress2() As String
            Get
                Return vCustAddress2
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
                '                vCustAddress2 = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.ProperCase).Trim
                vCustAddress2 = Value
            End Set
        End Property

        Public Property CustCity() As String
            Get
                Return vCustCity
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 20)
                '                vCustCity = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.ProperCase).Trim()
                vCustCity = Value
            End Set
        End Property

        Public Property CustState() As String
            Get
                Return vCustState
            End Get
            Set(ByVal Value As String)
                Value = Microsoft.VisualBasic.Left(DNRUtil.CleanUpString(Value).Trim, 2)
                vCustState = Microsoft.VisualBasic.Strings.StrConv(Value, VbStrConv.Uppercase).Trim()
            End Set
        End Property

        Public Property CustZip() As String
            Get
                Return vCustZip
            End Get
            Set(ByVal Value As String)
                vCustZip = Microsoft.VisualBasic.Left(DNRUtil.String2Number(Value).Trim, 10)
            End Set
        End Property

        Public Property CustPhone() As String
            Get
                Return vCustPhone
            End Get
            Set(ByVal Value As String)
                vCustPhone = Microsoft.VisualBasic.Left(DNRUtil.String2Number(Value).Trim, 10)
            End Set
        End Property
        Public Property CustEmail() As String
            Get
                Return vCustEmail
            End Get
            Set(ByVal Value As String)
                vCustEmail = Value.Trim()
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

        'Public Property MailTo() As Boolean
        '    Get
        '        Return vMailTo
        '    End Get
        '    Set(ByVal value As Boolean)
        '        vMailTo = value
        '    End Set
        'End Property


    End Class

End Namespace
