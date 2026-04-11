Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class TransactionService
        Private ReadOnly dbHelper As New DatabaseHelper()
        Private ReadOnly accountService As New AccountService()

        ' Deposit Money
        Public Sub Deposit(accountID As Integer, amount As Decimal, Optional type As String = "Deposit")
            If amount <= 0 Then
                Throw New ArgumentException("Amount must be greater than zero.")
            End If

            Dim currentAccount = accountService.GetAccount(accountID)
            If currentAccount Is Nothing Then Throw New Exception("Account not found.")

            Dim newBalance As Decimal = currentAccount.Balance + amount
            UpdateBalanceAndRecordTransaction(accountID, type, amount, newBalance)
        End Sub

        ' Withdraw Money
        Public Sub Withdraw(accountID As Integer, amount As Decimal, Optional type As String = "Withdraw")
            If amount <= 0 Then
                Throw New ArgumentException("Amount must be greater than zero.")
            End If

            Dim currentAccount = accountService.GetAccount(accountID)
            If currentAccount Is Nothing Then Throw New Exception("Account not found.")

            If currentAccount.Balance < amount Then
                Throw New Exception("Insufficient funds.")
            End If

            Dim newBalance As Decimal = currentAccount.Balance - amount
            UpdateBalanceAndRecordTransaction(accountID, type, amount, newBalance)
        End Sub

        ' Transfer Money
        Public Sub Transfer(fromAccountID As Integer, toAccountID As Integer, amount As Decimal)
            If amount <= 0 Then Throw New ArgumentException("Amount must be greater than zero.")
            If fromAccountID = toAccountID Then Throw New ArgumentException("Cannot transfer to the same account.")

            Dim fromAccount = accountService.GetAccount(fromAccountID)
            Dim toAccount = accountService.GetAccount(toAccountID)

            If fromAccount Is Nothing Then Throw New Exception("Source account not found.")
            If toAccount Is Nothing Then Throw New Exception("Destination account not found.")

            If fromAccount.Balance < amount Then
                Throw New Exception("Insufficient funds in the source account.")
            End If

            ' Begin transfer (in a real-world app this should be a DB transaction)
            Dim fromNewBalance As Decimal = fromAccount.Balance - amount
            UpdateBalanceAndRecordTransaction(fromAccountID, "Transfer Out to " & toAccountID, amount, fromNewBalance)

            Dim toNewBalance As Decimal = toAccount.Balance + amount
            UpdateBalanceAndRecordTransaction(toAccountID, "Transfer In from " & fromAccountID, amount, toNewBalance)
        End Sub

        ' Helper to update balance and log transaction (ideally should be a single SQLiteTransaction)
        Private Sub UpdateBalanceAndRecordTransaction(accountID As Integer, type As String, amount As Decimal, newBalance As Decimal)
            ' Update balance
            Dim queryUpdate As String = "UPDATE Accounts SET Balance = @Balance WHERE AccountID = @AccountID"
            Dim paramUpdate As New Dictionary(Of String, Object) From {
                {"@Balance", newBalance},
                {"@AccountID", accountID}
            }
            dbHelper.ExecuteNonQuery(queryUpdate, paramUpdate)

            ' Record transaction
            Dim queryInsert As String = "INSERT INTO Transactions (AccountID, Type, Amount) VALUES (@AccountID, @Type, @Amount)"
            Dim paramInsert As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID},
                {"@Type", type},
                {"@Amount", amount}
            }
            dbHelper.ExecuteNonQuery(queryInsert, paramInsert)
        End Sub

        ' Get Transaction History
        Public Function GetTransactionHistory(accountID As Integer, startDate As DateTime, endDate As DateTime) As List(Of Transaction)
            Dim endOfDay As DateTime = endDate.Date.AddDays(1).AddTicks(-1)

            Dim query As String = "SELECT * FROM Transactions WHERE AccountID = @AccountID AND Date >= @StartDate AND Date <= @EndDate ORDER BY Date DESC"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID},
                {"@StartDate", startDate.ToString("yyyy-MM-dd HH:mm:ss")},
                {"@EndDate", endOfDay.ToString("yyyy-MM-dd HH:mm:ss")}
            }

            Dim dt As DataTable = dbHelper.ExecuteQuery(query, parameters)
            Dim transactions As New List(Of Transaction)()
            For Each row As DataRow In dt.Rows
                transactions.Add(New Transaction With {
                    .TransactionID = Convert.ToInt32(row("TransactionID")),
                    .AccountID = Convert.ToInt32(row("AccountID")),
                    .Type = row("Type").ToString(),
                    .Amount = Convert.ToDecimal(row("Amount")),
                    .TransactionDate = Convert.ToDateTime(row("Date"))
                })
            Next
            Return transactions
        End Function
    End Class
End Namespace
