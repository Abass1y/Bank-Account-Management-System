Imports BankAccountManagement.BusinessLogic
Imports System.IO


Namespace Presentation
    Public Class LoginForm
        Inherits Form

        Private authService As New AuthService()

        ' UI Elements
        Private pnlLeft As Panel
        Private pnlRight As Panel
        Private lblTitle As Label
        Private cmbRole As ComboBox
        Private txtUsername As TextBox
        Private txtPassword As TextBox
        Private btnLogin As Button
        Private lblError As Label

        Public Sub New()
            InitializeComponents()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Bank Account Management System - Login"
            Me.Size = New Drawing.Size(800, 500)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.BackColor = Drawing.Color.White

            ' Left Panel
            pnlLeft = New Panel() With {
                .Name = "pnlLeft",
                .Dock = DockStyle.Left,
                .Width = 300,
                .BackColor = Drawing.Color.Navy
            }

            ' Logo inside left panel
            Dim picLogo As New PictureBox() With {
                .Name = "picLogo",
                .Size = New Drawing.Size(150, 150),
                .Location = New Drawing.Point(75, 50),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BackColor = Drawing.Color.Transparent
            }
            
            Dim logoPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bank_logo.png")
            If File.Exists(logoPath) Then
                picLogo.Image = Drawing.Image.FromFile(logoPath)
            End If
            pnlLeft.Controls.Add(picLogo)

            ' Title inside left panel
            Dim lblAppTitle As New Label() With {
                .Text = "Bank System",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.White,
                .Location = New Drawing.Point(75, 210),
                .AutoSize = True
            }
            pnlLeft.Controls.Add(lblAppTitle)

            ' Right Panel
            pnlRight = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.White
            }

            lblTitle = New Label() With {
                .Text = "Login to your account",
                .Font = New Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(80, 70),
                .AutoSize = True
            }

            cmbRole = New ComboBox() With {
                .Name = "cmbRole",
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Font = New Drawing.Font("Segoe UI", 14),
                .Location = New Drawing.Point(80, 150),
                .Width = 340
            }
            cmbRole.Items.Add("Admin")
            cmbRole.Items.Add("Employee")
            cmbRole.Items.Add("Customer")
            cmbRole.SelectedIndex = 0

            txtUsername = New TextBox() With {
                .Name = "txtUsername",
                .Font = New Drawing.Font("Segoe UI", 14),
                .Location = New Drawing.Point(80, 220),
                .Width = 340,
                .PlaceholderText = "Username"
            }

            txtPassword = New TextBox() With {
                .Name = "txtPassword",
                .Font = New Drawing.Font("Segoe UI", 14),
                .Location = New Drawing.Point(80, 290),
                .Width = 340,
                .UseSystemPasswordChar = True,
                .PlaceholderText = "Password"
            }

            btnLogin = New Button() With {
                .Name = "btnLogin",
                .Text = "Login",
                .Font = New Drawing.Font("Segoe UI", 14, Drawing.FontStyle.Bold),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Drawing.Color.Navy,
                .ForeColor = Drawing.Color.White,
                .Location = New Drawing.Point(80, 360),
                .Width = 340,
                .Height = 50,
                .Cursor = Cursors.Hand
            }
            btnLogin.FlatAppearance.BorderSize = 0
            AddHandler btnLogin.Click, AddressOf BtnLogin_Click

            lblError = New Label() With {
                .Name = "lblError",
                .Text = "Missing Info!!!",
                .Font = New Drawing.Font("Segoe UI", 11),
                .ForeColor = Drawing.Color.Red,
                .Location = New Drawing.Point(80, 420),
                .AutoSize = True,
                .Visible = False
            }

            pnlRight.Controls.Add(lblTitle)
            pnlRight.Controls.Add(cmbRole)
            pnlRight.Controls.Add(txtUsername)
            pnlRight.Controls.Add(txtPassword)
            pnlRight.Controls.Add(btnLogin)
            pnlRight.Controls.Add(lblError)

            Me.Controls.Add(pnlRight)
            Me.Controls.Add(pnlLeft)

            Me.AcceptButton = btnLogin
        End Sub

        Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
            lblError.Visible = False
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text

            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                lblError.Text = "Username or password cannot be empty!!!"
                lblError.Visible = True
                Return
            End If

            Try
                Dim isCustomer As Boolean = (cmbRole.SelectedItem.ToString() = "Customer")
                Dim user = authService.Authenticate(username, password, isCustomer)
                If user IsNot Nothing Then
                    Dim dashboard As New DashboardForm(user)
                    Me.Hide()
                    dashboard.ShowDialog()
                    Me.Close()
                Else
                    lblError.Text = "Invalid username or password!!!"
                    lblError.Visible = True
                End If
            Catch ex As Exception
                MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
