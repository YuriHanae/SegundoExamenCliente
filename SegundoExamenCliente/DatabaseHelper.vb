Imports System.Configuration
Imports System.Data.SqlClient

Public Class DatabaseHelper
    Public Shared Function GetConnection() As SqlConnection

        Dim connectionString As String = ConfigurationManager.ConnectionStrings("ClientesDB").ConnectionString
        Return New SqlConnection(connectionString)
    End Function

End Class
