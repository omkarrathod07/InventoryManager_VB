Imports System.Data.SqlClient

Public Class LoginForm
    Private connString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SqlConnection(connString)
            Dim query As String = "SELECT Role FROM Users WHERE Username=@User AND Password=@Pass"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@User", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@Pass", txtPassword.Text)

                conn.Open()
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    Dim userRole As String = result.ToString()
                    Dim productForm As New Product(userRole)
                    productForm.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Invalid username or password.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtPassword.Clear()
                    txtPassword.Focus()
                End If
            End Using
        End Using
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class