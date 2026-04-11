Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic
Imports System.Data
Imports System.Text.RegularExpressions

Namespace Presentation
    Public Class ManageUsersForm
        Inherits Form

        Private userService As New UserService()
        Private currentUser As User

        Private pnlMain As Panel
        Private dgvUsers As DataGridView
        
        Private txtUsername As TextBox
        Private txtPassword As TextBox
        Private txtFullName As TextBox
        Private txtEmail As TextBox
        Private txtPhone As TextBox
        Private txtAddress As TextBox
        Private cmbRole As ComboBox

        Private chkManageUsers As CheckBox
        Private chkManageAccounts As CheckBox
        Private chkPerformTransactions As CheckBox
        Private chkViewReports As CheckBox

        Private btnCreate As Button
        Private btnDelete As Button
        Private btnRefresh As Button

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            LoadUsers()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Manage Users"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim lblTitle As New Label() With {
                .Text = "Manage System Users & Permissions",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            dgvUsers = New DataGridView() With {
                .Location = New Drawing.Point(20, 60),
                .Size = New Drawing.Size(800, 200),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            }

            btnRefresh = CreateFlatBtn("btnRefresh", "Refresh List", Drawing.Color.Navy, 20, 270)
            AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

            btnDelete = CreateFlatBtn("btnDelete", "Delete Selected", Drawing.Color.Crimson, 670, 270)
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click

            ' Input Section
            Dim pnlInput As New Panel() With {
                .Location = New Drawing.Point(20, 320),
                .Size = New Drawing.Size(800, 300),
                .BackColor = Drawing.Color.White
            }

            Dim lblSubTitle As New Label() With {
                .Text = "Add New User",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 10),
                .AutoSize = True
            }

            txtUsername = CreateTextBox("Username", 20, 50)
            txtPassword = CreateTextBox("Password", 200, 50)
            txtPassword.UseSystemPasswordChar = True
            cmbRole = New ComboBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(380, 50),
                .Width = 150,
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            cmbRole.Items.Add("Admin")
            cmbRole.Items.Add("Employee")
            cmbRole.SelectedIndex = 1

            txtFullName = CreateTextBox("Full Name", 20, 100)
            txtEmail = CreateTextBox("Email Address", 200, 100)
            txtPhone = CreateTextBox("Phone Number", 380, 100)
            txtAddress = CreateTextBox("Full Address", 20, 150)
            txtAddress.Width = 510

            ' Permissions section
            Dim lblPerms As New Label() With {
                .Text = "Permissions:",
                .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(550, 50),
                .AutoSize = True
            }
            chkManageUsers = CreateCheckBox("Manage Users", 550, 80)
            chkManageAccounts = CreateCheckBox("Manage Accounts", 550, 110)
            chkPerformTransactions = CreateCheckBox("Perform Transactions", 550, 140)
            chkViewReports = CreateCheckBox("View Reports", 550, 170)

            btnCreate = CreateFlatBtn("btnCreate", "Create User", Drawing.Color.Green, 20, 220)
            AddHandler btnCreate.Click, AddressOf BtnCreate_Click

            pnlInput.Controls.Add(lblSubTitle)
            pnlInput.Controls.Add(txtUsername)
            pnlInput.Controls.Add(txtPassword)
            pnlInput.Controls.Add(cmbRole)
            pnlInput.Controls.Add(txtFullName)
            pnlInput.Controls.Add(txtEmail)
            pnlInput.Controls.Add(txtPhone)
            pnlInput.Controls.Add(txtAddress)
            pnlInput.Controls.Add(lblPerms)
            pnlInput.Controls.Add(chkManageUsers)
            pnlInput.Controls.Add(chkManageAccounts)
            pnlInput.Controls.Add(chkPerformTransactions)
            pnlInput.Controls.Add(chkViewReports)
            pnlInput.Controls.Add(btnCreate)

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(dgvUsers)
            pnlMain.Controls.Add(btnRefresh)
            pnlMain.Controls.Add(btnDelete)
            pnlMain.Controls.Add(pnlInput)

            Me.Controls.Add(pnlMain)
        End Sub

        Private Function CreateTextBox(placeholder As String, x As Integer, y As Integer) As TextBox
            Return New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(x, y),
                .Width = 160,
                .PlaceholderText = placeholder
            }
        End Function

        Private Function CreateCheckBox(text As String, x As Integer, y As Integer) As CheckBox
            Return New CheckBox() With {
                .Text = text,
                .Font = New Drawing.Font("Segoe UI", 10),
                .Location = New Drawing.Point(x, y),
                .AutoSize = True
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

        Private Sub LoadUsers()
            Try
                Dim users = userService.GetAllUsers()
                dgvUsers.DataSource = users
                If dgvUsers.Columns.Contains("PasswordHash") Then dgvUsers.Columns("PasswordHash").Visible = False
            Catch ex As Exception
                MessageBox.Show("Error loading users: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
            LoadUsers()
        End Sub

        Private Sub BtnCreate_Click(sender As Object, e As EventArgs)
            ' --- STRICT VALIDATION PHASE 1 ---
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text
            Dim email As String = txtEmail.Text.Trim()
            Dim fullName As String = txtFullName.Text.Trim()

            ' 1. Check Required Fields
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) OrElse String.IsNullOrWhiteSpace(fullName) Then
                MessageBox.Show("Username, Password, and Full Name are strictly required!", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 2. Check Username & Password Length
            If username.Length < 4 Then
                MessageBox.Show("Username must be at least 4 characters long.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If password.Length < 6 Then
                MessageBox.Show("Password must be at least 6 characters long for security.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 3. Validate Email Format
            If Not String.IsNullOrWhiteSpace(email) AndAlso Not IsValidEmail(email) Then
                MessageBox.Show("Please enter a valid email address (e.g., user@example.com)", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim newUser As New User() With {
                .Username = username,
                .Role = cmbRole.SelectedItem.ToString(),
                .FullName = fullName,
                .Email = email,
                .PhoneNumber = txtPhone.Text.Trim(),
                .Address = txtAddress.Text.Trim(),
                .CanManageUsers = chkManageUsers.Checked,
                .CanManageAccounts = chkManageAccounts.Checked,
                .CanPerformTransactions = chkPerformTransactions.Checked,
                .CanViewReports = chkViewReports.Checked
            }

            Try
                userService.CreateUser(newUser, txtPassword.Text)
                MessageBox.Show("User created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtUsername.Clear()
                txtPassword.Clear()
                txtFullName.Clear()
                txtEmail.Clear()
                txtPhone.Clear()
                txtAddress.Clear()
                chkManageUsers.Checked = False
                chkManageAccounts.Checked = False
                chkPerformTransactions.Checked = False
                chkViewReports.Checked = False
                LoadUsers()
            Catch ex As Exception
                MessageBox.Show("Error creating user: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
            If dgvUsers.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row = dgvUsers.SelectedRows(0)
            Dim selectedUserId As Integer = Convert.ToInt32(row.Cells("UserID").Value)

            If selectedUserId = currentUser.UserID Then
                MessageBox.Show("You cannot delete your own account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim result = MessageBox.Show($"Are you sure you want to delete User ID {selectedUserId}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.Yes Then
                Try
                    userService.DeleteUser(selectedUserId)
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadUsers()
                Catch ex As Exception
                    MessageBox.Show("Error deleting user: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub

        Private Function IsValidEmail(email As String) As Boolean
            Dim pattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
            Return Regex.IsMatch(email, pattern)
        End Function
    End Class
End Namespace
