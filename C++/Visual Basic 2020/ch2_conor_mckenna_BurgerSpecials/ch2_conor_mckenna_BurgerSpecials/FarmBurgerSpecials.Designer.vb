<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBurgerSpecials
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
        Me.lblFarmBurgerSpecials = New System.Windows.Forms.Label()
        Me.picVeggie = New System.Windows.Forms.PictureBox()
        Me.picPrimeBeef = New System.Windows.Forms.PictureBox()
        Me.btnPrimeBeef = New System.Windows.Forms.Button()
        Me.btnSelectMeal = New System.Windows.Forms.Button()
        Me.btnVeggie = New System.Windows.Forms.Button()
        Me.btnExitWindow = New System.Windows.Forms.Button()
        Me.lblChooseBurger = New System.Windows.Forms.Label()
        Me.lblEnjoy = New System.Windows.Forms.Label()
        CType(Me.picVeggie, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPrimeBeef, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFarmBurgerSpecials
        '
        Me.lblFarmBurgerSpecials.AutoSize = True
        Me.lblFarmBurgerSpecials.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFarmBurgerSpecials.ForeColor = System.Drawing.Color.Red
        Me.lblFarmBurgerSpecials.Location = New System.Drawing.Point(284, 37)
        Me.lblFarmBurgerSpecials.Name = "lblFarmBurgerSpecials"
        Me.lblFarmBurgerSpecials.Size = New System.Drawing.Size(233, 25)
        Me.lblFarmBurgerSpecials.TabIndex = 0
        Me.lblFarmBurgerSpecials.Text = "Farm Burger Specials"
        '
        'picVeggie
        '
        Me.picVeggie.Image = Global.ch2_conor_mckenna_BurgerSpecials.My.Resources.Resources.veggieburger_pic
        Me.picVeggie.Location = New System.Drawing.Point(441, 83)
        Me.picVeggie.Name = "picVeggie"
        Me.picVeggie.Size = New System.Drawing.Size(301, 298)
        Me.picVeggie.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picVeggie.TabIndex = 1
        Me.picVeggie.TabStop = False
        Me.picVeggie.Visible = False
        '
        'picPrimeBeef
        '
        Me.picPrimeBeef.Image = Global.ch2_conor_mckenna_BurgerSpecials.My.Resources.Resources.primebeefburger_pic
        Me.picPrimeBeef.Location = New System.Drawing.Point(48, 83)
        Me.picPrimeBeef.Name = "picPrimeBeef"
        Me.picPrimeBeef.Size = New System.Drawing.Size(300, 298)
        Me.picPrimeBeef.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPrimeBeef.TabIndex = 2
        Me.picPrimeBeef.TabStop = False
        Me.picPrimeBeef.Visible = False
        '
        'btnPrimeBeef
        '
        Me.btnPrimeBeef.BackColor = System.Drawing.Color.Wheat
        Me.btnPrimeBeef.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrimeBeef.Location = New System.Drawing.Point(132, 436)
        Me.btnPrimeBeef.Name = "btnPrimeBeef"
        Me.btnPrimeBeef.Size = New System.Drawing.Size(125, 44)
        Me.btnPrimeBeef.TabIndex = 3
        Me.btnPrimeBeef.Text = "Prime Beef"
        Me.btnPrimeBeef.UseVisualStyleBackColor = False
        '
        'btnSelectMeal
        '
        Me.btnSelectMeal.BackColor = System.Drawing.Color.Wheat
        Me.btnSelectMeal.Enabled = False
        Me.btnSelectMeal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectMeal.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSelectMeal.Location = New System.Drawing.Point(338, 436)
        Me.btnSelectMeal.Name = "btnSelectMeal"
        Me.btnSelectMeal.Size = New System.Drawing.Size(125, 44)
        Me.btnSelectMeal.TabIndex = 4
        Me.btnSelectMeal.Text = "Select Meal"
        Me.btnSelectMeal.UseVisualStyleBackColor = False
        '
        'btnVeggie
        '
        Me.btnVeggie.BackColor = System.Drawing.Color.Wheat
        Me.btnVeggie.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVeggie.Location = New System.Drawing.Point(550, 436)
        Me.btnVeggie.Name = "btnVeggie"
        Me.btnVeggie.Size = New System.Drawing.Size(125, 44)
        Me.btnVeggie.TabIndex = 5
        Me.btnVeggie.Text = "Veggie"
        Me.btnVeggie.UseVisualStyleBackColor = False
        '
        'btnExitWindow
        '
        Me.btnExitWindow.BackColor = System.Drawing.Color.Wheat
        Me.btnExitWindow.Enabled = False
        Me.btnExitWindow.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExitWindow.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnExitWindow.Location = New System.Drawing.Point(338, 606)
        Me.btnExitWindow.Name = "btnExitWindow"
        Me.btnExitWindow.Size = New System.Drawing.Size(125, 44)
        Me.btnExitWindow.TabIndex = 6
        Me.btnExitWindow.Text = "Exit Window"
        Me.btnExitWindow.UseVisualStyleBackColor = False
        '
        'lblChooseBurger
        '
        Me.lblChooseBurger.AutoSize = True
        Me.lblChooseBurger.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChooseBurger.Location = New System.Drawing.Point(250, 512)
        Me.lblChooseBurger.Name = "lblChooseBurger"
        Me.lblChooseBurger.Size = New System.Drawing.Size(301, 16)
        Me.lblChooseBurger.TabIndex = 9
        Me.lblChooseBurger.Text = "Choose a burger and the click Select Meal button!"
        '
        'lblEnjoy
        '
        Me.lblEnjoy.AutoSize = True
        Me.lblEnjoy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnjoy.Location = New System.Drawing.Point(321, 554)
        Me.lblEnjoy.Name = "lblEnjoy"
        Me.lblEnjoy.Size = New System.Drawing.Size(159, 16)
        Me.lblEnjoy.TabIndex = 10
        Me.lblEnjoy.Text = "Enjoy you burger special!"
        Me.lblEnjoy.Visible = False
        '
        'frmBurgerSpecials
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FloralWhite
        Me.ClientSize = New System.Drawing.Size(800, 661)
        Me.Controls.Add(Me.lblEnjoy)
        Me.Controls.Add(Me.lblChooseBurger)
        Me.Controls.Add(Me.btnExitWindow)
        Me.Controls.Add(Me.btnVeggie)
        Me.Controls.Add(Me.btnSelectMeal)
        Me.Controls.Add(Me.btnPrimeBeef)
        Me.Controls.Add(Me.picPrimeBeef)
        Me.Controls.Add(Me.picVeggie)
        Me.Controls.Add(Me.lblFarmBurgerSpecials)
        Me.Name = "frmBurgerSpecials"
        Me.Text = "Burger Specials"
        CType(Me.picVeggie, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPrimeBeef, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblFarmBurgerSpecials As Label
    Friend WithEvents picVeggie As PictureBox
    Friend WithEvents picPrimeBeef As PictureBox
    Friend WithEvents btnPrimeBeef As Button
    Friend WithEvents btnSelectMeal As Button
    Friend WithEvents btnVeggie As Button
    Friend WithEvents btnExitWindow As Button
    Friend WithEvents lblChooseBurger As Label
    Friend WithEvents lblEnjoy As Label
End Class
