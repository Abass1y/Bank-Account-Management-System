Imports BankAccountManagement.DataAccess
Imports BankAccountManagement.Models
Imports System.Data

Namespace BusinessLogic
    Public Class BillService
        Private ReadOnly dbHelper As New DatabaseHelper()

        ' Issue a new bill to a customer
        Public Sub IssueBill(bill As Bill)
            Dim query As String = "INSERT INTO Bills (CustomerID, BillType, Amount, Description, DueDate) " &
                                  "VALUES (@CustomerID, @BillType, @Amount, @Description, @DueDate)"
            
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@CustomerID", bill.CustomerID},
                {"@BillType", bill.BillType},
                {"@Amount", bill.Amount},
                {"@Description", If(String.IsNullOrEmpty(bill.Description), DBNull.Value, bill.Description)},
                {"@DueDate", If(bill.DueDate = DateTime.MinValue, DBNull.Value, bill.DueDate)}
            }
            dbHelper.ExecuteNonQuery(query, parameters)
        End Sub

        ' Get all bills (for Admin)
        Public Function GetAllBills() As DataTable
            Dim query As String = "SELECT b.*, a.FullName as CustomerName " &
                                  "FROM Bills b JOIN Accounts a ON b.CustomerID = a.AccountID " &
                                  "ORDER BY b.IssueDate DESC"
            Return dbHelper.ExecuteQuery(query)
        End Function

        ' Get bills for a specific customer
        Public Function GetCustomerBills(customerID As Integer) As DataTable
            Dim query As String = "SELECT * FROM Bills WHERE CustomerID = @CustomerID ORDER BY IssueDate DESC"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@CustomerID", customerID}
            }
            Return dbHelper.ExecuteQuery(query, parameters)
        End Function

        ' Pay a bill by ID
        Public Function PayBill(billID As Integer, customerID As Integer) As Boolean
            ' 1. Check if bill exists and is unpaid
            Dim checkQuery As String = "SELECT Amount, Status FROM Bills WHERE BillID = @BillID AND CustomerID = @CustomerID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@BillID", billID},
                {"@CustomerID", customerID}
            }
            Dim dt = dbHelper.ExecuteQuery(checkQuery, parameters)

            If dt.Rows.Count = 0 Then Throw New Exception("Bill not found or does not belong to you.")
            
            Dim row = dt.Rows(0)
            If row("Status").ToString() = "Paid" Then Throw New Exception("Bill is already paid.")

            Dim amount As Decimal = Convert.ToDecimal(row("Amount"))

            ' 2. Check balance
            Dim accService As New AccountService()
            Dim acc = accService.GetAccount(customerID)
            If acc.Balance < amount Then Throw New Exception("Insufficient balance.")

            ' 3. Process payment
            ' Update Bill Status
            Dim updateQuery As String = "UPDATE Bills SET Status = 'Paid' WHERE BillID = @BillID"
            dbHelper.ExecuteNonQuery(updateQuery, parameters)

            ' Create Transaction (Withdrawal)
            Dim tService As New TransactionService()
            tService.Withdraw(customerID, amount, "Bill Payment")

            Return True
        End Function
    End Class
End Namespace
