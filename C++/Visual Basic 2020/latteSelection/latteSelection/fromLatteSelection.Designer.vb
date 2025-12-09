<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fromLatteSelection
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
        Me.btnMocha = New System.Windows.Forms.Button()
        Me.btnPumpkin = New System.Windows.Forms.Button()
        Me.btnSelectLatte = New System.Windows.Forms.Button()
        Me.btnExitWindow = New System.Windows.Forms.Button()
        Me.picPumpkin = New System.Windows.Forms.PictureBox()
        Me.picMocha = New System.Windows.Forms.PictureBox()
        Me.txtconfirmation = New System.Windows.Forms.TextBox()
        Me.txtconfirmationOfPurchase = New System.Windows.Forms.TextBox()
        CType(Me.picPumpkin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMocha, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.ForeColor = System.Drawing.Color.SaddleBrown
        Me.lblHeading.Location = New System.Drawing.Point(260, 35)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(168, 25)
        Me.lblHeading.TabIndex = 1
        Me.lblHeading.Text = "Latte Selection"
        '
        'btnMocha
        '
        Me.btnMocha.BackColor = System.Drawing.Color.Bisque
        Me.btnMocha.Location = New System.Drawing.Point(99, 424)
        Me.btnMocha.Name = "btnMocha"
        Me.btnMocha.Size = New System.Drawing.Size(111, 36)
        Me.btnMocha.TabIndex = 4
        Me.btnMocha.Text = "Mocha"
        Me.btnMocha.UseVisualStyleBackColor = False
        '
        'btnPumpkin
        '
        Me.btnPumpkin.BackColor = System.Drawing.Color.Bisque
        Me.btnPumpkin.Location = New System.Drawing.Point(485, 424)
        Me.btnPumpkin.Name = "btnPumpkin"
        Me.btnPumpkin.Size = New System.Drawing.Size(111, 36)
        Me.btnPumpkin.TabIndex = 5
        Me.btnPumpkin.Text = "Pumpkin Spice"
        Me.btnPumpkin.UseCompatibleTextRendering = True
        Me.btnPumpkin.UseVisualStyleBackColor = False
        '
        'btnSelectLatte
        '
        Me.btnSelectLatte.BackColor = System.Drawing.Color.Bisque
        Me.btnSelectLatte.Enabled = False
        Me.btnSelectLatte.Location = New System.Drawing.Point(302, 424)
        Me.btnSelectLatte.Name = "btnSelectLatte"
        Me.btnSelectLatte.Size = New System.Drawing.Size(111, 36)
        Me.btnSelectLatte.TabIndex = 6
        Me.btnSelectLatte.Text = "Select Latte"
        Me.btnSelectLatte.UseVisualStyleBackColor = False
        Me.btnSelectLatte.Visible = False
        '
        'btnExitWindow
        '
        Me.btnExitWindow.BackColor = System.Drawing.Color.Bisque
        Me.btnExitWindow.Location = New System.Drawing.Point(302, 576)
        Me.btnExitWindow.Name = "btnExitWindow"
        Me.btnExitWindow.Size = New System.Drawing.Size(111, 36)
        Me.btnExitWindow.TabIndex = 7
        Me.btnExitWindow.Text = "Exit Window"
        Me.btnExitWindow.UseVisualStyleBackColor = False
        Me.btnExitWindow.Visible = False
        '
        'picPumpkin
        '
        Me.picPumpkin.Image = Global.latteSelection.My.Resources.Resources.pumpkinSpiceLattePic
        Me.picPumpkin.Location = New System.Drawing.Point(376, 130)
        Me.picPumpkin.Name = "picPumpkin"
        Me.picPumpkin.Size = New System.Drawing.Size(300, 250)
        Me.picPumpkin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPumpkin.TabIndex = 3
        Me.picPumpkin.TabStop = False
        Me.picPumpkin.Visible = False
        '
        'picMocha
        '
        Me.picMocha.Image = Global.latteSelection.My.Resources.Resources.MochaLattePic
        Me.picMocha.Location = New System.Drawing.Point(24, 130)
        Me.picMocha.Name = "picMocha"
        Me.picMocha.Size = New System.Drawing.Size(300, 250)
        Me.picMocha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMocha.TabIndex = 2
        Me.picMocha.TabStop = False
        Me.picMocha.Visible = False
        '
        'txtconfirmation
        '
        Me.txtconfirmation.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtconfirmation.Location = New System.Drawing.Point(194, 479)
        Me.txtconfirmation.Name = "txtconfirmation"
        Me.txtconfirmation.Size = New System.Drawing.Size(349, 27)
        Me.txtconfirmation.TabIndex = 8
        Me.txtconfirmation.Text = "Choose a latte flavor and then click Select Latte."
        '
        'txtconfirmationOfPurchase
        '
        Me.txtconfirmationOfPurchase.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtconfirmationOfPurchase.Location = New System.Drawing.Point(283, 529)
        Me.txtconfirmationOfPurchase.Name = "txtconfirmationOfPurchase"
        Me.txtconfirmationOfPurchase.Size = New System.Drawing.Size(156, 23)
        Me.txtconfirmationOfPurchase.TabIndex = 9
        Me.txtconfirmationOfPurchase.Text = "Enjoy your latter selection"
        Me.txtconfirmationOfPurchase.Visible = False
        '
        'fromLatteSelection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(714, 661)
        Me.Controls.Add(Me.txtconfirmationOfPurchase)
        Me.Controls.Add(Me.txtconfirmation)
        Me.Controls.Add(Me.btnExitWindow)
        Me.Controls.Add(Me.btnSelectLatte)
        Me.Controls.Add(Me.btnPumpkin)
        Me.Controls.Add(Me.btnMocha)
        Me.Controls.Add(Me.picPumpkin)
        Me.Controls.Add(Me.picMocha)
        Me.Controls.Add(Me.lblHeading)
        Me.Name = "fromLatteSelection"
        Me.Text = "Latte Selection"
        CType(Me.picPumpkin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMocha, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As Label
    Friend WithEvents picMocha As PictureBox
    Friend WithEvents picPumpkin As PictureBox
    Friend WithEvents btnMocha As Button
    Friend WithEvents btnPumpkin As Button
    Friend WithEvents btnSelectLatte As Button
    Friend WithEvents btnExitWindow As Button
    Friend WithEvents txtconfirmation As TextBox
    Friend WithEvents txtconfirmationOfPurchase As TextBox
End Class
