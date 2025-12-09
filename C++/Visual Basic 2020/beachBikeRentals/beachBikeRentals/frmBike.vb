Public Class frmBeachBikeRentals

    'cost per bike renatal- used in mulytiple procedures'
    Const _cdecPricePerDay As Decimal = 9.95

    Private Sub txtNumberOfDays_TextChanged(sender As Object, e As EventArgs) Handles txtNumberOfDays.TextChanged
        txtNumberOfDays.Focus()
    End Sub

    Private Sub MaskedTextBox1_MaskInputRejected(sender As Object, e As MaskInputRejectedEventArgs)

    End Sub

    Private Sub lblTotalCost_Click(sender As Object, e As EventArgs) Handles lblTotalCostOfBikeRental.Click

    End Sub

    Private Sub btnCost_Click(sender As Object, e As EventArgs) Handles btnCost.Click
        Dim strNumberOfDays As String
        Dim intNumberOfDays As Integer
        Dim decTotalCost As Decimal

        strNumberOfDays = txtNumberOfDays.Text
        intNumberOfDays = Convert.ToInt32(strNumberOfDays)
        decTotalCost = intNumberOfDays * _cdecPricePerDay
        lblTotalCost.Text = decTotalCost.ToString("C")

    End Sub

    Private Sub frmBeachBikeRentals_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub lblTotalCost_Click_1(sender As Object, e As EventArgs) Handles lblTotalCost.Click
        lblTotalCost.Text = ""
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtNumberOfDays.Clear()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub txtTotalCost_TextChanged(sender As Object, e As EventArgs)

    End Sub
End Class
