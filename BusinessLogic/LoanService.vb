Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class LoanService
        Private ReadOnly dbHelper As New DatabaseHelper()
        Private ReadOnly transactionService As New TransactionService()

        Public Sub RequestLoan(accountID As Integer, amount As Decimal)
            Dim query As String = "INSERT INTO Loans (AccountID, Amount, Status) VALUES (@AccountID, @Amount, 'Pending')"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID},
                {"@Amount", amount}
            }
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub

        Public Function GetAllLoans() As DataTable
            Dim query As String = "SELECT L.LoanID, L.AccountID, A.FullName, L.Amount, L.Status, L.RequestDate " &
                                 "FROM Loans L JOIN Accounts A ON L.AccountID = A.AccountID"
            Return dbHelper.ExecuteQuery(query)
        End Function

        Public Function GetCustomerLoans(accountID As Integer) As DataTable
            Dim query As String = "SELECT LoanID, Amount, Status, RequestDate FROM Loans WHERE AccountID = @AccountID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@AccountID", accountID}
            }
            Return dbHelper.ExecuteQuery(query, parameters)
        End Function

        Public Sub ApproveLoan(loanID As Integer)
            ' 1. Get loan details
            Dim queryLoan As String = "SELECT AccountID, Amount FROM Loans WHERE LoanID = @LoanID"
            Dim pLoan As New Dictionary(Of String, Object) From {{"@LoanID", loanID}}
            Dim dt = dbHelper.ExecuteQuery(queryLoan, pLoan)

            If dt.Rows.Count = 1 Then
                Dim accountID = Convert.ToInt32(dt.Rows(0)("AccountID"))
                Dim amount = Convert.ToDecimal(dt.Rows(0)("Amount"))

                ' 2. Update Status
                Dim queryUpdate As String = "UPDATE Loans SET Status = 'Approved' WHERE LoanID = @LoanID"
                dbHelper.ExecuteNonQuery(queryUpdate, pLoan)

                ' 3. Inject money into account balance via TransactionService
                transactionService.Deposit(accountID, amount, "Loan Payout")
            End If
        End Sub

        Public Sub RejectLoan(loanID As Integer)
            Dim query As String = "UPDATE Loans SET Status = 'Rejected' WHERE LoanID = @LoanID"
            Dim parameters As New Dictionary(Of String, Object) From {{"@LoanID", loanID}}
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub
    End Class
End Namespace
