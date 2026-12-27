<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoanForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblName = New Label()
        txtName = New TextBox()
        lblIncome = New Label()
        txtIncome = New TextBox()
        lblYears = New Label()
        txtYears = New TextBox()
        lblAmount = New Label()
        txtAmount = New TextBox()
        btnCheck = New Button()
        btnRepayment = New Button()
        lblResult = New Label()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblName.ForeColor = Drawing.Color.White
        lblName.Location = New System.Drawing.Point(136, 33)
        lblName.Margin = New Padding(4, 0, 4, 0)
        lblName.Name = "lblName"
        lblName.Size = New System.Drawing.Size(184, 38)
        lblName.TabIndex = 0
        lblName.Text = "Applicant Name:"
        ' 
        ' txtName
        ' 
        txtName.Location = New System.Drawing.Point(328, 33)
        txtName.Margin = New Padding(4, 5, 4, 5)
        txtName.Name = "txtName"
        txtName.Size = New System.Drawing.Size(257, 31)
        txtName.TabIndex = 1
        ' 
        ' lblIncome
        ' 
        lblIncome.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblIncome.ForeColor = Drawing.Color.White
        lblIncome.Location = New System.Drawing.Point(50, 93)
        lblIncome.Margin = New Padding(4, 0, 4, 0)
        lblIncome.Name = "lblIncome"
        lblIncome.Size = New System.Drawing.Size(270, 38)
        lblIncome.TabIndex = 2
        lblIncome.Text = "Monthly Business Income:"
        ' 
        ' txtIncome
        ' 
        txtIncome.Location = New System.Drawing.Point(328, 100)
        txtIncome.Margin = New Padding(4, 5, 4, 5)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New System.Drawing.Size(257, 31)
        txtIncome.TabIndex = 3
        ' 
        ' lblYears
        ' 
        lblYears.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblYears.ForeColor = Drawing.Color.White
        lblYears.Location = New System.Drawing.Point(23, 160)
        lblYears.Margin = New Padding(4, 0, 4, 0)
        lblYears.Name = "lblYears"
        lblYears.Size = New System.Drawing.Size(297, 38)
        lblYears.TabIndex = 4
        lblYears.Text = "Number of Years in Business:"
        ' 
        ' txtYears
        ' 
        txtYears.Location = New System.Drawing.Point(328, 160)
        txtYears.Margin = New Padding(4, 5, 4, 5)
        txtYears.Name = "txtYears"
        txtYears.Size = New System.Drawing.Size(257, 31)
        txtYears.TabIndex = 5
        ' 
        ' lblAmount
        ' 
        lblAmount.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblAmount.ForeColor = Drawing.Color.White
        lblAmount.Location = New System.Drawing.Point(56, 226)
        lblAmount.Margin = New Padding(4, 0, 4, 0)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New System.Drawing.Size(257, 38)
        lblAmount.TabIndex = 6
        lblAmount.Text = "Loan Amount Requested:"
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New System.Drawing.Point(328, 226)
        txtAmount.Margin = New Padding(4, 5, 4, 5)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New System.Drawing.Size(258, 31)
        txtAmount.TabIndex = 7
        ' 
        ' btnCheck
        ' 
        btnCheck.BackColor = Drawing.Color.SeaGreen
        btnCheck.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnCheck.ForeColor = Drawing.Color.White
        btnCheck.Location = New System.Drawing.Point(37, 299)
        btnCheck.Margin = New Padding(4, 5, 4, 5)
        btnCheck.Name = "btnCheck"
        btnCheck.Size = New System.Drawing.Size(257, 57)
        btnCheck.TabIndex = 8
        btnCheck.Text = "Check Eligibility"
        btnCheck.UseVisualStyleBackColor = False
        ' 
        ' btnRepayment
        ' 
        btnRepayment.BackColor = Drawing.Color.RoyalBlue
        btnRepayment.Enabled = False
        btnRepayment.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnRepayment.ForeColor = Drawing.Color.White
        btnRepayment.Location = New System.Drawing.Point(328, 299)
        btnRepayment.Margin = New Padding(4, 5, 4, 5)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New System.Drawing.Size(257, 57)
        btnRepayment.TabIndex = 9
        btnRepayment.Text = "Loan Repayment"
        btnRepayment.UseVisualStyleBackColor = False
        ' 
        ' lblResult
        ' 
        lblResult.BackColor = Drawing.Color.White
        lblResult.Location = New System.Drawing.Point(43, 375)
        lblResult.Margin = New Padding(4, 0, 4, 0)
        lblResult.Name = "lblResult"
        lblResult.Size = New System.Drawing.Size(543, 142)
        lblResult.TabIndex = 10
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Drawing.Color.SlateGray
        btnBack.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnBack.ForeColor = Drawing.Color.White
        btnBack.Location = New System.Drawing.Point(421, 533)
        btnBack.Margin = New Padding(4, 5, 4, 5)
        btnBack.Name = "btnBack"
        btnBack.Size = New System.Drawing.Size(164, 57)
        btnBack.TabIndex = 11
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' LoanForm
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Drawing.Color.MidnightBlue
        ClientSize = New System.Drawing.Size(629, 617)
        Controls.Add(lblName)
        Controls.Add(txtName)
        Controls.Add(lblIncome)
        Controls.Add(txtIncome)
        Controls.Add(lblYears)
        Controls.Add(txtYears)
        Controls.Add(lblAmount)
        Controls.Add(txtAmount)
        Controls.Add(btnCheck)
        Controls.Add(btnRepayment)
        Controls.Add(lblResult)
        Controls.Add(btnBack)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Margin = New Padding(4, 5, 4, 5)
        Name = "LoanForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Microfinance Loan Module"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblIncome As System.Windows.Forms.Label
    Friend WithEvents txtIncome As System.Windows.Forms.TextBox
    Friend WithEvents lblYears As System.Windows.Forms.Label
    Friend WithEvents txtYears As System.Windows.Forms.TextBox
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnCheck As System.Windows.Forms.Button
    Friend WithEvents btnRepayment As System.Windows.Forms.Button
    Friend WithEvents lblResult As System.Windows.Forms.Label
    Friend WithEvents btnBack As System.Windows.Forms.Button
End Class
