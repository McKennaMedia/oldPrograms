<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIMAXTheatre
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
        Me.picIMAXTheatre = New System.Windows.Forms.PictureBox()
        Me.cboTicketType = New System.Windows.Forms.ComboBox()
        Me.btnCost = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.lblTicketNumberLead = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtTickets = New System.Windows.Forms.TextBox()
        CType(Me.picIMAXTheatre, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picIMAXTheatre
        '
        Me.picIMAXTheatre.Location = New System.Drawing.Point(0, 0)
        Me.picIMAXTheatre.Name = "picIMAXTheatre"
        Me.picIMAXTheatre.Size = New System.Drawing.Size(388, 447)
        Me.picIMAXTheatre.TabIndex = 0
        Me.picIMAXTheatre.TabStop = False
        '
        'cboTicketType
        '
        Me.cboTicketType.FormattingEnabled = True
        Me.cboTicketType.Items.AddRange(New Object() {"Matinee ($16)", "Evening($27)"})
        Me.cboTicketType.Location = New System.Drawing.Point(530, 94)
        Me.cboTicketType.Name = "cboTicketType"
        Me.cboTicketType.Size = New System.Drawing.Size(121, 21)
        Me.cboTicketType.TabIndex = 1
        '
        'btnCost
        '
        Me.btnCost.Location = New System.Drawing.Point(565, 271)
        Me.btnCost.Name = "btnCost"
        Me.btnCost.Size = New System.Drawing.Size(75, 23)
        Me.btnCost.TabIndex = 2
        Me.btnCost.Text = "Ticket Cost"
        Me.btnCost.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(565, 329)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 3
        Me.btnClear.Text = "Clear Form"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Location = New System.Drawing.Point(537, 38)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(111, 13)
        Me.lblHeader.TabIndex = 4
        Me.lblHeader.Text = "IMAX Theatre Tickets"
        '
        'lblTicketNumberLead
        '
        Me.lblTicketNumberLead.AutoSize = True
        Me.lblTicketNumberLead.Location = New System.Drawing.Point(543, 148)
        Me.lblTicketNumberLead.Name = "lblTicketNumberLead"
        Me.lblTicketNumberLead.Size = New System.Drawing.Size(97, 13)
        Me.lblTicketNumberLead.TabIndex = 5
        Me.lblTicketNumberLead.Text = "Number of Tickets:"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(537, 396)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(140, 13)
        Me.lblTotal.TabIndex = 6
        Me.lblTotal.Text = "XXXXXXXXXXXXXXXXXXX"
        '
        'txtTickets
        '
        Me.txtTickets.Location = New System.Drawing.Point(580, 204)
        Me.txtTickets.Name = "txtTickets"
        Me.txtTickets.Size = New System.Drawing.Size(25, 20)
        Me.txtTickets.TabIndex = 7
        Me.txtTickets.Text = "XX"
        '
        'frmIMAXTheatre
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtTickets)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTicketNumberLead)
        Me.Controls.Add(Me.lblHeader)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCost)
        Me.Controls.Add(Me.cboTicketType)
        Me.Controls.Add(Me.picIMAXTheatre)
        Me.Name = "frmIMAXTheatre"
        Me.Text = "Purchase IMAX Theatre Tickets"
        CType(Me.picIMAXTheatre, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picIMAXTheatre As PictureBox
    Friend WithEvents cboTicketType As ComboBox
    Friend WithEvents btnCost As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lblHeader As Label
    Friend WithEvents lblTicketNumberLead As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtTickets As TextBox
End Class
