Namespace Models
    Public Class Bill
        Public Property BillID As Integer
        Public Property CustomerID As Integer
        Public Property BillType As String
        Public Property Amount As Decimal
        Public Property Status As String ' 'Unpaid', 'Paid'
        Public Property Description As String
        Public Property IssueDate As DateTime
        Public Property DueDate As DateTime

        ' Extra info for UI
        Public Property CustomerSubName As String ' Username or FullName of target user
    End Class
End Namespace
