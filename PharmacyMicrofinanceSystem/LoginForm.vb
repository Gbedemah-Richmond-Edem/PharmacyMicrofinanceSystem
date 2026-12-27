' Login form: only authorised personnel can reach the system
Public Class LoginForm
    ' Hardcoded credentials, as required by the assignment
    Private Const ValidUsername As String = "pharmacist"
    Private Const ValidPassword As String = "pharma300"

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AcceptButton = btnLogin ' Pressing Enter logs in
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' The comparison is case-sensitive
        If txtUsername.Text.Trim() = ValidUsername AndAlso txtPassword.Text = ValidPassword Then
            txtUsername.Clear()
            txtPassword.Clear()
            Hide()
            Using dashboard As New DashboardForm()
                dashboard.ShowDialog() ' Returns when the user logs out
            End Using
            Show()
            txtUsername.Focus()
        Else
            MessageBox.Show("Invalid Login Credentials", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class
