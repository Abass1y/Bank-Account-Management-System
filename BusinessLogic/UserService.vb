Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class UserService
        Private ReadOnly dbHelper As New DatabaseHelper()
        Private ReadOnly authService As New AuthService()

        Public Function GetAllUsers() As DataTable
            Dim query As String = "SELECT UserID, Username, Role, FullName, Email, PhoneNumber, Address, CanManageUsers, CanManageAccounts, CanPerformTransactions, CanViewReports FROM Users"
            Return dbHelper.ExecuteQuery(query)
        End Function

        Public Sub CreateUser(user As User, password As String)
            Dim hashedPassword As String = authService.HashPassword(password)
            Dim query As String = "INSERT INTO Users (Username, PasswordHash, Role, FullName, Email, PhoneNumber, Address, CanManageUsers, CanManageAccounts, CanPerformTransactions, CanViewReports) " &
                                  "VALUES (@Username, @PasswordHash, @Role, @FullName, @Email, @PhoneNumber, @Address, @CanManageUsers, @CanManageAccounts, @CanPerformTransactions, @CanViewReports)"
            
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@Username", user.Username},
                {"@PasswordHash", hashedPassword},
                {"@Role", user.Role},
                {"@FullName", If(String.IsNullOrEmpty(user.FullName), DBNull.Value, user.FullName)},
                {"@Email", If(String.IsNullOrEmpty(user.Email), DBNull.Value, user.Email)},
                {"@PhoneNumber", If(String.IsNullOrEmpty(user.PhoneNumber), DBNull.Value, user.PhoneNumber)},
                {"@Address", If(String.IsNullOrEmpty(user.Address), DBNull.Value, user.Address)},
                {"@CanManageUsers", user.CanManageUsers},
                {"@CanManageAccounts", user.CanManageAccounts},
                {"@CanPerformTransactions", user.CanPerformTransactions},
                {"@CanViewReports", user.CanViewReports}
            }

            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub

        Public Sub DeleteUser(userID As Integer)
            Dim query As String = "DELETE FROM Users WHERE UserID = @UserID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@UserID", userID}
            }
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub
        Public Sub UpdateUserProfile(user As User)
            Dim query As String
            If user.Role = "Customer" Then
                query = "UPDATE Accounts SET FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber, Address = @Address WHERE AccountID = @UserID"
            Else
                query = "UPDATE Users SET FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber, Address = @Address WHERE UserID = @UserID"
            End If
            
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@UserID", user.UserID},
                {"@FullName", If(String.IsNullOrEmpty(user.FullName), DBNull.Value, user.FullName)},
                {"@Email", If(String.IsNullOrEmpty(user.Email), DBNull.Value, user.Email)},
                {"@PhoneNumber", If(String.IsNullOrEmpty(user.PhoneNumber), DBNull.Value, user.PhoneNumber)},
                {"@Address", If(String.IsNullOrEmpty(user.Address), DBNull.Value, user.Address)}
            }
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub

        Public Function UpdatePassword(username As String, currentPassword As String, newPassword As String, isCustomer As Boolean) As Boolean
            ' First verify current password using AuthService logic
            Dim hashedCurrent As String = authService.HashPassword(currentPassword)
            Dim queryCheck As String
            Dim table As String = If(isCustomer, "Accounts", "Users")
            Dim idColumn As String = If(isCustomer, "AccountID", "UserID")

            queryCheck = $"SELECT {idColumn} FROM {table} WHERE Username = @Username AND PasswordHash = @PasswordHash"
            
            Dim pCheck As New Dictionary(Of String, Object) From {
                {"@Username", username},
                {"@PasswordHash", hashedCurrent}
            }
            Dim dt = dbHelper.ExecuteQuery(queryCheck, pCheck)

            If dt.Rows.Count = 1 Then
                ' Verified, now update it
                Dim hashedNew As String = authService.HashPassword(newPassword)
                Dim queryUpdate As String = $"UPDATE {table} SET PasswordHash = @NewPassword WHERE Username = @Username"
                Dim pUpdate As New Dictionary(Of String, Object) From {
                    {"@Username", username},
                    {"@NewPassword", hashedNew}
                }
                dbHelper.ExecuteNonQuery(queryUpdate, pUpdate)
                Return True
            End If
            Return False
        End Function
    End Class
End Namespace
