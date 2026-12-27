<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashboardForm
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
        btnPharmacy = New Button()
        btnLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' btnPharmacy
        ' 
        btnPharmacy.BackColor = Drawing.Color.SeaGreen
        btnPharmacy.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
        btnPharmacy.ForeColor = Drawing.Color.White
        btnPharmacy.Location = New System.Drawing.Point(86, 50)
        btnPharmacy.Margin = New Padding(4, 5, 4, 5)
        btnPharmacy.Name = "btnPharmacy"
        btnPharmacy.Size = New System.Drawing.Size(331, 57)
        btnPharmacy.TabIndex = 0
        btnPharmacy.Text = "Pharmacy Billing Module"
        btnPharmacy.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Drawing.Color.RoyalBlue
        btnLoan.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
        btnLoan.ForeColor = Drawing.Color.White
        btnLoan.Location = New System.Drawing.Point(86, 133)
        btnLoan.Margin = New Padding(4, 5, 4, 5)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New System.Drawing.Size(331, 57)
        btnLoan.TabIndex = 1
        btnLoan.Text = "Microfinance Loan Module"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Drawing.Color.Firebrick
        btnLogout.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnLogout.ForeColor = Drawing.Color.White
        btnLogout.Location = New System.Drawing.Point(86, 220)
        btnLogout.Margin = New Padding(4, 5, 4, 5)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New System.Drawing.Size(331, 57)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Drawing.Color.MidnightBlue
        ClientSize = New System.Drawing.Size(514, 350)
        Controls.Add(btnPharmacy)
        Controls.Add(btnLoan)
        Controls.Add(btnLogout)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Margin = New Padding(4, 5, 4, 5)
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnPharmacy As System.Windows.Forms.Button
    Friend WithEvents btnLoan As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
End Class
