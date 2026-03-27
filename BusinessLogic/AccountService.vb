Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class AccountService
        Private ReadOnly dbHelper As New DatabaseHelper()

        ' Create a new account
        Public Function CreateAccount(fullName As String, initialBalance As Decimal) As Integer
            If initialBalance < 0 Then
                Throw New ArgumentException("Initial balance cannot be negative.")
            End If

            Dim query As String = "INSERT INTO Accounts (FullName, Balance) VALUES (@FullName, @Balance); SELECT SCOPE_IDENTITY();"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@FullName", fullName},
                {"@Balance", initialBalance}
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
            ' First delete related transactions
            Dim query1 As String = "DELETE FROM Transactions WHERE AccountID = @AccountID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID}
            }
            dbHelper.ExecuteNonQuery(query1, parameters)

            ' Then delete the account
            Dim query2 As String = "DELETE FROM Accounts WHERE AccountID = @AccountID"
            dbHelper.ExecuteNonQuery(query2, parameters)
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

        Private Function MapDataTableToAccounts(dt As DataTable) As List(Of Account)
            Dim accounts As New List(Of Account)()
            For Each row As DataRow In dt.Rows
                accounts.Add(New Account With {
                    .AccountID = Convert.ToInt32(row("AccountID")),
                    .FullName = row("FullName").ToString(),
                    .Balance = Convert.ToDecimal(row("Balance")),
                    .CreatedDate = Convert.ToDateTime(row("CreatedDate"))
                })
            Next
            Return accounts
        End Function
    End Class
End Namespace
