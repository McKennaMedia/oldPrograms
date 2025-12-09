Public Class frmVRForward
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles picVRCrown.Click

    End Sub

    Private Sub frmVRForward_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub picVREarbud_Click(sender As Object, e As EventArgs) Handles picVREarbud.Click

    End Sub

    Private Sub btnVRCrown_Click(sender As Object, e As EventArgs) Handles btnVRCrown.Click
        picVRCrown.Visible = True
        btnExitWindow.Enabled = True
        picVREarbud.Visible = False

    End Sub

    Private Sub btnVREarbud_Click(sender As Object, e As EventArgs) Handles btnVREarbud.Click
        picVREarbud.Visible = True
        picVRCrown.Visible = False
        btnExitWindow.Enabled = True

    End Sub

    Private Sub btnExitWindow_Click(sender As Object, e As EventArgs) Handles btnExitWindow.Click
        Close()

    End Sub
End Class
