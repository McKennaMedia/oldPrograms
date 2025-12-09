<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIceSkatingRink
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
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.lblHeadingInfo = New System.Windows.Forms.Label()
        Me.lblLength = New System.Windows.Forms.Label()
        Me.lblWidth = New System.Windows.Forms.Label()
        Me.lblDepth = New System.Windows.Forms.Label()
        Me.lblTotalVolumeLead = New System.Windows.Forms.Label()
        Me.lblTotalVolumeDisplay = New System.Windows.Forms.Label()
        Me.txtDepth = New System.Windows.Forms.TextBox()
        Me.txtWidth = New System.Windows.Forms.TextBox()
        Me.txtLength = New System.Windows.Forms.TextBox()
        Me.btnCalculateVolume = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.picIceRink = New System.Windows.Forms.PictureBox()
        CType(Me.picIceRink, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Century", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.Location = New System.Drawing.Point(247, 9)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(307, 41)
        Me.lblHeading.TabIndex = 0
        Me.lblHeading.Text = "Ice Skating Rink"
        '
        'lblHeadingInfo
        '
        Me.lblHeadingInfo.AutoSize = True
        Me.lblHeadingInfo.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingInfo.Location = New System.Drawing.Point(119, 55)
        Me.lblHeadingInfo.Name = "lblHeadingInfo"
        Me.lblHeadingInfo.Size = New System.Drawing.Size(563, 40)
        Me.lblHeadingInfo.TabIndex = 1
        Me.lblHeadingInfo.Text = "Enter your desired length, width, and depth to calculate the total volume of " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "cu" &
    "bic feet of ice needed to fill your ice skating rink"
        Me.lblHeadingInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblLength
        '
        Me.lblLength.AutoSize = True
        Me.lblLength.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLength.Location = New System.Drawing.Point(172, 136)
        Me.lblLength.Name = "lblLength"
        Me.lblLength.Size = New System.Drawing.Size(189, 16)
        Me.lblLength.TabIndex = 2
        Me.lblLength.Text = "Enter your desired length here:"
        '
        'lblWidth
        '
        Me.lblWidth.AutoSize = True
        Me.lblWidth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWidth.Location = New System.Drawing.Point(172, 174)
        Me.lblWidth.Name = "lblWidth"
        Me.lblWidth.Size = New System.Drawing.Size(183, 16)
        Me.lblWidth.TabIndex = 3
        Me.lblWidth.Text = "Enter your desired width here:"
        '
        'lblDepth
        '
        Me.lblDepth.AutoSize = True
        Me.lblDepth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDepth.Location = New System.Drawing.Point(172, 210)
        Me.lblDepth.Name = "lblDepth"
        Me.lblDepth.Size = New System.Drawing.Size(187, 16)
        Me.lblDepth.TabIndex = 4
        Me.lblDepth.Text = "Enter your desired depth here:"
        '
        'lblTotalVolumeLead
        '
        Me.lblTotalVolumeLead.AutoSize = True
        Me.lblTotalVolumeLead.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalVolumeLead.Location = New System.Drawing.Point(172, 250)
        Me.lblTotalVolumeLead.Name = "lblTotalVolumeLead"
        Me.lblTotalVolumeLead.Size = New System.Drawing.Size(182, 16)
        Me.lblTotalVolumeLead.TabIndex = 5
        Me.lblTotalVolumeLead.Text = "The total volume you need is:"
        '
        'lblTotalVolumeDisplay
        '
        Me.lblTotalVolumeDisplay.AutoSize = True
        Me.lblTotalVolumeDisplay.Location = New System.Drawing.Point(371, 252)
        Me.lblTotalVolumeDisplay.Name = "lblTotalVolumeDisplay"
        Me.lblTotalVolumeDisplay.Size = New System.Drawing.Size(52, 13)
        Me.lblTotalVolumeDisplay.TabIndex = 6
        Me.lblTotalVolumeDisplay.Text = "XXXX.XX"
        '
        'txtDepth
        '
        Me.txtDepth.BackColor = System.Drawing.Color.LightCyan
        Me.txtDepth.Location = New System.Drawing.Point(374, 206)
        Me.txtDepth.Name = "txtDepth"
        Me.txtDepth.Size = New System.Drawing.Size(59, 20)
        Me.txtDepth.TabIndex = 3
        Me.txtDepth.Text = "XXX.XX"
        Me.txtDepth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtWidth
        '
        Me.txtWidth.BackColor = System.Drawing.Color.LightCyan
        Me.txtWidth.Location = New System.Drawing.Point(374, 170)
        Me.txtWidth.Name = "txtWidth"
        Me.txtWidth.Size = New System.Drawing.Size(59, 20)
        Me.txtWidth.TabIndex = 2
        Me.txtWidth.Text = "XXX.XX"
        Me.txtWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtLength
        '
        Me.txtLength.BackColor = System.Drawing.Color.LightCyan
        Me.txtLength.Location = New System.Drawing.Point(374, 132)
        Me.txtLength.Name = "txtLength"
        Me.txtLength.Size = New System.Drawing.Size(59, 20)
        Me.txtLength.TabIndex = 1
        Me.txtLength.Text = "XXX.XX"
        Me.txtLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnCalculateVolume
        '
        Me.btnCalculateVolume.BackColor = System.Drawing.Color.LightCyan
        Me.btnCalculateVolume.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCalculateVolume.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculateVolume.Location = New System.Drawing.Point(175, 356)
        Me.btnCalculateVolume.Name = "btnCalculateVolume"
        Me.btnCalculateVolume.Size = New System.Drawing.Size(96, 43)
        Me.btnCalculateVolume.TabIndex = 4
        Me.btnCalculateVolume.Text = "Calculate Total Volume"
        Me.btnCalculateVolume.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.LightCyan
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(337, 356)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(96, 43)
        Me.btnClear.TabIndex = 5
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.LightCyan
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(494, 356)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(96, 43)
        Me.btnExit.TabIndex = 6
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'picIceRink
        '
        Me.picIceRink.Image = Global.ch_4IceSkatingRink.My.Resources.Resources.CH_4IceRink
        Me.picIceRink.Location = New System.Drawing.Point(538, 110)
        Me.picIceRink.Name = "picIceRink"
        Me.picIceRink.Size = New System.Drawing.Size(250, 207)
        Me.picIceRink.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picIceRink.TabIndex = 7
        Me.picIceRink.TabStop = False
        '
        'frmIceSkatingRink
        '
        Me.AcceptButton = Me.btnCalculateVolume
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightCyan
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.picIceRink)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculateVolume)
        Me.Controls.Add(Me.txtLength)
        Me.Controls.Add(Me.txtWidth)
        Me.Controls.Add(Me.txtDepth)
        Me.Controls.Add(Me.lblTotalVolumeDisplay)
        Me.Controls.Add(Me.lblTotalVolumeLead)
        Me.Controls.Add(Me.lblDepth)
        Me.Controls.Add(Me.lblWidth)
        Me.Controls.Add(Me.lblLength)
        Me.Controls.Add(Me.lblHeadingInfo)
        Me.Controls.Add(Me.lblHeading)
        Me.Name = "frmIceSkatingRink"
        Me.Text = "Ice Skating Rink"
        CType(Me.picIceRink, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As Label
    Friend WithEvents lblHeadingInfo As Label
    Friend WithEvents lblLength As Label
    Friend WithEvents lblWidth As Label
    Friend WithEvents lblDepth As Label
    Friend WithEvents lblTotalVolumeLead As Label
    Friend WithEvents lblTotalVolumeDisplay As Label
    Friend WithEvents txtDepth As TextBox
    Friend WithEvents txtWidth As TextBox
    Friend WithEvents txtLength As TextBox
    Friend WithEvents btnCalculateVolume As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents picIceRink As PictureBox
End Class
