Imports System.Data.SqlClient

Public Class Inventory
    Private connString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True"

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