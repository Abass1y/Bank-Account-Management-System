Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class TransactionForm
        Inherits Form

        Private transactionService As New TransactionService()
        Private transactionType As String

        ' UI Elements
        Private lblTitle As Label
        Private lblAccountID As Label
        Private txtAccountID As TextBox
        Private lblToAccountID As Label
        Private txtToAccountID As TextBox
        Private lblAmount As Label
        Private txtAmount As TextBox
        Private btnSubmit As Button

        Public Sub New(type As String)
            transactionType = type
            InitializeComponents()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = $"{transactionType} Funds"
            Me.Size = New Drawing.Size(400, 300)
            Me.StartPosition = FormStartPosition.CenterParent

            lblTitle = New Label() With {
                .Text = transactionType,
                .Font = New Drawing.Font("Arial", 14, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 10),
                .AutoSize = True
            }

            lblAccountID = New Label() With {
                .Text = "Account ID:",
                .Location = New Drawing.Point(20, 60),
                .AutoSize = True
            }

            txtAccountID = New TextBox() With {
                .Location = New Drawing.Point(150, 60),
                .Width = 150
            }

            lblToAccountID = New Label() With {
                .Text = "To Account ID:",
                .Location = New Drawing.Point(20, 100),
                .AutoSize = True,
                .Visible = (transactionType = "Transfer")
            }

            txtToAccountID = New TextBox() With {
                .Location = New Drawing.Point(150, 100),
                .Width = 150,
                .Visible = (transactionType = "Transfer")
            }

            lblAmount = New Label() With {
                .Text = "Amount:",
                .Location = New Drawing.Point(20, 140),
                .AutoSize = True
            }

            txtAmount = New TextBox() With {
                .Location = New Drawing.Point(150, 140),
                .Width = 150
            }

            btnSubmit = New Button() With {
                .Text = "Submit " & transactionType,
                .Location = New Drawing.Point(150, 190),
                .Width = 150
            }
            AddHandler btnSubmit.Click, AddressOf BtnSubmit_Click

            Me.Controls.Add(lblTitle)
            Me.Controls.Add(lblAccountID)
            Me.Controls.Add(txtAccountID)
            Me.Controls.Add(lblToAccountID)
            Me.Controls.Add(txtToAccountID)
            Me.Controls.Add(lblAmount)
            Me.Controls.Add(txtAmount)
            Me.Controls.Add(btnSubmit)
        End Sub

        Private Sub BtnSubmit_Click(sender As Object, e As EventArgs)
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
                If transactionType = "Deposit" Then
                    transactionService.Deposit(accountID, amount)
                    MessageBox.Show("Deposit successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ElseIf transactionType = "Withdraw" Then
                    transactionService.Withdraw(accountID, amount)
                    MessageBox.Show("Withdrawal successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ElseIf transactionType = "Transfer" Then
                    Dim toAccountIDStr As String = txtToAccountID.Text.Trim()
                    Dim toAccountID As Integer

                    If Not Integer.TryParse(toAccountIDStr, toAccountID) Then
                        MessageBox.Show("Please enter a valid Destination Account ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    transactionService.Transfer(accountID, toAccountID, amount)
                    MessageBox.Show("Transfer successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Transaction failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
