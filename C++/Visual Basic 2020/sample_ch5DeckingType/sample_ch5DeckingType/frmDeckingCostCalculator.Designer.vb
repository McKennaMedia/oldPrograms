<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDeckingCostCalc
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
        Me.lblHeaderDeckingCost = New System.Windows.Forms.Label()
        Me.lblSquareFottage = New System.Windows.Forms.Label()
        Me.picDeck = New System.Windows.Forms.PictureBox()
        Me.grpDeckType = New System.Windows.Forms.GroupBox()
        Me.radLumber = New System.Windows.Forms.RadioButton()
        Me.radRedwood = New System.Windows.Forms.RadioButton()
        Me.radComposite = New System.Windows.Forms.RadioButton()
        Me.lblCostEstimateLead = New System.Windows.Forms.Label()
        Me.lblCostEstimate = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.txtSquareFootage = New System.Windows.Forms.TextBox()
        CType(Me.picDeck, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDeckType.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeaderDeckingCost
        '
        Me.lblHeaderDeckingCost.AutoSize = True
        Me.lblHeaderDeckingCost.Font = New System.Drawing.Font("Century", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderDeckingCost.ForeColor = System.Drawing.Color.Sienna
        Me.lblHeaderDeckingCost.Location = New System.Drawing.Point(43, 34)
        Me.lblHeaderDeckingCost.Name = "lblHeaderDeckingCost"
        Me.lblHeaderDeckingCost.Size = New System.Drawing.Size(400, 38)
        Me.lblHeaderDeckingCost.TabIndex = 0
        Me.lblHeaderDeckingCost.Text = "Decking Cost Calculator"
        '
        'lblSquareFottage
        '
        Me.lblSquareFottage.AutoSize = True
        Me.lblSquareFottage.Font = New System.Drawing.Font("Goudy Old Style", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSquareFottage.ForeColor = System.Drawing.Color.Sienna
        Me.lblSquareFottage.Location = New System.Drawing.Point(114, 131)
        Me.lblSquareFottage.Name = "lblSquareFottage"
        Me.lblSquareFottage.Size = New System.Drawing.Size(133, 23)
        Me.lblSquareFottage.TabIndex = 1
        Me.lblSquareFottage.Text = "Square Footage:"
        Me.lblSquareFottage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picDeck
        '
        Me.picDeck.Location = New System.Drawing.Point(449, 22)
        Me.picDeck.Name = "picDeck"
        Me.picDeck.Size = New System.Drawing.Size(339, 416)
        Me.picDeck.TabIndex = 2
        Me.picDeck.TabStop = False
        '
        'grpDeckType
        '
        Me.grpDeckType.BackColor = System.Drawing.Color.AliceBlue
        Me.grpDeckType.Controls.Add(Me.radComposite)
        Me.grpDeckType.Controls.Add(Me.radRedwood)
        Me.grpDeckType.Controls.Add(Me.radLumber)
        Me.grpDeckType.Font = New System.Drawing.Font("Goudy Old Style", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpDeckType.ForeColor = System.Drawing.Color.Sienna
        Me.grpDeckType.Location = New System.Drawing.Point(118, 197)
        Me.grpDeckType.Name = "grpDeckType"
        Me.grpDeckType.Size = New System.Drawing.Size(259, 135)
        Me.grpDeckType.TabIndex = 3
        Me.grpDeckType.TabStop = False
        Me.grpDeckType.Text = "DeckingType"
        '
        'radLumber
        '
        Me.radLumber.AutoSize = True
        Me.radLumber.Checked = True
        Me.radLumber.Location = New System.Drawing.Point(33, 33)
        Me.radLumber.Name = "radLumber"
        Me.radLumber.Size = New System.Drawing.Size(218, 27)
        Me.radLumber.TabIndex = 0
        Me.radLumber.TabStop = True
        Me.radLumber.Text = "Pressure-Treated Lumber"
        Me.radLumber.UseVisualStyleBackColor = True
        '
        'radRedwood
        '
        Me.radRedwood.AutoSize = True
        Me.radRedwood.Location = New System.Drawing.Point(33, 66)
        Me.radRedwood.Name = "radRedwood"
        Me.radRedwood.Size = New System.Drawing.Size(100, 27)
        Me.radRedwood.TabIndex = 1
        Me.radRedwood.Text = "Redwood"
        Me.radRedwood.UseVisualStyleBackColor = True
        '
        'radComposite
        '
        Me.radComposite.AutoSize = True
        Me.radComposite.Location = New System.Drawing.Point(33, 99)
        Me.radComposite.Name = "radComposite"
        Me.radComposite.Size = New System.Drawing.Size(111, 27)
        Me.radComposite.TabIndex = 2
        Me.radComposite.Text = "Composite"
        Me.radComposite.UseVisualStyleBackColor = True
        '
        'lblCostEstimateLead
        '
        Me.lblCostEstimateLead.AutoSize = True
        Me.lblCostEstimateLead.Font = New System.Drawing.Font("Goudy Old Style", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostEstimateLead.ForeColor = System.Drawing.Color.Sienna
        Me.lblCostEstimateLead.Location = New System.Drawing.Point(114, 351)
        Me.lblCostEstimateLead.Name = "lblCostEstimateLead"
        Me.lblCostEstimateLead.Size = New System.Drawing.Size(120, 23)
        Me.lblCostEstimateLead.TabIndex = 3
        Me.lblCostEstimateLead.Text = "Cost Estimate:"
        '
        'lblCostEstimate
        '
        Me.lblCostEstimate.AutoSize = True
        Me.lblCostEstimate.Font = New System.Drawing.Font("Goudy Old Style", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostEstimate.ForeColor = System.Drawing.Color.Sienna
        Me.lblCostEstimate.Location = New System.Drawing.Point(233, 351)
        Me.lblCostEstimate.Name = "lblCostEstimate"
        Me.lblCostEstimate.Size = New System.Drawing.Size(84, 23)
        Me.lblCostEstimate.TabIndex = 4
        Me.lblCostEstimate.Text = "$0000.00"
        '
        'btnCalculate
        '
        Me.btnCalculate.ForeColor = System.Drawing.Color.Sienna
        Me.btnCalculate.Location = New System.Drawing.Point(99, 398)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(86, 40)
        Me.btnCalculate.TabIndex = 5
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.ForeColor = System.Drawing.Color.Sienna
        Me.btnClear.Location = New System.Drawing.Point(258, 398)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(84, 40)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'txtSquareFootage
        '
        Me.txtSquareFootage.Location = New System.Drawing.Point(277, 135)
        Me.txtSquareFootage.Name = "txtSquareFootage"
        Me.txtSquareFootage.Size = New System.Drawing.Size(100, 20)
        Me.txtSquareFootage.TabIndex = 7
        Me.txtSquareFootage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'frmDeckingCostCalc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtSquareFootage)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.lblCostEstimate)
        Me.Controls.Add(Me.lblCostEstimateLead)
        Me.Controls.Add(Me.grpDeckType)
        Me.Controls.Add(Me.picDeck)
        Me.Controls.Add(Me.lblSquareFottage)
        Me.Controls.Add(Me.lblHeaderDeckingCost)
        Me.Name = "frmDeckingCostCalc"
        Me.Text = "Decking Cost Calculator"
        CType(Me.picDeck, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDeckType.ResumeLayout(False)
        Me.grpDeckType.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeaderDeckingCost As Label
    Friend WithEvents lblSquareFottage As Label
    Friend WithEvents picDeck As PictureBox
    Friend WithEvents grpDeckType As GroupBox
    Friend WithEvents radComposite As RadioButton
    Friend WithEvents radRedwood As RadioButton
    Friend WithEvents radLumber As RadioButton
    Friend WithEvents lblCostEstimateLead As Label
    Friend WithEvents lblCostEstimate As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents txtSquareFootage As TextBox
End Class
