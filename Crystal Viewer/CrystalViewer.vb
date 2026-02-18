Public Class CrystalViewer

    Private Sub CrystalViewer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '    Dim daCrystal As New System.Data.SqlClient.SqlDataAdapter("SELECT * FROM vwPropertyOwners", DNRUtil.DNRConn)
        '    daCrystal.MissingSchemaAction = MissingSchemaAction.AddWithKey
        '    Dim cbCrystal As New System.Data.SqlClient.SqlCommandBuilder(daCrystal)
        '    '        Dim dsProp As New PropertiesWithOwners.vwPropertyOwnersDataTable
        '    Dim dsProp As New System.Data.DataSet

        '    Dim rptReport As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        '    '        rptReport.Load(Application.StartupPath & "\PropertyListing.rpt")
        '    rptReport = CrystalReportViewer1.ReportSource
        '    daCrystal.Fill(dsProp)
        '    rptReport.SetDataSource(dsProp)
        '    rptReport.Refresh()
        '    Me.CrystalReportViewer1.ReportSource = rptReport


    End Sub


    'Private Sub ConfigureCrystalReports()
    '    Dim projectReport As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    '    Dim reportPath As String = Application.StartupPath & "\PropertyListing.rpt"
    '    projectReport.Load(reportPath)
    '    Dim myDataSet As DataSet = New PropertiesWithOwners
    '    projectReport.SetDataSource(myDataSet) ' review Overload methods.
    '    CrystalReportViewer1.ReportSource = projectReport
    'End Sub


End Class