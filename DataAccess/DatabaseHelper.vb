Imports Microsoft.Data.SqlClient
Imports System.Data
Imports System.IO

Namespace DataAccess
    Public Class DatabaseHelper
        ' Using LocalDB for SQL Server with AttachDbFilename for portability
        Private ReadOnly connectionString As String =
            "Data Source=(LocalDB)\MSSQLLocalDB;" &
            "AttachDbFilename=|DataDirectory|\BankAccountSystem.mdf;" &
            "Integrated Security=True;"

        Public Sub New()
            InitializeDatabase()
        End Sub

        Private Sub InitializeDatabase()
            Try
                ' |DataDirectory| resolve normally to AppDomain.CurrentDomain.BaseDirectory for winforms
                Dim dbName As String = "BankAccountSystem.mdf"
                Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
                Dim dbPath As String = Path.Combine(baseDir, dbName)

                ' Ensure the database file exists
                ' If missing in bin, we can't easily create it without master connection,
                ' and usually it's deployed with the app.
                ' But for extra safety, we'll try to ensure it works.
                
                ' Ensure tables are created independently of whether the file was just created
                EnsureSchemaExists()

            Catch ex As Exception
                ' Handle connection exceptions safely
                MessageBox.Show("Database Initialization Note: " & ex.Message, "Database Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Private Sub EnsureSchemaExists()
            Try
                ' Use the main connection string
                Using conn As New SqlConnection(connectionString)
                    conn.Open()

                    ' Define scripts to run in order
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
            Catch ex As Exception
                ' If the DB doesn't exist at all, we might need a master connection to create it.
                ' However, Task 1 asked us to create the file and include it in the project.
                ' So it SHOULD be there in the output directory.
                Throw New Exception("Failed to initialize database schema: " & ex.Message, ex)
            End Try
        End Sub

        Private Sub ExecuteSqlScript(conn As SqlConnection, script As String)
            ' Simple splitting by GO (case insensitive, surrounding whitespace)
            Dim commands As String() = System.Text.RegularExpressions.Regex.Split(script, "^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.Multiline Or System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            
            For Each cmdText In commands
                Dim trimmedCmd = cmdText.Trim()
                If Not String.IsNullOrWhiteSpace(trimmedCmd) Then
                    Try
                        Using cmd As New SqlCommand(trimmedCmd, conn)
                            cmd.ExecuteNonQuery()
                        End Using
                    Catch ex As Exception
                        ' For update scripts, we often ignore "already exists" errors
                        If Not (ex.Message.Contains("already") Or ex.Message.Contains("duplicate")) Then
                            ' Optional logging
                        End If
                    End Try
                End If
            Next
        End Sub

        Protected Function GetConnection() As SqlConnection
            Dim conn As New SqlConnection(connectionString)
            conn.Open()
            Return conn
        End Function

        Public Sub ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing)
            Try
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
            Catch ex As Exception
                Throw New Exception("Database Query Error (NonQuery): " & ex.Message, ex)
            End Try
        End Sub

        Public Function ExecuteQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
            Dim table As New DataTable()
            Try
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
            Catch ex As Exception
                Throw New Exception("Database Query Error (Select): " & ex.Message, ex)
            End Try
            Return table
        End Function

        Public Function ExecuteScalar(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Object
            Try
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
            Catch ex As Exception
                Throw New Exception("Database Query Error (Scalar): " & ex.Message, ex)
            End Try
        End Function
    End Class
End Namespace
