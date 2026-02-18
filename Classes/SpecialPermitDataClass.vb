Namespace DCLData

    Public Class SpecialPermitData

        ' DNR Deep Creek Lake Permits
        ' Special Permit Table Data Class

        ' Private internal variables

        Private vSpecialPermitKey As Integer = -1
        Private vSpecialPermitNumber As String = ""
        Private vDateIssued As Date = #1/1/1800#
        Private vDateExpires As Date = #1/1/1800#
        Private vPermitKey As Integer = -1
        Private vBelow2462Indicator As Boolean = False
        Private vExclusiveIndicator As Boolean = False
        Private vZoningIndicator As Boolean = False
        Private vDescription As String = ""
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date = #1/1/1800#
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
            vSpecialPermitKey = -1
            vSpecialPermitNumber = ""
            vDateIssued = #1/1/1800#
            vDateExpires = #1/1/1800#
            vPermitKey = -1
            vBelow2462Indicator = False
            vExclusiveIndicator = False
            vZoningIndicator = False
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
            vDescription = ""
        End Sub

        ' Load data fields from table using table key
        Public Sub LoadData(ByVal intKey As Integer)
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblSpecialPermit " _
                    & "WHERE SpecialPermitKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.SpecialPermitKey = oReaderSQL.Item("SpecialPermitKey")
                Me.SpecialPermitNumber = oReaderSQL.Item("SpecialPermitNumber").ToString
                Me.DateIssued = oReaderSQL.Item("DateIssued")
                Try
                    Me.DateExpires = oReaderSQL.Item("DateExpires")
                Catch ex As Exception
                End Try
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Me.Below2462Indicator = oReaderSQL.Item("Below2462Indicator")
                Me.ExclusiveIndicator = oReaderSQL.Item("ExclusiveIndicator")
                Me.ZoningIndicator = oReaderSQL.Item("ZoningIndicator")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Me.LastModified = oReaderSQL.Item("LastModified")
                Me.Description = oReaderSQL.Item("Description").ToString
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                Me.CreateID = oReaderSQL.Item("CreateID").ToString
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
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblSpecialPermit " _
                    & "WHERE SpecialPermitKey = " & Me.SpecialPermitKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblSpecialPermit")
            daSQL.UpdateCommand = cbSQL.GetUpdateCommand
            daSQL.InsertCommand = cbSQL.GetInsertCommand
            daSQL.DeleteCommand = cbSQL.GetDeleteCommand
            With dsSQL.Tables("tblSpecialPermit").Rows(0)
                .Item("SpecialPermitKey") = Me.SpecialPermitKey
                .Item("SpecialPermitNumber") = Me.SpecialPermitNumber
                Try
                    .Item("DateIssued") = Me.DateIssued
                Catch ex As Exception
                    .Item("DateIssued") = #1/1/1800#
                End Try
                Try
                    .Item("DateExpires") = Me.DateExpires
                Catch ex As Exception
                    .Item("DateExpires") = #1/1/1800#
                End Try
                .Item("PermitKey") = Me.PermitKey
                .Item("Below2462Indicator") = Me.Below2462Indicator
                .Item("ExclusiveIndicator") = Me.ExclusiveIndicator
                .Item("ZoningIndicator") = Me.ZoningIndicator
                .Item("UserID") = DNRUtil.UserID
                Try
                    .Item("LastModified") = Date.Now
                Catch ex As Exception
                    .Item("LastModified") = #1/1/1800#
                End Try
                .Item("Description") = Me.Description
                Try
                    .Item("CreateDate") = Me.CreateDate
                Catch ex As Exception
                    .Item("CrfeateDate") = Date.Now
                End Try
                .Item("CreateID") = Me.CreateID
            End With
            daSQL.Update(dsSQL, "tblSpecialPermit")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            If Me.PermitKey = -1 Then
                MessageBox.Show("Please select a regular permit before continuing.  ", "No Permit Selected", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Exit Function
            End If
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblSpecialPermit (UserID, PermitKey, SpecialPermitNumber) VALUES ('" & strRnd & "', " & Me.PermitKey & ", 'NewRec')", conDNR)
            Try
                cmdSQL.ExecuteScalar()
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True)
            End Try
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblSpecialPermit WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.SpecialPermitKey = oDSGetKey.Tables(0).Rows(0).Item("SpecialPermitKey")
            Me.CreateID = DNRUtil.UserID
            Me.CreateDate = Date.Now
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return Me.SpecialPermitKey
        End Function

        'Public Function GetInvoiceBalance() As Integer
        '    Dim objInv As New DCLData.InvoiceData(Me.SpecialPermitKey, "S")
        '    Dim intBal As Integer
        '    Dim drBal As System.Data.SqlClient.SqlDataReader
        '    Dim conBal As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
        '    '            Dim cmdBal As New System.Data.SqlClient.SqlCommand("SELECT SUM(AmountPaid) AS AmtPaid " _
        '    '                    + "FROM tblPayment WHERE InvoiceKey = " + objInv.InvoiceKey.ToString.Trim, conBal)

        '    Dim cmdbal As New System.Data.SqlClient.SqlCommand("SELECT SUM(AmountPaid) AS AmtPaid " _
        '            + "FROM tblSpecialPermit INNER JOIN tblInvoice ON tblSpecialPermit.SpecialPermitKey = " _
        '            + "tblInvoice.SpecialPermitKey INNER JOIN tblPayment ON tblInvoice.InvoiceKey = " _
        '            + "tblPayment.InvoiceKey WHERE tblSpecialPermit.SpecialPermitKey = " + Me.SpecialPermitKey.ToString.Trim, conBal)

        '    conBal.Open()
        '    drBal = cmdBal.ExecuteReader
        '    While drBal.Read
        '        Try
        '            intBal = drBal.Item("AmtPaid")
        '        Catch ex As Exception
        '            intBal = 0
        '        End Try
        '    End While
        '    Return objInv.InvoiceAmount - intBal
        '    conBal.Close()
        '    drBal.Close()
        '    cmdBal.Dispose()
        'End Function


        ' Exposed class fields

        Public Property SpecialPermitKey() As Integer
            Get
                Return vSpecialPermitKey
            End Get
            Set(ByVal Value As Integer)
                vSpecialPermitKey = Value
            End Set
        End Property

        Public Property SpecialPermitNumber() As String
            Get
                Return vSpecialPermitNumber
            End Get
            Set(ByVal Value As String)
                vSpecialPermitNumber = Microsoft.VisualBasic.Left(Value.ToString.Trim, 10)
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

        Public Property DateExpires() As Date
            Get
                Return vDateExpires
            End Get
            Set(ByVal value As Date)
                Try
                    vDateExpires = value
                Catch ex As Exception
                    vDateExpires = #1/1/1800#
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

        Public Property Below2462Indicator() As Boolean
            Get
                Return vBelow2462Indicator
            End Get
            Set(ByVal Value As Boolean)
                Try
                    vBelow2462Indicator = Value
                Catch ex As Exception
                    vBelow2462Indicator = False
                End Try
            End Set
        End Property

        Public Property ExclusiveIndicator() As Boolean
            Get
                Return vExclusiveIndicator
            End Get
            Set(ByVal Value As Boolean)
                Try
                    vExclusiveIndicator = Value
                Catch ex As Exception
                    vExclusiveIndicator = False
                End Try
            End Set
        End Property

        Public Property ZoningIndicator() As Boolean
            Get
                Return vZoningIndicator
            End Get
            Set(ByVal Value As Boolean)
                Try
                    vZoningIndicator = Value
                Catch ex As Exception
                    vZoningIndicator = False
                End Try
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

        Public Property Description() As String
            Get
                Return vDescription
            End Get
            Set(ByVal Value As String)
                vDescription = Value.ToString.Trim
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