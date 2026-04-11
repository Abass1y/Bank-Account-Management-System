Imports BankAccountManagement.BusinessLogic
Imports BankAccountManagement.Models

Namespace Presentation
    Public Class TransactionForm
        Inherits Form

        Private transactionService As New TransactionService()
        Private currentUser As User

        ' UI Elements
        Private pnlMain As Panel
        Private cmbType As ComboBox
        Private txtAccountID As TextBox
        Private txtToAccountID As TextBox
        Private txtAmount As TextBox
        Private btnSubmit As Button

        Public Sub New(title As String, user As User)
            currentUser = user
            InitializeComponents()
            If currentUser.CanPerformTransactions Then
                ' default
            End If
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Process Transactions"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim lblTitle As New Label() With {
                .Text = "Process Transactions",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            Dim pnlInput As New Panel() With {
                .Location = New Drawing.Point(20, 70),
                .Size = New Drawing.Size(800, 350),
                .BackColor = Drawing.Color.White
            }

            Dim lblSubTitle As New Label() With {
                .Text = "New Transaction",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            cmbType = New ComboBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(20, 70),
                .Width = 250,
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            cmbType.Items.Add("Deposit")
            cmbType.Items.Add("Withdraw")
            cmbType.Items.Add("Transfer")
            cmbType.SelectedIndex = 0
            AddHandler cmbType.SelectedIndexChanged, AddressOf CmbType_SelectedIndexChanged

            txtAccountID = New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(20, 120),
                .Width = 250,
                .PlaceholderText = "Account ID"
            }

            txtToAccountID = New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(290, 120),
                .Width = 250,
                .PlaceholderText = "Destination Account ID",
                .Visible = False
            }

            txtAmount = New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(20, 170),
                .Width = 250,
                .PlaceholderText = "Amount (e.g. 100)"
            }

            btnSubmit = New Button() With {
                .Text = "Submit Transaction",
                .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                .BackColor = Drawing.Color.Navy,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(20, 230),
                .Size = New Drawing.Size(250, 40),
                .Cursor = Cursors.Hand
            }
            btnSubmit.FlatAppearance.BorderSize = 0
            AddHandler btnSubmit.Click, AddressOf BtnSubmit_Click

            pnlInput.Controls.Add(lblSubTitle)
            pnlInput.Controls.Add(cmbType)
            pnlInput.Controls.Add(txtAccountID)
            pnlInput.Controls.Add(txtToAccountID)
            pnlInput.Controls.Add(txtAmount)
            pnlInput.Controls.Add(btnSubmit)

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(pnlInput)

            ' If user doesn't have permissions, disable everything over visual layer
            If Not currentUser.CanPerformTransactions Then
                Dim lblBlock As New Label() With {
                    .Text = "You do not have permission to process transactions.",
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

        Private Sub CmbType_SelectedIndexChanged(sender As Object, e As EventArgs)
            If cmbType.SelectedItem.ToString() = "Transfer" Then
                txtToAccountID.Visible = True
            Else
                txtToAccountID.Visible = False
                txtToAccountID.Clear()
            End If
        End Sub

        Private Sub BtnSubmit_Click(sender As Object, e As EventArgs)
            Dim tType As String = cmbType.SelectedItem.ToString()
            Dim accountIDStr As String = txtAccountID.Text.Trim()
            Dim amountStr As String = txtAmount.Text.Trim()
            Dim accountID As Integer
            Dim amount As Decimal

            If Not Integer.TryParse(accountIDStr, accountID) Then
                MessageBox.Show("Please enter a valid Account ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Not Decimal.TryParse(amountStr, amount) OrElse amount <= 0 Then
                MessageBox.Show("Please enter a valid positive amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                If tType = "Deposit" Then
                    transactionService.Deposit(accountID, amount)
                    MessageBox.Show("Deposit successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ElseIf tType = "Withdraw" Then
                    transactionService.Withdraw(accountID, amount)
                    MessageBox.Show("Withdrawal successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ElseIf tType = "Transfer" Then
                    Dim toAccountIDStr As String = txtToAccountID.Text.Trim()
                    Dim toAccountID As Integer

                    If Not Integer.TryParse(toAccountIDStr, toAccountID) Then
                        MessageBox.Show("Please enter a valid Destination Account ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    transactionService.Transfer(accountID, toAccountID, amount)
                    MessageBox.Show("Transfer successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                txtAccountID.Clear()
                txtToAccountID.Clear()
                txtAmount.Clear()

            Catch ex As Exception
                MessageBox.Show("Transaction failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
