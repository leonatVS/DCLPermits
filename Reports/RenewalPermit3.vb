Imports System.Collections.Generic
Public Class RenewalPermit3
    ' Minimal placeholder that implements the methods used by the VB WinForms code
    Public Sub SetDataSource(ByVal ds As System.Data.DataSet)
        ' no-op placeholder
    End Sub
    Public Sub SetDataSource(ByVal dt As System.Data.DataTable)
        ' Accept DataTable calls from legacy code - no-op placeholder
    End Sub
    Public Sub SetDataSource(ByVal obj As Object)
        ' Generic overload to accept any type passed by the VB forms
    End Sub

    Private _subreports As List(Of SubreportPlaceholder)

    Public Sub New()
        _subreports = New List(Of SubreportPlaceholder)()
        ' ensure at least two placeholders to match existing calls
        _subreports.Add(New SubreportPlaceholder())
        _subreports.Add(New SubreportPlaceholder())
    End Sub

    Public ReadOnly Property Subreports As List(Of SubreportPlaceholder)
        Get
            Return _subreports
        End Get
    End Property

    Public Class SubreportPlaceholder
        Public Sub SetDataSource(ByVal dt As System.Data.DataTable)
            ' no-op placeholder
        End Sub
    End Class
End Class
