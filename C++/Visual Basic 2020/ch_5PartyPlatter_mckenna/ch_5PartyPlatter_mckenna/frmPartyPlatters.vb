Public Class frmPartyPlatter
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtLoyaltyPoints.Focus()
        txtLoyaltyPoints.Clear()
        radVeggiePlatter.Checked = True
        radPickup.Checked = True
        lblTotalCost.Text = ""
        radCheesePlatter.Checked = False
        radMeatCheesePlatter.Checked = False
        radMeatPlatter.Checked = False
        radTrifectaPlatter.Checked = False
        radPrepay.Checked = False


    End Sub

    Private Sub frmPartyPlatter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtLoyaltyPoints.Focus()
        txtLoyaltyPoints.Clear()
        radVeggiePlatter.Checked = True
        radPickup.Checked = True
        lblTotalCost.Text = ""
        radCheesePlatter.Checked = False
        radMeatCheesePlatter.Checked = False
        radMeatPlatter.Checked = False
        radTrifectaPlatter.Checked = False
        radPrepay.Checked = False
    End Sub

    Private Sub btnDisplayTotal_Click(sender As Object, e As EventArgs) Handles btnDisplayTotal.Click
        'Discounts from 5%-100% loyalty points from 10-200'
        Dim decDiscount5 As Decimal = 0.05
        Dim decDiscount10 As Decimal = 0.1
        Dim decDiscount15 As Decimal = 0.15
        Dim decDiscount20 As Decimal = 0.2
        Dim decDiscount25 As Decimal = 0.25
        Dim decDiscount30 As Decimal = 0.3
        Dim decDiscount35 As Decimal = 0.35
        Dim decDiscount40 As Decimal = 0.4
        Dim decDiscount45 As Decimal = 0.45
        Dim decDiscount50 As Decimal = 0.5
        Dim decDiscount55 As Decimal = 0.55
        Dim decDiscount60 As Decimal = 0.6
        Dim decDiscount65 As Decimal = 0.65
        Dim decDiscount70 As Decimal = 0.7
        Dim decDiscount75 As Decimal = 0.75
        Dim decDiscount80 As Decimal = 0.8
        Dim decDiscount85 As Decimal = 0.85
        Dim decDiscount90 As Decimal = 0.9
        Dim decDiscount95 As Decimal = 0.95
        Dim decDiscount100 As Decimal = 1
        'discounts from 5%-100%'

        'Cost of platters
        Dim decVeggiePlatter As Decimal = 7.99
        Dim decCheesePlatter As Decimal = 9.99
        Dim decMeatPlatter As Decimal = 12.99
        Dim decMeatCheesePlatter As Decimal = 19.99
        Dim decTrifectaPlatter As Decimal = 29.99
        'Cost of platters'

        Dim decDiscountPrice As Decimal 'how much off the customer gets (discount * subtotal = dicountprice)
        Dim decTotalCost As Decimal 'This is subtotal - discount price = total price

        If radVeggiePlatter.Checked = True Then
            If txtLoyaltyPoints.Text < 10 Then
                lblTotalCost.Text = decVeggiePlatter.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 10 And txtLoyaltyPoints.Text < 20 Then
                decDiscountPrice = decVeggiePlatter * decDiscount5
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 20 And txtLoyaltyPoints.Text < 30 Then
                decDiscountPrice = decVeggiePlatter * decDiscount10
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 30 And txtLoyaltyPoints.Text < 40 Then
                decDiscountPrice = decVeggiePlatter * decDiscount15
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 40 And txtLoyaltyPoints.Text < 50 Then
                decDiscountPrice = decVeggiePlatter * decDiscount20
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 50 And txtLoyaltyPoints.Text < 60 Then
                decDiscountPrice = decVeggiePlatter * decDiscount25
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 60 And txtLoyaltyPoints.Text < 70 Then
                decDiscountPrice = decVeggiePlatter * decDiscount30
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 70 And txtLoyaltyPoints.Text < 80 Then
                decDiscountPrice = decVeggiePlatter * decDiscount35
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 80 And txtLoyaltyPoints.Text < 90 Then
                decDiscountPrice = decVeggiePlatter * decDiscount40
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 90 And txtLoyaltyPoints.Text < 100 Then
                decDiscountPrice = decVeggiePlatter * decDiscount45
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 100 And txtLoyaltyPoints.Text < 110 Then
                decDiscountPrice = decVeggiePlatter * decDiscount50
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 110 And txtLoyaltyPoints.Text < 120 Then
                decDiscountPrice = decVeggiePlatter * decDiscount55
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 120 And txtLoyaltyPoints.Text < 130 Then
                decDiscountPrice = decVeggiePlatter * decDiscount60
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 130 And txtLoyaltyPoints.Text < 140 Then
                decDiscountPrice = decVeggiePlatter * decDiscount65
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 140 And txtLoyaltyPoints.Text < 150 Then
                decDiscountPrice = decVeggiePlatter * decDiscount70
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 150 And txtLoyaltyPoints.Text < 160 Then
                decDiscountPrice = decVeggiePlatter * decDiscount75
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 160 And txtLoyaltyPoints.Text < 170 Then
                decDiscountPrice = decVeggiePlatter * decDiscount80
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 170 And txtLoyaltyPoints.Text < 180 Then
                decDiscountPrice = decVeggiePlatter * decDiscount85
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 180 And txtLoyaltyPoints.Text < 190 Then
                decDiscountPrice = decVeggiePlatter * decDiscount90
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 190 And txtLoyaltyPoints.Text < 200 Then
                decDiscountPrice = decVeggiePlatter * decDiscount95
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("c")
            ElseIf txtLoyaltyPoints.Text = 200 Then
                decDiscountPrice = decVeggiePlatter * decDiscount100
                decTotalCost = decVeggiePlatter - decDiscountPrice
                lblTotalCost.Text = "Free!"
            Else
                MsgBox("We can only offer you a free platter, please enter a maximum of 200 loyalty points", 17, "Invalid Input")

            End If
        End If

        If radCheesePlatter.Checked = True Then
            If txtLoyaltyPoints.Text < 10 Then
                lblTotalCost.Text = decCheesePlatter.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 10 And txtLoyaltyPoints.Text < 20 Then
                decDiscountPrice = decCheesePlatter * decDiscount5
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 20 And txtLoyaltyPoints.Text < 30 Then
                decDiscountPrice = decCheesePlatter * decDiscount10
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 30 And txtLoyaltyPoints.Text < 40 Then
                decDiscountPrice = decCheesePlatter * decDiscount15
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 40 And txtLoyaltyPoints.Text < 50 Then
                decDiscountPrice = decCheesePlatter * decDiscount20
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 50 And txtLoyaltyPoints.Text < 60 Then
                decDiscountPrice = decCheesePlatter * decDiscount25
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 60 And txtLoyaltyPoints.Text < 70 Then
                decDiscountPrice = decCheesePlatter * decDiscount30
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 70 And txtLoyaltyPoints.Text < 80 Then
                decDiscountPrice = decCheesePlatter * decDiscount35
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 80 And txtLoyaltyPoints.Text < 90 Then
                decDiscountPrice = decCheesePlatter * decDiscount40
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 90 And txtLoyaltyPoints.Text < 100 Then
                decDiscountPrice = decCheesePlatter * decDiscount45
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 100 And txtLoyaltyPoints.Text < 110 Then
                decDiscountPrice = decCheesePlatter * decDiscount50
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 110 And txtLoyaltyPoints.Text < 120 Then
                decDiscountPrice = decCheesePlatter * decDiscount55
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 120 And txtLoyaltyPoints.Text < 130 Then
                decDiscountPrice = decCheesePlatter * decDiscount60
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 130 And txtLoyaltyPoints.Text < 140 Then
                decDiscountPrice = decCheesePlatter * decDiscount65
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 140 And txtLoyaltyPoints.Text < 150 Then
                decDiscountPrice = decCheesePlatter * decDiscount70
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 150 And txtLoyaltyPoints.Text < 160 Then
                decDiscountPrice = decCheesePlatter * decDiscount75
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 160 And txtLoyaltyPoints.Text < 170 Then
                decDiscountPrice = decCheesePlatter * decDiscount80
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 170 And txtLoyaltyPoints.Text < 180 Then
                decDiscountPrice = decCheesePlatter * decDiscount85
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 180 And txtLoyaltyPoints.Text < 190 Then
                decDiscountPrice = decCheesePlatter * decDiscount90
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 190 And txtLoyaltyPoints.Text < 200 Then
                decDiscountPrice = decCheesePlatter * decDiscount95
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text = 200 Then
                decDiscountPrice = decCheesePlatter * decDiscount100
                decTotalCost = decCheesePlatter - decDiscountPrice
                lblTotalCost.Text = "Free!"
            Else
                MsgBox("We can only offer you a free platter, please enter a maximum of 200 loyalty points", 17, "Invalid Input")

            End If
        End If
        If radMeatPlatter.Checked = True Then
            If txtLoyaltyPoints.Text < 10 Then
                lblTotalCost.Text = decMeatPlatter.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 10 And txtLoyaltyPoints.Text < 20 Then
                decDiscountPrice = decMeatPlatter * decDiscount5
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 20 And txtLoyaltyPoints.Text < 30 Then
                decDiscountPrice = decMeatPlatter * decDiscount10
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 30 And txtLoyaltyPoints.Text < 40 Then
                decDiscountPrice = decMeatPlatter * decDiscount15
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 40 And txtLoyaltyPoints.Text < 50 Then
                decDiscountPrice = decMeatPlatter * decDiscount20
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 50 And txtLoyaltyPoints.Text < 60 Then
                decDiscountPrice = decMeatPlatter * decDiscount25
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 60 And txtLoyaltyPoints.Text < 70 Then
                decDiscountPrice = decMeatPlatter * decDiscount30
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 70 And txtLoyaltyPoints.Text < 80 Then
                decDiscountPrice = decMeatPlatter * decDiscount35
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 80 And txtLoyaltyPoints.Text < 90 Then
                decDiscountPrice = decMeatPlatter * decDiscount40
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 90 And txtLoyaltyPoints.Text < 100 Then
                decDiscountPrice = decMeatPlatter * decDiscount45
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 100 And txtLoyaltyPoints.Text < 110 Then
                decDiscountPrice = decMeatPlatter * decDiscount50
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 110 And txtLoyaltyPoints.Text < 120 Then
                decDiscountPrice = decMeatPlatter * decDiscount55
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 120 And txtLoyaltyPoints.Text < 130 Then
                decDiscountPrice = decMeatPlatter * decDiscount60
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 130 And txtLoyaltyPoints.Text < 140 Then
                decDiscountPrice = decMeatPlatter * decDiscount65
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 140 And txtLoyaltyPoints.Text < 150 Then
                decDiscountPrice = decMeatPlatter * decDiscount70
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 150 And txtLoyaltyPoints.Text < 160 Then
                decDiscountPrice = decMeatPlatter * decDiscount75
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 160 And txtLoyaltyPoints.Text < 170 Then
                decDiscountPrice = decMeatPlatter * decDiscount80
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 170 And txtLoyaltyPoints.Text < 180 Then
                decDiscountPrice = decMeatPlatter * decDiscount85
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 180 And txtLoyaltyPoints.Text < 190 Then
                decDiscountPrice = decMeatPlatter * decDiscount90
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 190 And txtLoyaltyPoints.Text < 200 Then
                decDiscountPrice = decMeatPlatter * decDiscount95
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text = 200 Then
                decDiscountPrice = decMeatPlatter * decDiscount100
                decTotalCost = decMeatPlatter - decDiscountPrice
                lblTotalCost.Text = "Free!"
            Else
                MsgBox("We can only offer you a free platter, please enter a maximum of 200 loyalty points", 17, "Invalid Input")
            End If
        End If

        If radMeatCheesePlatter.Checked = True Then
            If txtLoyaltyPoints.Text < 10 Then
                lblTotalCost.Text = decMeatCheesePlatter.ToString("c")
            ElseIf txtLoyaltyPoints.Text >= 10 And txtLoyaltyPoints.Text < 20 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount5
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 20 And txtLoyaltyPoints.Text < 30 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount10
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 30 And txtLoyaltyPoints.Text < 40 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount15
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 40 And txtLoyaltyPoints.Text < 50 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount20
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 50 And txtLoyaltyPoints.Text < 60 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount25
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 60 And txtLoyaltyPoints.Text < 70 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount30
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 70 And txtLoyaltyPoints.Text < 80 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount35
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 80 And txtLoyaltyPoints.Text < 90 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount40
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 90 And txtLoyaltyPoints.Text < 100 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount45
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 100 And txtLoyaltyPoints.Text < 110 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount50
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 110 And txtLoyaltyPoints.Text < 120 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount55
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 120 And txtLoyaltyPoints.Text < 130 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount60
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 130 And txtLoyaltyPoints.Text < 140 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount65
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 140 And txtLoyaltyPoints.Text < 150 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount70
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 150 And txtLoyaltyPoints.Text < 160 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount75
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 160 And txtLoyaltyPoints.Text < 170 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount80
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 170 And txtLoyaltyPoints.Text < 180 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount85
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 180 And txtLoyaltyPoints.Text < 190 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount90
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 190 And txtLoyaltyPoints.Text < 200 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount95
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text = 200 Then
                decDiscountPrice = decMeatCheesePlatter * decDiscount100
                decTotalCost = decMeatCheesePlatter - decDiscountPrice
                lblTotalCost.Text = "Free!"
            Else
                MsgBox("We can only offer you a free platter, please enter a maximum of 200 loyalty points", 17, "Invalid Input")
                End If
            End If

        If radTrifectaPlatter.Checked = True Then
            If txtLoyaltyPoints.Text < 10 Then
                lblTotalCost.Text = decTrifectaPlatter.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 10 And txtLoyaltyPoints.Text < 20 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount5
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 20 And txtLoyaltyPoints.Text < 30 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount10
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 30 And txtLoyaltyPoints.Text < 40 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount15
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 40 And txtLoyaltyPoints.Text < 50 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount20
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 50 And txtLoyaltyPoints.Text < 60 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount25
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 60 And txtLoyaltyPoints.Text < 70 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount30
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 70 And txtLoyaltyPoints.Text < 80 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount35
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 80 And txtLoyaltyPoints.Text < 90 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount40
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 90 And txtLoyaltyPoints.Text < 100 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount45
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 100 And txtLoyaltyPoints.Text < 110 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount50
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 110 And txtLoyaltyPoints.Text < 120 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount55
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 120 And txtLoyaltyPoints.Text < 130 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount60
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 130 And txtLoyaltyPoints.Text < 140 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount65
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 140 And txtLoyaltyPoints.Text < 150 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount70
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 150 And txtLoyaltyPoints.Text < 160 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount75
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 160 And txtLoyaltyPoints.Text < 170 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount80
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 170 And txtLoyaltyPoints.Text < 180 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount85
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 180 And txtLoyaltyPoints.Text < 190 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount90
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text >= 190 And txtLoyaltyPoints.Text < 200 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount95
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = decTotalCost.ToString("C")
            ElseIf txtLoyaltyPoints.Text = 200 Then
                decDiscountPrice = decTrifectaPlatter * decDiscount100
                decTotalCost = decTrifectaPlatter - decDiscountPrice
                lblTotalCost.Text = "Free!"
            Else
                MsgBox("We can only offer you a free platter, please enter a maximum of 200 loyalty points", 17, "Invalid Input")
            End If
        End If
    End Sub
End Class
