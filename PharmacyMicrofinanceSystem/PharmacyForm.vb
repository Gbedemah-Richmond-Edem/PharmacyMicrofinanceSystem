' Pharmacy billing: medicine charges + services + 15% VAT
Public Class PharmacyForm
    Private Const VatRate As Decimal = 0.15D
    Private Const HighValueLimit As Decimal = 3000D

    Private Sub PharmacyForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The order here must match the prices in GetUnitPrice
        cboCategory.Items.AddRange(New Object() {"Basic Medicines (120)", "Antibiotics (250)", "Specialized Medicines (400)"})
    End Sub

    ' Returns the unit price of the selected category
    Private Function GetUnitPrice() As Decimal
        Select Case cboCategory.SelectedIndex
            Case 0 : Return 120D
            Case 1 : Return 250D
            Case Else : Return 400D
        End Select
    End Function

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        ' Validate the inputs
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse cboCategory.SelectedIndex < 0 OrElse nudQuantity.Value < 1D Then
            MessageBox.Show("Enter the customer name, a category and a quantity of at least 1.", "Missing Information")
            Return
        End If

        Dim medicineCharges As Decimal = GetUnitPrice() * nudQuantity.Value

        ' Add each selected service
        Dim serviceCharges As Decimal = 0D
        If chkPressure.Checked Then serviceCharges += 40D
        If chkSugar.Checked Then serviceCharges += 60D
        If chkConsult.Checked Then serviceCharges += 100D

        Dim subtotal As Decimal = medicineCharges + serviceCharges
        Dim vat As Decimal = subtotal * VatRate
        Dim finalBill As Decimal = subtotal + vat

        lblResult.Text = String.Join(Environment.NewLine,
            "Customer: " & txtName.Text.Trim(),
            "Medicine Charges: " & medicineCharges.ToString("N2"),
            "Service Charges: " & serviceCharges.ToString("N2"),
            "Subtotal: " & subtotal.ToString("N2"),
            "VAT (15%): " & vat.ToString("N2"),
            "Final Bill: " & finalBill.ToString("N2"))

        lblHighValue.Text = If(finalBill > HighValueLimit, "High-Value Pharmacy Transaction", "")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Clear()
        cboCategory.SelectedIndex = -1
        nudQuantity.Value = 0D
        chkPressure.Checked = False
        chkSugar.Checked = False
        chkConsult.Checked = False
        lblResult.Text = ""
        lblHighValue.Text = ""
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub

    Private Sub lblName_Click(sender As Object, e As EventArgs) Handles lblName.Click

    End Sub
End Class
