Imports Microsoft.Data.SqlClient
Imports System.Data
Imports System.IO

Namespace DataAccess
    Public Class DatabaseHelper

        ' Named database connection - LocalDB will manage the attachment
        Private ReadOnly _dbName As String = "BankAccountSystem"
        Private ReadOnly _connectionString As String

        Public Sub New()
            ' Resolve the MDF path from the application's base directory
            Dim mdfPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BankAccountSystem.mdf")

            ' Build the connection string using AttachDbFilename with the resolved path
            _connectionString = $"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={mdfPath};Integrated Security=True;Connect Timeout=30;"

            InitializeDatabase(mdfPath)
        End Sub

        Private Sub InitializeDatabase(mdfPath As String)
            Try
                ' If the MDF file doesn't exist, create a blank one via master
                If Not File.Exists(mdfPath) Then
                    Dim masterConn As String = "Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;"
                    Using conn As New SqlConnection(masterConn)
                        conn.Open()
                        ' Check if a DB with this file is already registered
                        Dim checkCmd As New SqlCommand(
                            $"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{_dbName}') " &
                            $"CREATE DATABASE [{_dbName}] ON (NAME = '{_dbName}', FILENAME = '{mdfPath.Replace("'", "''")}')",
                            conn)
                        checkCmd.ExecuteNonQuery()

                        ' Detach so we can use AttachDbFilename approach
                        Try
                            Dim detachCmd As New SqlCommand($"EXEC sp_detach_db '{_dbName}'", conn)
                            detachCmd.ExecuteNonQuery()
                        Catch
                            ' OK if already detached
                        End Try
                    End Using
                End If

                ' Now connect using the file path and run schema scripts
                EnsureSchemaExists()

            Catch ex As Exception
                MessageBox.Show(
                    "Database startup error:" & vbCrLf & ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub EnsureSchemaExists()
            Using conn As New SqlConnection(_connectionString)
                conn.Open()

                Dim scripts As String() = {
                    "database_setup.sql",
                    "create_bills_table.sql",
                    "create_loans_table.sql",
                    "update_accounts.sql",
                    "update_database.sql"
                }

                For Each scriptFile In scripts
                    Dim scriptPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, scriptFile)
                    If File.Exists(scriptPath) Then
                        ExecuteSqlScript(conn, File.ReadAllText(scriptPath))
                    End If
                Next
            End Using
        End Sub

        Private Sub ExecuteSqlScript(conn As SqlConnection, script As String)
            Dim commands As String() = System.Text.RegularExpressions.Regex.Split(
                script, "^\s*GO\s*$",
                System.Text.RegularExpressions.RegexOptions.Multiline Or
                System.Text.RegularExpressions.RegexOptions.IgnoreCase)

            For Each cmdText In commands
                Dim trimmed = cmdText.Trim()
                If Not String.IsNullOrWhiteSpace(trimmed) Then
                    Try
                        Using cmd As New SqlCommand(trimmed, conn)
                            cmd.CommandTimeout = 30
                            cmd.ExecuteNonQuery()
                        End Using
                    Catch ex As SqlException
                        ' Silently ignore "already exists" and "duplicate" errors
                        ' which happen when scripts are run on an existing database
                        Dim ignorable As Boolean = ex.Message.ToLower().Contains("already") OrElse
                                                   ex.Message.ToLower().Contains("duplicate") OrElse
                                                   ex.Number = 2714 OrElse   ' Object already exists
                                                   ex.Number = 1913          ' Index already exists
                        If Not ignorable Then
                            ' Non-fatal, continue with other statements
                        End If
                    End Try
                End If
            Next
        End Sub

        Protected Function GetConnection() As SqlConnection
            Dim conn As New SqlConnection(_connectionString)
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
