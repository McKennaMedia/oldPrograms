<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBuildingPlanConversion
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
        Me.lblHeadingBuildingPlan = New System.Windows.Forms.Label()
        Me.lblInputLead = New System.Windows.Forms.Label()
        Me.lblDisplayConversion = New System.Windows.Forms.Label()
        Me.txtUserInput = New System.Windows.Forms.TextBox()
        Me.grpConversionBox = New System.Windows.Forms.GroupBox()
        Me.radMetricConversion = New System.Windows.Forms.RadioButton()
        Me.radImperialConversion = New System.Windows.Forms.RadioButton()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.grpConversionBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeadingBuildingPlan
        '
        Me.lblHeadingBuildingPlan.AutoSize = True
        Me.lblHeadingBuildingPlan.Font = New System.Drawing.Font("Centaur", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingBuildingPlan.Location = New System.Drawing.Point(136, 31)
        Me.lblHeadingBuildingPlan.Name = "lblHeadingBuildingPlan"
        Me.lblHeadingBuildingPlan.Size = New System.Drawing.Size(349, 36)
        Me.lblHeadingBuildingPlan.TabIndex = 0
        Me.lblHeadingBuildingPlan.Text = "Building Plans Conversion"
        '
        'lblInputLead
        '
        Me.lblInputLead.AutoSize = True
        Me.lblInputLead.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInputLead.Location = New System.Drawing.Point(101, 130)
        Me.lblInputLead.Name = "lblInputLead"
        Me.lblInputLead.Size = New System.Drawing.Size(248, 18)
        Me.lblInputLead.TabIndex = 1
        Me.lblInputLead.Text = "Enter Amount you wish to convert:"
        '
        'lblDisplayConversion
        '
        Me.lblDisplayConversion.AutoSize = True
        Me.lblDisplayConversion.Location = New System.Drawing.Point(101, 337)
        Me.lblDisplayConversion.Name = "lblDisplayConversion"
        Me.lblDisplayConversion.Size = New System.Drawing.Size(420, 13)
        Me.lblDisplayConversion.TabIndex = 3
        Me.lblDisplayConversion.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblDisplayConversion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtUserInput
        '
        Me.txtUserInput.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserInput.Location = New System.Drawing.Point(355, 125)
        Me.txtUserInput.Name = "txtUserInput"
        Me.txtUserInput.Size = New System.Drawing.Size(67, 26)
        Me.txtUserInput.TabIndex = 4
        Me.txtUserInput.Text = "888.888"
        Me.txtUserInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'grpConversionBox
        '
        Me.grpConversionBox.Controls.Add(Me.radMetricConversion)
        Me.grpConversionBox.Controls.Add(Me.radImperialConversion)
        Me.grpConversionBox.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpConversionBox.Location = New System.Drawing.Point(213, 180)
        Me.grpConversionBox.Name = "grpConversionBox"
        Me.grpConversionBox.Size = New System.Drawing.Size(195, 122)
        Me.grpConversionBox.TabIndex = 5
        Me.grpConversionBox.TabStop = False
        Me.grpConversionBox.Text = "Conversion Options"
        '
        'radMetricConversion
        '
        Me.radMetricConversion.AutoSize = True
        Me.radMetricConversion.Location = New System.Drawing.Point(6, 72)
        Me.radMetricConversion.Name = "radMetricConversion"
        Me.radMetricConversion.Size = New System.Drawing.Size(135, 22)
        Me.radMetricConversion.TabIndex = 1
        Me.radMetricConversion.TabStop = True
        Me.radMetricConversion.Text = "Metric (Meters)"
        Me.radMetricConversion.UseVisualStyleBackColor = True
        '
        'radImperialConversion
        '
        Me.radImperialConversion.AutoSize = True
        Me.radImperialConversion.Location = New System.Drawing.Point(6, 35)
        Me.radImperialConversion.Name = "radImperialConversion"
        Me.radImperialConversion.Size = New System.Drawing.Size(144, 22)
        Me.radImperialConversion.TabIndex = 0
        Me.radImperialConversion.TabStop = True
        Me.radImperialConversion.Text = "Imperial (Inches)"
        Me.radImperialConversion.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        Me.btnCalculate.BackColor = System.Drawing.Color.Bisque
        Me.btnCalculate.Location = New System.Drawing.Point(142, 403)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(99, 41)
        Me.btnCalculate.TabIndex = 2
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Bisque
        Me.btnClear.Location = New System.Drawing.Point(386, 403)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(99, 41)
        Me.btnClear.TabIndex = 3
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'frmBuildingPlanConversion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Bisque
        Me.ClientSize = New System.Drawing.Size(620, 502)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.grpConversionBox)
        Me.Controls.Add(Me.txtUserInput)
        Me.Controls.Add(Me.lblDisplayConversion)
        Me.Controls.Add(Me.lblInputLead)
        Me.Controls.Add(Me.lblHeadingBuildingPlan)
        Me.Name = "frmBuildingPlanConversion"
        Me.Text = "Building Plans Conversion"
        Me.grpConversionBox.ResumeLayout(False)
        Me.grpConversionBox.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeadingBuildingPlan As Label
    Friend WithEvents lblInputLead As Label
    Friend WithEvents lblDisplayConversion As Label
    Friend WithEvents txtUserInput As TextBox
    Friend WithEvents grpConversionBox As GroupBox
    Friend WithEvents radMetricConversion As RadioButton
    Friend WithEvents radImperialConversion As RadioButton
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
End Class
