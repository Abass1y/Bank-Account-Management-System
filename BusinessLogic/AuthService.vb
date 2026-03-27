Imports System.Security.Cryptography
Imports System.Text
Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class AuthService
        Private ReadOnly dbHelper As New DatabaseHelper()

        ' Hash password using SHA256
        Public Function HashPassword(password As String) As String
            Using sha256 As SHA256 = SHA256.Create()
                Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
                Dim builder As New StringBuilder()
                For i As Integer = 0 To bytes.Length - 1
                    builder.Append(bytes(i).ToString("x2"))
                Next
                Return builder.ToString()
            End Using
        End Function

        ' Authenticate user based on Username and Password
        Public Function Authenticate(username As String, password As String) As User
            Dim hashedPassword As String = HashPassword(password)
            Dim query As String = "SELECT * FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@Username", username},
                {"@PasswordHash", hashedPassword}
            }

            Dim dt As DataTable = dbHelper.ExecuteQuery(query, parameters)
            If dt.Rows.Count = 1 Then
                Dim row As DataRow = dt.Rows(0)
                Return New User With {
                    .UserID = Convert.ToInt32(row("UserID")),
                    .Username = row("Username").ToString(),
                    .PasswordHash = row("PasswordHash").ToString(),
                    .Role = row("Role").ToString()
                }
            End If
            Return Nothing
        End Function
    End Class
End Namespace
