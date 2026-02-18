Namespace DCLData

    Public Class InvoiceData

        ' DNR Deep Creek Lake Permits
        ' Invoice Table Data Class

        ' Private internal variables

        Private vInvoiceKey As Integer = -1
        Private vInvoiceNumber As String = ""
        Private vPermitKey As Integer = -1
        Private vSpecialPermitKey As Integer = -1
        Private vRegularPermitKey As Integer = -1
        Private vInvoiceDate As Date = #1/1/1800#
        Private vInvoiceAmount As Integer = 0
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String
        Private vCreateDate As Date = Date.Now
        Private vDescription As String = ""
        Public HasData As Boolean = False
        Private vPermitType As String = ""

        ' Constructor with no arguments
        Public Sub New()
            Call Initialize()
        End Sub

        ' Constructor with Key value passed 
        Public Sub New(ByVal intKey As Integer)
            Call LoadData(intKey)
        End Sub

        Public Sub New(ByVal PermitKey As Integer, ByVal strType As String)
            Call LoadData(PermitKey, strType)
        End Sub

        Public Sub New(ByVal strInvoiceNumber As String)
            Call LoadData(strInvoiceNumber.Trim)
        End Sub

        ' Initialize blank record
        Public Sub Initialize()
            HasData = False
            vInvoiceKey = -1
            vInvoiceNumber = ""
            vPermitKey = -1
            vSpecialPermitKey = -1
            vRegularPermitKey = -1
            vInvoiceDate = #1/1/1800#
            vInvoiceAmount = 0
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
            oCmdSQL.CommandText = "SELECT * FROM tblInvoice " _
                    & "WHERE InvoiceKey = " & intKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.InvoiceKey = oReaderSQL.Item("InvoiceKey")
                Me.InvoiceNumber = oReaderSQL.Item("InvoiceNumber").ToString
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Try
                    Me.SpecialPermitKey = oReaderSQL.Item("SpecialPermitKey")
                Catch ex As Exception
                    Me.SpecialPermitKey = -1
                End Try
                Try
                    Me.RegularPermitKey = oReaderSQL.Item("RegularPermitKey")
                Catch ex As Exception
                    Me.RegularPermitKey = -1
                End Try
                Try
                    Me.InvoiceDate = oReaderSQL.Item("InvoiceDate")
                Catch ex As Exception
                    Me.InvoiceDate = Date.Now
                End Try
                Me.InvoiceAmount = oReaderSQL.Item("InvoiceAmount")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = oReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Try
                    Me.CreateDate = oReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                Try
                    Me.CreateID = oReaderSQL.Item("CreateID")
                Catch ex As Exception
                    Me.CreateID = "Unknown"
                End Try
                Try
                    Me.Description = oReaderSQL.Item("Description")
                Catch ex As Exception
                    Me.Description = ""
                End Try
                Me.PermitType = oReaderSQL.Item("PermitType")
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Load data fields from table using table key
        Public Sub LoadData(ByVal strInvNumber As String)
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblInvoice " _
                    & "WHERE InvoiceNumber = '" & strInvNumber.Trim + "' "
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.InvoiceKey = oReaderSQL.Item("InvoiceKey")
                Me.InvoiceNumber = oReaderSQL.Item("InvoiceNumber").ToString
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Try
                    Me.SpecialPermitKey = oReaderSQL.Item("SpecialPermitKey")
                Catch ex As Exception
                    Me.SpecialPermitKey = -1
                End Try
                Try
                    Me.RegularPermitKey = oReaderSQL.Item("RegularPermitKey")
                Catch ex As Exception
                    Me.RegularPermitKey = -1
                End Try
                Try
                    Me.InvoiceDate = oReaderSQL.Item("InvoiceDate")
                Catch ex As Exception
                    Me.InvoiceDate = Date.Now
                End Try
                Me.InvoiceAmount = oReaderSQL.Item("InvoiceAmount")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = oReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Try
                    Me.CreateDate = oReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                Try
                    Me.CreateID = oReaderSQL.Item("CreateID")
                Catch ex As Exception
                    Me.CreateID = "Unknown"
                End Try
                Try
                    Me.Description = oReaderSQL.Item("Description")
                Catch ex As Exception
                    Me.Description = ""
                End Try
                Me.PermitType = oReaderSQL.Item("PermitType")
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Load data fields from table using table key
        Public Sub LoadData(ByVal PermitKey As Integer, ByVal PermitType As String)
            PermitType = Microsoft.VisualBasic.Left(PermitType, 1).ToString.ToUpper.Trim
            If PermitType <> "S" And PermitType <> "R" Then
                Call LoadData(PermitKey)
                Exit Sub
            End If
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            If PermitType = "S" Then
                oCmdSQL.CommandText = "SELECT * FROM tblInvoice " _
                        & "WHERE SpecialPermitKey = " & PermitKey.ToString
            Else
                oCmdSQL.CommandText = "SELECT * FROM tblInvoice " _
                        & "WHERE RegularPermitKey = " & PermitKey.ToString
            End If
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call Initialize()
            Else
                oReaderSQL.Read()
                Me.InvoiceKey = oReaderSQL.Item("InvoiceKey")
                Me.InvoiceNumber = oReaderSQL.Item("InvoiceNumber").ToString
                Me.PermitKey = oReaderSQL.Item("PermitKey")
                Try
                    Me.SpecialPermitKey = oReaderSQL.Item("SpecialPermitKey")
                Catch ex As Exception
                    Me.SpecialPermitKey = -1
                End Try
                Try
                    Me.RegularPermitKey = oReaderSQL.Item("RegularPermitKey")
                Catch ex As Exception
                    Me.RegularPermitKey = -1
                End Try
                Try
                    Me.InvoiceDate = oReaderSQL.Item("InvoiceDate")
                Catch ex As Exception
                    Me.InvoiceDate = Date.Now
                End Try
                Me.InvoiceAmount = oReaderSQL.Item("InvoiceAmount")
                Me.UserID = oReaderSQL.Item("UserID").ToString
                Try
                    Me.LastModified = oReaderSQL.Item("LastModified")
                Catch ex As Exception
                    Me.LastModified = Date.Now
                End Try
                Try
                    Me.CreateDate = oReaderSQL.Item("CreateDate")
                Catch ex As Exception
                    Me.CreateDate = Date.Now
                End Try
                Try
                    Me.CreateID = oReaderSQL.Item("CreateID")
                Catch ex As Exception
                    Me.CreateID = DNRUtil.UserID
                End Try
                Try
                    Me.Description = oReaderSQL.Item("Description")
                Catch ex As Exception
                    Me.Description = ""
                End Try
                Me.PermitType = oReaderSQL.Item("PermitType")
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Save data to table
        Public Sub SaveRecord(ByVal intKey As Integer)
            Me.InvoiceKey = intKey
            Call Me.SaveRecord()
        End Sub

        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblInvoice " _
                    & "WHERE InvoiceKey = " & Me.InvoiceKey, DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblInvoice")
            daSQL.UpdateCommand = cbSQL.GetUpdateCommand
            daSQL.DeleteCommand = cbSQL.GetDeleteCommand
            daSQL.InsertCommand = cbSQL.GetInsertCommand
            With dsSQL.Tables("tblInvoice").Rows(0)
                .Item("InvoiceKey") = Me.InvoiceKey
                .Item("InvoiceNumber") = Me.InvoiceNumber
                .Item("PermitKey") = Me.PermitKey
                .Item("SpecialPermitKey") = Me.SpecialPermitKey
                .Item("RegularPermitKey") = Me.RegularPermitKey
                .Item("InvoiceDate") = Me.InvoiceDate
                .Item("InvoiceAmount") = Me.InvoiceAmount
                .Item("UserID") = Me.UserID
                .Item("LastModified") = Me.LastModified
                .Item("CreateDate") = Me.CreateDate
                .Item("CreateID") = Me.CreateID
                .Item("Description") = Me.Description
                .Item("PermitType") = Me.PermitType
            End With
            Try
                daSQL.Update(dsSQL, "tblInvoice")
            Catch ex As Exception
                MessageBox.Show(Err.Description)
            End Try
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblInvoice (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim oDSGetKey As New System.Data.DataSet
            oDSGetKey = DNRUtil.GetDataset("SELECT * FROM tblInvoice WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.InvoiceKey = oDSGetKey.Tables(0).Rows(0).Item("InvoiceKey")
            Me.CreateDate = Date.Now
            Me.CreateID = DNRUtil.UserID
            cmdSQL.Dispose()
            oDSGetKey.Dispose()
            conDNR.Dispose()
            Call Me.SaveRecord()
            Return Me.InvoiceKey
        End Function

        ' Exposed class fields

        Public Property InvoiceKey() As Integer
            Get
                Return vInvoiceKey
            End Get
            Set(ByVal Value As Integer)
                vInvoiceKey = Value
            End Set
        End Property

        Public Property InvoiceNumber() As String
            Get
                Return vInvoiceNumber
            End Get
            Set(ByVal Value As String)
                vInvoiceNumber = Microsoft.VisualBasic.Left(Value.ToString.Trim, 10)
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

        Public Property SpecialPermitKey() As Integer
            Get
                Return vSpecialPermitKey
            End Get
            Set(ByVal Value As Integer)
                vSpecialPermitKey = Value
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

        Public Property InvoiceDate() As Date
            Get
                Return vInvoiceDate
            End Get
            Set(ByVal Value As Date)
                Try
                    vInvoiceDate = Value
                Catch ex As Exception
                    vInvoiceDate = #1/1/1800#
                End Try
            End Set
        End Property

        Public Property InvoiceAmount() As Integer
            Get
                Return vInvoiceAmount
            End Get
            Set(ByVal Value As Integer)
                vInvoiceAmount = Value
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

        Public Property PermitType() As String
            Get
                Return vPermitType
            End Get
            Set(ByVal value As String)
                vPermitType = Microsoft.VisualBasic.Left(value.Trim, 1)
            End Set
        End Property

        Public Property Description() As String
            Get
                Return vDescription
            End Get
            Set(ByVal value As String)
                vDescription = value.ToString.Trim
            End Set
        End Property

    End Class

End Namespace