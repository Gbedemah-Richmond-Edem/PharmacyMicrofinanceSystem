' Microfinance loans: eligibility check and repayment calculation
Public Class LoanForm
    Private Const MinimumIncome As Decimal = 1500D
    Private Const MinimumYears As Decimal = 3D
    Private Const AnnualRate As Double = 0.12
    Private Const Months As Integer = 24

    Private loanAmount As Decimal ' Saved after a successful eligibility check

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        btnRepayment.Enabled = False
        lblResult.Text = ""
        Dim income, years, amount As Decimal

        ' Validate the inputs
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse
           Not Decimal.TryParse(txtIncome.Text, income) OrElse income < 0D OrElse
           Not Decimal.TryParse(txtYears.Text, years) OrElse years < 0D OrElse
           Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0D Then
            MessageBox.Show("Enter a name and valid numbers in all fields.", "Invalid Input")
            Return
        End If

        ' Both conditions must be met
        If income >= MinimumIncome AndAlso years >= MinimumYears Then
            loanAmount = amount
            btnRepayment.Enabled = True
            lblResult.Text = txtName.Text.Trim() & " is eligible for the loan."
        Else
            lblResult.Text = "Loan Application Rejected"
            MessageBox.Show("Loan Application Rejected", "Loan Status")
        End If
    End Sub

    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click
        ' Amortization: M = P r (1 + r)^n / ((1 + r)^n - 1)
        Dim r As Double = AnnualRate / 12
        Dim factor As Double = Math.Pow(1 + r, Months)
        Dim monthly As Double = CDbl(loanAmount) * r * factor / (factor - 1)
        Dim total As Double = monthly * Months

        lblResult.Text = "Monthly Repayment: " & monthly.ToString("N2") & Environment.NewLine &
                         "Total Repayment: " & total.ToString("N2")
    End Sub

    ' Any change to the figures requires a new eligibility check
    Private Sub InputChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged, txtIncome.TextChanged, txtYears.TextChanged, txtAmount.TextChanged
        btnRepayment.Enabled = False
        lblResult.Text = ""
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub
End Class
