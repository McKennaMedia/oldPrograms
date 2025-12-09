<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCampusMusicCafe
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCampusMusicCafe))
        Me.lblCampusMusicCafe = New System.Windows.Forms.Label()
        Me.lblAllAreWelcome = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnLocationInformation = New System.Windows.Forms.Button()
        Me.lblClickForDetails = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblDetails = New System.Windows.Forms.Label()
        Me.lblFacebookPageInfo = New System.Windows.Forms.Label()
        Me.btnExitWindow = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCampusMusicCafe
        '
        Me.lblCampusMusicCafe.AutoSize = True
        Me.lblCampusMusicCafe.Font = New System.Drawing.Font("Tempus Sans ITC", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCampusMusicCafe.Location = New System.Drawing.Point(106, 9)
        Me.lblCampusMusicCafe.Name = "lblCampusMusicCafe"
        Me.lblCampusMusicCafe.Size = New System.Drawing.Size(588, 46)
        Me.lblCampusMusicCafe.TabIndex = 0
        Me.lblCampusMusicCafe.Text = "Campus Music Café Open Mic Night" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblAllAreWelcome
        '
        Me.lblAllAreWelcome.AutoSize = True
        Me.lblAllAreWelcome.Font = New System.Drawing.Font("Tempus Sans ITC", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAllAreWelcome.Location = New System.Drawing.Point(205, 371)
        Me.lblAllAreWelcome.Name = "lblAllAreWelcome"
        Me.lblAllAreWelcome.Size = New System.Drawing.Size(388, 35)
        Me.lblAllAreWelcome.TabIndex = 1
        Me.lblAllAreWelcome.Text = "All college students are welcome!"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(204, 58)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(389, 310)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'btnLocationInformation
        '
        Me.btnLocationInformation.BackColor = System.Drawing.Color.SandyBrown
        Me.btnLocationInformation.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLocationInformation.Location = New System.Drawing.Point(341, 429)
        Me.btnLocationInformation.Name = "btnLocationInformation"
        Me.btnLocationInformation.Size = New System.Drawing.Size(94, 37)
        Me.btnLocationInformation.TabIndex = 3
        Me.btnLocationInformation.Text = "Details"
        Me.btnLocationInformation.UseVisualStyleBackColor = False
        '
        'lblClickForDetails
        '
        Me.lblClickForDetails.AutoSize = True
        Me.lblClickForDetails.BackColor = System.Drawing.Color.Bisque
        Me.lblClickForDetails.Font = New System.Drawing.Font("Tempus Sans ITC", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClickForDetails.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblClickForDetails.Location = New System.Drawing.Point(244, 406)
        Me.lblClickForDetails.Name = "lblClickForDetails"
        Me.lblClickForDetails.Size = New System.Drawing.Size(309, 20)
        Me.lblClickForDetails.TabIndex = 4
        Me.lblClickForDetails.Text = "Click the button below for more information"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'lblDetails
        '
        Me.lblDetails.AutoSize = True
        Me.lblDetails.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetails.Location = New System.Drawing.Point(338, 469)
        Me.lblDetails.Name = "lblDetails"
        Me.lblDetails.Size = New System.Drawing.Size(122, 48)
        Me.lblDetails.TabIndex = 9
        Me.lblDetails.Text = "October 30, 2018" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Open ""Mic""" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Start Time: 8:00 PM" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblDetails.Visible = False
        '
        'lblFacebookPageInfo
        '
        Me.lblFacebookPageInfo.AutoSize = True
        Me.lblFacebookPageInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFacebookPageInfo.Location = New System.Drawing.Point(191, 517)
        Me.lblFacebookPageInfo.Name = "lblFacebookPageInfo"
        Me.lblFacebookPageInfo.Size = New System.Drawing.Size(419, 16)
        Me.lblFacebookPageInfo.TabIndex = 10
        Me.lblFacebookPageInfo.Text = "For more information, view the Campus Music Café's Facebook page."
        '
        'btnExitWindow
        '
        Me.btnExitWindow.BackColor = System.Drawing.Color.SandyBrown
        Me.btnExitWindow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExitWindow.Location = New System.Drawing.Point(341, 548)
        Me.btnExitWindow.Name = "btnExitWindow"
        Me.btnExitWindow.Size = New System.Drawing.Size(94, 37)
        Me.btnExitWindow.TabIndex = 11
        Me.btnExitWindow.Text = "Exit Window"
        Me.btnExitWindow.UseVisualStyleBackColor = False
        Me.btnExitWindow.Visible = False
        '
        'frmCampusMusicCafe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Bisque
        Me.ClientSize = New System.Drawing.Size(800, 611)
        Me.Controls.Add(Me.btnExitWindow)
        Me.Controls.Add(Me.lblFacebookPageInfo)
        Me.Controls.Add(Me.lblDetails)
        Me.Controls.Add(Me.lblClickForDetails)
        Me.Controls.Add(Me.btnLocationInformation)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblAllAreWelcome)
        Me.Controls.Add(Me.lblCampusMusicCafe)
        Me.Name = "frmCampusMusicCafe"
        Me.Text = "Campus Music Cafe"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblCampusMusicCafe As Label
    Friend WithEvents lblAllAreWelcome As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnLocationInformation As Button
    Friend WithEvents lblClickForDetails As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents lblDetails As Label
    Friend WithEvents lblFacebookPageInfo As Label
    Friend WithEvents btnExitWindow As Button
End Class
