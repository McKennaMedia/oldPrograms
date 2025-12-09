Public Class frmIntenationalSnacks
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnBeanBurrito_Click(sender As Object, e As EventArgs) Handles btnBeanBurrito.Click
        picBeanBurrito.Visible = True
        picFalafel.Visible = False
        picGreekYogurt.Visible = False
        picSpringRolls.Visible = False
        btnConfirmSnack.Enabled = True


    End Sub

    Private Sub btnFalafel_Click(sender As Object, e As EventArgs) Handles btnFalafel.Click
        picFalafel.Visible = True
        picBeanBurrito.Visible = False
        picGreekYogurt.Visible = False
        picSpringRolls.Visible = False
        btnConfirmSnack.Enabled = True

    End Sub

    Private Sub btnGreekYogurt_Click(sender As Object, e As EventArgs) Handles btnGreekYogurt.Click
        picGreekYogurt.Visible = True
        picFalafel.Visible = False
        picBeanBurrito.Visible = False
        picSpringRolls.Visible = False
        btnConfirmSnack.Enabled = True

    End Sub

    Private Sub btnSpringRolls_Click(sender As Object, e As EventArgs) Handles btnSpringRolls.Click
        picSpringRolls.Visible = True
        picBeanBurrito.Visible = False
        picGreekYogurt.Visible = False
        picFalafel.Visible = False
        btnConfirmSnack.Enabled = True

    End Sub

    Private Sub btnConfirmSnack_Click(sender As Object, e As EventArgs) Handles btnConfirmSnack.Click
        btnFalafel.Enabled = False
        btnSpringRolls.Enabled = False
        btnGreekYogurt.Enabled = False
        btnBeanBurrito.Enabled = False
        btnExitWindow.Enabled = True
        lblConfirmation.Visible = True
        btnExitWindow.Visible = True

    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()

    End Sub
End Class
