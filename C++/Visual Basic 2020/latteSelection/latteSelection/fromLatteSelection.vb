Public Class fromLatteSelection
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblHeading.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub lblHeading_Click(sender As Object, e As EventArgs) Handles lblHeading.Click

    End Sub

    Private Sub btnMocha_Click(sender As Object, e As EventArgs) Handles btnMocha.Click
        picPumpkin.Visible = False     'this makes the picPumpkin visable, disables picMocha and'
        picMocha.Visible = True        'enables select latte button and exit window button'
        btnSelectLatte.Enabled = True
        btnExitWindow.Enabled = True
        btnSelectLatte.Visible = True
        btnExitWindow.Visible = True


    End Sub

    Private Sub btnPumpkin_Click(sender As Object, e As EventArgs) Handles btnPumpkin.Click
        picPumpkin.Visible = True
        picMocha.Visible = False
        btnSelectLatte.Enabled = True
        btnExitWindow.Enabled = True
        btnSelectLatte.Visible = True
        btnExitWindow.Visible = True


    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()

    End Sub

    Private Sub picPumpkin_Click(sender As Object, e As EventArgs) Handles picPumpkin.Click

    End Sub

    Private Sub btnSelectLatte_Click(sender As Object, e As EventArgs) Handles btnSelectLatte.Click
        txtconfirmationOfPurchase.Visible = True  'this line of code is great'

    End Sub

    Private Sub txtconfirmationOfPurchase_TextChanged(sender As Object, e As EventArgs) Handles txtconfirmationOfPurchase.TextChanged

    End Sub
End Class
