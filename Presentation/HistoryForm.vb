Imports BankAccountManagement.BusinessLogic
Imports BankAccountManagement.Models

Namespace Presentation
    Public Class HistoryForm
        Inherits Form

        Private transactionService As New TransactionService()
        Private currentUser As User

        ' UI Elements
        Private pnlMain As Panel
        Private txtAccountID As TextBox
        Private dtpStartDate As DateTimePicker
        Private dtpEndDate As DateTimePicker
        Private btnSearch As Button
        Private btnExport As Button
        Private dgvHistory As DataGridView

        Public Sub New(Optional user As User = Nothing)
            currentUser = user
            InitializeComponents()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Transaction History"
            Me.Size = New Drawing.Size(850, 650)
            Me.BackColor = Drawing.Color.LightGray
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Drawing.Color.LightGray,
                .Padding = New Padding(20)
            }

            Dim lblTitle As New Label() With {
                .Text = "Transaction History Reports",
                .Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.FromArgb(64, 64, 64),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            Dim pnlFilter As New Panel() With {
                .Location = New Drawing.Point(20, 70),
                .Size = New Drawing.Size(800, 100),
                .BackColor = Drawing.Color.White
            }

            txtAccountID = New TextBox() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(20, 35),
                .Width = 150,
                .PlaceholderText = "Account ID"
            }

            If currentUser IsNot Nothing AndAlso currentUser.Role = "Customer" Then
                txtAccountID.Text = currentUser.UserID.ToString()
                txtAccountID.ReadOnly = True
            End If

            Dim lblStart As New Label() With {.Text = "From:", .Font = New Drawing.Font("Segoe UI", 10), .Location = New Drawing.Point(190, 38), .AutoSize = True}
            
            dtpStartDate = New DateTimePicker() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(240, 35),
                .Width = 130,
                .Format = DateTimePickerFormat.Short
            }

            Dim lblEnd As New Label() With {.Text = "To:", .Font = New Drawing.Font("Segoe UI", 10), .Location = New Drawing.Point(390, 38), .AutoSize = True}

            dtpEndDate = New DateTimePicker() With {
                .Font = New Drawing.Font("Segoe UI", 11),
                .Location = New Drawing.Point(430, 35),
                .Width = 130,
                .Format = DateTimePickerFormat.Short
            }

            btnSearch = New Button() With {
                .Text = "Search",
                .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                .BackColor = Drawing.Color.Navy,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(580, 35),
                .Size = New Drawing.Size(120, 32),
                .Cursor = Cursors.Hand
            }
            btnSearch.FlatAppearance.BorderSize = 0
            AddHandler btnSearch.Click, AddressOf BtnSearch_Click

            btnExport = New Button() With {
                .Text = "Export to Excel (CSV)",
                .Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold),
                .BackColor = Drawing.Color.SeaGreen,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(710, 35),
                .Size = New Drawing.Size(160, 32),
                .Cursor = Cursors.Hand,
                .Visible = False ' Hidden until search is done
            }
            btnExport.FlatAppearance.BorderSize = 0
            AddHandler btnExport.Click, AddressOf BtnExport_Click

            pnlFilter.Controls.Add(txtAccountID)
            pnlFilter.Controls.Add(lblStart)
            pnlFilter.Controls.Add(dtpStartDate)
            pnlFilter.Controls.Add(lblEnd)
            pnlFilter.Controls.Add(dtpEndDate)
            pnlFilter.Controls.Add(btnSearch)
            pnlFilter.Controls.Add(btnExport)

            dgvHistory = New DataGridView() With {
                .Location = New Drawing.Point(20, 190),
                .Size = New Drawing.Size(800, 400),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            }

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(pnlFilter)
            pnlMain.Controls.Add(dgvHistory)

            If currentUser IsNot Nothing AndAlso Not currentUser.CanViewReports Then
                Dim lblBlock As New Label() With {
                    .Text = "You do not have permission to view reports.",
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
                If history.Count > 0 Then
                    btnExport.Visible = True
                Else
                    btnExport.Visible = False
                    MessageBox.Show("No transactions found for the selected criteria.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading transaction history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnExport_Click(sender As Object, e As EventArgs)
            If dgvHistory.Rows.Count = 0 Then Return

            Dim sfd As New SaveFileDialog()
            sfd.Filter = "CSV File (*.csv)|*.csv"
            sfd.FileName = "BankStatement_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    Dim sb As New System.Text.StringBuilder()

                    ' Headers
                    Dim headers = dgvHistory.Columns.Cast(Of DataGridViewColumn).Select(Function(c) c.HeaderText)
                    sb.AppendLine(String.Join(",", headers))

                    ' Rows
                    For Each row As DataGridViewRow In dgvHistory.Rows
                        If Not row.IsNewRow Then
                            Dim cells = row.Cells.Cast(Of DataGridViewCell).Select(Function(c) If(c.Value IsNot Nothing, c.Value.ToString().Replace(",", " "), ""))
                            sb.AppendLine(String.Join(",", cells))
                        End If
                    Next

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString())
                    MessageBox.Show("Statement exported successfully!", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error exporting file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Sub
    End Class
End Namespace
