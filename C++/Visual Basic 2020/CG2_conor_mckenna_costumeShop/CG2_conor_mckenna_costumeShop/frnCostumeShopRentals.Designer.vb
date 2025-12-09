<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCostumeShop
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCostumeShop))
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.txtConfirmation = New System.Windows.Forms.TextBox()
        Me.btnRenaissanceFair = New System.Windows.Forms.Button()
        Me.btnStormtrooper = New System.Windows.Forms.Button()
        Me.btnBatmanBatgirl = New System.Windows.Forms.Button()
        Me.btnPirate = New System.Windows.Forms.Button()
        Me.btnConfirmation = New System.Windows.Forms.Button()
        Me.btnExitNow = New System.Windows.Forms.Button()
        Me.picBatmanBatgirl = New System.Windows.Forms.PictureBox()
        Me.picPirate = New System.Windows.Forms.PictureBox()
        Me.picRenaissanceFair = New System.Windows.Forms.PictureBox()
        Me.picStormtrooper = New System.Windows.Forms.PictureBox()
        Me.lblCostumeRentals = New System.Windows.Forms.Label()
        Me.lblRenaissanceCost = New System.Windows.Forms.Label()
        Me.lblStormtrooperCost = New System.Windows.Forms.Label()
        Me.lblBatmanCost = New System.Windows.Forms.Label()
        Me.lblPirateCost = New System.Windows.Forms.Label()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBatmanBatgirl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPirate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRenaissanceFair, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picStormtrooper, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtConfirmation
        '
        Me.txtConfirmation.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmation.Location = New System.Drawing.Point(339, 395)
        Me.txtConfirmation.Multiline = True
        Me.txtConfirmation.Name = "txtConfirmation"
        Me.txtConfirmation.Size = New System.Drawing.Size(107, 71)
        Me.txtConfirmation.TabIndex = 1
        Me.txtConfirmation.Text = "Your order has " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "been confirmed!" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Please click the" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Exit Now button."
        Me.txtConfirmation.Visible = False
        '
        'btnRenaissanceFair
        '
        Me.btnRenaissanceFair.BackColor = System.Drawing.Color.BurlyWood
        Me.btnRenaissanceFair.Location = New System.Drawing.Point(106, 263)
        Me.btnRenaissanceFair.Name = "btnRenaissanceFair"
        Me.btnRenaissanceFair.Size = New System.Drawing.Size(100, 38)
        Me.btnRenaissanceFair.TabIndex = 5
        Me.btnRenaissanceFair.Text = "Renaissance Fair " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Costume"
        Me.btnRenaissanceFair.UseVisualStyleBackColor = False
        '
        'btnStormtrooper
        '
        Me.btnStormtrooper.BackColor = System.Drawing.Color.BurlyWood
        Me.btnStormtrooper.Location = New System.Drawing.Point(554, 263)
        Me.btnStormtrooper.Name = "btnStormtrooper"
        Me.btnStormtrooper.Size = New System.Drawing.Size(100, 38)
        Me.btnStormtrooper.TabIndex = 6
        Me.btnStormtrooper.Text = "Stormtrooper Costume"
        Me.btnStormtrooper.UseVisualStyleBackColor = False
        '
        'btnBatmanBatgirl
        '
        Me.btnBatmanBatgirl.BackColor = System.Drawing.Color.BurlyWood
        Me.btnBatmanBatgirl.Location = New System.Drawing.Point(106, 538)
        Me.btnBatmanBatgirl.Name = "btnBatmanBatgirl"
        Me.btnBatmanBatgirl.Size = New System.Drawing.Size(100, 38)
        Me.btnBatmanBatgirl.TabIndex = 7
        Me.btnBatmanBatgirl.Text = "Batman/Batgirl Costume"
        Me.btnBatmanBatgirl.UseVisualStyleBackColor = False
        '
        'btnPirate
        '
        Me.btnPirate.BackColor = System.Drawing.Color.BurlyWood
        Me.btnPirate.Location = New System.Drawing.Point(554, 538)
        Me.btnPirate.Name = "btnPirate"
        Me.btnPirate.Size = New System.Drawing.Size(100, 38)
        Me.btnPirate.TabIndex = 8
        Me.btnPirate.Text = "Pirate Costume"
        Me.btnPirate.UseVisualStyleBackColor = False
        '
        'btnConfirmation
        '
        Me.btnConfirmation.BackColor = System.Drawing.Color.BurlyWood
        Me.btnConfirmation.Enabled = False
        Me.btnConfirmation.Location = New System.Drawing.Point(342, 333)
        Me.btnConfirmation.Name = "btnConfirmation"
        Me.btnConfirmation.Size = New System.Drawing.Size(100, 38)
        Me.btnConfirmation.TabIndex = 9
        Me.btnConfirmation.Text = "Confirm Order"
        Me.btnConfirmation.UseVisualStyleBackColor = False
        '
        'btnExitNow
        '
        Me.btnExitNow.BackColor = System.Drawing.Color.BurlyWood
        Me.btnExitNow.Location = New System.Drawing.Point(342, 494)
        Me.btnExitNow.Name = "btnExitNow"
        Me.btnExitNow.Size = New System.Drawing.Size(100, 38)
        Me.btnExitNow.TabIndex = 10
        Me.btnExitNow.Text = "Exit Now"
        Me.btnExitNow.UseVisualStyleBackColor = False
        Me.btnExitNow.Visible = False
        '
        'picBatmanBatgirl
        '
        Me.picBatmanBatgirl.Image = CType(resources.GetObject("picBatmanBatgirl.Image"), System.Drawing.Image)
        Me.picBatmanBatgirl.Location = New System.Drawing.Point(50, 333)
        Me.picBatmanBatgirl.Name = "picBatmanBatgirl"
        Me.picBatmanBatgirl.Size = New System.Drawing.Size(240, 199)
        Me.picBatmanBatgirl.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picBatmanBatgirl.TabIndex = 11
        Me.picBatmanBatgirl.TabStop = False
        Me.picBatmanBatgirl.Visible = False
        '
        'picPirate
        '
        Me.picPirate.Image = CType(resources.GetObject("picPirate.Image"), System.Drawing.Image)
        Me.picPirate.Location = New System.Drawing.Point(485, 333)
        Me.picPirate.Name = "picPirate"
        Me.picPirate.Size = New System.Drawing.Size(240, 199)
        Me.picPirate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPirate.TabIndex = 12
        Me.picPirate.TabStop = False
        Me.picPirate.Visible = False
        '
        'picRenaissanceFair
        '
        Me.picRenaissanceFair.Image = CType(resources.GetObject("picRenaissanceFair.Image"), System.Drawing.Image)
        Me.picRenaissanceFair.Location = New System.Drawing.Point(50, 58)
        Me.picRenaissanceFair.Name = "picRenaissanceFair"
        Me.picRenaissanceFair.Size = New System.Drawing.Size(240, 199)
        Me.picRenaissanceFair.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picRenaissanceFair.TabIndex = 13
        Me.picRenaissanceFair.TabStop = False
        Me.picRenaissanceFair.Visible = False
        '
        'picStormtrooper
        '
        Me.picStormtrooper.Image = CType(resources.GetObject("picStormtrooper.Image"), System.Drawing.Image)
        Me.picStormtrooper.Location = New System.Drawing.Point(485, 58)
        Me.picStormtrooper.Name = "picStormtrooper"
        Me.picStormtrooper.Size = New System.Drawing.Size(240, 199)
        Me.picStormtrooper.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picStormtrooper.TabIndex = 14
        Me.picStormtrooper.TabStop = False
        Me.picStormtrooper.Visible = False
        '
        'lblCostumeRentals
        '
        Me.lblCostumeRentals.AutoSize = True
        Me.lblCostumeRentals.Font = New System.Drawing.Font("Tempus Sans ITC", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostumeRentals.Location = New System.Drawing.Point(232, 9)
        Me.lblCostumeRentals.Name = "lblCostumeRentals"
        Me.lblCostumeRentals.Size = New System.Drawing.Size(293, 46)
        Me.lblCostumeRentals.TabIndex = 15
        Me.lblCostumeRentals.Text = "Costume Rentals!"
        '
        'lblRenaissanceCost
        '
        Me.lblRenaissanceCost.AutoSize = True
        Me.lblRenaissanceCost.Location = New System.Drawing.Point(112, 304)
        Me.lblRenaissanceCost.Name = "lblRenaissanceCost"
        Me.lblRenaissanceCost.Size = New System.Drawing.Size(94, 13)
        Me.lblRenaissanceCost.TabIndex = 16
        Me.lblRenaissanceCost.Text = "$40 Week Rental!"
        Me.lblRenaissanceCost.Visible = False
        '
        'lblStormtrooperCost
        '
        Me.lblStormtrooperCost.AutoSize = True
        Me.lblStormtrooperCost.Location = New System.Drawing.Point(560, 304)
        Me.lblStormtrooperCost.Name = "lblStormtrooperCost"
        Me.lblStormtrooperCost.Size = New System.Drawing.Size(94, 13)
        Me.lblStormtrooperCost.TabIndex = 17
        Me.lblStormtrooperCost.Text = "$49 Week Rental!"
        Me.lblStormtrooperCost.Visible = False
        '
        'lblBatmanCost
        '
        Me.lblBatmanCost.AutoSize = True
        Me.lblBatmanCost.Location = New System.Drawing.Point(103, 585)
        Me.lblBatmanCost.Name = "lblBatmanCost"
        Me.lblBatmanCost.Size = New System.Drawing.Size(94, 13)
        Me.lblBatmanCost.TabIndex = 18
        Me.lblBatmanCost.Text = "$36 Week Rental!"
        Me.lblBatmanCost.Visible = False
        '
        'lblPirateCost
        '
        Me.lblPirateCost.AutoSize = True
        Me.lblPirateCost.Location = New System.Drawing.Point(563, 585)
        Me.lblPirateCost.Name = "lblPirateCost"
        Me.lblPirateCost.Size = New System.Drawing.Size(91, 13)
        Me.lblPirateCost.TabIndex = 19
        Me.lblPirateCost.Text = "$29 Week Rental"
        Me.lblPirateCost.Visible = False
        '
        'frmCostumeShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Bisque
        Me.ClientSize = New System.Drawing.Size(784, 611)
        Me.Controls.Add(Me.lblPirateCost)
        Me.Controls.Add(Me.lblBatmanCost)
        Me.Controls.Add(Me.lblStormtrooperCost)
        Me.Controls.Add(Me.lblRenaissanceCost)
        Me.Controls.Add(Me.lblCostumeRentals)
        Me.Controls.Add(Me.picStormtrooper)
        Me.Controls.Add(Me.picRenaissanceFair)
        Me.Controls.Add(Me.picPirate)
        Me.Controls.Add(Me.picBatmanBatgirl)
        Me.Controls.Add(Me.btnExitNow)
        Me.Controls.Add(Me.btnConfirmation)
        Me.Controls.Add(Me.btnPirate)
        Me.Controls.Add(Me.btnBatmanBatgirl)
        Me.Controls.Add(Me.btnStormtrooper)
        Me.Controls.Add(Me.btnRenaissanceFair)
        Me.Controls.Add(Me.txtConfirmation)
        Me.Name = "frmCostumeShop"
        Me.Text = "Costume Rentals"
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBatmanBatgirl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPirate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRenaissanceFair, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picStormtrooper, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents txtConfirmation As TextBox
    Friend WithEvents btnRenaissanceFair As Button
    Friend WithEvents btnStormtrooper As Button
    Friend WithEvents btnBatmanBatgirl As Button
    Friend WithEvents btnPirate As Button
    Friend WithEvents btnConfirmation As Button
    Friend WithEvents btnExitNow As Button
    Friend WithEvents picBatmanBatgirl As PictureBox
    Friend WithEvents picPirate As PictureBox
    Friend WithEvents picRenaissanceFair As PictureBox
    Friend WithEvents picStormtrooper As PictureBox
    Friend WithEvents lblCostumeRentals As Label
    Friend WithEvents lblRenaissanceCost As Label
    Friend WithEvents lblStormtrooperCost As Label
    Friend WithEvents lblBatmanCost As Label
    Friend WithEvents lblPirateCost As Label
End Class
