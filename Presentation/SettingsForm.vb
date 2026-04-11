Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class SettingsForm
        Inherits Form

        Private userService As New UserService()
        Private currentUser As User
        Private logoutAction As Action

        Private pnlMain As Panel

        ' Profile Update Controls
        Private txtFullName As TextBox
        Private txtEmail As TextBox
        Private txtPhone As TextBox
        Private txtAddress As TextBox
        Private btnSaveProfile As Button

        ' Password Update Controls
        Private txtOldPassword As TextBox
        Private txtNewPassword As TextBox
        Private txtConfirmPassword As TextBox
        Private btnChangePassword As Button

        ' System Settings Controls
        Private btnLockApp As Button

        Public Sub New(user As User, onLogout As Action)
            currentUser = user
            logoutAction = onLogout
            InitializeComponents()
            LoadProfileData()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "System Settings"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim lblTitle As New Label() With {
                .Text = "Account Settings & Preferences",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            ' ------------- PROFILE SECTION -------------
            Dim pnlProfile As New Panel() With {
                .Location = New Drawing.Point(20, 70),
                .Size = New Drawing.Size(380, 400),
                .BackColor = Drawing.Color.White
            }
            Dim lblProfile As New Label() With {.Text = "Update Profile", .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold), .Location = New Drawing.Point(20, 10), .AutoSize = True}
            
            txtFullName = CreateTextBox("Full Name", 20, 50, 340)
            txtEmail = CreateTextBox("Email Address", 20, 100, 340)
            txtPhone = CreateTextBox("Phone Number", 20, 150, 340)
            txtAddress = CreateTextBox("Mailing Address", 20, 200, 340)

            btnSaveProfile = CreateFlatBtn("btnSaveProfile", "Save Details", Drawing.Color.Green, 20, 260)
            AddHandler btnSaveProfile.Click, AddressOf BtnSaveProfile_Click

            pnlProfile.Controls.Add(lblProfile)
            pnlProfile.Controls.Add(txtFullName)
            pnlProfile.Controls.Add(txtEmail)
            pnlProfile.Controls.Add(txtPhone)
            pnlProfile.Controls.Add(txtAddress)
            pnlProfile.Controls.Add(btnSaveProfile)

            ' ------------- PASSWORD SECTION -------------
            Dim pnlPassword As New Panel() With {
                .Location = New Drawing.Point(420, 70),
                .Size = New Drawing.Size(380, 250),
                .BackColor = Drawing.Color.White
            }
            Dim lblPassword As New Label() With {.Text = "Change Password", .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold), .Location = New Drawing.Point(20, 10), .AutoSize = True}
            
            txtOldPassword = CreateTextBox("Current Password", 20, 50, 340)
            txtOldPassword.UseSystemPasswordChar = True
            
            txtNewPassword = CreateTextBox("New Password", 20, 100, 340)
            txtNewPassword.UseSystemPasswordChar = True
            
            txtConfirmPassword = CreateTextBox("Confirm New Password", 20, 150, 340)
            txtConfirmPassword.UseSystemPasswordChar = True

            btnChangePassword = CreateFlatBtn("btnChangePassword", "Update Password", Drawing.Color.OrangeRed, 20, 200)
            AddHandler btnChangePassword.Click, AddressOf BtnChangePassword_Click

            pnlPassword.Controls.Add(lblPassword)
            pnlPassword.Controls.Add(txtOldPassword)
            pnlPassword.Controls.Add(txtNewPassword)
            pnlPassword.Controls.Add(txtConfirmPassword)
            pnlPassword.Controls.Add(btnChangePassword)

            ' ------------- SYSTEM CONTROL SECTION -------------
            Dim pnlSystem As New Panel() With {
                .Location = New Drawing.Point(420, 340),
                .Size = New Drawing.Size(380, 130),
                .BackColor = Drawing.Color.White
            }
            Dim lblSystem As New Label() With {.Text = "System Controls", .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold), .Location = New Drawing.Point(20, 10), .AutoSize = True}

            btnLockApp = CreateFlatBtn("btnLockApp", "Lock Application", Drawing.Color.Red, 20, 60)
            AddHandler btnLockApp.Click, AddressOf BtnLockApp_Click

            Dim lblSysVersion As New Label() With {.Text = "Version: 1.1.0-Release", .Font = New Drawing.Font("Segoe UI", 9), .ForeColor = Drawing.Color.Gray, .Location = New Drawing.Point(200, 70), .AutoSize = True}

            pnlSystem.Controls.Add(lblSystem)
            pnlSystem.Controls.Add(btnLockApp)
            pnlSystem.Controls.Add(lblSysVersion)

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(pnlProfile)
            pnlMain.Controls.Add(pnlPassword)
            pnlMain.Controls.Add(pnlSystem)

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

        Private Sub LoadProfileData()
            txtFullName.Text = currentUser.FullName
            txtEmail.Text = currentUser.Email
            txtPhone.Text = currentUser.PhoneNumber
            txtAddress.Text = currentUser.Address
        End Sub

        Private Sub BtnSaveProfile_Click(sender As Object, e As EventArgs)
            currentUser.FullName = txtFullName.Text.Trim()
            currentUser.Email = txtEmail.Text.Trim()
            currentUser.PhoneNumber = txtPhone.Text.Trim()
            currentUser.Address = txtAddress.Text.Trim()

            Try
                userService.UpdateUserProfile(currentUser)
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error updating profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnChangePassword_Click(sender As Object, e As EventArgs)
            Dim oldPass = txtOldPassword.Text
            Dim newPass = txtNewPassword.Text
            Dim confirmPass = txtConfirmPassword.Text

            If String.IsNullOrEmpty(oldPass) OrElse String.IsNullOrEmpty(newPass) OrElse String.IsNullOrEmpty(confirmPass) Then
                MessageBox.Show("Please fill out all password fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If newPass <> confirmPass Then
                MessageBox.Show("New password and confirm password do not match.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Phase 1 Validation check on Settings too
            If newPass.Length < 6 Then
                MessageBox.Show("New password must be at least 6 characters long.", "Security Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim isCustomer As Boolean = (currentUser.Role = "Customer")
                Dim success = userService.UpdatePassword(currentUser.Username, oldPass, newPass, isCustomer)
                If success Then
                    MessageBox.Show("Password changed successfully! You will now be logged out.", "Security Setup", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    If logoutAction IsNot Nothing Then
                        logoutAction.Invoke()
                    End If
                Else
                    MessageBox.Show("The current password you entered is incorrect.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show("Error updating password: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnLockApp_Click(sender As Object, e As EventArgs)
            If logoutAction IsNot Nothing Then
                logoutAction.Invoke()
            End If
        End Sub
    End Class
End Namespace
