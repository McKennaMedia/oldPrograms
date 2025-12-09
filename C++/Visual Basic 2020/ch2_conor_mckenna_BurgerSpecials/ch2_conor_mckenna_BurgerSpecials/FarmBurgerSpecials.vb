Public Class frmBurgerSpecials
    Private Sub btnSelectMeal_Click(sender As Object, e As EventArgs) Handles btnSelectMeal.Click
        btnExitWindow.Enabled = True
        lblEnjoy.Visible = True
        btnPrimeBeef.Enabled = False
        btnVeggie.Enabled = False
        btnSelectMeal.Enabled = False


    End Sub

    Private Sub btnPrimeBeef_Click(sender As Object, e As EventArgs) Handles btnPrimeBeef.Click
        picPrimeBeef.Visible = True
        picVeggie.Visible = False
        btnSelectMeal.Enabled = True

    End Sub

    Private Sub btnVeggie_Click(sender As Object, e As EventArgs) Handles btnVeggie.Click
        picVeggie.Visible = True
        picPrimeBeef.Visible = False
        btnSelectMeal.Enabled = True


    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()

    End Sub
End Class
