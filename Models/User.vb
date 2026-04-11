Namespace Models
    Public Class User
        Public Property UserID As Integer
        Public Property Username As String
        Public Property PasswordHash As String
        Public Property Role As String
        
        ' Full Info
        Public Property FullName As String
        Public Property Email As String
        Public Property PhoneNumber As String
        Public Property Address As String

        ' Permissions
        Public Property CanManageUsers As Boolean
        Public Property CanManageAccounts As Boolean
        Public Property CanPerformTransactions As Boolean
        Public Property CanViewReports As Boolean

        Public Sub New()
            ' Default permissions
            CanManageUsers = False
            CanManageAccounts = False
            CanPerformTransactions = False
            CanViewReports = False
        End Sub
    End Class
End Namespace
