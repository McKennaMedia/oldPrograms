<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVRForward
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
        Me.btnVRCrown = New System.Windows.Forms.Button()
        Me.btnVREarbud = New System.Windows.Forms.Button()
        Me.btnExitWindow = New System.Windows.Forms.Button()
        Me.picVRCrown = New System.Windows.Forms.PictureBox()
        Me.picVREarbud = New System.Windows.Forms.PictureBox()
        Me.lblVRForward = New System.Windows.Forms.Label()
        CType(Me.picVRCrown, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picVREarbud, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnVRCrown
        '
        Me.btnVRCrown.Location = New System.Drawing.Point(147, 303)
        Me.btnVRCrown.Name = "btnVRCrown"
        Me.btnVRCrown.Size = New System.Drawing.Size(121, 37)
        Me.btnVRCrown.TabIndex = 0
        Me.btnVRCrown.Text = "VR Crown"
        Me.btnVRCrown.UseVisualStyleBackColor = True
        '
        'btnVREarbud
        '
        Me.btnVREarbud.Location = New System.Drawing.Point(538, 303)
        Me.btnVREarbud.Name = "btnVREarbud"
        Me.btnVREarbud.Size = New System.Drawing.Size(121, 37)
        Me.btnVREarbud.TabIndex = 1
        Me.btnVREarbud.Text = "VR Earbud"
        Me.btnVREarbud.UseVisualStyleBackColor = True
        '
        'btnExitWindow
        '
        Me.btnExitWindow.Location = New System.Drawing.Point(342, 361)
        Me.btnExitWindow.Name = "btnExitWindow"
        Me.btnExitWindow.Size = New System.Drawing.Size(121, 37)
        Me.btnExitWindow.TabIndex = 2
        Me.btnExitWindow.Text = "Exit Window"
        Me.btnExitWindow.UseVisualStyleBackColor = True
        '
        'picVRCrown
        '
        Me.picVRCrown.Location = New System.Drawing.Point(62, 63)
        Me.picVRCrown.Name = "picVRCrown"
        Me.picVRCrown.Size = New System.Drawing.Size(308, 234)
        Me.picVRCrown.TabIndex = 3
        Me.picVRCrown.TabStop = False
        '
        'picVREarbud
        '
        Me.picVREarbud.Location = New System.Drawing.Point(427, 63)
        Me.picVREarbud.Name = "picVREarbud"
        Me.picVREarbud.Size = New System.Drawing.Size(308, 234)
        Me.picVREarbud.TabIndex = 4
        Me.picVREarbud.TabStop = False
        '
        'lblVRForward
        '
        Me.lblVRForward.AutoSize = True
        Me.lblVRForward.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVRForward.Location = New System.Drawing.Point(299, 21)
        Me.lblVRForward.Name = "lblVRForward"
        Me.lblVRForward.Size = New System.Drawing.Size(205, 39)
        Me.lblVRForward.TabIndex = 5
        Me.lblVRForward.Text = "VR Forward"
        '
        'frmVRForward
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblVRForward)
        Me.Controls.Add(Me.picVREarbud)
        Me.Controls.Add(Me.picVRCrown)
        Me.Controls.Add(Me.btnExitWindow)
        Me.Controls.Add(Me.btnVREarbud)
        Me.Controls.Add(Me.btnVRCrown)
        Me.Name = "frmVRForward"
        Me.Text = "Virtual Reality Headsets"
        CType(Me.picVRCrown, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picVREarbud, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnVRCrown As Button
    Friend WithEvents btnVREarbud As Button
    Friend WithEvents btnExitWindow As Button
    Friend WithEvents picVRCrown As PictureBox
    Friend WithEvents picVREarbud As PictureBox
    Friend WithEvents lblVRForward As Label
End Class
