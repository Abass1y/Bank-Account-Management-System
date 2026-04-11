Namespace Models
    Public Class Account
        Public Property AccountID As Integer
        Public Property FullName As String
        Public Property Balance As Decimal
        Public Property CreatedDate As DateTime

        ' Authentication & Profile Info
        Public Property Username As String
        Public Property PasswordHash As String
        Public Property Email As String
        Public Property PhoneNumber As String
        Public Property Address As String
    End Class
End Namespace
