<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmComicConvention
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
        Me.lblHeaderComicConvention = New System.Windows.Forms.Label()
        Me.lblGroupSizeLead = New System.Windows.Forms.Label()
        Me.lblRegistrationCostLead = New System.Windows.Forms.Label()
        Me.lblRegistrationCost = New System.Windows.Forms.Label()
        Me.txtGroupSizeInput = New System.Windows.Forms.TextBox()
        Me.grpSelectBadgeType = New System.Windows.Forms.GroupBox()
        Me.radConvention = New System.Windows.Forms.RadioButton()
        Me.radConventionAutographs = New System.Windows.Forms.RadioButton()
        Me.radConventionSuperheroExperiance = New System.Windows.Forms.RadioButton()
        Me.btnCalculateCost = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.picSuperhero = New System.Windows.Forms.PictureBox()
        Me.grpSelectBadgeType.SuspendLayout()
        CType(Me.picSuperhero, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeaderComicConvention
        '
        Me.lblHeaderComicConvention.AutoSize = True
        Me.lblHeaderComicConvention.Font = New System.Drawing.Font("Comic Sans MS", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderComicConvention.ForeColor = System.Drawing.Color.Firebrick
        Me.lblHeaderComicConvention.Location = New System.Drawing.Point(48, 163)
        Me.lblHeaderComicConvention.Name = "lblHeaderComicConvention"
        Me.lblHeaderComicConvention.Size = New System.Drawing.Size(484, 45)
        Me.lblHeaderComicConvention.TabIndex = 0
        Me.lblHeaderComicConvention.Text = "Comic Convention Registration"
        '
        'lblGroupSizeLead
        '
        Me.lblGroupSizeLead.AutoSize = True
        Me.lblGroupSizeLead.Font = New System.Drawing.Font("Comic Sans MS", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGroupSizeLead.ForeColor = System.Drawing.Color.Firebrick
        Me.lblGroupSizeLead.Location = New System.Drawing.Point(189, 238)
        Me.lblGroupSizeLead.Name = "lblGroupSizeLead"
        Me.lblGroupSizeLead.Size = New System.Drawing.Size(114, 26)
        Me.lblGroupSizeLead.TabIndex = 1
        Me.lblGroupSizeLead.Text = "Group Size:"
        '
        'lblRegistrationCostLead
        '
        Me.lblRegistrationCostLead.AutoSize = True
        Me.lblRegistrationCostLead.Font = New System.Drawing.Font("Comic Sans MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegistrationCostLead.ForeColor = System.Drawing.Color.Firebrick
        Me.lblRegistrationCostLead.Location = New System.Drawing.Point(146, 424)
        Me.lblRegistrationCostLead.Name = "lblRegistrationCostLead"
        Me.lblRegistrationCostLead.Size = New System.Drawing.Size(142, 23)
        Me.lblRegistrationCostLead.TabIndex = 2
        Me.lblRegistrationCostLead.Text = "Registration Cost:"
        '
        'lblRegistrationCost
        '
        Me.lblRegistrationCost.AutoSize = True
        Me.lblRegistrationCost.Font = New System.Drawing.Font("Comic Sans MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegistrationCost.ForeColor = System.Drawing.Color.Firebrick
        Me.lblRegistrationCost.Location = New System.Drawing.Point(305, 424)
        Me.lblRegistrationCost.Name = "lblRegistrationCost"
        Me.lblRegistrationCost.Size = New System.Drawing.Size(85, 23)
        Me.lblRegistrationCost.TabIndex = 3
        Me.lblRegistrationCost.Text = "$8888.88"
        '
        'txtGroupSizeInput
        '
        Me.txtGroupSizeInput.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGroupSizeInput.ForeColor = System.Drawing.Color.Firebrick
        Me.txtGroupSizeInput.Location = New System.Drawing.Point(319, 236)
        Me.txtGroupSizeInput.Name = "txtGroupSizeInput"
        Me.txtGroupSizeInput.Size = New System.Drawing.Size(38, 29)
        Me.txtGroupSizeInput.TabIndex = 4
        Me.txtGroupSizeInput.Text = "88"
        Me.txtGroupSizeInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'grpSelectBadgeType
        '
        Me.grpSelectBadgeType.BackColor = System.Drawing.Color.Aqua
        Me.grpSelectBadgeType.Controls.Add(Me.radConvention)
        Me.grpSelectBadgeType.Controls.Add(Me.radConventionAutographs)
        Me.grpSelectBadgeType.Controls.Add(Me.radConventionSuperheroExperiance)
        Me.grpSelectBadgeType.Font = New System.Drawing.Font("Comic Sans MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpSelectBadgeType.Location = New System.Drawing.Point(144, 288)
        Me.grpSelectBadgeType.Name = "grpSelectBadgeType"
        Me.grpSelectBadgeType.Size = New System.Drawing.Size(292, 120)
        Me.grpSelectBadgeType.TabIndex = 5
        Me.grpSelectBadgeType.TabStop = False
        Me.grpSelectBadgeType.Text = "Select Badge Type:"
        '
        'radConvention
        '
        Me.radConvention.AutoSize = True
        Me.radConvention.Font = New System.Drawing.Font("Comic Sans MS", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radConvention.Location = New System.Drawing.Point(6, 89)
        Me.radConvention.Name = "radConvention"
        Me.radConvention.Size = New System.Drawing.Size(103, 25)
        Me.radConvention.TabIndex = 8
        Me.radConvention.TabStop = True
        Me.radConvention.Text = "Convention"
        Me.radConvention.UseVisualStyleBackColor = True
        '
        'radConventionAutographs
        '
        Me.radConventionAutographs.AutoSize = True
        Me.radConventionAutographs.Font = New System.Drawing.Font("Comic Sans MS", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radConventionAutographs.Location = New System.Drawing.Point(6, 60)
        Me.radConventionAutographs.Name = "radConventionAutographs"
        Me.radConventionAutographs.Size = New System.Drawing.Size(207, 25)
        Me.radConventionAutographs.TabIndex = 7
        Me.radConventionAutographs.TabStop = True
        Me.radConventionAutographs.Text = "Convention + Autographs"
        Me.radConventionAutographs.UseVisualStyleBackColor = True
        '
        'radConventionSuperheroExperiance
        '
        Me.radConventionSuperheroExperiance.AutoSize = True
        Me.radConventionSuperheroExperiance.Font = New System.Drawing.Font("Comic Sans MS", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radConventionSuperheroExperiance.Location = New System.Drawing.Point(6, 29)
        Me.radConventionSuperheroExperiance.Name = "radConventionSuperheroExperiance"
        Me.radConventionSuperheroExperiance.Size = New System.Drawing.Size(283, 25)
        Me.radConventionSuperheroExperiance.TabIndex = 6
        Me.radConventionSuperheroExperiance.TabStop = True
        Me.radConventionSuperheroExperiance.Text = "Convention + Superhero Experience"
        Me.radConventionSuperheroExperiance.UseVisualStyleBackColor = True
        '
        'btnCalculateCost
        '
        Me.btnCalculateCost.BackColor = System.Drawing.Color.Aqua
        Me.btnCalculateCost.Location = New System.Drawing.Point(144, 479)
        Me.btnCalculateCost.Name = "btnCalculateCost"
        Me.btnCalculateCost.Size = New System.Drawing.Size(97, 38)
        Me.btnCalculateCost.TabIndex = 0
        Me.btnCalculateCost.Text = "Calculate"
        Me.btnCalculateCost.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Aqua
        Me.btnClear.Location = New System.Drawing.Point(339, 479)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(97, 38)
        Me.btnClear.TabIndex = 1
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'picSuperhero
        '
        Me.picSuperhero.Image = Global.ch_5ComicConvention_Mckenna.My.Resources.Resources.ch_5Superhero
        Me.picSuperhero.Location = New System.Drawing.Point(0, 0)
        Me.picSuperhero.Name = "picSuperhero"
        Me.picSuperhero.Size = New System.Drawing.Size(581, 160)
        Me.picSuperhero.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picSuperhero.TabIndex = 9
        Me.picSuperhero.TabStop = False
        '
        'frmComicConvention
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(580, 529)
        Me.Controls.Add(Me.picSuperhero)
        Me.Controls.Add(Me.btnCalculateCost)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.grpSelectBadgeType)
        Me.Controls.Add(Me.txtGroupSizeInput)
        Me.Controls.Add(Me.lblRegistrationCost)
        Me.Controls.Add(Me.lblRegistrationCostLead)
        Me.Controls.Add(Me.lblGroupSizeLead)
        Me.Controls.Add(Me.lblHeaderComicConvention)
        Me.ForeColor = System.Drawing.Color.Firebrick
        Me.Name = "frmComicConvention"
        Me.Text = "Comic Convention Registration"
        Me.grpSelectBadgeType.ResumeLayout(False)
        Me.grpSelectBadgeType.PerformLayout()
        CType(Me.picSuperhero, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeaderComicConvention As Label
    Friend WithEvents lblGroupSizeLead As Label
    Friend WithEvents lblRegistrationCostLead As Label
    Friend WithEvents lblRegistrationCost As Label
    Friend WithEvents txtGroupSizeInput As TextBox
    Friend WithEvents grpSelectBadgeType As GroupBox
    Friend WithEvents radConvention As RadioButton
    Friend WithEvents radConventionAutographs As RadioButton
    Friend WithEvents radConventionSuperheroExperiance As RadioButton
    Friend WithEvents btnCalculateCost As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents picSuperhero As PictureBox
End Class
