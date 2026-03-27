Imports BankAccountManagement.BusinessLogic

Namespace Presentation
    Public Class HistoryForm
        Inherits Form

        Private transactionService As New TransactionService()

        ' UI Elements
        Private lblTitle As Label
        Private lblAccountID As Label
        Private txtAccountID As TextBox
        Private lblStartDate As Label
        Private dtpStartDate As DateTimePicker
        Private lblEndDate As Label
        Private dtpEndDate As DateTimePicker
        Private btnSearch As Button
        Private dgvHistory As DataGridView

        Public Sub New()
            InitializeComponents()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Transaction History"
            Me.Size = New Drawing.Size(650, 500)
            Me.StartPosition = FormStartPosition.CenterParent

            lblTitle = New Label() With {
                .Text = "Transaction History",
                .Font = New Drawing.Font("Arial", 14, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 10),
                .AutoSize = True
            }

            lblAccountID = New Label() With {
                .Text = "Account ID:",
                .Location = New Drawing.Point(20, 50),
                .AutoSize = True
            }

            txtAccountID = New TextBox() With {
                .Location = New Drawing.Point(100, 50),
                .Width = 100
            }

            lblStartDate = New Label() With {
                .Text = "Start Date:",
                .Location = New Drawing.Point(220, 50),
                .AutoSize = True
            }

            dtpStartDate = New DateTimePicker() With {
                .Location = New Drawing.Point(290, 50),
                .Width = 100,
                .Format = DateTimePickerFormat.Short
            }

            lblEndDate = New Label() With {
                .Text = "End Date:",
                .Location = New Drawing.Point(400, 50),
                .AutoSize = True
            }

            dtpEndDate = New DateTimePicker() With {
                .Location = New Drawing.Point(470, 50),
                .Width = 100,
                .Format = DateTimePickerFormat.Short
            }

            btnSearch = New Button() With {
                .Text = "Search",
                .Location = New Drawing.Point(100, 80),
                .Width = 100
            }
            AddHandler btnSearch.Click, AddressOf BtnSearch_Click

            dgvHistory = New DataGridView() With {
                .Location = New Drawing.Point(20, 120),
                .Size = New Drawing.Size(590, 300),
                .ReadOnly = True,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .AllowUserToAddRows = False
            }

            Me.Controls.Add(lblTitle)
            Me.Controls.Add(lblAccountID)
            Me.Controls.Add(txtAccountID)
            Me.Controls.Add(lblStartDate)
            Me.Controls.Add(dtpStartDate)
            Me.Controls.Add(lblEndDate)
            Me.Controls.Add(dtpEndDate)
            Me.Controls.Add(btnSearch)
            Me.Controls.Add(dgvHistory)
        End Sub

        Private Sub BtnSearch_Click(sender As Object, e As EventArgs)
            Dim accountIDStr As String = txtAccountID.Text.Trim()
            Dim accountID As Integer

            If Not Integer.TryParse(accountIDStr, accountID) Then
                MessageBox.Show("Please enter a valid Account ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim startDate As DateTime = dtpStartDate.Value.Date
            Dim endDate As DateTime = dtpEndDate.Value.Date

            If startDate > endDate Then
                MessageBox.Show("Start date must be before or equal to End date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim history = transactionService.GetTransactionHistory(accountID, startDate, endDate)
                dgvHistory.DataSource = history
                If history.Count = 0 Then
                    MessageBox.Show("No transactions found for the selected criteria.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading transaction history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
