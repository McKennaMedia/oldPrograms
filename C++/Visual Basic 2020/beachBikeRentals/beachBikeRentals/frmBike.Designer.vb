<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBeachBikeRentals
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
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.lblCostHeading = New System.Windows.Forms.Label()
        Me.picBikeLady = New System.Windows.Forms.PictureBox()
        Me.txtNumberOfDays = New System.Windows.Forms.TextBox()
        Me.lblTotalCostOfBikeRental = New System.Windows.Forms.Label()
        Me.lblRentalDays = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.btnCost = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        CType(Me.picBikeLady, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Font = New System.Drawing.Font("Tahoma", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.Location = New System.Drawing.Point(143, 34)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(354, 42)
        Me.lblHeader.TabIndex = 0
        Me.lblHeader.Text = "Beach Bike Rentals"
        '
        'lblCostHeading
        '
        Me.lblCostHeading.AutoSize = True
        Me.lblCostHeading.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostHeading.Location = New System.Drawing.Point(263, 103)
        Me.lblCostHeading.Name = "lblCostHeading"
        Me.lblCostHeading.Size = New System.Drawing.Size(115, 21)
        Me.lblCostHeading.TabIndex = 1
        Me.lblCostHeading.Text = "$9.95 per Day"
        '
        'picBikeLady
        '
        Me.picBikeLady.Location = New System.Drawing.Point(12, 363)
        Me.picBikeLady.Name = "picBikeLady"
        Me.picBikeLady.Size = New System.Drawing.Size(616, 295)
        Me.picBikeLady.TabIndex = 2
        Me.picBikeLady.TabStop = False
        '
        'txtNumberOfDays
        '
        Me.txtNumberOfDays.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumberOfDays.Location = New System.Drawing.Point(434, 147)
        Me.txtNumberOfDays.Name = "txtNumberOfDays"
        Me.txtNumberOfDays.Size = New System.Drawing.Size(30, 27)
        Me.txtNumberOfDays.TabIndex = 4
        Me.txtNumberOfDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblTotalCostOfBikeRental
        '
        Me.lblTotalCostOfBikeRental.AutoSize = True
        Me.lblTotalCostOfBikeRental.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCostOfBikeRental.Location = New System.Drawing.Point(205, 197)
        Me.lblTotalCostOfBikeRental.Name = "lblTotalCostOfBikeRental"
        Me.lblTotalCostOfBikeRental.Size = New System.Drawing.Size(201, 21)
        Me.lblTotalCostOfBikeRental.TabIndex = 6
        Me.lblTotalCostOfBikeRental.Text = "Total Cost of Bike Rental:"
        '
        'lblRentalDays
        '
        Me.lblRentalDays.AutoSize = True
        Me.lblRentalDays.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRentalDays.Location = New System.Drawing.Point(214, 147)
        Me.lblRentalDays.Name = "lblRentalDays"
        Me.lblRentalDays.Size = New System.Drawing.Size(192, 21)
        Me.lblRentalDays.TabIndex = 7
        Me.lblRentalDays.Text = "Number of Rental Days:"
        '
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.Location = New System.Drawing.Point(430, 197)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(0, 21)
        Me.lblTotalCost.TabIndex = 9
        '
        'btnCost
        '
        Me.btnCost.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.btnCost.Location = New System.Drawing.Point(67, 299)
        Me.btnCost.Name = "btnCost"
        Me.btnCost.Size = New System.Drawing.Size(89, 37)
        Me.btnCost.TabIndex = 10
        Me.btnCost.Text = "Find Cost"
        Me.btnCost.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Location = New System.Drawing.Point(276, 299)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(89, 37)
        Me.btnClear.TabIndex = 11
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.btnExit.Location = New System.Drawing.Point(477, 299)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(89, 37)
        Me.btnExit.TabIndex = 12
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'frmBeachBikeRentals
        '
        Me.AcceptButton = Me.btnCost
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(640, 670)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCost)
        Me.Controls.Add(Me.lblTotalCost)
        Me.Controls.Add(Me.lblRentalDays)
        Me.Controls.Add(Me.lblTotalCostOfBikeRental)
        Me.Controls.Add(Me.txtNumberOfDays)
        Me.Controls.Add(Me.picBikeLady)
        Me.Controls.Add(Me.lblCostHeading)
        Me.Controls.Add(Me.lblHeader)
        Me.Name = "frmBeachBikeRentals"
        Me.Text = "Beach Bike Rentals"
        CType(Me.picBikeLady, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeader As Label
    Friend WithEvents lblCostHeading As Label
    Friend WithEvents picBikeLady As PictureBox
    Friend WithEvents txtNumberOfDays As TextBox
    Friend WithEvents lblTotalCostOfBikeRental As Label
    Friend WithEvents lblRentalDays As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents btnCost As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
End Class
