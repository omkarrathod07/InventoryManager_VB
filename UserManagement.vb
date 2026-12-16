Imports System.Data.SqlClient

Public Class UserManagement
    Private connString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True"

    Private Sub UserManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers()
    End Sub

    ' 1. READ: Load all users into DataGridView
    Private Sub LoadUsers()
        Using conn As New SqlConnection(connString)
            Dim query As String = "SELECT UserID, Username, Password, Role FROM Users"
            Using adapter As New SqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvUsers.DataSource = table
            End Using
        End Using
    End Sub

    ' 2. CREATE: Add a new user
    Private Sub btnAddUser_Click(sender As Object, e As EventArgs) Handles btnAddUser.Click
        If Not ValidateInputs() Then Return

        Try
            Using conn As New SqlConnection(connString)
                Dim query As String = "INSERT INTO Users (Username, Password, Role) VALUES (@User, @Pass, @Role)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@User", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@Pass", txtPassword.Text)
                    cmd.Parameters.AddWithValue("@Role", cmbRole.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields()
            LoadUsers()
        Catch ex As SqlException When ex.Number = 2627 ' Unique constraint violation
            MessageBox.Show("That username already exists. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' 3. UPDATE: Modify existing user credentials or role
    Private Sub btnUpdateUser_Click(sender As Object, e As EventArgs) Handles btnUpdateUser.Click
        If String.IsNullOrWhiteSpace(txtUserID.Text) Then
            MessageBox.Show("Select a user from the table first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateInputs() Then Return

        Try
            Using conn As New SqlConnection(connString)
                Dim query As String = "UPDATE Users SET Username=@User, Password=@Pass, Role=@Role WHERE UserID=@ID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ID", Integer.Parse(txtUserID.Text))
                    cmd.Parameters.AddWithValue("@User", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@Pass", txtPassword.Text)
                    cmd.Parameters.AddWithValue("@Role", cmbRole.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields()
            LoadUsers()
        Catch ex As SqlException When ex.Number = 2627
            MessageBox.Show("That username is already taken.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' 4. DELETE: Remove a user (prevents deleting the last remaining Admin)
    Private Sub btnDeleteUser_Click(sender As Object, e As EventArgs) Handles btnDeleteUser.Click
        If String.IsNullOrWhiteSpace(txtUserID.Text) Then
            MessageBox.Show("Select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Prevent deleting the primary 'admin' account
        If txtUsername.Text.Trim().ToLower() = "admin" Then
            MessageBox.Show("The default 'admin' account cannot be deleted.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show("Delete user '" & txtUsername.Text & "'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            Using conn As New SqlConnection(connString)
                Dim query As String = "DELETE FROM Users WHERE UserID=@ID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ID", Integer.Parse(txtUserID.Text))
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ClearFields()
            LoadUsers()
        End If
    End Sub

    ' Populate fields when clicking a row in DataGridView
    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
            txtUserID.Text = row.Cells("UserID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtPassword.Text = row.Cells("Password").Value.ToString()
            cmbRole.Text = row.Cells("Role").Value.ToString()
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtUserID.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = -1
        txtUsername.Focus()
    End Sub

    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) OrElse cmbRole.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in Username, Password, and select a Role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        Return True
    End Function
End Class