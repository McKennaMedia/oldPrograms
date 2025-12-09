<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFitnessTrackerApp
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
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.lblHeadingInfo = New System.Windows.Forms.Label()
        Me.lblUsersFirstName = New System.Windows.Forms.Label()
        Me.lblUsersBirthDate = New System.Windows.Forms.Label()
        Me.lblEnterBirthDay = New System.Windows.Forms.Label()
        Me.lblEnterBirthMonth = New System.Windows.Forms.Label()
        Me.lblEnterBirthYear = New System.Windows.Forms.Label()
        Me.lblCurrentDate = New System.Windows.Forms.Label()
        Me.lblEnterCurrentDay = New System.Windows.Forms.Label()
        Me.lblEnterCurrentMonth = New System.Windows.Forms.Label()
        Me.lblEnterCurrentYear = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtBirthYear = New System.Windows.Forms.TextBox()
        Me.txtBirthMonth = New System.Windows.Forms.TextBox()
        Me.txtBirthDay = New System.Windows.Forms.TextBox()
        Me.txtCurrentYear = New System.Windows.Forms.TextBox()
        Me.txtCurrentMonth = New System.Windows.Forms.TextBox()
        Me.txtCurrentDay = New System.Windows.Forms.TextBox()
        Me.btnCalculateHoursExercised = New System.Windows.Forms.Button()
        Me.btnCLearData = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lblTotalExerciseInLifeTime = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Century", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.Location = New System.Drawing.Point(231, 22)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(338, 38)
        Me.lblHeading.TabIndex = 2
        Me.lblHeading.Text = "Fitness Tracker App"
        '
        'lblHeadingInfo
        '
        Me.lblHeadingInfo.AutoSize = True
        Me.lblHeadingInfo.Font = New System.Drawing.Font("Century", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingInfo.Location = New System.Drawing.Point(166, 87)
        Me.lblHeadingInfo.Name = "lblHeadingInfo"
        Me.lblHeadingInfo.Size = New System.Drawing.Size(469, 40)
        Me.lblHeadingInfo.TabIndex = 3
        Me.lblHeadingInfo.Text = "Enter your first name, birthdate, and current date to calculate " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "the hours you h" &
    "ave worked out in your lifetime!"
        Me.lblHeadingInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUsersFirstName
        '
        Me.lblUsersFirstName.AutoSize = True
        Me.lblUsersFirstName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsersFirstName.Location = New System.Drawing.Point(362, 141)
        Me.lblUsersFirstName.Name = "lblUsersFirstName"
        Me.lblUsersFirstName.Size = New System.Drawing.Size(76, 16)
        Me.lblUsersFirstName.TabIndex = 4
        Me.lblUsersFirstName.Text = "First Name:"
        '
        'lblUsersBirthDate
        '
        Me.lblUsersBirthDate.AutoSize = True
        Me.lblUsersBirthDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsersBirthDate.Location = New System.Drawing.Point(86, 164)
        Me.lblUsersBirthDate.Name = "lblUsersBirthDate"
        Me.lblUsersBirthDate.Size = New System.Drawing.Size(161, 16)
        Me.lblUsersBirthDate.TabIndex = 5
        Me.lblUsersBirthDate.Text = "Birth Date (Numeric Form)"
        '
        'lblEnterBirthDay
        '
        Me.lblEnterBirthDay.AutoSize = True
        Me.lblEnterBirthDay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterBirthDay.Location = New System.Drawing.Point(86, 233)
        Me.lblEnterBirthDay.Name = "lblEnterBirthDay"
        Me.lblEnterBirthDay.Size = New System.Drawing.Size(36, 16)
        Me.lblEnterBirthDay.TabIndex = 6
        Me.lblEnterBirthDay.Text = "Day:"
        '
        'lblEnterBirthMonth
        '
        Me.lblEnterBirthMonth.AutoSize = True
        Me.lblEnterBirthMonth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterBirthMonth.Location = New System.Drawing.Point(86, 195)
        Me.lblEnterBirthMonth.Name = "lblEnterBirthMonth"
        Me.lblEnterBirthMonth.Size = New System.Drawing.Size(47, 16)
        Me.lblEnterBirthMonth.TabIndex = 7
        Me.lblEnterBirthMonth.Text = "Month:"
        '
        'lblEnterBirthYear
        '
        Me.lblEnterBirthYear.AutoSize = True
        Me.lblEnterBirthYear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterBirthYear.Location = New System.Drawing.Point(86, 273)
        Me.lblEnterBirthYear.Name = "lblEnterBirthYear"
        Me.lblEnterBirthYear.Size = New System.Drawing.Size(40, 16)
        Me.lblEnterBirthYear.TabIndex = 8
        Me.lblEnterBirthYear.Text = "Year:"
        '
        'lblCurrentDate
        '
        Me.lblCurrentDate.AutoSize = True
        Me.lblCurrentDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrentDate.Location = New System.Drawing.Point(521, 164)
        Me.lblCurrentDate.Name = "lblCurrentDate"
        Me.lblCurrentDate.Size = New System.Drawing.Size(177, 16)
        Me.lblCurrentDate.TabIndex = 9
        Me.lblCurrentDate.Text = "Current Date (Numeric Form)"
        '
        'lblEnterCurrentDay
        '
        Me.lblEnterCurrentDay.AutoSize = True
        Me.lblEnterCurrentDay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterCurrentDay.Location = New System.Drawing.Point(521, 233)
        Me.lblEnterCurrentDay.Name = "lblEnterCurrentDay"
        Me.lblEnterCurrentDay.Size = New System.Drawing.Size(36, 16)
        Me.lblEnterCurrentDay.TabIndex = 10
        Me.lblEnterCurrentDay.Text = "Day:"
        '
        'lblEnterCurrentMonth
        '
        Me.lblEnterCurrentMonth.AutoSize = True
        Me.lblEnterCurrentMonth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterCurrentMonth.Location = New System.Drawing.Point(521, 195)
        Me.lblEnterCurrentMonth.Name = "lblEnterCurrentMonth"
        Me.lblEnterCurrentMonth.Size = New System.Drawing.Size(47, 16)
        Me.lblEnterCurrentMonth.TabIndex = 11
        Me.lblEnterCurrentMonth.Text = "Month:"
        '
        'lblEnterCurrentYear
        '
        Me.lblEnterCurrentYear.AutoSize = True
        Me.lblEnterCurrentYear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterCurrentYear.Location = New System.Drawing.Point(521, 273)
        Me.lblEnterCurrentYear.Name = "lblEnterCurrentYear"
        Me.lblEnterCurrentYear.Size = New System.Drawing.Size(40, 16)
        Me.lblEnterCurrentYear.TabIndex = 12
        Me.lblEnterCurrentYear.Text = "Year:"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(361, 160)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(79, 20)
        Me.txtFirstName.TabIndex = 1
        Me.txtFirstName.Text = "XXXXXXXXXX"
        Me.txtFirstName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtBirthYear
        '
        Me.txtBirthYear.Location = New System.Drawing.Point(157, 273)
        Me.txtBirthYear.Name = "txtBirthYear"
        Me.txtBirthYear.Size = New System.Drawing.Size(45, 20)
        Me.txtBirthYear.TabIndex = 4
        Me.txtBirthYear.Text = "XXXX"
        Me.txtBirthYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtBirthMonth
        '
        Me.txtBirthMonth.Location = New System.Drawing.Point(157, 194)
        Me.txtBirthMonth.Name = "txtBirthMonth"
        Me.txtBirthMonth.Size = New System.Drawing.Size(26, 20)
        Me.txtBirthMonth.TabIndex = 2
        Me.txtBirthMonth.Text = "XX"
        Me.txtBirthMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtBirthDay
        '
        Me.txtBirthDay.Location = New System.Drawing.Point(157, 232)
        Me.txtBirthDay.Name = "txtBirthDay"
        Me.txtBirthDay.Size = New System.Drawing.Size(26, 20)
        Me.txtBirthDay.TabIndex = 3
        Me.txtBirthDay.Text = "X"
        Me.txtBirthDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtCurrentYear
        '
        Me.txtCurrentYear.Location = New System.Drawing.Point(590, 273)
        Me.txtCurrentYear.Name = "txtCurrentYear"
        Me.txtCurrentYear.Size = New System.Drawing.Size(45, 20)
        Me.txtCurrentYear.TabIndex = 7
        Me.txtCurrentYear.Text = "XXXX"
        Me.txtCurrentYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtCurrentMonth
        '
        Me.txtCurrentMonth.Location = New System.Drawing.Point(590, 194)
        Me.txtCurrentMonth.Name = "txtCurrentMonth"
        Me.txtCurrentMonth.Size = New System.Drawing.Size(26, 20)
        Me.txtCurrentMonth.TabIndex = 5
        Me.txtCurrentMonth.Text = "XX"
        Me.txtCurrentMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtCurrentDay
        '
        Me.txtCurrentDay.Location = New System.Drawing.Point(590, 232)
        Me.txtCurrentDay.Name = "txtCurrentDay"
        Me.txtCurrentDay.Size = New System.Drawing.Size(26, 20)
        Me.txtCurrentDay.TabIndex = 6
        Me.txtCurrentDay.Text = "X"
        Me.txtCurrentDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnCalculateHoursExercised
        '
        Me.btnCalculateHoursExercised.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCalculateHoursExercised.Location = New System.Drawing.Point(157, 383)
        Me.btnCalculateHoursExercised.Name = "btnCalculateHoursExercised"
        Me.btnCalculateHoursExercised.Size = New System.Drawing.Size(81, 39)
        Me.btnCalculateHoursExercised.TabIndex = 8
        Me.btnCalculateHoursExercised.Text = "Calculate Hours"
        Me.btnCalculateHoursExercised.UseVisualStyleBackColor = True
        '
        'btnCLearData
        '
        Me.btnCLearData.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCLearData.Location = New System.Drawing.Point(360, 383)
        Me.btnCLearData.Name = "btnCLearData"
        Me.btnCLearData.Size = New System.Drawing.Size(81, 39)
        Me.btnCLearData.TabIndex = 9
        Me.btnCLearData.Text = "Clear"
        Me.btnCLearData.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(590, 383)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(81, 39)
        Me.btnExit.TabIndex = 10
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'lblTotalExerciseInLifeTime
        '
        Me.lblTotalExerciseInLifeTime.AutoSize = True
        Me.lblTotalExerciseInLifeTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalExerciseInLifeTime.Location = New System.Drawing.Point(188, 319)
        Me.lblTotalExerciseInLifeTime.Name = "lblTotalExerciseInLifeTime"
        Me.lblTotalExerciseInLifeTime.Size = New System.Drawing.Size(424, 64)
        Me.lblTotalExerciseInLifeTime.TabIndex = 24
        Me.lblTotalExerciseInLifeTime.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblTotalExerciseInLifeTime.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'frmFitnessTrackerApp
        '
        Me.AcceptButton = Me.btnCalculateHoursExercised
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.CancelButton = Me.btnCLearData
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTotalExerciseInLifeTime)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCLearData)
        Me.Controls.Add(Me.btnCalculateHoursExercised)
        Me.Controls.Add(Me.txtCurrentDay)
        Me.Controls.Add(Me.txtCurrentMonth)
        Me.Controls.Add(Me.txtCurrentYear)
        Me.Controls.Add(Me.txtBirthDay)
        Me.Controls.Add(Me.txtBirthMonth)
        Me.Controls.Add(Me.txtBirthYear)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.lblEnterCurrentYear)
        Me.Controls.Add(Me.lblEnterCurrentMonth)
        Me.Controls.Add(Me.lblEnterCurrentDay)
        Me.Controls.Add(Me.lblCurrentDate)
        Me.Controls.Add(Me.lblEnterBirthYear)
        Me.Controls.Add(Me.lblEnterBirthMonth)
        Me.Controls.Add(Me.lblEnterBirthDay)
        Me.Controls.Add(Me.lblUsersBirthDate)
        Me.Controls.Add(Me.lblUsersFirstName)
        Me.Controls.Add(Me.lblHeadingInfo)
        Me.Controls.Add(Me.lblHeading)
        Me.Name = "frmFitnessTrackerApp"
        Me.Text = "Fittness Tracker App"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblHeadingInfo As Label
    Friend WithEvents lblUsersFirstName As Label
    Friend WithEvents lblUsersBirthDate As Label
    Friend WithEvents lblEnterBirthDay As Label
    Friend WithEvents lblEnterBirthMonth As Label
    Friend WithEvents lblEnterBirthYear As Label
    Friend WithEvents lblCurrentDate As Label
    Friend WithEvents lblEnterCurrentDay As Label
    Friend WithEvents lblEnterCurrentMonth As Label
    Friend WithEvents lblEnterCurrentYear As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtBirthYear As TextBox
    Friend WithEvents txtBirthMonth As TextBox
    Friend WithEvents txtBirthDay As TextBox
    Friend WithEvents txtCurrentYear As TextBox
    Friend WithEvents txtCurrentMonth As TextBox
    Friend WithEvents txtCurrentDay As TextBox
    Friend WithEvents btnCalculateHoursExercised As Button
    Friend WithEvents btnCLearData As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblTotalExerciseInLifeTime As Label
End Class
