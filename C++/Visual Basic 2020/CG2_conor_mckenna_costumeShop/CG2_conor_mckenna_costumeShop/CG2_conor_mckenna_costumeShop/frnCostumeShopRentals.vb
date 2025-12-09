Public Class frmCostumeShop
    Private Sub txtPriceOfRenaissanceFair_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnRenaissanceFair_Click(sender As Object, e As EventArgs) Handles btnRenaissanceFair.Click
        picRenaissanceFair.Visible = True
        picStormtrooper.Visible = False
        picBatmanBatgirl.Visible = False
        picPirate.Visible = False
        btnConfirmation.Enabled = True
        lblRenaissanceCost.Visible = True
        lblBatmanCost.Visible = False
        lblPirateCost.Visible = False
        lblStormtrooperCost.Visible = False





    End Sub

    Private Sub btnStormtrooper_Click(sender As Object, e As EventArgs) Handles btnStormtrooper.Click
        picStormtrooper.Visible = True
        picPirate.Visible = False
        picBatmanBatgirl.Visible = False
        picRenaissanceFair.Visible = False
        btnConfirmation.Enabled = True
        lblRenaissanceCost.Visible = False
        lblBatmanCost.Visible = False
        lblPirateCost.Visible = False
        lblStormtrooperCost.Visible = True


    End Sub

    Private Sub btnExitNow_Click(sender As Object, e As EventArgs) Handles btnExitNow.Click
        Close()
    End Sub

    Private Sub btnBatmanBatgirl_Click(sender As Object, e As EventArgs) Handles btnBatmanBatgirl.Click
        picBatmanBatgirl.Visible = True
        picRenaissanceFair.Visible = False
        picStormtrooper.Visible = False
        picPirate.Visible = False
        btnConfirmation.Enabled = True
        lblRenaissanceCost.Visible = False
        lblBatmanCost.Visible = True
        lblPirateCost.Visible = False
        lblStormtrooperCost.Visible = False


    End Sub

    Private Sub btnPirate_Click(sender As Object, e As EventArgs) Handles btnPirate.Click
        picPirate.Visible = True
        picRenaissanceFair.Visible = False
        picBatmanBatgirl.Visible = False
        picStormtrooper.Visible = False
        btnConfirmation.Enabled = True
        lblRenaissanceCost.Visible = False
        lblBatmanCost.Visible = False
        lblPirateCost.Visible = True
        lblStormtrooperCost.Visible = False


    End Sub

    Private Sub btnConfirmation_Click(sender As Object, e As EventArgs) Handles btnConfirmation.Click
        btnPirate.Enabled = False
        btnRenaissanceFair.Enabled = False
        btnStormtrooper.Enabled = False
        btnBatmanBatgirl.Enabled = False
        btnExitNow.Enabled = True
        txtConfirmation.Visible = True
        btnExitNow.Visible = True

    End Sub
End Class
