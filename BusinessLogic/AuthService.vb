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

        ' Authenticate user based on Username, Password, and Role
        Public Function Authenticate(username As String, password As String, Optional isCustomer As Boolean = False) As User
            Dim hashedPassword As String = HashPassword(password)
            If isCustomer Then
                Dim query As String = "SELECT * FROM Accounts WHERE Username = @Username AND PasswordHash = @PasswordHash"
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@Username", username},
                    {"@PasswordHash", hashedPassword}
                }
                Dim dt As DataTable = dbHelper.ExecuteQuery(query, parameters)
                If dt.Rows.Count = 1 Then
                    Dim row As DataRow = dt.Rows(0)
                    Return New User With {
                        .UserID = Convert.ToInt32(row("AccountID")),
                        .Username = row("Username").ToString(),
                        .PasswordHash = row("PasswordHash").ToString(),
                        .Role = "Customer",
                        .FullName = row("FullName").ToString(),
                        .Email = If(IsDBNull(row("Email")), "", row("Email").ToString()),
                        .PhoneNumber = If(IsDBNull(row("PhoneNumber")), "", row("PhoneNumber").ToString()),
                        .Address = If(IsDBNull(row("Address")), "", row("Address").ToString()),
                        .CanManageUsers = False,
                        .CanManageAccounts = False,
                        .CanPerformTransactions = False,
                        .CanViewReports = True ' Allow them to view their own statements
                    }
                End If
            Else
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
                        .Role = row("Role").ToString(),
                        .FullName = If(IsDBNull(row("FullName")), "", row("FullName").ToString()),
                        .Email = If(IsDBNull(row("Email")), "", row("Email").ToString()),
                        .PhoneNumber = If(IsDBNull(row("PhoneNumber")), "", row("PhoneNumber").ToString()),
                        .Address = If(IsDBNull(row("Address")), "", row("Address").ToString()),
                        .CanManageUsers = If(IsDBNull(row("CanManageUsers")), False, Convert.ToBoolean(row("CanManageUsers"))),
                        .CanManageAccounts = If(IsDBNull(row("CanManageAccounts")), False, Convert.ToBoolean(row("CanManageAccounts"))),
                        .CanPerformTransactions = If(IsDBNull(row("CanPerformTransactions")), False, Convert.ToBoolean(row("CanPerformTransactions"))),
                        .CanViewReports = If(IsDBNull(row("CanViewReports")), False, Convert.ToBoolean(row("CanViewReports")))
                    }
                End If
            End If
            Return Nothing
        End Function
    End Class
End Namespace
