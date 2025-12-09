<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLondonTubeTickets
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
        Me.lblHeaderLondonTubeTickets = New System.Windows.Forms.Label()
        Me.lblTicketInputLead = New System.Windows.Forms.Label()
        Me.lblTotalCostLead = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.txtTicketInput = New System.Windows.Forms.TextBox()
        Me.grpZones = New System.Windows.Forms.GroupBox()
        Me.radZones1_6 = New System.Windows.Forms.RadioButton()
        Me.radZones1_5 = New System.Windows.Forms.RadioButton()
        Me.radZone1_3 = New System.Windows.Forms.RadioButton()
        Me.btnCalculateTotal = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.grpZones.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeaderLondonTubeTickets
        '
        Me.lblHeaderLondonTubeTickets.AutoSize = True
        Me.lblHeaderLondonTubeTickets.BackColor = System.Drawing.Color.Linen
        Me.lblHeaderLondonTubeTickets.Font = New System.Drawing.Font("Centaur", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderLondonTubeTickets.ForeColor = System.Drawing.Color.Sienna
        Me.lblHeaderLondonTubeTickets.Location = New System.Drawing.Point(157, 18)
        Me.lblHeaderLondonTubeTickets.Name = "lblHeaderLondonTubeTickets"
        Me.lblHeaderLondonTubeTickets.Size = New System.Drawing.Size(293, 36)
        Me.lblHeaderLondonTubeTickets.TabIndex = 0
        Me.lblHeaderLondonTubeTickets.Text = "London Tube Tickets"
        '
        'lblTicketInputLead
        '
        Me.lblTicketInputLead.AutoSize = True
        Me.lblTicketInputLead.BackColor = System.Drawing.Color.Linen
        Me.lblTicketInputLead.Font = New System.Drawing.Font("Centaur", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketInputLead.ForeColor = System.Drawing.Color.Sienna
        Me.lblTicketInputLead.Location = New System.Drawing.Point(194, 114)
        Me.lblTicketInputLead.Name = "lblTicketInputLead"
        Me.lblTicketInputLead.Size = New System.Drawing.Size(195, 21)
        Me.lblTicketInputLead.TabIndex = 1
        Me.lblTicketInputLead.Text = "Enter Number of Tickets:"
        '
        'lblTotalCostLead
        '
        Me.lblTotalCostLead.AutoSize = True
        Me.lblTotalCostLead.BackColor = System.Drawing.Color.Linen
        Me.lblTotalCostLead.Font = New System.Drawing.Font("Centaur", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCostLead.ForeColor = System.Drawing.Color.Sienna
        Me.lblTotalCostLead.Location = New System.Drawing.Point(131, 296)
        Me.lblTotalCostLead.Name = "lblTotalCostLead"
        Me.lblTotalCostLead.Size = New System.Drawing.Size(377, 21)
        Me.lblTotalCostLead.TabIndex = 2
        Me.lblTotalCostLead.Text = "Your Total Cost for Your Fare in U.S. Currency is:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.BackColor = System.Drawing.Color.Linen
        Me.lblTotalCost.Font = New System.Drawing.Font("Centaur", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.ForeColor = System.Drawing.Color.Sienna
        Me.lblTotalCost.Location = New System.Drawing.Point(285, 335)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(68, 21)
        Me.lblTotalCost.TabIndex = 3
        Me.lblTotalCost.Text = "$888.88"
        '
        'txtTicketInput
        '
        Me.txtTicketInput.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTicketInput.Location = New System.Drawing.Point(408, 111)
        Me.txtTicketInput.Name = "txtTicketInput"
        Me.txtTicketInput.Size = New System.Drawing.Size(42, 26)
        Me.txtTicketInput.TabIndex = 4
        Me.txtTicketInput.Text = "888"
        Me.txtTicketInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'grpZones
        '
        Me.grpZones.BackColor = System.Drawing.Color.Bisque
        Me.grpZones.Controls.Add(Me.radZones1_6)
        Me.grpZones.Controls.Add(Me.radZones1_5)
        Me.grpZones.Controls.Add(Me.radZone1_3)
        Me.grpZones.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpZones.Location = New System.Drawing.Point(244, 153)
        Me.grpZones.Name = "grpZones"
        Me.grpZones.Size = New System.Drawing.Size(151, 116)
        Me.grpZones.TabIndex = 5
        Me.grpZones.TabStop = False
        Me.grpZones.Text = "Select A Zone:"
        '
        'radZones1_6
        '
        Me.radZones1_6.AutoSize = True
        Me.radZones1_6.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radZones1_6.Location = New System.Drawing.Point(6, 81)
        Me.radZones1_6.Name = "radZones1_6"
        Me.radZones1_6.Size = New System.Drawing.Size(128, 22)
        Me.radZones1_6.TabIndex = 2
        Me.radZones1_6.TabStop = True
        Me.radZones1_6.Text = "Zones 1-6: £6.00"
        Me.radZones1_6.UseVisualStyleBackColor = True
        '
        'radZones1_5
        '
        Me.radZones1_5.AutoSize = True
        Me.radZones1_5.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radZones1_5.Location = New System.Drawing.Point(6, 53)
        Me.radZones1_5.Name = "radZones1_5"
        Me.radZones1_5.Size = New System.Drawing.Size(128, 22)
        Me.radZones1_5.TabIndex = 1
        Me.radZones1_5.TabStop = True
        Me.radZones1_5.Text = "Zones 1-5: £5.90"
        Me.radZones1_5.UseVisualStyleBackColor = True
        '
        'radZone1_3
        '
        Me.radZone1_3.AutoSize = True
        Me.radZone1_3.Font = New System.Drawing.Font("Centaur", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radZone1_3.Location = New System.Drawing.Point(6, 25)
        Me.radZone1_3.Name = "radZone1_3"
        Me.radZone1_3.Size = New System.Drawing.Size(124, 22)
        Me.radZone1_3.TabIndex = 0
        Me.radZone1_3.TabStop = True
        Me.radZone1_3.Text = "Zone 1-3: £4.90"
        Me.radZone1_3.UseVisualStyleBackColor = True
        '
        'btnCalculateTotal
        '
        Me.btnCalculateTotal.BackColor = System.Drawing.Color.Bisque
        Me.btnCalculateTotal.Location = New System.Drawing.Point(163, 393)
        Me.btnCalculateTotal.Name = "btnCalculateTotal"
        Me.btnCalculateTotal.Size = New System.Drawing.Size(102, 44)
        Me.btnCalculateTotal.TabIndex = 0
        Me.btnCalculateTotal.Text = "Calculate"
        Me.btnCalculateTotal.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Bisque
        Me.btnClear.Location = New System.Drawing.Point(348, 393)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(102, 44)
        Me.btnClear.TabIndex = 1
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'frmLondonTubeTickets
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Linen
        Me.ClientSize = New System.Drawing.Size(638, 473)
        Me.Controls.Add(Me.btnCalculateTotal)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.grpZones)
        Me.Controls.Add(Me.txtTicketInput)
        Me.Controls.Add(Me.lblTotalCost)
        Me.Controls.Add(Me.lblTotalCostLead)
        Me.Controls.Add(Me.lblTicketInputLead)
        Me.Controls.Add(Me.lblHeaderLondonTubeTickets)
        Me.Name = "frmLondonTubeTickets"
        Me.Text = "London Tube Tickets"
        Me.grpZones.ResumeLayout(False)
        Me.grpZones.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeaderLondonTubeTickets As Label
    Friend WithEvents lblTicketInputLead As Label
    Friend WithEvents lblTotalCostLead As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents txtTicketInput As TextBox
    Friend WithEvents grpZones As GroupBox
    Friend WithEvents radZones1_6 As RadioButton
    Friend WithEvents radZones1_5 As RadioButton
    Friend WithEvents radZone1_3 As RadioButton
    Friend WithEvents btnCalculateTotal As Button
    Friend WithEvents btnClear As Button
End Class
