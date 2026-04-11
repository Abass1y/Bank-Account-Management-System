Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class AccountService
        Private ReadOnly dbHelper As New DatabaseHelper()
        Private ReadOnly authService As New AuthService()

        ' Create a new account
        Public Function CreateAccount(account As Account, password As String) As Integer
            If account.Balance < 0 Then
                Throw New ArgumentException("Initial balance cannot be negative.")
            End If

            Dim hashedPassword As String = Nothing
            If Not String.IsNullOrEmpty(password) Then
                hashedPassword = authService.HashPassword(password)
            End If

            Dim query As String = "INSERT INTO Accounts (FullName, Balance, Username, PasswordHash, Email, PhoneNumber, Address) VALUES (@FullName, @Balance, @Username, @PasswordHash, @Email, @PhoneNumber, @Address); SELECT SCOPE_IDENTITY();"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@FullName", account.FullName},
                {"@Balance", account.Balance},
                {"@Username", If(String.IsNullOrEmpty(account.Username), DBNull.Value, account.Username)},
                {"@PasswordHash", If(String.IsNullOrEmpty(hashedPassword), DBNull.Value, hashedPassword)},
                {"@Email", If(String.IsNullOrEmpty(account.Email), DBNull.Value, account.Email)},
                {"@PhoneNumber", If(String.IsNullOrEmpty(account.PhoneNumber), DBNull.Value, account.PhoneNumber)},
                {"@Address", If(String.IsNullOrEmpty(account.Address), DBNull.Value, account.Address)}
            }
            Dim resultId = dbHelper.ExecuteScalar(query, parameters)
            Return Convert.ToInt32(resultId)
        End Function

        ' Retrieve all accounts
        Public Function GetAllAccounts() As List(Of Account)
            Dim query As String = "SELECT * FROM Accounts"
            Dim dt As DataTable = dbHelper.ExecuteQuery(query)
            Return MapDataTableToAccounts(dt)
        End Function

        ' Update account information
        Public Sub UpdateAccount(accountID As Integer, fullName As String)
            Dim query As String = "UPDATE Accounts SET FullName = @FullName WHERE AccountID = @AccountID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@FullName", fullName},
                {"@AccountID", accountID}
            }
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub

        ' Delete an account
        Public Sub DeleteAccount(accountID As Integer)
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID}
            }

            ' 1. Delete related loans
            Dim queryLoans As String = "DELETE FROM Loans WHERE AccountID = @AccountID"
            dbHelper.ExecuteNonQuery(queryLoans, parameters)

            ' 2. Delete related bills
            Dim queryBills As String = "DELETE FROM Bills WHERE CustomerID = @AccountID"
            dbHelper.ExecuteNonQuery(queryBills, parameters)

            ' 3. Delete related transactions
            Dim queryTransactions As String = "DELETE FROM Transactions WHERE AccountID = @AccountID"
            dbHelper.ExecuteNonQuery(queryTransactions, parameters)

            ' 4. Then delete the account itself
            Dim queryAccount As String = "DELETE FROM Accounts WHERE AccountID = @AccountID"
            dbHelper.ExecuteNonQuery(queryAccount, parameters)
        End Sub

        ' Get account by ID
        Public Function GetAccount(accountID As Integer) As Account
            Dim query As String = "SELECT * FROM Accounts WHERE AccountID = @AccountID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID}
            }
            Dim dt As DataTable = dbHelper.ExecuteQuery(query, parameters)
            If dt.Rows.Count = 1 Then
                Return MapDataTableToAccounts(dt).First()
            End If
            Return Nothing
        End Function

        ' Get total balance across all accounts
        Public Function GetTotalBankBalance() As Decimal
            Dim query As String = "SELECT SUM(Balance) FROM Accounts"
            Dim result = dbHelper.ExecuteScalar(query)
            If result Is DBNull.Value OrElse result Is Nothing Then Return 0
            Return Convert.ToDecimal(result)
        End Function

        ' Get total number of accounts
        Public Function GetTotalAccountCount() As Integer
            Dim query As String = "SELECT COUNT(*) FROM Accounts"
            Dim result = dbHelper.ExecuteScalar(query)
            Return Convert.ToInt32(result)
        End Function

        ' Get most recent transactions (Global or for specific account)
        Public Function GetRecentTransactions(limit As Integer, Optional accountID As Integer? = Nothing) As DataTable
            Dim query As String = "SELECT TOP (@Limit) Date, Type as [Description], Amount, 'Completed' as Status FROM Transactions "
            If accountID.HasValue Then
                query &= " WHERE AccountID = @AccountID "
            End If
            query &= " ORDER BY Date DESC"

            Dim parameters As New Dictionary(Of String, Object) From {
                {"@Limit", limit}
            }
            If accountID.HasValue Then
                parameters.Add("@AccountID", accountID.Value)
            End If

            Return dbHelper.ExecuteQuery(query, parameters)
        End Function

        ' Get monthly transaction totals for the last 6 months
        Public Function GetMonthlyStats(Optional accountID As Integer? = Nothing) As DataTable
            Dim query As String = "SELECT FORMAT(Date, 'MMM') as [Month], SUM(Amount) as Total " &
                                 "FROM Transactions "
            If accountID.HasValue Then
                query &= " WHERE AccountID = @AccountID "
            End If
            query &= " GROUP BY FORMAT(Date, 'MMM'), MONTH(Date) " &
                     " ORDER BY MONTH(Date) DESC"

            Dim parameters As Dictionary(Of String, Object) = Nothing
            If accountID.HasValue Then
                parameters = New Dictionary(Of String, Object) From {{"@AccountID", accountID.Value}}
            End If

            Return dbHelper.ExecuteQuery(query, parameters)
        End Function

        Private Function MapDataTableToAccounts(dt As DataTable) As List(Of Account)
            Dim accounts As New List(Of Account)()
            For Each row As DataRow In dt.Rows
                accounts.Add(New Account With {
                    .AccountID = Convert.ToInt32(row("AccountID")),
                    .FullName = row("FullName").ToString(),
                    .Balance = Convert.ToDecimal(row("Balance")),
                    .CreatedDate = Convert.ToDateTime(row("CreatedDate")),
                    .Username = If(IsDBNull(row("Username")), "", row("Username").ToString()),
                    .PasswordHash = If(IsDBNull(row("PasswordHash")), "", row("PasswordHash").ToString()),
                    .Email = If(IsDBNull(row("Email")), "", row("Email").ToString()),
                    .PhoneNumber = If(IsDBNull(row("PhoneNumber")), "", row("PhoneNumber").ToString()),
                    .Address = If(IsDBNull(row("Address")), "", row("Address").ToString())
                })
            Next
            Return accounts
        End Function
    End Class
End Namespace
