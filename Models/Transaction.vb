Namespace Models
    Public Class Transaction
        Public Property TransactionID As Integer
        Public Property AccountID As Integer
        Public Property Type As String ' Deposit, Withdraw, Transfer
        Public Property Amount As Decimal
        Public Property TransactionDate As DateTime
    End Class
End Namespace
