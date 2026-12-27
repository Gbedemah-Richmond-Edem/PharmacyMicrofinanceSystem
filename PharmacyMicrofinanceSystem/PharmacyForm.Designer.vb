<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PharmacyForm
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
        lblCategory = New Label()
        cboCategory = New ComboBox()
        lblQty = New Label()
        nudQuantity = New NumericUpDown()
        lblServices = New Label()
        chkPressure = New CheckBox()
        chkSugar = New CheckBox()
        chkConsult = New CheckBox()
        btnCalculate = New Button()
        btnClear = New Button()
        btnBack = New Button()
        lblResult = New Label()
        lblHighValue = New Label()
        CType(nudQuantity, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
        lblName.ForeColor = Drawing.Color.White
        lblName.Location = New System.Drawing.Point(43, 14)
        lblName.Margin = New Padding(4, 0, 4, 0)
        lblName.Name = "lblName"
        lblName.Size = New System.Drawing.Size(229, 38)
        lblName.TabIndex = 0
        lblName.Text = "Customer Name:"
        ' 
        ' txtName
        ' 
        txtName.Location = New System.Drawing.Point(288, 14)
        txtName.Margin = New Padding(4, 5, 4, 5)
        txtName.Name = "txtName"
        txtName.Size = New System.Drawing.Size(284, 31)
        txtName.TabIndex = 1
        ' 
        ' lblCategory
        ' 
        lblCategory.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblCategory.ForeColor = Drawing.Color.White
        lblCategory.Location = New System.Drawing.Point(43, 74)
        lblCategory.Margin = New Padding(4, 0, 4, 0)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New System.Drawing.Size(229, 38)
        lblCategory.TabIndex = 2
        lblCategory.Text = "Medicine Category:"
        ' 
        ' cboCategory
        ' 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cboCategory.Location = New System.Drawing.Point(288, 74)
        cboCategory.Margin = New Padding(4, 5, 4, 5)
        cboCategory.Name = "cboCategory"
        cboCategory.Size = New System.Drawing.Size(284, 33)
        cboCategory.TabIndex = 3
        ' 
        ' lblQty
        ' 
        lblQty.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblQty.ForeColor = Drawing.Color.White
        lblQty.Location = New System.Drawing.Point(43, 134)
        lblQty.Margin = New Padding(4, 0, 4, 0)
        lblQty.Name = "lblQty"
        lblQty.Size = New System.Drawing.Size(229, 38)
        lblQty.TabIndex = 4
        lblQty.Text = "Quantity Purchased:"
        ' 
        ' nudQuantity
        ' 
        nudQuantity.Location = New System.Drawing.Point(288, 134)
        nudQuantity.Margin = New Padding(4, 5, 4, 5)
        nudQuantity.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        nudQuantity.Name = "nudQuantity"
        nudQuantity.Size = New System.Drawing.Size(286, 31)
        nudQuantity.TabIndex = 5
        ' 
        ' lblServices
        ' 
        lblServices.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        lblServices.ForeColor = Drawing.Color.White
        lblServices.Location = New System.Drawing.Point(43, 206)
        lblServices.Margin = New Padding(4, 0, 4, 0)
        lblServices.Name = "lblServices"
        lblServices.Size = New System.Drawing.Size(229, 38)
        lblServices.TabIndex = 6
        lblServices.Text = "Additional Services:"
        ' 
        ' chkPressure
        ' 
        chkPressure.Font = New System.Drawing.Font("Segoe UI", 10F)
        chkPressure.ForeColor = Drawing.Color.White
        chkPressure.Location = New System.Drawing.Point(280, 201)
        chkPressure.Margin = New Padding(4, 5, 4, 5)
        chkPressure.Name = "chkPressure"
        chkPressure.Size = New System.Drawing.Size(314, 40)
        chkPressure.TabIndex = 7
        chkPressure.Text = "Blood Pressure Test (40)"
        ' 
        ' chkSugar
        ' 
        chkSugar.Font = New System.Drawing.Font("Segoe UI", 10F)
        chkSugar.ForeColor = Drawing.Color.White
        chkSugar.Location = New System.Drawing.Point(280, 251)
        chkSugar.Margin = New Padding(4, 5, 4, 5)
        chkSugar.Name = "chkSugar"
        chkSugar.Size = New System.Drawing.Size(314, 40)
        chkSugar.TabIndex = 8
        chkSugar.Text = "Blood Sugar Test (60)"
        ' 
        ' chkConsult
        ' 
        chkConsult.Font = New System.Drawing.Font("Segoe UI", 10F)
        chkConsult.ForeColor = Drawing.Color.White
        chkConsult.Location = New System.Drawing.Point(280, 301)
        chkConsult.Margin = New Padding(4, 5, 4, 5)
        chkConsult.Name = "chkConsult"
        chkConsult.Size = New System.Drawing.Size(314, 40)
        chkConsult.TabIndex = 9
        chkConsult.Text = "Medical Consultation (100)"
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Drawing.Color.SeaGreen
        btnCalculate.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnCalculate.ForeColor = Drawing.Color.White
        btnCalculate.Location = New System.Drawing.Point(43, 351)
        btnCalculate.Margin = New Padding(4, 5, 4, 5)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New System.Drawing.Size(164, 57)
        btnCalculate.TabIndex = 10
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Drawing.Color.Firebrick
        btnClear.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnClear.ForeColor = Drawing.Color.White
        btnClear.Location = New System.Drawing.Point(225, 351)
        btnClear.Margin = New Padding(4, 5, 4, 5)
        btnClear.Name = "btnClear"
        btnClear.Size = New System.Drawing.Size(164, 57)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Drawing.Color.RoyalBlue
        btnBack.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
        btnBack.ForeColor = Drawing.Color.White
        btnBack.Location = New System.Drawing.Point(410, 351)
        btnBack.Margin = New Padding(4, 5, 4, 5)
        btnBack.Name = "btnBack"
        btnBack.Size = New System.Drawing.Size(164, 57)
        btnBack.TabIndex = 12
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' lblResult
        ' 
        lblResult.BackColor = Drawing.Color.White
        lblResult.Location = New System.Drawing.Point(43, 423)
        lblResult.Margin = New Padding(4, 0, 4, 0)
        lblResult.Name = "lblResult"
        lblResult.Size = New System.Drawing.Size(543, 197)
        lblResult.TabIndex = 13
        ' 
        ' lblHighValue
        ' 
        lblHighValue.BackColor = Drawing.Color.White
        lblHighValue.ForeColor = Drawing.Color.DarkRed
        lblHighValue.Location = New System.Drawing.Point(43, 633)
        lblHighValue.Margin = New Padding(4, 0, 4, 0)
        lblHighValue.Name = "lblHighValue"
        lblHighValue.Size = New System.Drawing.Size(543, 50)
        lblHighValue.TabIndex = 14
        ' 
        ' PharmacyForm
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Drawing.Color.MidnightBlue
        ClientSize = New System.Drawing.Size(649, 717)
        Controls.Add(lblName)
        Controls.Add(txtName)
        Controls.Add(lblCategory)
        Controls.Add(cboCategory)
        Controls.Add(lblQty)
        Controls.Add(nudQuantity)
        Controls.Add(lblServices)
        Controls.Add(chkPressure)
        Controls.Add(chkSugar)
        Controls.Add(chkConsult)
        Controls.Add(btnCalculate)
        Controls.Add(btnClear)
        Controls.Add(btnBack)
        Controls.Add(lblResult)
        Controls.Add(lblHighValue)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Margin = New Padding(4, 5, 4, 5)
        Name = "PharmacyForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Pharmacy Billing Module"
        CType(nudQuantity, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents cboCategory As System.Windows.Forms.ComboBox
    Friend WithEvents lblQty As System.Windows.Forms.Label
    Friend WithEvents nudQuantity As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblServices As System.Windows.Forms.Label
    Friend WithEvents chkPressure As System.Windows.Forms.CheckBox
    Friend WithEvents chkSugar As System.Windows.Forms.CheckBox
    Friend WithEvents chkConsult As System.Windows.Forms.CheckBox
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents lblResult As System.Windows.Forms.Label
    Friend WithEvents lblHighValue As System.Windows.Forms.Label
End Class
