Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class LoansForm
        Inherits Form

        Private loanService As New LoanService()
        Private currentUser As User

        Private pnlMain As Panel
        Private dgvLoans As DataGridView
        Private txtAmount As TextBox
        Private btnRequest As Button
        Private btnApprove As Button
        Private btnReject As Button

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            LoadLoans()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Loan Management"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim isCust As Boolean = (currentUser.Role = "Customer")

            Dim lblTitle As New Label() With {
                .Text = If(isCust, "My Loan Requests", "Loan Moderation Dashboard"),
                .Font = New Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            dgvLoans = New DataGridView() With {
                .Location = New Drawing.Point(20, 70),
                .Size = New Drawing.Size(800, 250),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            }

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(dgvLoans)

            If isCust Then
                ' CUSTOMER SECTION: REQUEST LOAN
                Dim pnlRequest As New Panel() With {
                    .Location = New Drawing.Point(20, 340),
                    .Size = New Drawing.Size(400, 200),
                    .BackColor = Drawing.Color.White
                }
                Dim lblReq As New Label() With {.Text = "Request a New Loan", .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold), .Location = New Drawing.Point(20, 20), .AutoSize = True}
                
                txtAmount = New TextBox() With {
                    .Font = New Drawing.Font("Segoe UI", 12),
                    .Location = New Drawing.Point(20, 60),
                    .Width = 360,
                    .PlaceholderText = "Loan Amount ($)"
                }

                btnRequest = New Button() With {
                    .Text = "Submit Request",
                    .Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold),
                    .BackColor = Drawing.Color.Navy,
                    .ForeColor = Drawing.Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Location = New Drawing.Point(20, 110),
                    .Size = New Drawing.Size(360, 40),
                    .Cursor = Cursors.Hand
                }
                btnRequest.FlatAppearance.BorderSize = 0
                AddHandler btnRequest.Click, AddressOf BtnRequest_Click

                pnlRequest.Controls.Add(lblReq)
                pnlRequest.Controls.Add(txtAmount)
                pnlRequest.Controls.Add(btnRequest)
                pnlMain.Controls.Add(pnlRequest)
            Else
                ' ADMIN SECTION: APPROVE/REJECT
                btnApprove = New Button() With {
                    .Text = "Approve Selected",
                    .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                    .BackColor = Drawing.Color.Green,
                    .ForeColor = Drawing.Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Location = New Drawing.Point(20, 340),
                    .Size = New Drawing.Size(180, 40),
                    .Cursor = Cursors.Hand
                }
                btnApprove.FlatAppearance.BorderSize = 0
                AddHandler btnApprove.Click, AddressOf BtnApprove_Click

                btnReject = New Button() With {
                    .Text = "Reject Selected",
                    .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                    .BackColor = Drawing.Color.Crimson,
                    .ForeColor = Drawing.Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Location = New Drawing.Point(210, 340),
                    .Size = New Drawing.Size(180, 40),
                    .Cursor = Cursors.Hand
                }
                btnReject.FlatAppearance.BorderSize = 0
                AddHandler btnReject.Click, AddressOf BtnReject_Click

                pnlMain.Controls.Add(btnApprove)
                pnlMain.Controls.Add(btnReject)
            End If

            Me.Controls.Add(pnlMain)
        End Sub

        Private Sub LoadLoans()
            Try
                If currentUser.Role = "Customer" Then
                    dgvLoans.DataSource = loanService.GetCustomerLoans(currentUser.UserID)
                Else
                    dgvLoans.DataSource = loanService.GetAllLoans()
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading loans: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnRequest_Click(sender As Object, e As EventArgs)
            Dim amountStr = txtAmount.Text.Trim()
            Dim amount As Decimal
            If Not Decimal.TryParse(amountStr, amount) OrElse amount <= 0 Then
                MessageBox.Show("Please enter a valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                loanService.RequestLoan(currentUser.UserID, amount)
                MessageBox.Show("Your loan request has been sent to the bank. Please wait for approval.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtAmount.Clear()
                LoadLoans()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnApprove_Click(sender As Object, e As EventArgs)
            If dgvLoans.SelectedRows.Count = 0 Then Return
            Dim status = dgvLoans.SelectedRows(0).Cells("Status").Value.ToString()
            If status <> "Pending" Then
                MessageBox.Show("This loan has already been processed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim loanID = Convert.ToInt32(dgvLoans.SelectedRows(0).Cells("LoanID").Value)
            Try
                loanService.ApproveLoan(loanID)
                MessageBox.Show("Loan Approved! Funds have been deposited to the customer account.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadLoans()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnReject_Click(sender As Object, e As EventArgs)
            If dgvLoans.SelectedRows.Count = 0 Then Return
            Dim status = dgvLoans.SelectedRows(0).Cells("Status").Value.ToString()
            If status <> "Pending" Then Return

            Dim loanID = Convert.ToInt32(dgvLoans.SelectedRows(0).Cells("LoanID").Value)
            Try
                loanService.RejectLoan(loanID)
                MessageBox.Show("Loan Request Rejected.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadLoans()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
