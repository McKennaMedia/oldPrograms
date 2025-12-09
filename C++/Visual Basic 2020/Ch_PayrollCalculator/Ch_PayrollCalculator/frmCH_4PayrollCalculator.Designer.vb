<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPayrollCalculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblHeadingPayrollCalc = New System.Windows.Forms.Label()
        Me.lblPayrollDescription = New System.Windows.Forms.Label()
        Me.lblFicaTaxLead = New System.Windows.Forms.Label()
        Me.lblNetPayLead = New System.Windows.Forms.Label()
        Me.lblFicaTax = New System.Windows.Forms.Label()
        Me.lblFederalTax = New System.Windows.Forms.Label()
        Me.lblNetPay = New System.Windows.Forms.Label()
        Me.lblStateIncomeTax = New System.Windows.Forms.Label()
        Me.lblGrossPayInputLead = New System.Windows.Forms.Label()
        Me.txtGrossPayInput = New System.Windows.Forms.TextBox()
        Me.btnCalculatePay = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lblFederalTaxLead = New System.Windows.Forms.Label()
        Me.lblStateIncomeTaxLead = New System.Windows.Forms.Label()
        Me.picMoneyFalling = New System.Windows.Forms.PictureBox()
        Me.picMoneyFalling2 = New System.Windows.Forms.PictureBox()
        CType(Me.picMoneyFalling, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMoneyFalling2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeadingPayrollCalc
        '
        Me.lblHeadingPayrollCalc.AutoSize = True
        Me.lblHeadingPayrollCalc.Font = New System.Drawing.Font("Century Gothic", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingPayrollCalc.Location = New System.Drawing.Point(183, 9)
        Me.lblHeadingPayrollCalc.Name = "lblHeadingPayrollCalc"
        Me.lblHeadingPayrollCalc.Size = New System.Drawing.Size(440, 38)
        Me.lblHeadingPayrollCalc.TabIndex = 0
        Me.lblHeadingPayrollCalc.Text = "Biweekly Payroll Calculator"
        '
        'lblPayrollDescription
        '
        Me.lblPayrollDescription.AutoSize = True
        Me.lblPayrollDescription.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPayrollDescription.Location = New System.Drawing.Point(61, 53)
        Me.lblPayrollDescription.Name = "lblPayrollDescription"
        Me.lblPayrollDescription.Size = New System.Drawing.Size(682, 69)
        Me.lblPayrollDescription.TabIndex = 1
        Me.lblPayrollDescription.Text = "The Payroll calculator estimates your FICA tax (7.65%), Federal Tax (22%)," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " and " &
    "state income tax (4%) and displays your Net Pay" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblPayrollDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblFicaTaxLead
        '
        Me.lblFicaTaxLead.AutoSize = True
        Me.lblFicaTaxLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFicaTaxLead.Location = New System.Drawing.Point(346, 169)
        Me.lblFicaTaxLead.Name = "lblFicaTaxLead"
        Me.lblFicaTaxLead.Size = New System.Drawing.Size(117, 20)
        Me.lblFicaTaxLead.TabIndex = 2
        Me.lblFicaTaxLead.Text = "Your FICA Tax:"
        '
        'lblNetPayLead
        '
        Me.lblNetPayLead.AutoSize = True
        Me.lblNetPayLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetPayLead.Location = New System.Drawing.Point(342, 269)
        Me.lblNetPayLead.Name = "lblNetPayLead"
        Me.lblNetPayLead.Size = New System.Drawing.Size(121, 20)
        Me.lblNetPayLead.TabIndex = 3
        Me.lblNetPayLead.Text = "Your Net Pay is:"
        '
        'lblFicaTax
        '
        Me.lblFicaTax.AutoSize = True
        Me.lblFicaTax.Location = New System.Drawing.Point(481, 169)
        Me.lblFicaTax.Name = "lblFicaTax"
        Me.lblFicaTax.Size = New System.Drawing.Size(46, 13)
        Me.lblFicaTax.TabIndex = 4
        Me.lblFicaTax.Text = "$888.88"
        '
        'lblFederalTax
        '
        Me.lblFederalTax.AutoSize = True
        Me.lblFederalTax.Location = New System.Drawing.Point(481, 204)
        Me.lblFederalTax.Name = "lblFederalTax"
        Me.lblFederalTax.Size = New System.Drawing.Size(46, 13)
        Me.lblFederalTax.TabIndex = 5
        Me.lblFederalTax.Text = "$888.88"
        '
        'lblNetPay
        '
        Me.lblNetPay.AutoSize = True
        Me.lblNetPay.Location = New System.Drawing.Point(481, 276)
        Me.lblNetPay.Name = "lblNetPay"
        Me.lblNetPay.Size = New System.Drawing.Size(46, 13)
        Me.lblNetPay.TabIndex = 6
        Me.lblNetPay.Text = "$888.88"
        '
        'lblStateIncomeTax
        '
        Me.lblStateIncomeTax.AutoSize = True
        Me.lblStateIncomeTax.Location = New System.Drawing.Point(481, 239)
        Me.lblStateIncomeTax.Name = "lblStateIncomeTax"
        Me.lblStateIncomeTax.Size = New System.Drawing.Size(46, 13)
        Me.lblStateIncomeTax.TabIndex = 7
        Me.lblStateIncomeTax.Text = "$888.88"
        '
        'lblGrossPayInputLead
        '
        Me.lblGrossPayInputLead.AutoSize = True
        Me.lblGrossPayInputLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrossPayInputLead.Location = New System.Drawing.Point(257, 125)
        Me.lblGrossPayInputLead.Name = "lblGrossPayInputLead"
        Me.lblGrossPayInputLead.Size = New System.Drawing.Size(206, 20)
        Me.lblGrossPayInputLead.TabIndex = 8
        Me.lblGrossPayInputLead.Text = "Enter Your Gross Pay Here:"
        '
        'txtGrossPayInput
        '
        Me.txtGrossPayInput.Location = New System.Drawing.Point(484, 127)
        Me.txtGrossPayInput.Name = "txtGrossPayInput"
        Me.txtGrossPayInput.Size = New System.Drawing.Size(60, 20)
        Me.txtGrossPayInput.TabIndex = 9
        Me.txtGrossPayInput.Text = "8888.88"
        Me.txtGrossPayInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnCalculatePay
        '
        Me.btnCalculatePay.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCalculatePay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculatePay.Location = New System.Drawing.Point(190, 355)
        Me.btnCalculatePay.Name = "btnCalculatePay"
        Me.btnCalculatePay.Size = New System.Drawing.Size(95, 45)
        Me.btnCalculatePay.TabIndex = 10
        Me.btnCalculatePay.Text = "Calculate Net Pay"
        Me.btnCalculatePay.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(359, 355)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(95, 45)
        Me.btnClear.TabIndex = 11
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(528, 355)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(95, 45)
        Me.btnExit.TabIndex = 12
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'lblFederalTaxLead
        '
        Me.lblFederalTaxLead.AutoSize = True
        Me.lblFederalTaxLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFederalTaxLead.Location = New System.Drawing.Point(329, 204)
        Me.lblFederalTaxLead.Name = "lblFederalTaxLead"
        Me.lblFederalTaxLead.Size = New System.Drawing.Size(134, 20)
        Me.lblFederalTaxLead.TabIndex = 13
        Me.lblFederalTaxLead.Text = "Your Federal Tax:"
        '
        'lblStateIncomeTaxLead
        '
        Me.lblStateIncomeTaxLead.AutoSize = True
        Me.lblStateIncomeTaxLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStateIncomeTaxLead.Location = New System.Drawing.Point(287, 234)
        Me.lblStateIncomeTaxLead.Name = "lblStateIncomeTaxLead"
        Me.lblStateIncomeTaxLead.Size = New System.Drawing.Size(176, 20)
        Me.lblStateIncomeTaxLead.TabIndex = 14
        Me.lblStateIncomeTaxLead.Text = "Your State Income Tax:"
        '
        'picMoneyFalling
        '
        Me.picMoneyFalling.Image = Global.Ch_PayrollCalculator.My.Resources.Resources.ch_4MoneyFalling
        Me.picMoneyFalling.Location = New System.Drawing.Point(65, 110)
        Me.picMoneyFalling.Name = "picMoneyFalling"
        Me.picMoneyFalling.Size = New System.Drawing.Size(149, 222)
        Me.picMoneyFalling.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMoneyFalling.TabIndex = 15
        Me.picMoneyFalling.TabStop = False
        '
        'picMoneyFalling2
        '
        Me.picMoneyFalling2.Image = Global.Ch_PayrollCalculator.My.Resources.Resources.ch_4MoneyFalling
        Me.picMoneyFalling2.Location = New System.Drawing.Point(609, 110)
        Me.picMoneyFalling2.Name = "picMoneyFalling2"
        Me.picMoneyFalling2.Size = New System.Drawing.Size(149, 222)
        Me.picMoneyFalling2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMoneyFalling2.TabIndex = 16
        Me.picMoneyFalling2.TabStop = False
        '
        'frmPayrollCalculator
        '
        Me.AcceptButton = Me.btnCalculatePay
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.picMoneyFalling2)
        Me.Controls.Add(Me.picMoneyFalling)
        Me.Controls.Add(Me.lblStateIncomeTaxLead)
        Me.Controls.Add(Me.lblFederalTaxLead)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculatePay)
        Me.Controls.Add(Me.txtGrossPayInput)
        Me.Controls.Add(Me.lblGrossPayInputLead)
        Me.Controls.Add(Me.lblStateIncomeTax)
        Me.Controls.Add(Me.lblNetPay)
        Me.Controls.Add(Me.lblFederalTax)
        Me.Controls.Add(Me.lblFicaTax)
        Me.Controls.Add(Me.lblNetPayLead)
        Me.Controls.Add(Me.lblFicaTaxLead)
        Me.Controls.Add(Me.lblPayrollDescription)
        Me.Controls.Add(Me.lblHeadingPayrollCalc)
        Me.Name = "frmPayrollCalculator"
        Me.Text = "Payroll Calculator"
        CType(Me.picMoneyFalling, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMoneyFalling2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeadingPayrollCalc As Label
    Friend WithEvents lblPayrollDescription As Label
    Friend WithEvents lblFicaTaxLead As Label
    Friend WithEvents lblNetPayLead As Label
    Friend WithEvents lblFicaTax As Label
    Friend WithEvents lblFederalTax As Label
    Friend WithEvents lblNetPay As Label
    Friend WithEvents lblStateIncomeTax As Label
    Friend WithEvents lblGrossPayInputLead As Label
    Friend WithEvents txtGrossPayInput As TextBox
    Friend WithEvents btnCalculatePay As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblFederalTaxLead As Label
    Friend WithEvents lblStateIncomeTaxLead As Label
    Friend WithEvents picMoneyFalling As PictureBox
    Friend WithEvents picMoneyFalling2 As PictureBox
End Class
