<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPartyPlatter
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
        Me.lblHeaderPartyPlatter = New System.Windows.Forms.Label()
        Me.lblLoyaltyPointsLead = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.lblDescriptionLoyaltyPoints = New System.Windows.Forms.Label()
        Me.grpPartyPlatters = New System.Windows.Forms.GroupBox()
        Me.radMeatCheesePlatter = New System.Windows.Forms.RadioButton()
        Me.radTrifectaPlatter = New System.Windows.Forms.RadioButton()
        Me.radVeggiePlatter = New System.Windows.Forms.RadioButton()
        Me.radCheesePlatter = New System.Windows.Forms.RadioButton()
        Me.radMeatPlatter = New System.Windows.Forms.RadioButton()
        Me.grpPaymentOptions = New System.Windows.Forms.GroupBox()
        Me.radPrepay = New System.Windows.Forms.RadioButton()
        Me.radPickup = New System.Windows.Forms.RadioButton()
        Me.txtLoyaltyPoints = New System.Windows.Forms.TextBox()
        Me.btnDisplayTotal = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblTotalCostLead = New System.Windows.Forms.Label()
        Me.grpPartyPlatters.SuspendLayout()
        Me.grpPaymentOptions.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeaderPartyPlatter
        '
        Me.lblHeaderPartyPlatter.AutoSize = True
        Me.lblHeaderPartyPlatter.Font = New System.Drawing.Font("Century", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeaderPartyPlatter.Location = New System.Drawing.Point(141, 22)
        Me.lblHeaderPartyPlatter.Name = "lblHeaderPartyPlatter"
        Me.lblHeaderPartyPlatter.Size = New System.Drawing.Size(275, 41)
        Me.lblHeaderPartyPlatter.TabIndex = 0
        Me.lblHeaderPartyPlatter.Text = "Party Platters!"
        '
        'lblLoyaltyPointsLead
        '
        Me.lblLoyaltyPointsLead.AutoSize = True
        Me.lblLoyaltyPointsLead.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoyaltyPointsLead.Location = New System.Drawing.Point(261, 255)
        Me.lblLoyaltyPointsLead.Name = "lblLoyaltyPointsLead"
        Me.lblLoyaltyPointsLead.Size = New System.Drawing.Size(248, 20)
        Me.lblLoyaltyPointsLead.TabIndex = 1
        Me.lblLoyaltyPointsLead.Text = "Enter Your Loyalty Points Here:"
        '
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.Location = New System.Drawing.Point(521, 307)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(67, 20)
        Me.lblTotalCost.TabIndex = 2
        Me.lblTotalCost.Text = "$888.88"
        '
        'lblDescriptionLoyaltyPoints
        '
        Me.lblDescriptionLoyaltyPoints.AutoSize = True
        Me.lblDescriptionLoyaltyPoints.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescriptionLoyaltyPoints.Location = New System.Drawing.Point(379, 102)
        Me.lblDescriptionLoyaltyPoints.Name = "lblDescriptionLoyaltyPoints"
        Me.lblDescriptionLoyaltyPoints.Size = New System.Drawing.Size(237, 120)
        Me.lblDescriptionLoyaltyPoints.TabIndex = 3
        Me.lblDescriptionLoyaltyPoints.Text = "Loyalty is top priority for us, you " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "can enter your loyalty points for " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "a 5% di" &
    "scount towards your next" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Party Platter.For every 10 points" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "you get 5% off up t" &
    "o 190 points" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "per order!" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'grpPartyPlatters
        '
        Me.grpPartyPlatters.Controls.Add(Me.radMeatCheesePlatter)
        Me.grpPartyPlatters.Controls.Add(Me.radTrifectaPlatter)
        Me.grpPartyPlatters.Controls.Add(Me.radVeggiePlatter)
        Me.grpPartyPlatters.Controls.Add(Me.radCheesePlatter)
        Me.grpPartyPlatters.Controls.Add(Me.radMeatPlatter)
        Me.grpPartyPlatters.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPartyPlatters.Location = New System.Drawing.Point(38, 85)
        Me.grpPartyPlatters.Name = "grpPartyPlatters"
        Me.grpPartyPlatters.Size = New System.Drawing.Size(306, 153)
        Me.grpPartyPlatters.TabIndex = 6
        Me.grpPartyPlatters.TabStop = False
        Me.grpPartyPlatters.Text = "Party Platter Selection:"
        '
        'radMeatCheesePlatter
        '
        Me.radMeatCheesePlatter.AutoSize = True
        Me.radMeatCheesePlatter.Location = New System.Drawing.Point(6, 100)
        Me.radMeatCheesePlatter.Name = "radMeatCheesePlatter"
        Me.radMeatCheesePlatter.Size = New System.Drawing.Size(298, 24)
        Me.radMeatCheesePlatter.TabIndex = 13
        Me.radMeatCheesePlatter.TabStop = True
        Me.radMeatCheesePlatter.Text = "Meat and Cheese Platter: $19.99"
        Me.radMeatCheesePlatter.UseVisualStyleBackColor = True
        '
        'radTrifectaPlatter
        '
        Me.radTrifectaPlatter.AutoSize = True
        Me.radTrifectaPlatter.Location = New System.Drawing.Point(6, 124)
        Me.radTrifectaPlatter.Name = "radTrifectaPlatter"
        Me.radTrifectaPlatter.Size = New System.Drawing.Size(222, 24)
        Me.radTrifectaPlatter.TabIndex = 12
        Me.radTrifectaPlatter.TabStop = True
        Me.radTrifectaPlatter.Text = "Trifecta Platter: $29.99"
        Me.radTrifectaPlatter.UseVisualStyleBackColor = True
        '
        'radVeggiePlatter
        '
        Me.radVeggiePlatter.AutoSize = True
        Me.radVeggiePlatter.Location = New System.Drawing.Point(6, 31)
        Me.radVeggiePlatter.Name = "radVeggiePlatter"
        Me.radVeggiePlatter.Size = New System.Drawing.Size(203, 24)
        Me.radVeggiePlatter.TabIndex = 11
        Me.radVeggiePlatter.TabStop = True
        Me.radVeggiePlatter.Text = "Veggie Platter: $7.99"
        Me.radVeggiePlatter.UseVisualStyleBackColor = True
        '
        'radCheesePlatter
        '
        Me.radCheesePlatter.AutoSize = True
        Me.radCheesePlatter.Location = New System.Drawing.Point(6, 54)
        Me.radCheesePlatter.Name = "radCheesePlatter"
        Me.radCheesePlatter.Size = New System.Drawing.Size(205, 24)
        Me.radCheesePlatter.TabIndex = 10
        Me.radCheesePlatter.TabStop = True
        Me.radCheesePlatter.Text = "Cheese Platter: $9.99"
        Me.radCheesePlatter.UseVisualStyleBackColor = True
        '
        'radMeatPlatter
        '
        Me.radMeatPlatter.AutoSize = True
        Me.radMeatPlatter.Location = New System.Drawing.Point(6, 77)
        Me.radMeatPlatter.Name = "radMeatPlatter"
        Me.radMeatPlatter.Size = New System.Drawing.Size(198, 24)
        Me.radMeatPlatter.TabIndex = 9
        Me.radMeatPlatter.TabStop = True
        Me.radMeatPlatter.Text = "Meat Platter: $12.99"
        Me.radMeatPlatter.UseVisualStyleBackColor = True
        '
        'grpPaymentOptions
        '
        Me.grpPaymentOptions.Controls.Add(Me.radPrepay)
        Me.grpPaymentOptions.Controls.Add(Me.radPickup)
        Me.grpPaymentOptions.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPaymentOptions.Location = New System.Drawing.Point(44, 244)
        Me.grpPaymentOptions.Name = "grpPaymentOptions"
        Me.grpPaymentOptions.Size = New System.Drawing.Size(187, 101)
        Me.grpPaymentOptions.TabIndex = 0
        Me.grpPaymentOptions.TabStop = False
        Me.grpPaymentOptions.Text = "Payment Options:"
        '
        'radPrepay
        '
        Me.radPrepay.AutoSize = True
        Me.radPrepay.Location = New System.Drawing.Point(6, 63)
        Me.radPrepay.Name = "radPrepay"
        Me.radPrepay.Size = New System.Drawing.Size(94, 24)
        Me.radPrepay.TabIndex = 1
        Me.radPrepay.TabStop = True
        Me.radPrepay.Text = "Pre-Pay"
        Me.radPrepay.UseVisualStyleBackColor = True
        '
        'radPickup
        '
        Me.radPickup.AutoSize = True
        Me.radPickup.Location = New System.Drawing.Point(6, 31)
        Me.radPickup.Name = "radPickup"
        Me.radPickup.Size = New System.Drawing.Size(176, 24)
        Me.radPickup.TabIndex = 0
        Me.radPickup.TabStop = True
        Me.radPickup.Text = "Pay Upon Pick-up"
        Me.radPickup.UseVisualStyleBackColor = True
        '
        'txtLoyaltyPoints
        '
        Me.txtLoyaltyPoints.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoyaltyPoints.Location = New System.Drawing.Point(525, 252)
        Me.txtLoyaltyPoints.Name = "txtLoyaltyPoints"
        Me.txtLoyaltyPoints.Size = New System.Drawing.Size(36, 26)
        Me.txtLoyaltyPoints.TabIndex = 0
        Me.txtLoyaltyPoints.Text = "888"
        Me.txtLoyaltyPoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnDisplayTotal
        '
        Me.btnDisplayTotal.BackColor = System.Drawing.Color.Coral
        Me.btnDisplayTotal.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDisplayTotal.Location = New System.Drawing.Point(265, 357)
        Me.btnDisplayTotal.Name = "btnDisplayTotal"
        Me.btnDisplayTotal.Size = New System.Drawing.Size(124, 49)
        Me.btnDisplayTotal.TabIndex = 7
        Me.btnDisplayTotal.Text = "Display Total"
        Me.btnDisplayTotal.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Coral
        Me.btnClear.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(492, 357)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(124, 49)
        Me.btnClear.TabIndex = 8
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'lblTotalCostLead
        '
        Me.lblTotalCostLead.AutoSize = True
        Me.lblTotalCostLead.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCostLead.Location = New System.Drawing.Point(401, 307)
        Me.lblTotalCostLead.Name = "lblTotalCostLead"
        Me.lblTotalCostLead.Size = New System.Drawing.Size(108, 20)
        Me.lblTotalCostLead.TabIndex = 9
        Me.lblTotalCostLead.Text = "Your Total is:"
        '
        'frmPartyPlatter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSalmon
        Me.ClientSize = New System.Drawing.Size(661, 458)
        Me.Controls.Add(Me.lblTotalCostLead)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDisplayTotal)
        Me.Controls.Add(Me.txtLoyaltyPoints)
        Me.Controls.Add(Me.grpPaymentOptions)
        Me.Controls.Add(Me.grpPartyPlatters)
        Me.Controls.Add(Me.lblDescriptionLoyaltyPoints)
        Me.Controls.Add(Me.lblTotalCost)
        Me.Controls.Add(Me.lblLoyaltyPointsLead)
        Me.Controls.Add(Me.lblHeaderPartyPlatter)
        Me.Name = "frmPartyPlatter"
        Me.Text = "Party Platters"
        Me.grpPartyPlatters.ResumeLayout(False)
        Me.grpPartyPlatters.PerformLayout()
        Me.grpPaymentOptions.ResumeLayout(False)
        Me.grpPaymentOptions.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeaderPartyPlatter As Label
    Friend WithEvents lblLoyaltyPointsLead As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents lblDescriptionLoyaltyPoints As Label
    Friend WithEvents grpPartyPlatters As GroupBox
    Friend WithEvents radMeatCheesePlatter As RadioButton
    Friend WithEvents radTrifectaPlatter As RadioButton
    Friend WithEvents radVeggiePlatter As RadioButton
    Friend WithEvents radCheesePlatter As RadioButton
    Friend WithEvents radMeatPlatter As RadioButton
    Friend WithEvents grpPaymentOptions As GroupBox
    Friend WithEvents radPrepay As RadioButton
    Friend WithEvents radPickup As RadioButton
    Friend WithEvents txtLoyaltyPoints As TextBox
    Friend WithEvents btnDisplayTotal As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lblTotalCostLead As Label
End Class
