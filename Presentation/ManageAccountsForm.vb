Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic
Imports System.Text.RegularExpressions

Namespace Presentation
    Public Class ManageAccountsForm
        Inherits Form

        Private accountService As New AccountService()
        Private currentUser As User

        Private pnlMain As Panel
        Private dgvAccounts As DataGridView
        Private btnRefresh As Button
        
        Private txtFullName As TextBox
        Private txtUsername As TextBox
        Private txtPassword As TextBox
        Private txtEmail As TextBox
        Private txtPhone As TextBox
        Private txtAddress As TextBox
        Private txtInitialBalance As TextBox
        Private btnCreate As Button
        Private btnDelete As Button

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            If currentUser.CanManageAccounts Then
                LoadAccounts()
            End If
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Manage Accounts"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim lblTitle As New Label() With {
                .Text = "Manage Customer Accounts",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            dgvAccounts = New DataGridView() With {
                .Location = New Drawing.Point(20, 70),
                .Size = New Drawing.Size(800, 200),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            }

            btnRefresh = CreateFlatBtn("btnRefresh", "Refresh List", Drawing.Color.Navy, 20, 280)
            AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

            btnDelete = CreateFlatBtn("btnDelete", "Delete Selected", Drawing.Color.Crimson, 670, 280)
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click

            ' Input Section
            Dim pnlInput As New Panel() With {
                .Location = New Drawing.Point(20, 330),
                .Size = New Drawing.Size(800, 280),
                .BackColor = Drawing.Color.White
            }

            Dim lblSubTitle As New Label() With {
                .Text = "Open New Account",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 10),
                .AutoSize = True
            }

            txtUsername = CreateTextBox("Login Username", 20, 50, 200)
            txtPassword = CreateTextBox("Login Password", 240, 50, 200)
            txtPassword.UseSystemPasswordChar = True
            txtFullName = CreateTextBox("Full Name", 460, 50, 300)
            
            txtEmail = CreateTextBox("Email Address", 20, 110, 200)
            txtPhone = CreateTextBox("Phone Number", 240, 110, 200)
            txtAddress = CreateTextBox("Address", 460, 110, 300)

            txtInitialBalance = CreateTextBox("Initial Balance ($)", 20, 170, 200)

            btnCreate = CreateFlatBtn("btnCreate", "Create Account", Drawing.Color.Green, 20, 220)
            AddHandler btnCreate.Click, AddressOf BtnCreate_Click

            pnlInput.Controls.Add(lblSubTitle)
            pnlInput.Controls.Add(txtUsername)
            pnlInput.Controls.Add(txtPassword)
            pnlInput.Controls.Add(txtFullName)
            pnlInput.Controls.Add(txtEmail)
            pnlInput.Controls.Add(txtPhone)
            pnlInput.Controls.Add(txtAddress)
            pnlInput.Controls.Add(txtInitialBalance)
            pnlInput.Controls.Add(btnCreate)

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(dgvAccounts)
            pnlMain.Controls.Add(btnRefresh)
            pnlMain.Controls.Add(btnDelete)
            pnlMain.Controls.Add(pnlInput)

            If Not currentUser.CanManageAccounts Then
                Dim lblBlock As New Label() With {
                    .Text = "You do not have permission to manage accounts.",
                    .Font = New Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold),
                    .ForeColor = Drawing.Color.Crimson,
                    .Dock = DockStyle.Fill,
                    .TextAlign = Drawing.ContentAlignment.MiddleCenter
                }
                pnlMain.Controls.Clear()
                pnlMain.Controls.Add(lblBlock)
            End If

            Me.Controls.Add(pnlMain)
        End Sub

        Private Function CreateTextBox(placeholder As String, x As Integer, y As Integer, w As Integer) As TextBox
            Return New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(x, y),
                .Width = w,
                .PlaceholderText = placeholder
            }
        End Function

        Private Function CreateFlatBtn(name As String, text As String, backColor As Drawing.Color, x As Integer, y As Integer) As Button
            Dim btn As New Button() With {
                .Name = name,
                .Text = text,
                .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                .BackColor = backColor,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(x, y),
                .Size = New Drawing.Size(150, 35),
                .Cursor = Cursors.Hand
            }
            btn.FlatAppearance.BorderSize = 0
            Return btn
        End Function

        Private Sub LoadAccounts()
            Try
                Dim accounts = accountService.GetAllAccounts()
                dgvAccounts.DataSource = accounts
                If dgvAccounts.Columns.Contains("PasswordHash") Then
                    dgvAccounts.Columns("PasswordHash").Visible = False
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading accounts: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
            LoadAccounts()
        End Sub

        Private Sub BtnCreate_Click(sender As Object, e As EventArgs)
            Dim fullName As String = txtFullName.Text.Trim()
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text
            Dim email As String = txtEmail.Text.Trim()
            Dim initialBalanceStr As String = txtInitialBalance.Text.Trim()
            Dim initialBalance As Decimal

            ' 1. Check Required Fields
            If String.IsNullOrEmpty(fullName) OrElse String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                MessageBox.Show("Full Name, Username, and Password are strictly required to open an account.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 2. Check Username & Password Length
            If username.Length < 4 Then
                MessageBox.Show("Customer Username must be at least 4 characters long.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If password.Length < 6 Then
                MessageBox.Show("Customer Password must be at least 6 characters long.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 3. Validate Email Format
            If Not String.IsNullOrWhiteSpace(email) AndAlso Not IsValidEmail(email) Then
                MessageBox.Show("Please enter a valid email address.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 4. Validate Balance
            If Not Decimal.TryParse(initialBalanceStr, initialBalance) OrElse initialBalance < 0 Then
                MessageBox.Show("Initial balance must be a valid number >= 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            Dim newAcc As New Account() With {
                .FullName = fullName,
                .Balance = initialBalance,
                .Username = txtUsername.Text.Trim(),
                .Email = txtEmail.Text.Trim(),
                .PhoneNumber = txtPhone.Text.Trim(),
                .Address = txtAddress.Text.Trim()
            }

            Try
                Dim newId = accountService.CreateAccount(newAcc, txtPassword.Text)
                MessageBox.Show($"Account created successfully! Account ID: {newId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtFullName.Clear()
                txtUsername.Clear()
                txtPassword.Clear()
                txtEmail.Clear()
                txtPhone.Clear()
                txtAddress.Clear()
                txtInitialBalance.Clear()
                LoadAccounts()
            Catch ex As Exception
                MessageBox.Show("Error creating account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
            If dgvAccounts.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an account to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row = dgvAccounts.SelectedRows(0)
            Dim accountID As Integer = Convert.ToInt32(row.Cells("AccountID").Value)

            Dim result = MessageBox.Show($"Are you sure you want to delete Account ID {accountID}? This will also delete all associated transactions.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.Yes Then
                Try
                    accountService.DeleteAccount(accountID)
                    MessageBox.Show("Account deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadAccounts()
                Catch ex As Exception
                    MessageBox.Show("Error deleting account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Private Function IsValidEmail(email As String) As Boolean
            Dim pattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
            Return Regex.IsMatch(email, pattern)
        End Function
    End Class
End Namespace
