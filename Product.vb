Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class Product
    Private connString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True"
    Private CurrentUserRole As String
    Private isLoggingOut As Boolean = False
    Private printRowIndex As Integer = 0
    Public Sub New(role As String)
        InitializeComponent()
        CurrentUserRole = role
    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvProducts.Rows.Count = 0 Then
            MessageBox.Show("No product records available to print.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        printRowIndex = 0
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()
    End Sub
    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim titleFont As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim subFont As New Font("Segoe UI", 10, FontStyle.Regular)
        Dim headerFont As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim bodyFont As New Font("Segoe UI", 10, FontStyle.Regular)

        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim topMargin As Integer = e.MarginBounds.Top
        Dim yPos As Integer = topMargin

        e.Graphics.DrawString("INVENTORY STOCK REPORT", titleFont, Brushes.Black, leftMargin, yPos)
        yPos += 32
        e.Graphics.DrawString("Generated on: " & DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") & "  |  Printed by: " & CurrentUserRole, subFont, Brushes.DimGray, leftMargin, yPos)
        yPos += 25
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos)
        yPos += 10

        Dim colID As Integer = leftMargin
        Dim colName As Integer = leftMargin + 60
        Dim colCat As Integer = leftMargin + 260
        Dim colQty As Integer = leftMargin + 400
        Dim colPrice As Integer = leftMargin + 470
        Dim colTotal As Integer = leftMargin + 560

        e.Graphics.DrawString("ID", headerFont, Brushes.Black, colID, yPos)
        e.Graphics.DrawString("Product Name", headerFont, Brushes.Black, colName, yPos)
        e.Graphics.DrawString("Category", headerFont, Brushes.Black, colCat, yPos)
        e.Graphics.DrawString("Qty", headerFont, Brushes.Black, colQty, yPos)
        e.Graphics.DrawString("Unit Price", headerFont, Brushes.Black, colPrice, yPos)
        e.Graphics.DrawString("Total", headerFont, Brushes.Black, colTotal, yPos)

        yPos += 25
        e.Graphics.DrawLine(Pens.Gray, leftMargin, yPos, e.MarginBounds.Right, yPos)
        yPos += 8

        Dim grandTotal As Decimal = 0

        While printRowIndex < dgvProducts.Rows.Count
            Dim row As DataGridViewRow = dgvProducts.Rows(printRowIndex)

            If Not row.IsNewRow Then
                If yPos + 30 > e.MarginBounds.Bottom - 40 Then
                    e.HasMorePages = True
                    Return
                End If

                Dim id As String = row.Cells("ProductID").Value.ToString()
                Dim name As String = row.Cells("ProductName").Value.ToString()
                Dim cat As String = row.Cells("Category").Value.ToString()
                Dim qty As Integer = Convert.ToInt32(row.Cells("Quantity").Value)
                Dim price As Decimal = Convert.ToDecimal(row.Cells("UnitPrice").Value)
                Dim lineTotal As Decimal = qty * price

                If name.Length > 24 Then name = name.Substring(0, 21) & "..."

                e.Graphics.DrawString(id, bodyFont, Brushes.Black, colID, yPos)
                e.Graphics.DrawString(name, bodyFont, Brushes.Black, colName, yPos)
                e.Graphics.DrawString(cat, bodyFont, Brushes.Black, colCat, yPos)
                e.Graphics.DrawString(qty.ToString(), bodyFont, Brushes.Black, colQty, yPos)
                e.Graphics.DrawString(price.ToString("N2"), bodyFont, Brushes.Black, colPrice, yPos)
                e.Graphics.DrawString(lineTotal.ToString("N2"), bodyFont, Brushes.Black, colTotal, yPos)

                yPos += 24
            End If

            printRowIndex += 1
        End While

        For Each row As DataGridViewRow In dgvProducts.Rows
            If Not row.IsNewRow Then
                grandTotal += Convert.ToInt32(row.Cells("Quantity").Value) * Convert.ToDecimal(row.Cells("UnitPrice").Value)
            End If
        Next

        yPos += 10
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos)
        yPos += 10
        e.Graphics.DrawString("Total Stock Valuation: " & grandTotal.ToString("N2"), headerFont, Brushes.Black, colPrice - 60, yPos)

        e.HasMorePages = False
    End Sub
    Private Sub Product_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Inventory Management System - Logged in as: " & CurrentUserRole
        ApplyRolePermissions()
        LoadData()
    End Sub
    Private Sub ApplyRolePermissions()
        Select Case CurrentUserRole
            Case "Admin"
                btnAdd.Enabled = True
                btnUpdate.Enabled = True
                btnDelete.Enabled = True
                btnManageUsers.Visible = True

            Case "Staff A"
                btnAdd.Enabled = True
                btnUpdate.Enabled = True
                btnDelete.Enabled = False
                btnManageUsers.Visible = False

            Case "Staff B"
                btnAdd.Enabled = False
                btnUpdate.Enabled = False
                btnDelete.Enabled = True
                btnManageUsers.Visible = False

                txtName.ReadOnly = True
                cmbCategory.Enabled = False
                txtQty.ReadOnly = True
                txtPrice.ReadOnly = True

            Case Else
                btnAdd.Enabled = False
                btnUpdate.Enabled = False
                btnDelete.Enabled = False
                btnManageUsers.Visible = False
        End Select
    End Sub
    Private Sub btnManageUsers_Click(sender As Object, e As EventArgs) Handles btnManageUsers.Click
        Dim userForm As New UserManagement()
        userForm.ShowDialog()
    End Sub
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        isLoggingOut = True
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub
    Private Sub Product_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not isLoggingOut Then
            Application.Exit()
        End If
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
    Private Sub LoadData(Optional searchFilter As String = "")
        Using conn As New SqlConnection(connString)
            Dim query As String = "SELECT * FROM Products"
            If Not String.IsNullOrWhiteSpace(searchFilter) Then
                query &= " WHERE ProductName LIKE @Search"
            End If

            Using cmd As New SqlCommand(query, conn)
                If Not String.IsNullOrWhiteSpace(searchFilter) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchFilter & "%")
                End If

                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvProducts.DataSource = table
            End Using
        End Using
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Return

        Using conn As New SqlConnection(connString)
            Dim query As String = "INSERT INTO Products (ProductName, Category, Quantity, UnitPrice) VALUES (@Name, @Cat, @Qty, @Price)"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim())
                cmd.Parameters.AddWithValue("@Cat", cmbCategory.Text)
                cmd.Parameters.AddWithValue("@Qty", Integer.Parse(txtQty.Text))
                cmd.Parameters.AddWithValue("@Price", Decimal.Parse(txtPrice.Text))

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadData()
    End Sub
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrWhiteSpace(txtID.Text) Then
            MessageBox.Show("Select a product from the list first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateInputs() Then Return

        Using conn As New SqlConnection(connString)
            Dim query As String = "UPDATE Products SET ProductName=@Name, Category=@Cat, Quantity=@Qty, UnitPrice=@Price WHERE ProductID=@ID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ID", Integer.Parse(txtID.Text))
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim())
                cmd.Parameters.AddWithValue("@Cat", cmbCategory.Text)
                cmd.Parameters.AddWithValue("@Qty", Integer.Parse(txtQty.Text))
                cmd.Parameters.AddWithValue("@Price", Decimal.Parse(txtPrice.Text))

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Product updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadData()
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(txtID.Text) Then Return

        Dim confirm = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            Using conn As New SqlConnection(connString)
                Dim query As String = "DELETE FROM Products WHERE ProductID=@ID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ID", Integer.Parse(txtID.Text))
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ClearFields()
            LoadData()
        End If
    End Sub
    Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProducts.Rows(e.RowIndex)
            txtID.Text = row.Cells("ProductID").Value.ToString()
            txtName.Text = row.Cells("ProductName").Value.ToString()
            cmbCategory.Text = row.Cells("Category").Value.ToString()
            txtQty.Text = row.Cells("Quantity").Value.ToString()
            txtPrice.Text = row.Cells("UnitPrice").Value.ToString()
        End If
    End Sub
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadData(txtSearch.Text.Trim())
    End Sub
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub
    Private Sub ClearFields()
        txtID.Clear()
        txtName.Clear()
        cmbCategory.SelectedIndex = -1
        txtQty.Clear()
        txtPrice.Clear()
        txtName.Focus()
    End Sub
    Private Function ValidateInputs() As Boolean
        Dim qty As Integer
        Dim price As Decimal
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse Not Integer.TryParse(txtQty.Text, qty) OrElse Not Decimal.TryParse(txtPrice.Text, price) Then
            MessageBox.Show("Please enter a valid Product Name, numeric Quantity, and numeric Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        Return True
    End Function
End Class