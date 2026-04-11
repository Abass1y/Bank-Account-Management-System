Imports BankAccountManagement.Models
Imports BankAccountManagement.BusinessLogic
Imports System.Windows.Forms

Namespace Presentation
    Public Class PaymentsForm
        Inherits Form

        Private currentUser As User
        Private accountService As New AccountService()
        Private billService As New BillService()
        Private transactionService As New TransactionService()

        ' Shared Controls
        Private pnlMain As Panel
        Private lblBalance As Label
        Private dgvBills As DataGridView

        ' Admin Controls
        Private pnlIssueBill As Panel
        Private cmbCustomers As ComboBox
        Private cmbBillTypeAdmin As ComboBox
        Private txtAmountAdmin As TextBox
        Private txtDescriptionAdmin As TextBox
        Private dtDueDateAdmin As DateTimePicker

        ' Customer Controls
        Private pnlPayBill As Panel
        Private txtBillID As TextBox
        Private btnPayByID As Button

        Public Sub New(user As User)
            currentUser = user
            InitializeComponents()
            LoadData()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Billing & Payments"
            Me.Size = New Drawing.Size(900, 700)
            Me.BackColor = Drawing.Color.FromArgb(245, 245, 247)
            Me.FormBorderStyle = FormBorderStyle.None

            pnlMain = New Panel() With {
                .Dock = DockStyle.Fill,
                .Padding = New Padding(30)
            }

            Dim lblTitle As New Label() With {
                .Text = If(currentUser.Role = "Customer", "My Bills & Payments", "Bill Management System"),
                .Font = New Drawing.Font("Segoe UI", 22, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.Navy,
                .Location = New Drawing.Point(30, 20),
                .AutoSize = True
            }

            lblBalance = New Label() With {
                .Text = "Current Balance: $0.00",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .ForeColor = Drawing.Color.Green,
                .Location = New Drawing.Point(35, 70),
                .AutoSize = True,
                .Visible = (currentUser.Role = "Customer")
            }

            ' Grid for Bills
            dgvBills = New DataGridView() With {
                .Location = New Drawing.Point(30, 110),
                .Size = New Drawing.Size(820, 250),
                .BackgroundColor = Drawing.Color.White,
                .BorderStyle = BorderStyle.None,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .Font = New Drawing.Font("Segoe UI", 10)
            }

            pnlMain.Controls.Add(lblTitle)
            pnlMain.Controls.Add(lblBalance)
            pnlMain.Controls.Add(dgvBills)

            If currentUser.Role = "Customer" Then
                CreateCustomerUI()
            Else
                CreateAdminUI()
            End If

            Me.Controls.Add(pnlMain)
        End Sub

        Private Sub CreateCustomerUI()
            pnlPayBill = New Panel() With {
                .Location = New Drawing.Point(30, 380),
                .Size = New Drawing.Size(400, 220),
                .BackColor = Drawing.Color.White
            }

            Dim lblPayTitle As New Label() With {
                .Text = "Quick Pay by Bill ID",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            Dim lblBillID As New Label() With { .Text = "Enter Bill ID #", .Location = New Drawing.Point(20, 60), .AutoSize = True }
            txtBillID = New TextBox() With { .Location = New Drawing.Point(20, 85), .Width = 200, .Font = New Drawing.Font("Segoe UI", 12) }

            btnPayByID = New Button() With {
                .Text = "Verify & Pay Bill",
                .BackColor = Drawing.Color.Navy,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(20, 140),
                .Size = New Drawing.Size(200, 45)
            }
            AddHandler btnPayByID.Click, AddressOf BtnPayByID_Click

            pnlPayBill.Controls.AddRange({lblPayTitle, lblBillID, txtBillID, btnPayByID})
            pnlMain.Controls.Add(pnlPayBill)
        End Sub

        Private Sub CreateAdminUI()
            pnlIssueBill = New Panel() With {
                .Location = New Drawing.Point(30, 380),
                .Size = New Drawing.Size(820, 250),
                .BackColor = Drawing.Color.White
            }

            Dim lblIssueTitle As New Label() With {
                .Text = "Issue New Bill to Customer",
                .Font = New Drawing.Font("Segoe UI", 12, Drawing.FontStyle.Bold),
                .Location = New Drawing.Point(20, 20),
                .AutoSize = True
            }

            ' Customer Dropdown
            Dim lblCust As New Label() With { .Text = "Select Customer:", .Location = New Drawing.Point(20, 60), .AutoSize = True }
            cmbCustomers = New ComboBox() With { 
                .Location = New Drawing.Point(20, 80), 
                .Width = 250, 
                .DropDownStyle = ComboBoxStyle.DropDownList 
            }

            ' Bill Type
            Dim lblType As New Label() With { .Text = "Bill Type:", .Location = New Drawing.Point(300, 60), .AutoSize = True }
            cmbBillTypeAdmin = New ComboBox() With { 
                .Location = New Drawing.Point(300, 80), 
                .Width = 150, 
                .DropDownStyle = ComboBoxStyle.DropDownList 
            }
            cmbBillTypeAdmin.Items.AddRange({"Electricity", "Water", "Internet", "Maintenance", "Credit Card", "Other"})
            cmbBillTypeAdmin.SelectedIndex = 0

            ' Amount
            Dim lblAmt As New Label() With { .Text = "Amount ($):", .Location = New Drawing.Point(480, 60), .AutoSize = True }
            txtAmountAdmin = New TextBox() With { .Location = New Drawing.Point(480, 80), .Width = 100 }

            ' Due Date
            Dim lblDue As New Label() With { .Text = "Due Date:", .Location = New Drawing.Point(610, 60), .AutoSize = True }
            dtDueDateAdmin = New DateTimePicker() With { .Location = New Drawing.Point(610, 80), .Width = 180 }

            ' Description
            Dim lblDesc As New Label() With { .Text = "Description:", .Location = New Drawing.Point(20, 120), .AutoSize = True }
            txtDescriptionAdmin = New TextBox() With { .Location = New Drawing.Point(20, 140), .Width = 430 }

            Dim btnIssue As New Button() With {
                .Text = "Generate & Send Bill",
                .BackColor = Drawing.Color.DarkGreen,
                .ForeColor = Drawing.Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Location = New Drawing.Point(480, 130),
                .Size = New Drawing.Size(310, 45)
            }
            AddHandler btnIssue.Click, AddressOf BtnIssue_Click

            pnlIssueBill.Controls.AddRange({lblIssueTitle, lblCust, cmbCustomers, lblType, cmbBillTypeAdmin, lblAmt, txtAmountAdmin, lblDue, dtDueDateAdmin, lblDesc, txtDescriptionAdmin, btnIssue})
            pnlMain.Controls.Add(pnlIssueBill)
            
            LoadCustomers()
        End Sub

        Private Sub LoadData()
            If currentUser.Role = "Customer" Then
                dgvBills.DataSource = billService.GetCustomerBills(currentUser.UserID)
                
                Dim acc = accountService.GetAccount(currentUser.UserID)
                If acc IsNot Nothing Then
                    lblBalance.Text = "Current Balance: $" & acc.Balance.ToString("N2")
                End If
            Else
                dgvBills.DataSource = billService.GetAllBills()
            End If
        End Sub

        Private Sub LoadCustomers()
            Dim accounts = accountService.GetAllAccounts()
            cmbCustomers.DataSource = accounts
            cmbCustomers.DisplayMember = "FullName"
            cmbCustomers.ValueMember = "AccountID"
        End Sub

        Private Sub BtnIssue_Click(sender As Object, e As EventArgs)
            Try
                Dim amount As Decimal
                If Not Decimal.TryParse(txtAmountAdmin.Text, amount) OrElse amount <= 0 Then
                    MessageBox.Show("Please enter a valid amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim bill As New Bill With {
                    .CustomerID = Convert.ToInt32(cmbCustomers.SelectedValue),
                    .BillType = cmbBillTypeAdmin.SelectedItem.ToString(),
                    .Amount = amount,
                    .Description = txtDescriptionAdmin.Text,
                    .DueDate = dtDueDateAdmin.Value
                }

                billService.IssueBill(bill)
                MessageBox.Show("Bill issued successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                
                txtAmountAdmin.Clear()
                txtDescriptionAdmin.Clear()
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Error issuing bill: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnPayByID_Click(sender As Object, e As EventArgs)
            Dim billId As Integer
            If Not Integer.TryParse(txtBillID.Text, billId) Then
                MessageBox.Show("Please enter a valid Bill ID number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                If billService.PayBill(billId, currentUser.UserID) Then
                    MessageBox.Show("Payment successful! The bill has been marked as paid.", "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtBillID.Clear()
                    LoadData()
                End If
            Catch ex As Exception
                MessageBox.Show("Payment Failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace
