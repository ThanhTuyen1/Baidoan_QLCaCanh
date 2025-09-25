Imports System.Data.SqlClient

Public Class DBConnection
    Public Shared Function GetConnection() As SqlConnection
        Dim connString As String = "Server=.;Database=QLCaCanh;Trusted_Connection=True;"
        Return New SqlConnection(connString)
    End Function
End Class
