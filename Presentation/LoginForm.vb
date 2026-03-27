Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class LoginForm
        Inherits Form

        Private authService As New AuthService()

        ' UI Elements
        Private lblTitle As Label
        Private lblUsername As Label
        Private txtUsername As TextBox
        Private lblPassword As Label
        Private txtPassword As TextBox
        Private btnLogin As Button

        Public Sub New()
            InitializeComponents()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Bank Account Management System - Login"
            Me.Size = New Drawing.Size(400, 300)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False

            lblTitle = New Label() With {
                .Text = "Login to System",
                .Font = New Drawing.Font("Arial", 16, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(100, 20),
                .AutoSize = True
            }

            lblUsername = New Label() With {
                .Text = "Username:",
                .Location = New Drawing.Point(50, 80),
                .AutoSize = True
            }

            txtUsername = New TextBox() With {
                .Location = New Drawing.Point(150, 80),
                .Width = 180
            }

            lblPassword = New Label() With {
                .Text = "Password:",
                .Location = New Drawing.Point(50, 130),
                .AutoSize = True
            }

            txtPassword = New TextBox() With {
                .Location = New Drawing.Point(150, 130),
                .Width = 180,
                .UseSystemPasswordChar = True
            }

            btnLogin = New Button() With {
                .Text = "Login",
                .Location = New Drawing.Point(150, 180),
                .Width = 100,
                .Height = 30
            }
            AddHandler btnLogin.Click, AddressOf BtnLogin_Click

            Me.Controls.Add(lblTitle)
            Me.Controls.Add(lblUsername)
            Me.Controls.Add(txtUsername)
            Me.Controls.Add(lblPassword)
            Me.Controls.Add(txtPassword)
            Me.Controls.Add(btnLogin)

            Me.AcceptButton = btnLogin
        End Sub

        Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text

            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim user = authService.Authenticate(username, password)
                If user IsNot Nothing Then
                    Dim dashboard As New MainDashboard(user)
                    Me.Hide()
                    dashboard.ShowDialog()
                    Me.Close()
                Else
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
