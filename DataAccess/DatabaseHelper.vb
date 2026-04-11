Imports Microsoft.Data.SqlClient
Imports System.Data

Namespace DataAccess
    Public Class DatabaseHelper
        ' Using LocalDB for SQL Server
        Private ReadOnly connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=BankAccountSystem;"

        Public Sub New()
            InitializeDatabase()
        End Sub

        Private Sub InitializeDatabase()
            Try
                ' Creates the database if it doesn't exist
                Dim masterConnString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;"
                Using conn As New SqlConnection(masterConnString)
                    conn.Open()
                    Dim checkDbCmd As New SqlCommand("SELECT db_id('BankAccountSystem')", conn)
                    Dim dbId As Object = checkDbCmd.ExecuteScalar()

                    If dbId Is DBNull.Value OrElse dbId Is Nothing Then
                        Dim createDbCmd As New SqlCommand("CREATE DATABASE BankAccountSystem", conn)
                        createDbCmd.ExecuteNonQuery()
                    End If
                End Using

                ' Check if Users table exists and create it if not
                Using dbConn As New SqlConnection(connectionString)
                    dbConn.Open()
                    Dim checkTableCmd As New SqlCommand("SELECT OBJECT_ID('dbo.Users')", dbConn)
                    Dim tableId As Object = checkTableCmd.ExecuteScalar()

                    If tableId Is DBNull.Value OrElse tableId Is Nothing Then
                        ' Create tables by reading the file
                        Dim scriptPath As String = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database_setup.sql")
                        If System.IO.File.Exists(scriptPath) Then
                            Dim script As String = System.IO.File.ReadAllText(scriptPath)
                            Using scriptCmd As New SqlCommand(script, dbConn)
                                scriptCmd.ExecuteNonQuery()
                            End Using
                        End If
                    End If

                    ' Check if Bills table exists
                    Dim checkBillsCmd As New SqlCommand("SELECT OBJECT_ID('dbo.Bills')", dbConn)
                    Dim billsTableId As Object = checkBillsCmd.ExecuteScalar()
                    If billsTableId Is DBNull.Value OrElse billsTableId Is Nothing Then
                        Dim billsScriptPath As String = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "create_bills_table.sql")
                        If System.IO.File.Exists(billsScriptPath) Then
                            Dim script As String = System.IO.File.ReadAllText(billsScriptPath)
                            Using scriptCmd As New SqlCommand(script, dbConn)
                                scriptCmd.ExecuteNonQuery()
                            End Using
                        End If
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Database Initialization Error: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Startup Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ' We might want to rethrow or exit app
            End Try
        End Sub

        Protected Function GetConnection() As SqlConnection
            Dim conn As New SqlConnection(connectionString)
            conn.Open()
            Return conn
        End Function

        Public Sub ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing)
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        For Each param In parameters
                            cmd.Parameters.AddWithValue(param.Key, param.Value)
                        Next
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function ExecuteQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
            Dim table As New DataTable()
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        For Each param In parameters
                            cmd.Parameters.AddWithValue(param.Key, param.Value)
                        Next
                    End If
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(table)
                    End Using
                End Using
            End Using
            Return table
        End Function

        Public Function ExecuteScalar(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Object
            Using conn = GetConnection()
                Using cmd = New SqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        For Each param In parameters
                            cmd.Parameters.AddWithValue(param.Key, param.Value)
                        Next
                    End If
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End Function
    End Class
End Namespace
