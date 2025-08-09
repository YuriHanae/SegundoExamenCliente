Imports System.Data.SqlClient
Imports SegundoExamenCliente.Models

Public Class ClienteRepository
    Public Function GetAll() As List(Of Cliente)
        Dim clientes As New List(Of Cliente)
        Using conn As SqlConnection = DatabaseHelper.GetConnection()
            Dim cmd As New SqlCommand("SELECT ClienteId, Nombre, Apellidos, Email, Telefono, FROM Clientes", conn)
            conn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim cliente As New Cliente With {
                        .ClienteId = Convert.ToInt32(reader("ClienteId")),
                        .Nombre = reader("Nombre").ToString(),
                        .Apellidos = reader("Apellidos").ToString(),
                        .Email = reader("Email").ToString(),
                        .Telefono = reader("Telefono").ToString()
                    }
                    clientes.Add(cliente)
                End While
            End Using
        End Using
        Return clientes
    End Function

    Public Function Insert(cliente As Cliente) As Boolean
        Try
            Using conn As SqlConnection = DatabaseHelper.GetConnection()
                Dim cmd As New SqlCommand("INSERT INTO Clientes (Nombre, Apellidos, Email, Telefono, Contrasena) VALUES (@Nombre, @Apellidos, @Email, @Telefono, @Contrasena)", conn)
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre)
                cmd.Parameters.AddWithValue("@Apellidos", cliente.Apellidos)
                cmd.Parameters.AddWithValue("@Email", cliente.Email)
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono)
                cmd.Parameters.AddWithValue("@Contrasena", cliente.Contrasena)
                conn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        Catch ex As Exception


        End Try
    End Function

End Class
