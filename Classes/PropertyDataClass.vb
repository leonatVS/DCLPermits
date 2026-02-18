Namespace DCLData

    Public Class PropertyData

        ' DNR Deep Creek Lake Permits
        ' Property Data Class Object

        ' Private variables used internally to the class
        ' These or normally named 'v' + database field name for easy reference
        Private TableName As String = "tblProperty"
        Private KeyName As String = "PropKey"
        Private vPropKey As Integer = -1
        Private vPropAddress As String = ""
        Private vPropPhone As String = ""
        Private vPropSubDivision As String = ""
        Private vPropLakeSection As String = ""
        Private vPropHouseName As String = ""
        Private vPropLotNumber As String = ""
        Private vPropLiberFolio As String = ""
        Private vPropLakeFrontIndicator As Boolean = False
        Private vPropLakeFrontFootage As Double = 0
        Private vPropBackLotIndicator As Boolean = False
        Private vPropBackLotDescription As String = ""
        Private vPropMapNumber As String = ""
        Private vPropParcelNumber As String = ""
        Private vUserID As String = DNRUtil.UserID
        Private vLastModified As Date = Date.Now
        Private vCreateID As String = ""
        Private vCreateDate As Date
        Public HasData As Boolean = False

        ' Constructor with no arguments
        Public Sub New()
            Call InitProperty()
        End Sub

        ' Constructor with record key field (ID) to load data
        Public Sub New(ByVal intID As Integer)
            Call LoadData(intID)
        End Sub

        ' Blank / initialize property data fields
        Public Sub InitProperty()
            HasData = False
            vPropKey = -1
            vPropAddress = ""
            vPropPhone = ""
            vPropSubDivision = ""
            vPropLakeSection = ""
            vPropHouseName = ""
            vPropLotNumber = ""
            vPropLiberFolio = ""
            vPropLakeFrontIndicator = False
            vPropLakeFrontFootage = 0
            vPropBackLotIndicator = False
            vPropBackLotDescription = ""
            vPropMapNumber = -1
            vPropParcelNumber = -1
            vUserID = DNRUtil.UserID
            vLastModified = Date.Now
        End Sub

        ' Load property data fields based on key / ID field
        Public Sub LoadData(ByVal intKey As Integer)
            Me.PropKey = intKey
            Call Me.LoadData()
        End Sub

        Public Sub LoadData()
            Dim oConnSQL As New SqlClient.SqlConnection
            oConnSQL.ConnectionString = DNRUtil.DNRConn
            oConnSQL.Open()
            Dim oCmdSQL As New SqlClient.SqlCommand
            oCmdSQL.Connection = oConnSQL
            oCmdSQL.CommandText = "SELECT * FROM tblProperty " _
                    & "WHERE PropKey = " & Me.PropKey.ToString
            Dim oReaderSQL As SqlClient.SqlDataReader
            oReaderSQL = oCmdSQL.ExecuteReader
            If oReaderSQL.HasRows = False Then
                Call InitProperty()
            Else
                oReaderSQL.Read()
                Me.PropKey = oReaderSQL.Item("PropKey")
                Me.PropAddress = oReaderSQL.Item("PropAddress").ToString
                Me.PropPhone = oReaderSQL.Item("PropPhone").ToString
                Me.PropSubDivision = oReaderSQL.Item("PropSubDivision").ToString
                Me.PropLakeSection = oReaderSQL.Item("PropLakeSection").ToString
                Me.PropHouseName = oReaderSQL.Item("PropHouseName").ToString
                Me.PropLotNumber = oReaderSQL.Item("PropLotNumber").ToString
                Me.PropLiberFolio = oReaderSQL.Item("PropLiberFolio").ToString
                Me.PropLakeFrontIndicator = oReaderSQL.Item("PropLakeFrontIndicator")
                Try
                    Me.PropLakeFrontFootage = CType(oReaderSQL.Item("PropLakeFrontFootage"), Double)
                Catch ex As Exception
                    Me.PropLakeFrontFootage = 0
                End Try
                Me.PropBackLotIndicator = CType(oReaderSQL.Item("PropBackLotIndicator"), Boolean)
                Me.PropBackLotDescription = oReaderSQL.Item("PropBackLotDescription").ToString
                Try
                    Me.PropMapNumber = CType(oReaderSQL.Item("PropMapNumber"), Integer)
                Catch ex As Exception
                    Me.PropMapNumber = 0
                End Try
                Try
                    Me.PropParcelNumber = CType(oReaderSQL.Item("PropParcelNumber"), Integer)
                Catch ex As Exception
                    Me.PropParcelNumber = 0
                End Try
                Me.UserID = DNRUtil.UserID
                Me.LastModified = Date.Now
                Me.CreateID = oReaderSQL.Item("CreateID")
                Me.CreateDate = oReaderSQL.Item("CreateDate")
                HasData = True
            End If
            oCmdSQL.Dispose()
            oConnSQL.Dispose()
        End Sub

        ' Save property record from current class field values
        Public Sub SaveRecord()
            Dim daSQL As New System.data.sqlclient.SqlDataAdapter("SELECT * FROM tblProperty " _
                    & "WHERE PropKey = " & Me.PropKey.ToString & " ORDER BY PropKey", DNRUtil.DNRConn)
            Dim dsSQL As New System.Data.DataSet
            Dim cbSQL As New System.Data.SqlClient.SqlCommandBuilder(daSQL)
            daSQL.Fill(dsSQL, "tblProperty")
            With dsSQL.Tables("tblProperty").Rows(0)
                .Item("PropAddress") = Me.PropAddress
                .Item("PropPhone") = Me.PropPhone
                .Item("PropSubDivision") = Me.PropSubDivision
                .Item("PropLakeSection") = Me.PropLakeSection
                .Item("PropHouseName") = Me.PropHouseName
                .Item("PropLotNumber") = Me.PropLotNumber
                .Item("PropLiberFolio") = Me.PropLiberFolio
                .Item("PropLakeFrontIndicator") = Me.PropLakeFrontIndicator
                .Item("PropLakeFrontFootage") = Me.PropLakeFrontFootage
                .Item("PropBackLotIndicator") = Me.PropBackLotIndicator
                .Item("PropBackLotDescription") = Me.PropBackLotDescription
                .Item("PropMapNumber") = Me.PropMapNumber
                .Item("PropParcelNumber") = Me.PropParcelNumber
                .Item("CreateID") = Me.CreateID
                .Item("CreateDate") = Me.CreateDate
            End With
            daSQL.Update(dsSQL, "tblProperty")
            daSQL.Dispose()
            dsSQL.Dispose()
        End Sub

        Public Function SaveNewRec() As Integer
            Dim strRnd As String
            Randomize()
            strRnd = Rnd().ToString
            Dim conDNR As New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            conDNR.Open()
            Dim cmdSQL As New System.Data.SqlClient.SqlCommand("INSERT INTO tblProperty (UserID) VALUES ('" & strRnd & "')", conDNR)
            cmdSQL.ExecuteScalar()
            Dim dsProperty As New System.Data.DataSet
            dsProperty = DNRUtil.GetDataset("SELECT * FROM tblProperty WHERE UserID = '" & strRnd & "' ", DNRUtil.DNRConn)
            Me.PropKey = dsProperty.Tables(0).Rows(0).Item("PropKey")
            cmdSQL.Dispose()
            dsProperty.Dispose()
            conDNR.Dispose()
            Me.CreateDate = Date.Now
            Me.CreateID = DNRUtil.UserID
            Call Me.SaveRecord()
            Return Me.PropKey
        End Function


        ' Exposed class properties
        ' Normally named the same as the database fields for easy reference

        Public Property PropKey() As Integer
            Get
                Return vPropKey
            End Get
            Set(ByVal Value As Integer)
                vPropKey = Value
            End Set
        End Property

        Public Property PropAddress() As String
            Get
                Return vPropAddress
            End Get
            Set(ByVal Value As String)
                vPropAddress = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
            End Set
        End Property

        Public Property PropPhone() As String
            Get
                Return vPropPhone
            End Get
            Set(ByVal Value As String)
                vPropPhone = Microsoft.VisualBasic.Left(DNRUtil.String2Number(Value).Trim, 10)
            End Set
        End Property

        Public Property PropSubDivision() As String
            Get
                Return vPropSubDivision
            End Get
            Set(ByVal Value As String)
                vPropSubDivision = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
            End Set
        End Property

        Public Property PropLakeSection() As String
            Get
                Return vPropLakeSection
            End Get
            Set(ByVal Value As String)
                vPropLakeSection = Microsoft.VisualBasic.Left(DNRUtil.ChangeQuote(Value).ToString.Trim, 30)
            End Set
        End Property

        Public Property PropHouseName() As String
            Get
                Return vPropHouseName
            End Get
            Set(ByVal Value As String)
                vPropHouseName = Microsoft.VisualBasic.Left(DNRUtil.CleanUpString(Value).Trim, 30)
            End Set
        End Property

        Public Property PropLotNumber() As String
            Get
                Return vPropLotNumber
            End Get
            Set(ByVal Value As String)
                vPropLotNumber = Microsoft.VisualBasic.Left(Value.ToString.Trim, 10)
            End Set
        End Property

        Public Property PropLiberFolio() As String
            Get
                Return vPropLiberFolio
            End Get
            Set(ByVal Value As String)
                vPropLiberFolio = Microsoft.VisualBasic.Left(Value.ToString.Trim, 10)
            End Set
        End Property

        Public Property PropLakeFrontIndicator() As Boolean
            Get
                Return vPropLakeFrontIndicator
            End Get
            Set(ByVal Value As Boolean)
                vPropLakeFrontIndicator = Value
            End Set
        End Property

        Public Property PropLakeFrontFootage() As Double
            Get
                Return vPropLakeFrontFootage
            End Get
            Set(ByVal Value As Double)
                vPropLakeFrontFootage = Value
            End Set
        End Property

        Public Property PropBackLotIndicator() As Boolean
            Get
                Return vPropBackLotIndicator
            End Get
            Set(ByVal Value As Boolean)
                vPropBackLotIndicator = Value
            End Set
        End Property

        Public Property PropBackLotDescription() As String
            Get
                Return vPropBackLotDescription
            End Get
            Set(ByVal Value As String)
                vPropBackLotDescription = DNRUtil.CleanUpString(Value).Trim
            End Set
        End Property

        Public Property PropMapNumber() As String
            Get
                Return vPropMapNumber
            End Get
            Set(ByVal Value As String)
                vPropMapNumber = Value
            End Set
        End Property

        Public Property PropParcelNumber() As String
            Get
                Return vPropParcelNumber
            End Get
            Set(ByVal Value As String)
                vPropParcelNumber = Value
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

        ' End of exposed class properties

    End Class

End Namespace