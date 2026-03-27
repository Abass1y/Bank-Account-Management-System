Imports BankAccountManagement.Models

Namespace Presentation
    Public Class MainDashboard
        Inherits Form

        Private currentUser As User

        ' UI Elements
        Private menuStrip As MenuStrip
        Private msManageAccounts As ToolStripMenuItem
        Private msTransactions As ToolStripMenuItem
        Private msDeposit As ToolStripMenuItem
        Private msWithdraw As ToolStripMenuItem
        Private msTransfer As ToolStripMenuItem
        Private msHistory As ToolStripMenuItem
        Private msLogout As ToolStripMenuItem

        Private lblWelcome As Label
        Private lblRole As Label

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            ApplyRoleRestrictions()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Bank Account Management System - Dashboard"
            Me.Size = New Drawing.Size(800, 600)
            Me.StartPosition = FormStartPosition.CenterScreen

            menuStrip = New MenuStrip()

            msManageAccounts = New ToolStripMenuItem("Manage Accounts")
            AddHandler msManageAccounts.Click, AddressOf MsManageAccounts_Click

            msTransactions = New ToolStripMenuItem("Transactions")
            msDeposit = New ToolStripMenuItem("Deposit")
            AddHandler msDeposit.Click, AddressOf MsDeposit_Click
            
            msWithdraw = New ToolStripMenuItem("Withdraw")
            AddHandler msWithdraw.Click, AddressOf MsWithdraw_Click

            msTransfer = New ToolStripMenuItem("Transfer")
            AddHandler msTransfer.Click, AddressOf MsTransfer_Click

            msHistory = New ToolStripMenuItem("Transaction History")
            AddHandler msHistory.Click, AddressOf MsHistory_Click

            msTransactions.DropDownItems.Add(msDeposit)
            msTransactions.DropDownItems.Add(msWithdraw)
            msTransactions.DropDownItems.Add(msTransfer)
            msTransactions.DropDownItems.Add(New ToolStripSeparator())
            msTransactions.DropDownItems.Add(msHistory)

            msLogout = New ToolStripMenuItem("Logout")
            AddHandler msLogout.Click, AddressOf MsLogout_Click

            menuStrip.Items.Add(msManageAccounts)
            menuStrip.Items.Add(msTransactions)
            menuStrip.Items.Add(msLogout)

            Me.MainMenuStrip = menuStrip
            Me.Controls.Add(menuStrip)

            lblWelcome = New Label() With {
                .Text = "Welcome, " & currentUser.Username & "!",
                .Font = New Drawing.Font("Arial", 20, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(50, 100),
                .AutoSize = True
            }

            lblRole = New Label() With {
                .Text = "Role: " & currentUser.Role,
                .Font = New Drawing.Font("Arial", 12, Drawing.FontStyle.Regular),
                .Location = New Drawing.Point(50, 150),
                .AutoSize = True
            }

            Me.Controls.Add(lblWelcome)
            Me.Controls.Add(lblRole)
        End Sub

        Private Sub ApplyRoleRestrictions()
            ' Admins can do everything. Employees might have restrictions.
            ' Requirements: Role-based access (Admin, Employee)
            ' For this implementation, maybe Employee cannot delete accounts, but ManageAccounts Form handles that.
            ' We'll leave the menus available but restrict actions inside the forms.
            If currentUser.Role = "Employee" Then
                ' Example restriction: Employees can't access manage accounts? No they probably can to create them.
                ' We'll handle specific button visibility in ManageAccountsForm
            End If
        End Sub

        Private Sub MsManageAccounts_Click(sender As Object, e As EventArgs)
            Dim frm As New ManageAccountsForm(currentUser)
            frm.ShowDialog()
        End Sub

        Private Sub MsDeposit_Click(sender As Object, e As EventArgs)
            Dim frm As New TransactionForm("Deposit")
            frm.ShowDialog()
        End Sub

        Private Sub MsWithdraw_Click(sender As Object, e As EventArgs)
            Dim frm As New TransactionForm("Withdraw")
            frm.ShowDialog()
        End Sub

        Private Sub MsTransfer_Click(sender As Object, e As EventArgs)
            Dim frm As New TransactionForm("Transfer")
            frm.ShowDialog()
        End Sub

        Private Sub MsHistory_Click(sender As Object, e As EventArgs)
            Dim frm As New HistoryForm()
            frm.ShowDialog()
        End Sub

        Private Sub MsLogout_Click(sender As Object, e As EventArgs)
            Dim login As New LoginForm()
            Me.Hide()
            login.ShowDialog()
            Me.Close()
        End Sub
    End Class
End Namespace
