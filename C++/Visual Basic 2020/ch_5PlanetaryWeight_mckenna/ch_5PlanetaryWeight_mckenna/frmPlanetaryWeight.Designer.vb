<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPlanetaryWeight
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
        Me.lblHeaderVenusOrMars = New System.Windows.Forms.Label()
        Me.lblEnterWeightLead = New System.Windows.Forms.Label()
        Me.lblDisplayWeight = New System.Windows.Forms.Label()
        Me.btnDisplay = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.grpConvertWeight = New System.Windows.Forms.GroupBox()
        Me.radMarsWeight = New System.Windows.Forms.RadioButton()
        Me.radVenusWeight = New System.Windows.Forms.RadioButton()
        Me.txtWeightInput = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.grpConvertWeight.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeaderVenusOrMars
        '
        Me.lblHeaderVenusOrMars.AutoSize = True
        Me.lblHeaderVenusOrMars.Font = New System.Drawing.Font("Centaur", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderVenusOrMars.Location = New System.Drawing.Point(454, 9)
        Me.lblHeaderVenusOrMars.Name = "lblHeaderVenusOrMars"
        Me.lblHeaderVenusOrMars.Size = New System.Drawing.Size(214, 36)
        Me.lblHeaderVenusOrMars.TabIndex = 0
        Me.lblHeaderVenusOrMars.Text = "Venus or Mars?"
        '
        'lblEnterWeightLead
        '
        Me.lblEnterWeightLead.AutoSize = True
        Me.lblEnterWeightLead.Font = New System.Drawing.Font("Centaur", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterWeightLead.Location = New System.Drawing.Point(450, 83)
        Me.lblEnterWeightLead.Name = "lblEnterWeightLead"
        Me.lblEnterWeightLead.Size = New System.Drawing.Size(112, 21)
        Me.lblEnterWeightLead.TabIndex = 1
        Me.lblEnterWeightLead.Text = "Enter Weight:"
        '
        'lblDisplayWeight
        '
        Me.lblDisplayWeight.AutoSize = True
        Me.lblDisplayWeight.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisplayWeight.Location = New System.Drawing.Point(367, 373)
        Me.lblDisplayWeight.Name = "lblDisplayWeight"
        Me.lblDisplayWeight.Size = New System.Drawing.Size(421, 26)
        Me.lblDisplayWeight.TabIndex = 2
        Me.lblDisplayWeight.Text = "Your weight on Venus in Kilograms is XXX.X. Your Weight on Venus in Pounds is XXX" &
    ".X" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblDisplayWeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnDisplay
        '
        Me.btnDisplay.BackColor = System.Drawing.Color.Gold
        Me.btnDisplay.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDisplay.Location = New System.Drawing.Point(451, 260)
        Me.btnDisplay.Name = "btnDisplay"
        Me.btnDisplay.Size = New System.Drawing.Size(94, 46)
        Me.btnDisplay.TabIndex = 3
        Me.btnDisplay.Text = "Display"
        Me.btnDisplay.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Gold
        Me.btnClear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnClear.Location = New System.Drawing.Point(583, 260)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(94, 46)
        Me.btnClear.TabIndex = 4
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'grpConvertWeight
        '
        Me.grpConvertWeight.BackColor = System.Drawing.Color.White
        Me.grpConvertWeight.Controls.Add(Me.radMarsWeight)
        Me.grpConvertWeight.Controls.Add(Me.radVenusWeight)
        Me.grpConvertWeight.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpConvertWeight.Location = New System.Drawing.Point(451, 133)
        Me.grpConvertWeight.Name = "grpConvertWeight"
        Me.grpConvertWeight.Size = New System.Drawing.Size(226, 104)
        Me.grpConvertWeight.TabIndex = 5
        Me.grpConvertWeight.TabStop = False
        Me.grpConvertWeight.Text = "Convert Weight"
        '
        'radMarsWeight
        '
        Me.radMarsWeight.AutoSize = True
        Me.radMarsWeight.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radMarsWeight.Location = New System.Drawing.Point(6, 61)
        Me.radMarsWeight.Name = "radMarsWeight"
        Me.radMarsWeight.Size = New System.Drawing.Size(173, 22)
        Me.radMarsWeight.TabIndex = 1
        Me.radMarsWeight.TabStop = True
        Me.radMarsWeight.Text = "Convert to Mars Weight"
        Me.radMarsWeight.UseVisualStyleBackColor = True
        '
        'radVenusWeight
        '
        Me.radVenusWeight.AutoSize = True
        Me.radVenusWeight.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radVenusWeight.Location = New System.Drawing.Point(6, 25)
        Me.radVenusWeight.Name = "radVenusWeight"
        Me.radVenusWeight.Size = New System.Drawing.Size(180, 22)
        Me.radVenusWeight.TabIndex = 0
        Me.radVenusWeight.TabStop = True
        Me.radVenusWeight.Text = "Convert to Venus Weight"
        Me.radVenusWeight.UseVisualStyleBackColor = True
        '
        'txtWeightInput
        '
        Me.txtWeightInput.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtWeightInput.Location = New System.Drawing.Point(599, 83)
        Me.txtWeightInput.Name = "txtWeightInput"
        Me.txtWeightInput.Size = New System.Drawing.Size(46, 22)
        Me.txtWeightInput.TabIndex = 0
        Me.txtWeightInput.Text = "XXX"
        Me.txtWeightInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ch_5PlanetaryWeight_mckenna.My.Resources.Resources.planets
        Me.PictureBox1.Location = New System.Drawing.Point(0, -1)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(351, 453)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 6
        Me.PictureBox1.TabStop = False
        '
        'frmPlanetaryWeight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gold
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtWeightInput)
        Me.Controls.Add(Me.grpConvertWeight)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDisplay)
        Me.Controls.Add(Me.lblDisplayWeight)
        Me.Controls.Add(Me.lblEnterWeightLead)
        Me.Controls.Add(Me.lblHeaderVenusOrMars)
        Me.Name = "frmPlanetaryWeight"
        Me.Text = "Planetary Weight"
        Me.grpConvertWeight.ResumeLayout(False)
        Me.grpConvertWeight.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeaderVenusOrMars As Label
    Friend WithEvents lblEnterWeightLead As Label
    Friend WithEvents lblDisplayWeight As Label
    Friend WithEvents btnDisplay As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents grpConvertWeight As GroupBox
    Friend WithEvents txtWeightInput As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents radMarsWeight As RadioButton
    Friend WithEvents radVenusWeight As RadioButton
End Class
