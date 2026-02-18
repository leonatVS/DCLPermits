Namespace DCLData

    Public Class PaymentData

        ' DNR Deep Creek Lake Permits
        ' Payment Table Data Class

        ' Private internal variables

        ' Use the following two variables to formulate the queries and keep the code generic
        Private TableName As String = "tblPayment"
        Private KeyName As String = "PaymentKey"
        Private objKey As Object = Me.PaymentKey
        ' The following are internal field variables; they should be named "v" + PropertyName
        Private vPaymentKey As Integer = -1
        Private vInvoiceKey As Integer = -1
        Private vAmountPaid As Integer = 0
        Private vPaymentDate As Date = #1/1/1800#
        Private vCD As String = ""
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date
        Private vPayMethod As String
        ' HasData tells us whether any rows were returned on load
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
            vPaymentKey = -1
            vInvoiceKey = -1
            vAmountPaid = 0
            vPaymentDate = #1/1/1800#
            vCD = ""
            vPayMethod = ""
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
            oCmdSQL.CommandText = "SELECT * FROM " & TableName.ToString.Trim _
                    & " WHERE " & KeyName.ToString.Trim & " = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.PaymentKey = oReaderSQL.Item("PaymentKey")
                Me.InvoiceKey = oReaderSQL.Item("InvoiceKey")
                Me.AmountPaid = oReaderSQL.Item("AmountPaid")
                Me.PaymentDate = oReaderSQL.Item("PaymentDate")
                Me.CD = oReaderSQL.Item("CD")
                Me.PayMethod = oReaderSQL.Item("PayMethod")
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
            '            Me.PaymentKey = intKey
            objKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM " & TableName.ToString.Trim _
                    & " WHERE " & KeyName.ToString.Trim & " = " & objKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, TableName)
            With dsSQL.Tables(TableName).Rows(0)
                .Item("PaymentKey") = Me.PaymentKey
                .Item("InvoiceKey") = Me.InvoiceKey
                .Item("AmountPaid") = Me.AmountPaid
                .Item("PaymentDate") = Me.PaymentDate
                .Item("CD") = Me.CD
                .Item("PayMethod") = Me.PayMethod
                .Item("UserID") = DNRUtil.UserID
                .Item("LastModified") = Date.Now
                .Item("CreateDate") = Me.CreateDate
                .Item("CreateID") = Me.CreateID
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
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM " & TableName.ToString.Trim & " WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            '            Me.PaymentKey = oDSGetKey.Tables(0).Rows(0).Item(KeyName)
            objKey = oDSGetKey.Tables(0).Rows(0).Item(KeyName)
            Me.CreateID = DNRUtil.UserID
            Me.CreateDate = Date.Now
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            '            Return Me.PaymentKey
            Return objKey
        End Function

        ' Exposed class fields

        Public Property PaymentKey() As Integer
            Get
                Return vPaymentKey
            End Get
            Set(ByVal Value As Integer)
                vPaymentKey = Value
            End Set
        End Property

        Public Property InvoiceKey() As Integer
            Get
                Return vInvoiceKey
            End Get
            Set(ByVal Value As Integer)
                vInvoiceKey = Value
            End Set
        End Property

        Public Property AmountPaid() As Integer
            Get
                Return vAmountPaid
            End Get
            Set(ByVal Value As Integer)
                vAmountPaid = Value
            End Set
        End Property

        Public Property PaymentDate() As Date
            Get
                Return vPaymentDate
            End Get
            Set(ByVal Value As Date)
                Try
                    vPaymentDate = Value
                Catch ex As Exception
                    vPaymentDate = #1/1/1800#
                End Try
            End Set
        End Property

        Public Property CD() As String
            Get
                Return vCD
            End Get
            Set(ByVal Value As String)
                vCD = Microsoft.VisualBasic.Left(Value.ToString.Trim, 10)
            End Set
        End Property

        Public Property PayMethod() As String
            Get
                Return vPayMethod
            End Get
            Set(ByVal Value As String)
                vPayMethod = Microsoft.VisualBasic.Left(Value.ToString.Trim, 15)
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