'*** Deep Creek Lake Permits 
'*** Invoice edit form
'*** DNR 2006, MDickie

Public Class Invoice
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents txtPermitNumber As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtInvoiceNumber As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtInvoiceDate As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtInvoiceAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ButtonCancel As System.Windows.Forms.Button
    Friend WithEvents ButtonSaveInvoice As System.Windows.Forms.Button
    Friend WithEvents txtPermitKey As System.Windows.Forms.TextBox
    Friend WithEvents txtRegOrSpec As System.Windows.Forms.TextBox
    Friend WithEvents NewInvLabel As System.Windows.Forms.Label
    Friend WithEvents txtInvoiceKey As System.Windows.Forms.TextBox
    Friend WithEvents InvoiceGrid As System.Windows.Forms.DataGrid
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents ButtonDeleteInvoice As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Invoice))
        Me.txtPermitNumber = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtInvoiceNumber = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtInvoiceDate = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtInvoiceAmount = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ButtonCancel = New System.Windows.Forms.Button()
        Me.ButtonSaveInvoice = New System.Windows.Forms.Button()
        Me.txtPermitKey = New System.Windows.Forms.TextBox()
        Me.InvoiceGrid = New System.Windows.Forms.DataGrid()
        Me.txtRegOrSpec = New System.Windows.Forms.TextBox()
        Me.NewInvLabel = New System.Windows.Forms.Label()
        Me.txtInvoiceKey = New System.Windows.Forms.TextBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ButtonDeleteInvoice = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        CType(Me.InvoiceGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtPermitNumber
        '
        Me.txtPermitNumber.Location = New System.Drawing.Point(71, 23)
        Me.txtPermitNumber.Name = "txtPermitNumber"
        Me.txtPermitNumber.ReadOnly = True
        Me.txtPermitNumber.Size = New System.Drawing.Size(120, 20)
        Me.txtPermitNumber.TabIndex = 0
        Me.txtPermitNumber.Text = "PermitNumber"
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(71, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Permit Number:"
        '
        'txtInvoiceNumber
        '
        Me.txtInvoiceNumber.Location = New System.Drawing.Point(207, 23)
        Me.txtInvoiceNumber.Name = "txtInvoiceNumber"
        Me.txtInvoiceNumber.Size = New System.Drawing.Size(120, 20)
        Me.txtInvoiceNumber.TabIndex = 1
        Me.txtInvoiceNumber.Text = "InvoiceNumber"
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(207, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Invoice Number:"
        '
        'txtInvoiceDate
        '
        Me.txtInvoiceDate.Location = New System.Drawing.Point(71, 66)
        Me.txtInvoiceDate.Name = "txtInvoiceDate"
        Me.txtInvoiceDate.Size = New System.Drawing.Size(120, 20)
        Me.txtInvoiceDate.TabIndex = 2
        Me.txtInvoiceDate.Text = "Date"
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(71, 47)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Date:"
        '
        'txtInvoiceAmount
        '
        Me.txtInvoiceAmount.Location = New System.Drawing.Point(207, 66)
        Me.txtInvoiceAmount.Name = "txtInvoiceAmount"
        Me.txtInvoiceAmount.Size = New System.Drawing.Size(120, 20)
        Me.txtInvoiceAmount.TabIndex = 3
        Me.txtInvoiceAmount.Text = "Amount"
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(207, 47)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Amount:"
        '
        'ButtonCancel
        '
        Me.ButtonCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCancel.Location = New System.Drawing.Point(351, 23)
        Me.ButtonCancel.Name = "ButtonCancel"
        Me.ButtonCancel.Size = New System.Drawing.Size(88, 24)
        Me.ButtonCancel.TabIndex = 5
        Me.ButtonCancel.Text = "Close"
        Me.ToolTip1.SetToolTip(Me.ButtonCancel, "Close Window without saving")
        '
        'ButtonSaveInvoice
        '
        Me.ButtonSaveInvoice.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonSaveInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonSaveInvoice.Location = New System.Drawing.Point(351, 47)
        Me.ButtonSaveInvoice.Name = "ButtonSaveInvoice"
        Me.ButtonSaveInvoice.Size = New System.Drawing.Size(88, 24)
        Me.ButtonSaveInvoice.TabIndex = 6
        Me.ButtonSaveInvoice.Text = "Save"
        Me.ToolTip1.SetToolTip(Me.ButtonSaveInvoice, "Save changes and close")
        '
        'txtPermitKey
        '
        Me.txtPermitKey.Location = New System.Drawing.Point(333, 3)
        Me.txtPermitKey.Name = "txtPermitKey"
        Me.txtPermitKey.Size = New System.Drawing.Size(48, 20)
        Me.txtPermitKey.TabIndex = 10
        Me.txtPermitKey.TabStop = False
        Me.txtPermitKey.Text = "PermKey"
        Me.txtPermitKey.Visible = False
        '
        'InvoiceGrid
        '
        Me.InvoiceGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InvoiceGrid.DataMember = ""
        Me.InvoiceGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.InvoiceGrid.Location = New System.Drawing.Point(8, 150)
        Me.InvoiceGrid.Name = "InvoiceGrid"
        Me.InvoiceGrid.Size = New System.Drawing.Size(522, 130)
        Me.InvoiceGrid.TabIndex = 5
        '
        'txtRegOrSpec
        '
        Me.txtRegOrSpec.Location = New System.Drawing.Point(407, 105)
        Me.txtRegOrSpec.Name = "txtRegOrSpec"
        Me.txtRegOrSpec.Size = New System.Drawing.Size(32, 20)
        Me.txtRegOrSpec.TabIndex = 12
        Me.txtRegOrSpec.TabStop = False
        Me.txtRegOrSpec.Text = "RegOrSpec"
        Me.txtRegOrSpec.Visible = False
        '
        'NewInvLabel
        '
        Me.NewInvLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewInvLabel.ForeColor = System.Drawing.Color.Indigo
        Me.NewInvLabel.Location = New System.Drawing.Point(348, 128)
        Me.NewInvLabel.Name = "NewInvLabel"
        Me.NewInvLabel.Size = New System.Drawing.Size(88, 20)
        Me.NewInvLabel.TabIndex = 13
        Me.NewInvLabel.Text = "New Invoice"
        Me.NewInvLabel.Visible = False
        '
        'txtInvoiceKey
        '
        Me.txtInvoiceKey.Location = New System.Drawing.Point(359, 105)
        Me.txtInvoiceKey.Name = "txtInvoiceKey"
        Me.txtInvoiceKey.Size = New System.Drawing.Size(40, 20)
        Me.txtInvoiceKey.TabIndex = 14
        Me.txtInvoiceKey.TabStop = False
        Me.txtInvoiceKey.Text = "InvKey"
        Me.txtInvoiceKey.Visible = False
        '
        'ButtonDeleteInvoice
        '
        Me.ButtonDeleteInvoice.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.ButtonDeleteInvoice.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonDeleteInvoice.Location = New System.Drawing.Point(351, 71)
        Me.ButtonDeleteInvoice.Name = "ButtonDeleteInvoice"
        Me.ButtonDeleteInvoice.Size = New System.Drawing.Size(88, 24)
        Me.ButtonDeleteInvoice.TabIndex = 17
        Me.ButtonDeleteInvoice.Text = "Delete"
        Me.ToolTip1.SetToolTip(Me.ButtonDeleteInvoice, "Save changes and close")
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(71, 89)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 16)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Description: "
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(71, 105)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(256, 38)
        Me.txtDescription.TabIndex = 4
        '
        'Invoice
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(535, 289)
        Me.Controls.Add(Me.ButtonDeleteInvoice)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtInvoiceKey)
        Me.Controls.Add(Me.NewInvLabel)
        Me.Controls.Add(Me.txtRegOrSpec)
        Me.Controls.Add(Me.InvoiceGrid)
        Me.Controls.Add(Me.txtPermitKey)
        Me.Controls.Add(Me.ButtonSaveInvoice)
        Me.Controls.Add(Me.ButtonCancel)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtInvoiceAmount)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtInvoiceDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtInvoiceNumber)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtPermitNumber)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Invoice"
        Me.Text = "Invoice"
        CType(Me.InvoiceGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Public objInvoiceDS As New System.Data.DataSet
    Public blnDataChange As Boolean = False

    Private Sub ButtonCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCancel.Click
        If blnDataChange = False Then
            Me.Close()
        Else
            If DNRUtil.YesNo("Are you sure you want to exit without saving changes?") = True Then
                Me.Close()
            Else
                Exit Sub
            End If
        End If
    End Sub

    'Get data on load via the invoice data object.  If it has no data, it must be a new record
    Private Sub Invoice_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If DNRUtil.InvoiceKey = "-1" Then
            Me.NewInvLabel.Visible = True
            Me.txtDescription.Text = ""
            Dim intInvAmt As Integer = 0
            Dim xRow As DataRow = Nothing
            If DNRUtil.PermitType = "S" Then
                Try
                    Me.txtDescription.Text = "Special Permit issued " + Date.Now.ToShortDateString.Trim
                Catch ex As Exception
                End Try
                xRow = DNRUtil.GetARow("SELECT SUM(SpecialPermitFee) FROM refSpecialPermitFee", DNRUtil.DNRConn)
            Else
                xRow = DNRUtil.GetARow("SELECT SUM(FeeDue) FROM tblRegularPermitDetail WHERE " _
                        + "RegularPermitKey = " + DNRUtil.RegularPermitKey, DNRUtil.DNRConn)
            End If
            Try
                Me.txtInvoiceAmount.Text = Format(xRow.Item(0), "Currency")
            Catch ex As Exception
            End Try
            xRow = Nothing
            Try
                Me.txtPermitNumber.Text = DNRUtil.PermitNumber
            Catch ex As Exception
            End Try
            'Dim objRegPerm As New DCLData.RegPermitData(DNRUtil.RegularPermitKey)
            '            Me.txtInvoiceAmount.Text = Format(DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey), "Currency")
            Try
                Me.txtInvoiceDate.Text = Date.Now.ToShortDateString.Trim
            Catch ex As Exception
            End Try
            Dim intYear As Integer = Year(Date.Now)
            '*** Following three lines remmed out on 8/13/2007 by MDickie
            '*** Users evidently do not want invoice numbers based on Fiscal Year
            '*** So now basing it on calendar year alone.  
            'If Month(Date.Now) > 7 Then
            'intYear = intYear + 1
            'End If
            Try
                Me.txtInvoiceNumber.Text = Microsoft.VisualBasic.Right(intYear.ToString.Trim, 2) + "-" + DCLPMain.GetMaxInv()
            Catch ex As Exception
            End Try
        Else
            Dim objInvoice As DCLData.InvoiceData = Nothing
            Try
                objInvoice = New DCLData.InvoiceData(CType(DNRUtil.InvoiceKey, Integer))
                Me.NewInvLabel.Visible = False
                Try
                    Me.txtInvoiceKey.Text = objInvoice.InvoiceKey.ToString
                Catch ex As Exception
                End Try
                Try
                    Me.txtPermitNumber.Text = DNRUtil.PermitNumber.Trim
                Catch ex As Exception
                End Try
                Try
                    Me.txtInvoiceAmount.Text = Format(objInvoice.InvoiceAmount, "Currency")
                Catch ex As Exception
                End Try
                Try
                    Me.txtInvoiceDate.Text = objInvoice.InvoiceDate.ToShortDateString.ToString
                Catch ex As Exception
                End Try
                Try
                    Me.txtInvoiceNumber.Text = objInvoice.InvoiceNumber.ToString
                Catch ex As Exception
                End Try
                Try
                    Me.txtDescription.Text = objInvoice.Description.ToString
                Catch ex As Exception
                End Try
                'Call LoadInvGrid(CType(Me.txtInvoiceKey.Text, Integer))
                '                Call LoadInvGrid(CType(DNRUtil.InvoiceKey, Integer))
            Catch ex As Exception
                Call DNRUtil.ErrorLogger(ex, True)
            Finally
                objInvoice = Nothing
            End Try
        End If
        Call LoadInvGrid(CType(DNRUtil.InvoiceKey, Integer))
        blnDataChange = False
    End Sub

    'Save invoice data
    Private Sub ButtonSaveInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonSaveInvoice.Click
        Dim objInvoice As New DCLData.InvoiceData
        objInvoice.PermitKey = CType(DNRUtil.PermitKey, Integer)
        Try
            objInvoice.InvoiceAmount = Me.txtInvoiceAmount.Text
        Catch ex As Exception
            objInvoice.InvoiceAmount = 0
        End Try
        Try
            objInvoice.InvoiceDate = CType(Me.txtInvoiceDate.Text, Date)
        Catch ex As Exception
            objInvoice.InvoiceDate = #1/1/1800#
        End Try
        objInvoice.PermitType = Microsoft.VisualBasic.Left(DNRUtil.PermitType.Trim, 1)
        objInvoice.InvoiceNumber = Me.txtInvoiceNumber.Text
        objInvoice.SpecialPermitKey = DNRUtil.SpecialPermitKey
        objInvoice.RegularPermitKey = DNRUtil.RegularPermitKey
        Try
            objInvoice.Description = Me.txtDescription.Text.Trim
        Catch ex As Exception
            objInvoice.Description = ""
        End Try
        If Me.NewInvLabel.Visible = True Then
            Me.txtInvoiceKey.Text = objInvoice.SaveNewRec()
        Else
            objInvoice.SaveRecord(CType(Me.txtInvoiceKey.Text, Integer))
        End If
        '' Now save the details grid data
        Try
            objInvoiceDS.Tables(0).GetChanges()
        Catch ex As Exception
            Me.Close()
        End Try
        Dim intRows As Integer
        If objInvoiceDS.Tables.Count > 0 Then
            For intRows = 0 To objInvoiceDS.Tables(0).Rows.Count - 1
                Try
                    objInvoiceDS.Tables(0).Rows(intRows).Item(1) = CType(Me.txtInvoiceKey.Text, Integer)
                Catch ex As Exception
                End Try
            Next intRows
            Dim objInvoiceDA As New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM tblPayment", DNRUtil.DNRConn)
            Dim objInvoiceCB As System.Data.SqlClient.SqlCommandBuilder = New System.Data.SqlClient.SqlCommandBuilder(objInvoiceDA)
            objInvoiceDA.UpdateCommand = objInvoiceCB.GetUpdateCommand
            objInvoiceDA.InsertCommand = objInvoiceCB.GetInsertCommand
            objInvoiceDA.DeleteCommand = objInvoiceCB.GetDeleteCommand
            Try
                objInvoiceDA.Update(objInvoiceDS.Tables(0))
            Catch ex As Exception
                MessageBox.Show(Err.Description)
            End Try
            objInvoiceDS.Tables(0).AcceptChanges()
        End If
        '        Dim intBal As Integer

        '       intBal = DNRUtil.GetInvoiceBalance(DNRUtil.PermitKey)
        Dim objForm As DCLPEdit
        objForm = Application.OpenForms("DCLPEdit")
        '        objForm.txtRegPermBalance.Text = intBal
        '        objForm.txtSpecPermBalance.Text = intBal
        'Application.OpenForms("DCLPEditForm").Controls("txtRegPermBalance").Text = intBal
        'Application.OpenForms("DCLPEditForm").Controls("txtSpecPermBalance").Text = intBal

        'objForm.PermitTree.SelectedNode = objForm.PermitTree.SelectedNode.PrevVisibleNode
        'objForm.PermitTree.SelectedNode = objForm.PermitTree.SelectedNode.NextVisibleNode

        Try
            DCLPEdit.PermitTree.SelectedNode = DCLPEdit.PermitTree.SelectedNode.PrevVisibleNode
            DCLPEdit.PermitTree.SelectedNode = DCLPEdit.PermitTree.SelectedNode.NextVisibleNode
        Catch ex As Exception
        End Try
        Me.Close()
    End Sub

    Private Sub LoadInvGrid(ByVal intKey As Integer)
        'Fill Details grid control
        objInvoiceDS = DNRUtil.GetDataset("SELECT * FROM tblPayment " _
                & "WHERE InvoiceKey = " & intKey, DNRUtil.DNRConn)
        ' Set the DataGridTableStyle.MappingName property
        ' to the table in the data source to map to.
        Me.InvoiceGrid.SetDataBinding(objInvoiceDS, objInvoiceDS.Tables(0).TableName)
        Me.InvoiceGrid.TableStyles.Clear()
        Dim objTS As New DataGridTableStyle
        objTS.MappingName = Me.InvoiceGrid.DataMember
        Me.InvoiceGrid.TableStyles.Add(objTS)
        objTS.GridColumnStyles(0).Width = 0
        objTS.GridColumnStyles(1).Width = 0
        objTS.GridColumnStyles(2).Width = 100
        objTS.GridColumnStyles(3).Width = 100
        objTS.GridColumnStyles(4).Width = 100
        objTS.GridColumnStyles(5).Width = 100
        objTS.GridColumnStyles(6).Width = 0
        objTS.GridColumnStyles(7).Width = 0
        objTS.GridColumnStyles(8).Width = 0
        objTS.GridColumnStyles(9).Width = 0
        objTS.GridColumnStyles(2).HeaderText = "Payment Date"
        objTS.GridColumnStyles(3).HeaderText = "Amount"
        objTS.GridColumnStyles(4).HeaderText = "CD"
        objTS.GridColumnStyles(5).HeaderText = "FY"
        objInvoiceDS.Tables(0).Columns(1).DefaultValue = intKey
        objInvoiceDS.Tables(0).Columns(2).DefaultValue = Date.Now.ToShortDateString.ToString
        objInvoiceDS.Tables(0).Columns(5).DefaultValue = " "
        objInvoiceDS.Tables(0).Columns(6).DefaultValue = DNRUtil.UserID
        objInvoiceDS.Tables(0).Columns(7).DefaultValue = Date.Now
        objInvoiceDS.Tables(0).Columns(8).DefaultValue = DNRUtil.UserID
        objInvoiceDS.Tables(0).Columns(9).DefaultValue = Date.Now
    End Sub

    Private Sub InvoiceGrid_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles InvoiceGrid.Validated
        blnDataChange = True
    End Sub

    Private Sub txtDescription_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDescription.TextChanged
        blnDataChange = True
    End Sub

    Private Sub txtInvoiceAmount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInvoiceAmount.TextChanged
        blnDataChange = True
    End Sub

    Private Sub txtInvoiceDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInvoiceDate.TextChanged
        blnDataChange = True
    End Sub

    Private Sub ButtonDeleteInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonDeleteInvoice.Click
        Dim objConn As System.Data.SqlClient.SqlConnection = Nothing
        Dim cmdInvDel As System.Data.SqlClient.SqlCommand = Nothing
        Try
            objConn = New System.Data.SqlClient.SqlConnection(DNRUtil.DNRConn)
            cmdInvDel = New System.Data.SqlClient.SqlCommand("DELETE FROM tblInvoice WHERE InvoiceKey = " & DNRUtil.InvoiceKey.Trim, objConn)
            If DNRUtil.YesNo("Are you really sure you want to delete Invoice Number " + Me.txtInvoiceNumber.Text.Trim + "?") = True Then
                objConn.Open()
                cmdInvDel.ExecuteNonQuery()
                objConn.Close()
                MessageBox.Show("Invoice " + Me.txtInvoiceNumber.Text.Trim + " has been deleted.", "Invoice Deleted", MessageBoxButtons.OK)
            End If
        Catch ex As Exception
            MessageBox.Show("An Error Occured!" + vbCrLf + vbCrLf + ex.Message, "Error:", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            objConn = Nothing
            cmdInvDel = Nothing
            Me.Close()
        End Try
    End Sub
End Class
