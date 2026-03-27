Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class ManageAccountsForm
        Inherits Form

        Private accountService As New AccountService()
        Private currentUser As User

        ' UI Elements
        Private lblTitle As Label
        Private dgvAccounts As DataGridView
        Private btnRefresh As Button
        
        Private lblFullName As Label
        Private txtFullName As TextBox
        Private lblInitialBalance As Label
        Private txtInitialBalance As TextBox
        Private btnCreate As Button
        Private btnDelete As Button

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            LoadAccounts()
            ApplyRoleRestrictions()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Manage Accounts"
            Me.Size = New Drawing.Size(600, 500)
            Me.StartPosition = FormStartPosition.CenterParent

            lblTitle = New Label() With {
                .Text = "Account Management",
                .Font = New Drawing.Font("Arial", 14, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 10),
                .AutoSize = True
            }

            dgvAccounts = New DataGridView() With {
                .Location = New Drawing.Point(20, 50),
                .Size = New Drawing.Size(540, 200),
                .ReadOnly = True,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .AllowUserToAddRows = False
            }

            btnRefresh = New Button() With {
                .Text = "Refresh List",
                .Location = New Drawing.Point(20, 260),
                .Width = 100
            }
            AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

            lblFullName = New Label() With {
                .Text = "Full Name:",
                .Location = New Drawing.Point(20, 310),
                .AutoSize = True
            }

            txtFullName = New TextBox() With {
                .Location = New Drawing.Point(120, 310),
                .Width = 150
            }

            lblInitialBalance = New Label() With {
                .Text = "Initial Balance:",
                .Location = New Drawing.Point(20, 340),
                .AutoSize = True
            }

            txtInitialBalance = New TextBox() With {
                .Location = New Drawing.Point(120, 340),
                .Width = 150
            }

            btnCreate = New Button() With {
                .Text = "Create Account",
                .Location = New Drawing.Point(120, 380),
                .Width = 150
            }
            AddHandler btnCreate.Click, AddressOf BtnCreate_Click

            btnDelete = New Button() With {
                .Text = "Delete Selected",
                .Location = New Drawing.Point(410, 260),
                .Width = 150,
                .ForeColor = Drawing.Color.Red
            }
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click

            Me.Controls.Add(lblTitle)
            Me.Controls.Add(dgvAccounts)
            Me.Controls.Add(btnRefresh)
            Me.Controls.Add(lblFullName)
            Me.Controls.Add(txtFullName)
            Me.Controls.Add(lblInitialBalance)
            Me.Controls.Add(txtInitialBalance)
            Me.Controls.Add(btnCreate)
            Me.Controls.Add(btnDelete)
        End Sub

        Private Sub ApplyRoleRestrictions()
            If currentUser.Role = "Employee" Then
                btnDelete.Enabled = False ' Employees cannot delete accounts
            End If
        End Sub

        Private Sub LoadAccounts()
            Try
                Dim accounts = accountService.GetAllAccounts()
                dgvAccounts.DataSource = accounts
            Catch ex As Exception
                MessageBox.Show("Error loading accounts: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
            LoadAccounts()
        End Sub

        Private Sub BtnCreate_Click(sender As Object, e As EventArgs)
            Dim fullName As String = txtFullName.Text.Trim()
            Dim initialBalanceStr As String = txtInitialBalance.Text.Trim()
            Dim initialBalance As Decimal

            If String.IsNullOrEmpty(fullName) Then
                MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Not Decimal.TryParse(initialBalanceStr, initialBalance) OrElse initialBalance < 0 Then
                MessageBox.Show("Initial balance must be a valid number >= 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim newId = accountService.CreateAccount(fullName, initialBalance)
                MessageBox.Show($"Account created successfully! Account ID: {newId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtFullName.Clear()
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
    End Class
End Namespace
