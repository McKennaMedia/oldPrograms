<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBroadwayDiscounts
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
        Me.lblHeadingBroadwayDiscounts = New System.Windows.Forms.Label()
        Me.lblInputLead = New System.Windows.Forms.Label()
        Me.lblDisplayTotal = New System.Windows.Forms.Label()
        Me.txtInputGroupSize = New System.Windows.Forms.TextBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblHeadingBroadwayDiscounts
        '
        Me.lblHeadingBroadwayDiscounts.AutoSize = True
        Me.lblHeadingBroadwayDiscounts.Font = New System.Drawing.Font("Broadway", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingBroadwayDiscounts.Location = New System.Drawing.Point(31, 18)
        Me.lblHeadingBroadwayDiscounts.Name = "lblHeadingBroadwayDiscounts"
        Me.lblHeadingBroadwayDiscounts.Size = New System.Drawing.Size(610, 36)
        Me.lblHeadingBroadwayDiscounts.TabIndex = 0
        Me.lblHeadingBroadwayDiscounts.Text = "Broadway Ticket Group Discount"
        '
        'lblInputLead
        '
        Me.lblInputLead.AutoSize = True
        Me.lblInputLead.Font = New System.Drawing.Font("Calibri", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInputLead.Location = New System.Drawing.Point(91, 100)
        Me.lblInputLead.Name = "lblInputLead"
        Me.lblInputLead.Size = New System.Drawing.Size(369, 23)
        Me.lblInputLead.TabIndex = 1
        Me.lblInputLead.Text = "Please enter the amount of tickets you require:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblDisplayTotal
        '
        Me.lblDisplayTotal.AutoSize = True
        Me.lblDisplayTotal.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisplayTotal.Location = New System.Drawing.Point(215, 177)
        Me.lblDisplayTotal.Name = "lblDisplayTotal"
        Me.lblDisplayTotal.Size = New System.Drawing.Size(210, 19)
        Me.lblDisplayTotal.TabIndex = 2
        Me.lblDisplayTotal.Text = "Your Groups Total is: $8,888.88"
        '
        'txtInputGroupSize
        '
        Me.txtInputGroupSize.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInputGroupSize.Location = New System.Drawing.Point(490, 102)
        Me.txtInputGroupSize.Name = "txtInputGroupSize"
        Me.txtInputGroupSize.Size = New System.Drawing.Size(33, 22)
        Me.txtInputGroupSize.TabIndex = 3
        Me.txtInputGroupSize.Text = "XXX"
        Me.txtInputGroupSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnCalculate
        '
        Me.btnCalculate.BackColor = System.Drawing.Color.Thistle
        Me.btnCalculate.Location = New System.Drawing.Point(141, 244)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(109, 44)
        Me.btnCalculate.TabIndex = 4
        Me.btnCalculate.Text = "Calculate Cost"
        Me.btnCalculate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Thistle
        Me.btnClear.Location = New System.Drawing.Point(387, 244)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(109, 44)
        Me.btnClear.TabIndex = 5
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'frmBroadwayDiscounts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Plum
        Me.ClientSize = New System.Drawing.Size(641, 372)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.txtInputGroupSize)
        Me.Controls.Add(Me.lblDisplayTotal)
        Me.Controls.Add(Me.lblInputLead)
        Me.Controls.Add(Me.lblHeadingBroadwayDiscounts)
        Me.Name = "frmBroadwayDiscounts"
        Me.Text = "Broadway Ticket Group Discount"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeadingBroadwayDiscounts As Label
    Friend WithEvents lblInputLead As Label
    Friend WithEvents lblDisplayTotal As Label
    Friend WithEvents txtInputGroupSize As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
End Class
