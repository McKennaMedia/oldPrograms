<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIntenationalSnacks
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmIntenationalSnacks))
        Me.picSpringRolls = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.picGreekYogurt = New System.Windows.Forms.PictureBox()
        Me.picBeanBurrito = New System.Windows.Forms.PictureBox()
        Me.picFalafel = New System.Windows.Forms.PictureBox()
        Me.lblInternationalSnacks = New System.Windows.Forms.Label()
        Me.btnBeanBurrito = New System.Windows.Forms.Button()
        Me.btnFalafel = New System.Windows.Forms.Button()
        Me.btnGreekYogurt = New System.Windows.Forms.Button()
        Me.btnSpringRolls = New System.Windows.Forms.Button()
        Me.btnConfirmSnack = New System.Windows.Forms.Button()
        Me.btnExitWindow = New System.Windows.Forms.Button()
        Me.lblConfirmation = New System.Windows.Forms.Label()
        CType(Me.picSpringRolls, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picGreekYogurt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBeanBurrito, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFalafel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picSpringRolls
        '
        Me.picSpringRolls.Image = CType(resources.GetObject("picSpringRolls.Image"), System.Drawing.Image)
        Me.picSpringRolls.Location = New System.Drawing.Point(520, 285)
        Me.picSpringRolls.Name = "picSpringRolls"
        Me.picSpringRolls.Size = New System.Drawing.Size(223, 169)
        Me.picSpringRolls.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picSpringRolls.TabIndex = 0
        Me.picSpringRolls.TabStop = False
        Me.picSpringRolls.Visible = False
        '
        'picGreekYogurt
        '
        Me.picGreekYogurt.Image = CType(resources.GetObject("picGreekYogurt.Image"), System.Drawing.Image)
        Me.picGreekYogurt.Location = New System.Drawing.Point(61, 285)
        Me.picGreekYogurt.Name = "picGreekYogurt"
        Me.picGreekYogurt.Size = New System.Drawing.Size(223, 169)
        Me.picGreekYogurt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picGreekYogurt.TabIndex = 1
        Me.picGreekYogurt.TabStop = False
        Me.picGreekYogurt.Visible = False
        '
        'picBeanBurrito
        '
        Me.picBeanBurrito.Image = CType(resources.GetObject("picBeanBurrito.Image"), System.Drawing.Image)
        Me.picBeanBurrito.Location = New System.Drawing.Point(61, 72)
        Me.picBeanBurrito.Name = "picBeanBurrito"
        Me.picBeanBurrito.Size = New System.Drawing.Size(223, 169)
        Me.picBeanBurrito.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picBeanBurrito.TabIndex = 2
        Me.picBeanBurrito.TabStop = False
        Me.picBeanBurrito.Visible = False
        '
        'picFalafel
        '
        Me.picFalafel.Image = CType(resources.GetObject("picFalafel.Image"), System.Drawing.Image)
        Me.picFalafel.Location = New System.Drawing.Point(520, 72)
        Me.picFalafel.Name = "picFalafel"
        Me.picFalafel.Size = New System.Drawing.Size(223, 169)
        Me.picFalafel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picFalafel.TabIndex = 3
        Me.picFalafel.TabStop = False
        Me.picFalafel.Visible = False
        '
        'lblInternationalSnacks
        '
        Me.lblInternationalSnacks.AutoSize = True
        Me.lblInternationalSnacks.Font = New System.Drawing.Font("Verdana", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInternationalSnacks.Location = New System.Drawing.Point(180, 9)
        Me.lblInternationalSnacks.Name = "lblInternationalSnacks"
        Me.lblInternationalSnacks.Size = New System.Drawing.Size(442, 42)
        Me.lblInternationalSnacks.TabIndex = 4
        Me.lblInternationalSnacks.Text = "International Snacks!"
        '
        'btnBeanBurrito
        '
        Me.btnBeanBurrito.BackColor = System.Drawing.Color.Khaki
        Me.btnBeanBurrito.Location = New System.Drawing.Point(113, 247)
        Me.btnBeanBurrito.Name = "btnBeanBurrito"
        Me.btnBeanBurrito.Size = New System.Drawing.Size(102, 32)
        Me.btnBeanBurrito.TabIndex = 5
        Me.btnBeanBurrito.Text = "Bean Burrito"
        Me.btnBeanBurrito.UseVisualStyleBackColor = False
        '
        'btnFalafel
        '
        Me.btnFalafel.BackColor = System.Drawing.Color.Khaki
        Me.btnFalafel.Location = New System.Drawing.Point(582, 247)
        Me.btnFalafel.Name = "btnFalafel"
        Me.btnFalafel.Size = New System.Drawing.Size(102, 32)
        Me.btnFalafel.TabIndex = 6
        Me.btnFalafel.Text = "Falafel"
        Me.btnFalafel.UseVisualStyleBackColor = False
        '
        'btnGreekYogurt
        '
        Me.btnGreekYogurt.BackColor = System.Drawing.Color.Khaki
        Me.btnGreekYogurt.Location = New System.Drawing.Point(113, 460)
        Me.btnGreekYogurt.Name = "btnGreekYogurt"
        Me.btnGreekYogurt.Size = New System.Drawing.Size(102, 32)
        Me.btnGreekYogurt.TabIndex = 7
        Me.btnGreekYogurt.Text = "Greek Yogurt"
        Me.btnGreekYogurt.UseVisualStyleBackColor = False
        '
        'btnSpringRolls
        '
        Me.btnSpringRolls.BackColor = System.Drawing.Color.Khaki
        Me.btnSpringRolls.Location = New System.Drawing.Point(582, 460)
        Me.btnSpringRolls.Name = "btnSpringRolls"
        Me.btnSpringRolls.Size = New System.Drawing.Size(102, 32)
        Me.btnSpringRolls.TabIndex = 8
        Me.btnSpringRolls.Text = "Spring Rolls"
        Me.btnSpringRolls.UseVisualStyleBackColor = False
        '
        'btnConfirmSnack
        '
        Me.btnConfirmSnack.BackColor = System.Drawing.Color.Khaki
        Me.btnConfirmSnack.Enabled = False
        Me.btnConfirmSnack.Location = New System.Drawing.Point(352, 277)
        Me.btnConfirmSnack.Name = "btnConfirmSnack"
        Me.btnConfirmSnack.Size = New System.Drawing.Size(102, 32)
        Me.btnConfirmSnack.TabIndex = 9
        Me.btnConfirmSnack.Text = "Confirm Snack"
        Me.btnConfirmSnack.UseVisualStyleBackColor = False
        '
        'btnExitWindow
        '
        Me.btnExitWindow.BackColor = System.Drawing.Color.Khaki
        Me.btnExitWindow.Enabled = False
        Me.btnExitWindow.Location = New System.Drawing.Point(349, 422)
        Me.btnExitWindow.Name = "btnExitWindow"
        Me.btnExitWindow.Size = New System.Drawing.Size(102, 32)
        Me.btnExitWindow.TabIndex = 11
        Me.btnExitWindow.Text = "Exit Now"
        Me.btnExitWindow.UseVisualStyleBackColor = False
        Me.btnExitWindow.Visible = False
        '
        'lblConfirmation
        '
        Me.lblConfirmation.AutoSize = True
        Me.lblConfirmation.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConfirmation.Location = New System.Drawing.Point(291, 347)
        Me.lblConfirmation.Name = "lblConfirmation"
        Me.lblConfirmation.Size = New System.Drawing.Size(218, 18)
        Me.lblConfirmation.TabIndex = 12
        Me.lblConfirmation.Text = "Your request has been recieved!"
        Me.lblConfirmation.Visible = False
        '
        'frmIntenationalSnacks
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.NavajoWhite
        Me.ClientSize = New System.Drawing.Size(800, 586)
        Me.Controls.Add(Me.lblConfirmation)
        Me.Controls.Add(Me.btnExitWindow)
        Me.Controls.Add(Me.btnConfirmSnack)
        Me.Controls.Add(Me.btnSpringRolls)
        Me.Controls.Add(Me.btnGreekYogurt)
        Me.Controls.Add(Me.btnFalafel)
        Me.Controls.Add(Me.btnBeanBurrito)
        Me.Controls.Add(Me.lblInternationalSnacks)
        Me.Controls.Add(Me.picFalafel)
        Me.Controls.Add(Me.picBeanBurrito)
        Me.Controls.Add(Me.picGreekYogurt)
        Me.Controls.Add(Me.picSpringRolls)
        Me.Name = "frmIntenationalSnacks"
        Me.Text = "International Snacks"
        CType(Me.picSpringRolls, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picGreekYogurt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBeanBurrito, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFalafel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picSpringRolls As PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents picGreekYogurt As PictureBox
    Friend WithEvents picBeanBurrito As PictureBox
    Friend WithEvents picFalafel As PictureBox
    Friend WithEvents lblInternationalSnacks As Label
    Friend WithEvents btnBeanBurrito As Button
    Friend WithEvents btnFalafel As Button
    Friend WithEvents btnGreekYogurt As Button
    Friend WithEvents btnSpringRolls As Button
    Friend WithEvents btnConfirmSnack As Button
    Friend WithEvents btnExitWindow As Button
    Friend WithEvents lblConfirmation As Label
End Class
