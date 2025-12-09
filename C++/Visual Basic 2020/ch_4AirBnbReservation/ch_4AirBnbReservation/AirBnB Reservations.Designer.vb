<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrlandoAirBnb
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
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.lblCostPerNight = New System.Windows.Forms.Label()
        Me.lblNumbersOfNights = New System.Windows.Forms.Label()
        Me.lblCostToStay = New System.Windows.Forms.Label()
        Me.lblTotalCostDisplayed = New System.Windows.Forms.Label()
        Me.txtNumberOfNights = New System.Windows.Forms.TextBox()
        Me.picAirBnb = New System.Windows.Forms.PictureBox()
        Me.btnDisplayCost = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        CType(Me.picAirBnb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Font = New System.Drawing.Font("Cooper Black", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.Location = New System.Drawing.Point(517, 49)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(305, 40)
        Me.lblHeader.TabIndex = 0
        Me.lblHeader.Text = "Orlando AirBnB"
        '
        'lblCostPerNight
        '
        Me.lblCostPerNight.AutoSize = True
        Me.lblCostPerNight.Font = New System.Drawing.Font("Cooper Black", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostPerNight.Location = New System.Drawing.Point(579, 110)
        Me.lblCostPerNight.Name = "lblCostPerNight"
        Me.lblCostPerNight.Size = New System.Drawing.Size(192, 19)
        Me.lblCostPerNight.TabIndex = 1
        Me.lblCostPerNight.Text = "Only $XX.XX per Day!"
        '
        'lblNumbersOfNights
        '
        Me.lblNumbersOfNights.AutoSize = True
        Me.lblNumbersOfNights.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNumbersOfNights.Location = New System.Drawing.Point(503, 189)
        Me.lblNumbersOfNights.Name = "lblNumbersOfNights"
        Me.lblNumbersOfNights.Size = New System.Drawing.Size(153, 20)
        Me.lblNumbersOfNights.TabIndex = 2
        Me.lblNumbersOfNights.Text = "Number of Nights:"
        '
        'lblCostToStay
        '
        Me.lblCostToStay.AutoSize = True
        Me.lblCostToStay.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostToStay.Location = New System.Drawing.Point(520, 259)
        Me.lblCostToStay.Name = "lblCostToStay"
        Me.lblCostToStay.Size = New System.Drawing.Size(113, 20)
        Me.lblCostToStay.TabIndex = 3
        Me.lblCostToStay.Text = "Cost of Stay:"
        '
        'lblTotalCostDisplayed
        '
        Me.lblTotalCostDisplayed.AutoSize = True
        Me.lblTotalCostDisplayed.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCostDisplayed.Location = New System.Drawing.Point(694, 259)
        Me.lblTotalCostDisplayed.Name = "lblTotalCostDisplayed"
        Me.lblTotalCostDisplayed.Size = New System.Drawing.Size(77, 20)
        Me.lblTotalCostDisplayed.TabIndex = 4
        Me.lblTotalCostDisplayed.Text = "$XXX.XX"
        '
        'txtNumberOfNights
        '
        Me.txtNumberOfNights.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumberOfNights.Location = New System.Drawing.Point(698, 186)
        Me.txtNumberOfNights.Name = "txtNumberOfNights"
        Me.txtNumberOfNights.Size = New System.Drawing.Size(39, 26)
        Me.txtNumberOfNights.TabIndex = 5
        Me.txtNumberOfNights.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'picAirBnb
        '
        Me.picAirBnb.Image = Global.ch_4AirBnbReservation.My.Resources.Resources.air_bnb_picture_for_ch_4
        Me.picAirBnb.Location = New System.Drawing.Point(12, 3)
        Me.picAirBnb.Name = "picAirBnb"
        Me.picAirBnb.Size = New System.Drawing.Size(467, 461)
        Me.picAirBnb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picAirBnb.TabIndex = 6
        Me.picAirBnb.TabStop = False
        '
        'btnDisplayCost
        '
        Me.btnDisplayCost.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDisplayCost.Location = New System.Drawing.Point(496, 363)
        Me.btnDisplayCost.Name = "btnDisplayCost"
        Me.btnDisplayCost.Size = New System.Drawing.Size(101, 43)
        Me.btnDisplayCost.TabIndex = 7
        Me.btnDisplayCost.Text = "Display Cost"
        Me.btnDisplayCost.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(625, 363)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(101, 43)
        Me.btnClear.TabIndex = 8
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(754, 363)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(101, 43)
        Me.btnExit.TabIndex = 9
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmOrlandoAirBnb
        '
        Me.AcceptButton = Me.btnDisplayCost
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkKhaki
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(882, 469)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDisplayCost)
        Me.Controls.Add(Me.picAirBnb)
        Me.Controls.Add(Me.txtNumberOfNights)
        Me.Controls.Add(Me.lblTotalCostDisplayed)
        Me.Controls.Add(Me.lblCostToStay)
        Me.Controls.Add(Me.lblNumbersOfNights)
        Me.Controls.Add(Me.lblCostPerNight)
        Me.Controls.Add(Me.lblHeader)
        Me.Name = "frmOrlandoAirBnb"
        Me.Text = "AirBnB Reservations"
        CType(Me.picAirBnb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeader As Label
    Friend WithEvents lblCostPerNight As Label
    Friend WithEvents lblNumbersOfNights As Label
    Friend WithEvents lblCostToStay As Label
    Friend WithEvents lblTotalCostDisplayed As Label
    Friend WithEvents txtNumberOfNights As TextBox
    Friend WithEvents picAirBnb As PictureBox
    Friend WithEvents btnDisplayCost As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
End Class
