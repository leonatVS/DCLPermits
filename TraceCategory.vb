Public Class TraceCategory

    Const strERROR As String = "ERROR"
    Const strINFO As String = "INFO"
    Const strVERBOSE As String = "VERBOSE"
    Const strWARNING As String = "WARNING"

    Public Shared ReadOnly Property [ERROR]() As String
        Get
            Return strERROR
        End Get
    End Property

    Public Shared ReadOnly Property INFO() As String
        Get
            Return strINFO
        End Get
    End Property

    Public Shared ReadOnly Property VERBOSE() As String
        Get
            Return strVERBOSE
        End Get
    End Property
    Public Shared ReadOnly Property WARNING() As String
        Get
            Return strWARNING
        End Get
    End Property
End Class



