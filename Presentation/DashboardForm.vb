Imports BankAccountManagement.Models

Namespace Presentation
    Public Class DashboardForm
        Inherits Form

        Private currentUser As User

        ' Main layout panels
        Private pnlSidebar As Panel
        Private pnlHeader As Panel
        Private pnlMain As Panel
        
        ' Dashboard default content panel
        Private pnlDashboardContent As Panel
        Private chartPanel As Panel
        Private dgvRecentTransactions As DataGridView

        ' Existing Forms
        Private manageAccountsForm As ManageAccountsForm
        Private historyForm As HistoryForm
        Private manageUsersForm As ManageUsersForm
        Private settingsForm As SettingsForm
        Private paymentsForm As PaymentsForm
        Private loansForm As LoansForm
        
        ' Services
        Private accService As New BankAccountManagement.BusinessLogic.AccountService()
        Private monthStats As DataTable

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            InitializeDashboardContent()
            LoadDashboardView()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Bank Account Management System - Dashboard"
            Me.Size = New Drawing.Size(1200, 750)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.BackColor = Drawing.Color.LightGray
            Me.Icon = Nothing

            ' SIDEBAR
            pnlSidebar = New Panel() With {
                .Name = "pnlSidebar",
                .Dock = DockStyle.Left,
                .Width = 220,
                .BackColor = Drawing.Color.Navy
            }

            Dim lblBrand As New Label() With {
                .Text = "MyBank",
                .Font = New Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.White,
                .Dock = DockStyle.Top,
                .Height = 70,
                .TextAlign = Drawing.ContentAlignment.MiddleCenter
            }
            pnlSidebar.Controls.Add(lblBrand)

            Dim createNavBtn = Function(name As String, text As String, handler As EventHandler, permitted As Boolean) As Button
                                   Dim btn As New Button() With {
                                       .Name = name,
                                       .Text = text,
                                       .FlatStyle = FlatStyle.Flat,
                                       .ForeColor = Drawing.Color.White,
                                       .Height = 45,
                                       .Dock = DockStyle.Top,
                                       .Font = New Drawing.Font("Segoe UI", 11),
                                       .Cursor = Cursors.Hand,
                                       .TextAlign = Drawing.ContentAlignment.MiddleLeft,
                                       .Padding = New Padding(20, 0, 0, 0),
                                       .Visible = permitted ' Hide if no permission
                                   }
                                   btn.FlatAppearance.BorderSize = 0
                                   AddHandler btn.Click, handler
                                   Return btn
                               End Function

            Dim btnLogout = createNavBtn("btnLogout", "Logout", AddressOf BtnLogout_Click, True)
            btnLogout.Dock = DockStyle.Bottom
            pnlSidebar.Controls.Add(btnLogout)

            Dim isCust As Boolean = (currentUser.Role = "Customer")

            Dim btnManageUsers = createNavBtn("btnManageUsers", "Manage Users", AddressOf BtnManageUsers_Click, currentUser.CanManageUsers)
            Dim btnStatements = createNavBtn("btnStatements", "Statements", AddressOf BtnStatements_Click, currentUser.CanViewReports Or isCust)
            Dim btnPayments = createNavBtn("btnPayments", "Payments", AddressOf BtnPayments_Click, currentUser.CanPerformTransactions Or isCust)
            Dim btnTransfer = createNavBtn("btnTransfer", "Transactions", AddressOf BtnTransfer_Click, currentUser.CanPerformTransactions)
            Dim btnAccounts = createNavBtn("btnAccounts", "Accounts", AddressOf BtnAccounts_Click, currentUser.CanManageAccounts)
            Dim btnDashboard = createNavBtn("btnDashboard", "Dashboard", AddressOf BtnDashboard_Click, True)
            Dim btnSettings = createNavBtn("btnSettings", "Settings", AddressOf BtnSettings_Click, True)
            Dim btnLoans = createNavBtn("btnLoans", "Loans", AddressOf BtnLoans_Click, True)
            
            pnlSidebar.Controls.Add(btnLoans)
            pnlSidebar.Controls.Add(btnSettings)
            pnlSidebar.Controls.Add(btnManageUsers)
            pnlSidebar.Controls.Add(btnStatements)
            pnlSidebar.Controls.Add(btnPayments)
            pnlSidebar.Controls.Add(btnTransfer)
            pnlSidebar.Controls.Add(btnAccounts)
            pnlSidebar.Controls.Add(btnDashboard)

            lblBrand.BringToFront()
            btnDashboard.BringToFront()
            btnAccounts.BringToFront()
            btnTransfer.BringToFront()
            btnPayments.BringToFront()
            btnStatements.BringToFront()
            btnManageUsers.BringToFront()
            btnSettings.BringToFront()
            btnLoans.BringToFront()

            ' HEADER
            pnlHeader = New Panel() With {
                .Name = "pnlHeader",
                .Dock = DockStyle.Top,
                .Height = 70,
                .BackColor = Drawing.Color.White
            }
            
            Dim lblWelcomeUser As New Label() With {
                .Name = "lblWelcomeUser",
                .Text = "Welcome, " & If(String.IsNullOrEmpty(currentUser.FullName), currentUser.Username, currentUser.FullName) & " (" & currentUser.Role & ")",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Regular),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .AutoSize = True,
                .Location = New Drawing.Point(20, 20)
            }
            pnlHeader.Controls.Add(lblWelcomeUser)

            ' Main Content
            pnlMain = New Panel() With {
                .Name = "pnlMain",
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray
            }

            Me.Controls.Add(pnlMain)
            Me.Controls.Add(pnlHeader)
            Me.Controls.Add(pnlSidebar)
        End Sub

        Private Sub InitializeDashboardContent()
            pnlDashboardContent = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim isCust As Boolean = (currentUser.Role = "Customer")
            Dim balanceVal As String = "$0.00"
            Dim secondBoxTitle As String = "Active Accounts"
            Dim secondBoxVal As String = "0"
            
            Try
                If isCust Then
                    Dim acc = accService.GetAccount(currentUser.UserID)
                    If acc IsNot Nothing Then
                        balanceVal = "$" & acc.Balance.ToString("#,##0.00")
                        secondBoxTitle = "Account ID"
                        secondBoxVal = "#" & acc.AccountID.ToString()
                        
                        ' Load specific stats
                        dgvRecentTransactions.DataSource = accService.GetRecentTransactions(5, acc.AccountID)
                        monthStats = accService.GetMonthlyStats(acc.AccountID)
                    End If
                Else
                    ' Admin/Employee View
                    balanceVal = "$" & accService.GetTotalBankBalance().ToString("#,##0.00")
                    secondBoxVal = accService.GetTotalAccountCount().ToString()
                    
                    ' Load global stats
                    dgvRecentTransactions.DataSource = accService.GetRecentTransactions(5)
                    monthStats = accService.GetMonthlyStats()
                End If
            Catch ex As Exception
                ' Fallback if database is fresh
            End Try

            Dim pnlTotalBalance As New Panel() With {
                .Name = "pnlTotalBalance",
                .BackColor = Drawing.Color.White,
                .Size = New Drawing.Size(300, 120),
                .Location = New Drawing.Point(20, 20)
            }
            Dim lblTitleTB As New Label() With {.Text = If(isCust, "My Balance", "Total App Balance"), .Font = New Drawing.Font("Segoe UI", 12), .ForeColor = Drawing.Color.Gray, .Location = New Drawing.Point(20, 20), .AutoSize = True}
            Dim lblValTB As New Label() With {.Text = balanceVal, .Font = New Drawing.Font("Segoe UI", 24, Drawing.FontStyle.Bold), .ForeColor = Drawing.Color.Green, .Location = New Drawing.Point(20, 50), .AutoSize = True}
            pnlTotalBalance.Controls.Add(lblTitleTB)
            pnlTotalBalance.Controls.Add(lblValTB)

            Dim pnlActiveAccounts As New Panel() With {
                .Name = "pnlActiveAccounts",
                .BackColor = Drawing.Color.White,
                .Size = New Drawing.Size(300, 120),
                .Location = New Drawing.Point(340, 20)
            }
            Dim lblTitleAA As New Label() With {.Text = secondBoxTitle, .Font = New Drawing.Font("Segoe UI", 12), .ForeColor = Drawing.Color.Gray, .Location = New Drawing.Point(20, 20), .AutoSize = True}
            Dim lblValAA As New Label() With {.Text = secondBoxVal, .Font = New Drawing.Font("Segoe UI", 24, Drawing.FontStyle.Bold), .ForeColor = Drawing.Color.Navy, .Location = New Drawing.Point(20, 50), .AutoSize = True}
            pnlActiveAccounts.Controls.Add(lblTitleAA)
            pnlActiveAccounts.Controls.Add(lblValAA)

            pnlDashboardContent.Controls.Add(pnlTotalBalance)
            pnlDashboardContent.Controls.Add(pnlActiveAccounts)

            chartPanel = New Panel() With {
                .Name = "chartTransactions",
                .Size = New Drawing.Size(620, 300),
                .Location = New Drawing.Point(20, 160),
                .BackColor = Drawing.Color.White
            }
            AddHandler chartPanel.Paint, AddressOf DrawChart
            pnlDashboardContent.Controls.Add(chartPanel)

            dgvRecentTransactions = New DataGridView() With {
                .Name = "dgvRecentTransactions",
                .Size = New Drawing.Size(620, 200),
                .Location = New Drawing.Point(20, 480),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            }
            pnlDashboardContent.Controls.Add(dgvRecentTransactions)
        End Sub

        Private Sub DrawChart(sender As Object, e As PaintEventArgs)
            Dim g As Drawing.Graphics = e.Graphics
            g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias
            
            Dim fontTitle As New Drawing.Font("Segoe UI", 14, Drawing.FontStyle.Bold)
            g.DrawString("Transaction History", fontTitle, Drawing.Brushes.Black, New Drawing.PointF(20, 10))

            Dim penAxis As New Drawing.Pen(Drawing.Color.LightGray, 2)
            g.DrawLine(penAxis, 50, 250, 600, 250)
            g.DrawLine(penAxis, 50, 50, 50, 250)

            Dim points As New List(Of Drawing.Point)()
            Dim labels As New List(Of String)()

            If monthStats IsNot Nothing AndAlso monthStats.Rows.Count > 0 Then
                ' Map data to chart points
                Dim maxVal As Decimal = 1
                For Each row As DataRow In monthStats.Rows
                    If Convert.ToDecimal(row("Total")) > maxVal Then maxVal = Convert.ToDecimal(row("Total"))
                Next

                Dim itemWidth As Integer = 500 / monthStats.Rows.Count
                For i As Integer = 0 To monthStats.Rows.Count - 1
                    Dim val = Convert.ToDecimal(monthStats.Rows(i)("Total"))
                    Dim x = 100 + (i * itemWidth)
                    Dim y = 250 - (val / maxVal * 150) ' Scaling to fit axis
                    points.Add(New Drawing.Point(x, y))
                    labels.Add(monthStats.Rows(i)("Month").ToString())
                Next
            Else
                ' Default dummy points so chart isn't empty on first run
                points.AddRange({New Drawing.Point(100, 200), New Drawing.Point(200, 150), New Drawing.Point(300, 220)})
                labels.AddRange({"Jan", "Feb", "Mar"})
            End If
            
            Dim penLine As New Drawing.Pen(Drawing.Color.DodgerBlue, 3)
            If points.Count > 1 Then
                g.DrawLines(penLine, points.ToArray())
            End If

            Dim fontLabel As New Drawing.Font("Segoe UI", 10)
            For i As Integer = 0 To points.Count - 1
                g.FillEllipse(Drawing.Brushes.DodgerBlue, points(i).X - 5, points(i).Y - 5, 10, 10)
                g.DrawString(labels(i), fontLabel, Drawing.Brushes.Gray, points(i).X - 10, 260)
            Next
        End Sub

        Private Sub LoadDashboardView()
            pnlMain.Controls.Clear()
            pnlMain.Controls.Add(pnlDashboardContent)
        End Sub

        Private Sub LoadFormInPanel(frm As Form)
            pnlMain.Controls.Clear()
            frm.TopLevel = False
            frm.FormBorderStyle = FormBorderStyle.None
            frm.Dock = DockStyle.Fill
            pnlMain.Controls.Add(frm)
            frm.Show()
        End Sub

        Private Sub BtnDashboard_Click(sender As Object, e As EventArgs)
            LoadDashboardView()
        End Sub

        Private Sub BtnAccounts_Click(sender As Object, e As EventArgs)
            If manageAccountsForm Is Nothing OrElse manageAccountsForm.IsDisposed Then
                manageAccountsForm = New ManageAccountsForm(currentUser)
            End If
            LoadFormInPanel(manageAccountsForm)
        End Sub

        Private Sub BtnTransfer_Click(sender As Object, e As EventArgs)
            ' Rather than showing just Transfer interactively via popup, we can embed it
            ' For better design, we load TransactionForm initialized safely
            Dim tForm As New TransactionForm("Deposit/Withdraw/Transfer", currentUser)
            LoadFormInPanel(tForm)
        End Sub
        
        Private Sub BtnStatements_Click(sender As Object, e As EventArgs)
            If historyForm Is Nothing OrElse historyForm.IsDisposed Then
                historyForm = New HistoryForm(currentUser)
            End If
            LoadFormInPanel(historyForm)
        End Sub

        Private Sub BtnPayments_Click(sender As Object, e As EventArgs)
            If paymentsForm Is Nothing OrElse paymentsForm.IsDisposed Then
                paymentsForm = New PaymentsForm(currentUser)
            End If
            LoadFormInPanel(paymentsForm)
        End Sub

        Private Sub BtnLoans_Click(sender As Object, e As EventArgs)
            If loansForm Is Nothing OrElse loansForm.IsDisposed Then
                loansForm = New LoansForm(currentUser)
            End If
            LoadFormInPanel(loansForm)
        End Sub

        Private Sub BtnManageUsers_Click(sender As Object, e As EventArgs)
            If manageUsersForm Is Nothing OrElse manageUsersForm.IsDisposed Then
                manageUsersForm = New ManageUsersForm(currentUser)
            End If
            LoadFormInPanel(manageUsersForm)
        End Sub

        Private Sub BtnSettings_Click(sender As Object, e As EventArgs)
            If settingsForm Is Nothing OrElse settingsForm.IsDisposed Then
                settingsForm = New SettingsForm(currentUser, Sub() BtnLogout_Click(Nothing, Nothing))
            End If
            LoadFormInPanel(settingsForm)
        End Sub

        Private Sub BtnLogout_Click(sender As Object, e As EventArgs)
            Dim login As New LoginForm()
            Me.Hide()
            login.ShowDialog()
            Me.Close()
        End Sub
    End Class
End Namespace
