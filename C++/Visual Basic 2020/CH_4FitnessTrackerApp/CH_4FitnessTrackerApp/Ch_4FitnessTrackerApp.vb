Public Class frmFitnessTrackerApp

    Const _cintYear As Integer = 365
    Const _cintMonth As Integer = 30
    Const _cdecWeeklyExcercise As Decimal = 168.0
    Const _cdecDaysInWeek As Decimal = 7.0
    Const _cdecHoursOfExcercisePerDay As Decimal = _cdecWeeklyExcercise / _cdecDaysInWeek


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()

    End Sub

    Private Sub btnCLearData_Click(sender As Object, e As EventArgs) Handles btnCLearData.Click
        txtBirthDay.Clear()
        txtBirthMonth.Clear()
        txtBirthYear.Clear()
        txtCurrentDay.Clear()
        txtCurrentMonth.Clear()
        txtCurrentYear.Clear()
        txtFirstName.Clear()
        lblTotalExerciseInLifeTime.Text = ""
        txtFirstName.Focus()

    End Sub

    Private Sub frmFitnessTrackerApp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtBirthDay.Clear()
        txtBirthMonth.Clear()
        txtBirthYear.Clear()
        txtCurrentDay.Clear()
        txtCurrentMonth.Clear()
        txtCurrentYear.Clear()
        txtFirstName.Clear()
        lblTotalExerciseInLifeTime.Text = ""
        txtFirstName.Focus()
    End Sub

    Private Sub btnCalculateHoursExercised_Click(sender As Object, e As EventArgs) Handles btnCalculateHoursExercised.Click
        Dim strBirthDay As String  ' calculating users birth date into single days'
        Dim intBirthday As Integer

        strBirthDay = txtBirthDay.Text 'birthday to int
        intBirthday = Convert.ToInt32(strBirthDay)


        Dim strBirthMonth As String
        Dim intBirthMonth As Integer
        Dim intTotalMonthInDays As Integer

        strBirthMonth = txtBirthMonth.Text
        intBirthMonth = Convert.ToInt32(strBirthMonth) 'birth month to int

        intTotalMonthInDays = _cintMonth * intBirthMonth ' birth month to days

        Dim strBirthYear As String
        Dim intBirthYear As Integer
        Dim intTotalYearInDays As Integer


        strBirthYear = txtBirthYear.Text
        intBirthYear = Convert.ToInt32(strBirthYear) 'birth year to int

        intTotalYearInDays = _cintYear * intBirthYear ' birth year to days

        Dim intBirthDateInDays As Integer

        intBirthDateInDays = intBirthday + intTotalMonthInDays + intTotalYearInDays
        ' end of calculating users birth date into days'

        'Calculating current date into single days'

        Dim strCurrentDay As String
        Dim intCurrentDay As Integer

        strCurrentDay = txtCurrentDay.Text  'current day to int
        intCurrentDay = Convert.ToInt32(strCurrentDay)

        Dim strCurrentMonth As String
        Dim intCurrentMonth As Integer
        Dim intCurrentMonthInDays As Integer


        strCurrentMonth = txtCurrentMonth.Text
        intCurrentMonth = Convert.ToInt32(strCurrentMonth) 'current month to int

        intCurrentMonthInDays = _cintMonth * intCurrentMonth 'set current months into single days


        Dim strCurrentYear As String
        Dim intCurrentYear As Integer
        Dim intCurrentYearInDays As Integer


        strCurrentYear = txtCurrentYear.Text
        intCurrentYear = Convert.ToInt32(strCurrentYear) 'current year to int

        intCurrentYearInDays = _cintYear * intCurrentYear 'set current year to single days

        'add up current day, month in days, and year in days, to get total days
        Dim intCurrentDateInDays As Integer

        intCurrentDateInDays = intCurrentDay + intCurrentMonthInDays + intCurrentYearInDays

        'subtract users birthdate in days from current date in days
        'to get total days they have been alive

        Dim intTotalDaysAlive As Integer

        intTotalDaysAlive = intCurrentDateInDays - intBirthDateInDays  ' total days the user has been alive

        'calculate how many hours they work out per day by dividing 2.5 by 7 using constants

        Dim decTotalHoursPerDay As Decimal

        decTotalHoursPerDay = _cdecHoursOfExcercisePerDay * intTotalDaysAlive

        'DISPLAY their hours worked out in their lifetime
        'along with their first name

        lblTotalExerciseInLifeTime.Text = txtFirstName.Text & " you have worked out " & decTotalHoursPerDay.ToString("N2") & " hours in you life time!"





    End Sub

    Private Sub lblHeading_Click(sender As Object, e As EventArgs) Handles lblHeading.Click

    End Sub
End Class
