<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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
        lblUser = New Label()
        txtUsername = New TextBox()
        lblPass = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' lblUser
        ' 
        lblUser.Font = New System.Drawing.Font("Arial", 10F, Drawing.FontStyle.Bold)
        lblUser.ForeColor = Drawing.Color.White
        lblUser.Location = New System.Drawing.Point(43, 57)
        lblUser.Margin = New Padding(4, 0, 4, 0)
        lblUser.Name = "lblUser"
        lblUser.Size = New System.Drawing.Size(229, 38)
        lblUser.TabIndex = 0
        lblUser.Text = "Username:"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New System.Drawing.Point(286, 50)
        txtUsername.Margin = New Padding(4, 5, 4, 5)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New System.Drawing.Size(284, 31)
        txtUsername.TabIndex = 1
        ' 
        ' lblPass
        ' 
        lblPass.Font = New System.Drawing.Font("Arial", 10F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
        lblPass.ForeColor = Drawing.Color.White
        lblPass.Location = New System.Drawing.Point(43, 123)
        lblPass.Margin = New Padding(4, 0, 4, 0)
        lblPass.Name = "lblPass"
        lblPass.Size = New System.Drawing.Size(229, 38)
        lblPass.TabIndex = 2
        lblPass.Text = "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New System.Drawing.Point(286, 117)
        txtPassword.Margin = New Padding(4, 5, 4, 5)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New System.Drawing.Size(284, 31)
        txtPassword.TabIndex = 3
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Drawing.Color.SeaGreen
        btnLogin.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnLogin.ForeColor = Drawing.Color.White
        btnLogin.Location = New System.Drawing.Point(286, 200)
        btnLogin.Margin = New Padding(4, 5, 4, 5)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New System.Drawing.Size(130, 57)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Drawing.Color.Firebrick
        btnExit.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = Drawing.Color.White
        btnExit.Location = New System.Drawing.Point(440, 200)
        btnExit.Margin = New Padding(4, 5, 4, 5)
        btnExit.Name = "btnExit"
        btnExit.Size = New System.Drawing.Size(130, 57)
        btnExit.TabIndex = 5
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Drawing.Color.MidnightBlue
        ClientSize = New System.Drawing.Size(614, 333)
        Controls.Add(lblUser)
        Controls.Add(txtUsername)
        Controls.Add(lblPass)
        Controls.Add(txtPassword)
        Controls.Add(btnLogin)
        Controls.Add(btnExit)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Margin = New Padding(4, 5, 4, 5)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPass As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
End Class
