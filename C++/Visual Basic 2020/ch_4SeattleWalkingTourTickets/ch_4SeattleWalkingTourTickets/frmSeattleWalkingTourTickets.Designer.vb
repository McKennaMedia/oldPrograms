<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSeattleWalkingTour
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.picSeattleTour = New System.Windows.Forms.PictureBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDisplayCost = New System.Windows.Forms.Button()
        Me.txtUserInput = New System.Windows.Forms.TextBox()
        Me.lblTotalTicketCostDisplayed = New System.Windows.Forms.Label()
        Me.lblTotalTicketCost = New System.Windows.Forms.Label()
        Me.lblTicketAmount = New System.Windows.Forms.Label()
        Me.lblCostPerTicketHeading = New System.Windows.Forms.Label()
        Me.lblHeading = New System.Windows.Forms.Label()
        CType(Me.picSeattleTour, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picSeattleTour
        '
        Me.picSeattleTour.Image = Global.ch_4SeattleWalkingTourTickets.My.Resources.Resources.seattlewalkingtour
        Me.picSeattleTour.Location = New System.Drawing.Point(459, 12)
        Me.picSeattleTour.Name = "picSeattleTour"
        Me.picSeattleTour.Size = New System.Drawing.Size(361, 426)
        Me.picSeattleTour.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picSeattleTour.TabIndex = 19
        Me.picSeattleTour.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.Black
        Me.btnExit.Location = New System.Drawing.Point(342, 331)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(78, 44)
        Me.btnExit.TabIndex = 18
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.Black
        Me.btnClear.Location = New System.Drawing.Point(194, 331)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(78, 44)
        Me.btnClear.TabIndex = 17
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnDisplayCost
        '
        Me.btnDisplayCost.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDisplayCost.ForeColor = System.Drawing.Color.Black
        Me.btnDisplayCost.Location = New System.Drawing.Point(51, 331)
        Me.btnDisplayCost.Name = "btnDisplayCost"
        Me.btnDisplayCost.Size = New System.Drawing.Size(78, 44)
        Me.btnDisplayCost.TabIndex = 16
        Me.btnDisplayCost.Text = "Display Cost"
        Me.btnDisplayCost.UseVisualStyleBackColor = True
        '
        'txtUserInput
        '
        Me.txtUserInput.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserInput.Location = New System.Drawing.Point(342, 174)
        Me.txtUserInput.Name = "txtUserInput"
        Me.txtUserInput.Size = New System.Drawing.Size(41, 26)
        Me.txtUserInput.TabIndex = 15
        Me.txtUserInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblTotalTicketCostDisplayed
        '
        Me.lblTotalTicketCostDisplayed.AutoSize = True
        Me.lblTotalTicketCostDisplayed.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalTicketCostDisplayed.ForeColor = System.Drawing.Color.White
        Me.lblTotalTicketCostDisplayed.Location = New System.Drawing.Point(338, 229)
        Me.lblTotalTicketCostDisplayed.Name = "lblTotalTicketCostDisplayed"
        Me.lblTotalTicketCostDisplayed.Size = New System.Drawing.Size(58, 20)
        Me.lblTotalTicketCostDisplayed.TabIndex = 14
        Me.lblTotalTicketCostDisplayed.Text = "$88.88"
        '
        'lblTotalTicketCost
        '
        Me.lblTotalTicketCost.AutoSize = True
        Me.lblTotalTicketCost.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalTicketCost.ForeColor = System.Drawing.Color.White
        Me.lblTotalTicketCost.Location = New System.Drawing.Point(47, 226)
        Me.lblTotalTicketCost.Name = "lblTotalTicketCost"
        Me.lblTotalTicketCost.Size = New System.Drawing.Size(182, 24)
        Me.lblTotalTicketCost.TabIndex = 13
        Me.lblTotalTicketCost.Text = "Total Cost of Tickets:"
        '
        'lblTicketAmount
        '
        Me.lblTicketAmount.AutoSize = True
        Me.lblTicketAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketAmount.ForeColor = System.Drawing.Color.White
        Me.lblTicketAmount.Location = New System.Drawing.Point(47, 174)
        Me.lblTicketAmount.Name = "lblTicketAmount"
        Me.lblTicketAmount.Size = New System.Drawing.Size(249, 24)
        Me.lblTicketAmount.TabIndex = 12
        Me.lblTicketAmount.Text = "Enter the Number of Tickets:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblCostPerTicketHeading
        '
        Me.lblCostPerTicketHeading.AutoSize = True
        Me.lblCostPerTicketHeading.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostPerTicketHeading.ForeColor = System.Drawing.Color.White
        Me.lblCostPerTicketHeading.Location = New System.Drawing.Point(129, 73)
        Me.lblCostPerTicketHeading.Name = "lblCostPerTicketHeading"
        Me.lblCostPerTicketHeading.Size = New System.Drawing.Size(176, 25)
        Me.lblCostPerTicketHeading.TabIndex = 11
        Me.lblCostPerTicketHeading.Text = "$X.XX per Ticket"
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Century Gothic", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.ForeColor = System.Drawing.Color.White
        Me.lblHeading.Location = New System.Drawing.Point(12, 12)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(441, 38)
        Me.lblHeading.TabIndex = 10
        Me.lblHeading.Text = "Seattle Walking Tour Tickets"
        '
        'frmSeattleWalkingTour
        '
        Me.AcceptButton = Me.btnDisplayCost
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(832, 450)
        Me.Controls.Add(Me.picSeattleTour)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDisplayCost)
        Me.Controls.Add(Me.txtUserInput)
        Me.Controls.Add(Me.lblTotalTicketCostDisplayed)
        Me.Controls.Add(Me.lblTotalTicketCost)
        Me.Controls.Add(Me.lblTicketAmount)
        Me.Controls.Add(Me.lblCostPerTicketHeading)
        Me.Controls.Add(Me.lblHeading)
        Me.Name = "frmSeattleWalkingTour"
        Me.Text = "Form1"
        CType(Me.picSeattleTour, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picSeattleTour As PictureBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDisplayCost As Button
    Friend WithEvents txtUserInput As TextBox
    Friend WithEvents lblTotalTicketCostDisplayed As Label
    Friend WithEvents lblTotalTicketCost As Label
    Friend WithEvents lblTicketAmount As Label
    Friend WithEvents lblCostPerTicketHeading As Label
    Friend WithEvents lblHeading As Label
End Class
