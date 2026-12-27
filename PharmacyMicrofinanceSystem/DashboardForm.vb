' Dashboard: navigation to each module
Public Class DashboardForm
    Private Sub btnPharmacy_Click(sender As Object, e As EventArgs) Handles btnPharmacy.Click
        OpenModule(New PharmacyForm())
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        OpenModule(New LoanForm())
    End Sub

    ' Hides the dashboard while a module is open, then shows it again
    Private Sub OpenModule(moduleForm As Form)
        Hide()
        Using moduleForm
            moduleForm.ShowDialog()
        End Using
        Show()
    End Sub

    ' Closing the dashboard returns the user to the login form
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Close()
    End Sub

    Private Sub DashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
