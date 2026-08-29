Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms


Public Class Form1


    ' =========================================================
    ' FORM LOAD
    ' =========================================================

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        SetupAnimalComboBox()

        SetupButtons()

        CreateAnimalCards()

        LogMessage(
            "Zoo Management System started."
        )

        LogMessage(
            "Select an animal and choose an action."
        )

    End Sub


    ' =========================================================
    ' COMBOBOX
    ' =========================================================

    Private Sub SetupAnimalComboBox()

        cmbAnimal.Items.Clear()

        cmbAnimal.Items.Add("Lion")

        cmbAnimal.Items.Add("Duck")

        cmbAnimal.Items.Add("Fish")

        cmbAnimal.Items.Add("Eagle")

        cmbAnimal.SelectedIndex = 0

    End Sub


    ' =========================================================
    ' CREATE ANIMAL CARDS
    ' =========================================================

    Private Sub CreateAnimalCards()

        pnlCards.Controls.Clear()


        CreateAnimalCard(
            "LION",
            "IAnimal",
            "FEED • SLEEP • SOUND",
            "lion.png"
        )


        CreateAnimalCard(
            "DUCK",
            "IAnimal + ISwimmable + IFlyer",
            "FEED • SLEEP • SOUND • SWIM • FLY",
            "duck.png"
        )


        CreateAnimalCard(
            "FISH",
            "ISwimmable",
            "SWIM",
            "fish.png"
        )


        CreateAnimalCard(
            "EAGLE",
            "IAnimal + IFlyer",
            "FEED • SLEEP • SOUND • FLY",
            "eagle.png"
        )

    End Sub


    ' =========================================================
    ' CREATE ANIMAL CARD
    ' =========================================================

    Private Sub CreateAnimalCard(
        animalName As String,
        interfaceName As String,
        actions As String,
        imageFileName As String
    )

        Dim card As New Panel()


        card.Width = 245

        card.Height = 130

        card.BackColor =
            Color.White

        card.Margin =
            New Padding(8)

        card.Padding =
            New Padding(10)


        ' =====================================================
        ' IMAGE
        ' =====================================================

        Dim picture As New PictureBox()


        picture.Width = 80

        picture.Height = 100

        picture.Location =
            New Point(
                10,
                15
            )

        picture.SizeMode =
            PictureBoxSizeMode.Zoom

        picture.BackColor =
            Color.White


        picture.Image =
            LoadAnimalImage(
                imageFileName
            )


        ' =====================================================
        ' ANIMAL NAME
        ' =====================================================

        Dim lblName As New Label()


        lblName.Text =
            animalName

        lblName.AutoSize =
            True

        lblName.Font =
            New Font(
                "Segoe UI Semibold",
                14,
                FontStyle.Bold
            )

        lblName.ForeColor =
            Color.FromArgb(
                31,
                41,
                55
            )

        lblName.Location =
            New Point(
                100,
                12
            )


        ' =====================================================
        ' INTERFACE
        ' =====================================================

        Dim lblInterfaces As New Label()


        lblInterfaces.Text =
            interfaceName

        lblInterfaces.AutoSize =
            False

        lblInterfaces.Width =
            130

        lblInterfaces.Height =
            38

        lblInterfaces.Font =
            New Font(
                "Segoe UI",
                8,
                FontStyle.Regular
            )

        lblInterfaces.ForeColor =
            Color.FromArgb(
                79,
                70,
                229
            )

        lblInterfaces.Location =
            New Point(
                100,
                40
            )


        ' =====================================================
        ' ACTIONS
        ' =====================================================

        Dim lblActions As New Label()


        lblActions.Text =
            actions

        lblActions.AutoSize =
            False

        lblActions.Width =
            130

        lblActions.Height =
            45

        lblActions.Font =
            New Font(
                "Segoe UI",
                7,
                FontStyle.Regular
            )

        lblActions.ForeColor =
            Color.FromArgb(
                107,
                114,
                128
            )

        lblActions.Location =
            New Point(
                100,
                78
            )


        ' =====================================================
        ' ADD CONTROLS
        ' =====================================================

        card.Controls.Add(
            picture
        )

        card.Controls.Add(
            lblName
        )

        card.Controls.Add(
            lblInterfaces
        )

        card.Controls.Add(
            lblActions
        )


        pnlCards.Controls.Add(
            card
        )

    End Sub


    ' =========================================================
    ' LOAD IMAGE
    ' =========================================================

    Private Function LoadAnimalImage(
        fileName As String
    ) As Image

        Dim imagePath As String


        imagePath =
            Path.Combine(
                Application.StartupPath,
                "Images",
                fileName
            )


        If File.Exists(imagePath) Then

            Using stream As New FileStream(
                imagePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read
            )

                Using tempImage As Image =
                    Image.FromStream(stream)

                    Return New Bitmap(
                        tempImage
                    )

                End Using

            End Using

        End If


        MessageBox.Show(
            "IMAGE NOT FOUND:" &
            Environment.NewLine &
            Environment.NewLine &
            imagePath,
            "Zoo Management System",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )


        Return CreateMissingImage()

    End Function


    ' =========================================================
    ' MISSING IMAGE
    ' =========================================================

    Private Function CreateMissingImage() As Image

        Dim bitmap As New Bitmap(
            200,
            200
        )


        Using graphics As Graphics =
            Graphics.FromImage(bitmap)


            graphics.Clear(
                Color.FromArgb(
                    243,
                    244,
                    246
                )
            )


            Using font As New Font(
                "Segoe UI",
                10
            )

                Using brush As New SolidBrush(
                    Color.FromArgb(
                        107,
                        114,
                        128
                    )
                )

                    graphics.DrawString(
                        "NO IMAGE",
                        font,
                        brush,
                        65,
                        90
                    )

                End Using

            End Using

        End Using


        Return bitmap

    End Function


    ' =========================================================
    ' BUTTON SETUP
    ' =========================================================

    Private Sub SetupButtons()

        StyleButton(btnFeed, "FEED")

        StyleButton(btnSleep, "SLEEP")

        StyleButton(btnSound, "SOUND")

        StyleButton(btnSwim, "SWIM")

        StyleButton(btnFly, "FLY")

        StyleButton(btnRunAll, "RUN ALL")

        StyleButton(btnClear, "CLEAR LOG")

    End Sub


    ' =========================================================
    ' BUTTON STYLE
    ' =========================================================

    Private Sub StyleButton(
        button As Button,
        text As String
    )

        button.Text =
            text

        button.FlatStyle =
            FlatStyle.Flat

        button.FlatAppearance.BorderSize =
            0

        button.BackColor =
            Color.FromArgb(
                229,
                231,
                235
            )

        button.ForeColor =
            Color.FromArgb(
                31,
                41,
                55
            )

        button.Font =
            New Font(
                "Segoe UI Semibold",
                9,
                FontStyle.Bold
            )

        button.Cursor =
            Cursors.Hand

    End Sub


    ' =========================================================
    ' GET CURRENT ANIMAL
    ' =========================================================

    Private Function GetAnimal() As Object

        Select Case cmbAnimal.Text

            Case "Lion"

                Return New Lion()


            Case "Duck"

                Return New Duck()


            Case "Fish"

                Return New Fish()


            Case "Eagle"

                Return New Eagle()


            Case Else

                Return Nothing

        End Select

    End Function


    ' =========================================================
    ' LOG
    ' =========================================================

    Private Sub LogMessage(
        message As String
    )

        rtbLog.AppendText(
            "[" &
            DateTime.Now.ToString("HH:mm:ss") &
            "] " &
            message &
            Environment.NewLine
        )


        rtbLog.SelectionStart =
            rtbLog.TextLength


        rtbLog.ScrollToCaret()

    End Sub


    ' =========================================================
    ' FEED BUTTON
    ' =========================================================

    Private Sub btnFeed_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFeed.Click

        Dim animal As IAnimal =
            TryCast(
                GetAnimal(),
                IAnimal
            )


        If animal Is Nothing Then

            MessageBox.Show(
                "This animal cannot be fed."
            )

            Return

        End If


        animal.Feed()


        LogMessage(
            cmbAnimal.Text &
            " → IAnimal.Feed()"
        )

    End Sub


    ' =========================================================
    ' SLEEP BUTTON
    ' =========================================================

    Private Sub btnSleep_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSleep.Click

        Dim animal As IAnimal =
            TryCast(
                GetAnimal(),
                IAnimal
            )


        If animal Is Nothing Then

            MessageBox.Show(
                "This animal does not implement IAnimal."
            )

            Return

        End If


        animal.Sleep()


        LogMessage(
            cmbAnimal.Text &
            " → IAnimal.Sleep()"
        )

    End Sub


    ' =========================================================
    ' SOUND BUTTON
    ' =========================================================

    Private Sub btnSound_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSound.Click

        Dim animal As IAnimal =
            TryCast(
                GetAnimal(),
                IAnimal
            )


        If animal Is Nothing Then

            MessageBox.Show(
                "This animal does not implement IAnimal."
            )

            Return

        End If


        animal.MakeSound()


        LogMessage(
            cmbAnimal.Text &
            " → IAnimal.MakeSound()"
        )

    End Sub


    ' =========================================================
    ' SWIM BUTTON
    ' =========================================================

    Private Sub btnSwim_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSwim.Click

        Dim swimmer As ISwimmable =
            TryCast(
                GetAnimal(),
                ISwimmable
            )


        If swimmer Is Nothing Then

            MessageBox.Show(
                cmbAnimal.Text &
                " cannot swim."
            )

            Return

        End If


        swimmer.Swim()


        LogMessage(
            cmbAnimal.Text &
            " → ISwimmable.Swim()"
        )

    End Sub


    ' =========================================================
    ' FLY BUTTON
    ' =========================================================

    Private Sub btnFly_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFly.Click

        Dim flyer As IFlyer =
            TryCast(
                GetAnimal(),
                IFlyer
            )


        If flyer Is Nothing Then

            MessageBox.Show(
                cmbAnimal.Text &
                " cannot fly."
            )

            Return

        End If


        flyer.Fly()


        LogMessage(
            cmbAnimal.Text &
            " → IFlyer.Fly()"
        )

    End Sub


    ' =========================================================
    ' RUN ALL BUTTON
    ' =========================================================

    Private Sub btnRunAll_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRunAll.Click

        LogMessage(
            "======================================"
        )

        LogMessage(
            "POLYMORPHISM DEMONSTRATION"
        )

        LogMessage(
            "======================================"
        )


        ' -----------------------------------------------------
        ' IANIMAL
        ' -----------------------------------------------------

        Dim animals As New List(Of IAnimal)


        animals.Add(
            New Lion()
        )

        animals.Add(
            New Duck()
        )

        animals.Add(
            New Eagle()
        )


        LogMessage(
            "Testing IAnimal..."
        )


        For Each animal As IAnimal In animals

            animal.MakeSound()

            LogMessage(
                "IAnimal.MakeSound() executed."
            )

        Next


        ' -----------------------------------------------------
        ' ISWIMMABLE
        ' -----------------------------------------------------

        Dim swimmers As New List(Of ISwimmable)


        swimmers.Add(
            New Duck()
        )

        swimmers.Add(
            New Fish()
        )


        LogMessage(
            "Testing ISwimmable..."
        )


        For Each swimmer As ISwimmable In swimmers

            swimmer.Swim()

            LogMessage(
                "ISwimmable.Swim() executed."
            )

        Next


        ' -----------------------------------------------------
        ' IFLYER
        ' -----------------------------------------------------

        Dim flyers As New List(Of IFlyer)


        flyers.Add(
            New Duck()
        )

        flyers.Add(
            New Eagle()
        )


        LogMessage(
            "Testing IFlyer..."
        )


        For Each flyer As IFlyer In flyers

            flyer.Fly()

            LogMessage(
                "IFlyer.Fly() executed."
            )

        Next


        LogMessage("======================================")

        LogMessage("Demonstration completed.")

        LogMessage("======================================")

    End Sub


    ' =========================================================
    ' CLEAR LOG BUTTON
    ' =========================================================

    Private Sub btnClear_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnClear.Click

        rtbLog.Clear()


        LogMessage(
            "Activity log cleared."
        )

    End Sub


    ' =========================================================
    ' COMBOBOX CHANGE
    ' =========================================================

    Private Sub cmbAnimal_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbAnimal.SelectedIndexChanged

        If cmbAnimal.SelectedIndex >= 0 Then

            LogMessage(
                "Selected: " &
                cmbAnimal.Text
            )

        End If

    End Sub

End Class