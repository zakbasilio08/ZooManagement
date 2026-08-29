Imports System.Windows.Forms


' =========================================================
' LION
' =========================================================

Public Class Lion

    Implements IAnimal


    Public Sub Feed() Implements IAnimal.Feed

        MessageBox.Show(
            "The lion is eating.",
            "Lion",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Sleep() Implements IAnimal.Sleep

        MessageBox.Show(
            "The lion is sleeping.",
            "Lion",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub MakeSound() Implements IAnimal.MakeSound

        MessageBox.Show(
            "ROAR!",
            "Lion",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

End Class



' =========================================================
' DUCK
' =========================================================

Public Class Duck

    Implements IAnimal
    Implements ISwimmable
    Implements IFlyer


    Public Sub Feed() Implements IAnimal.Feed

        MessageBox.Show(
            "The duck is eating.",
            "Duck",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Sleep() Implements IAnimal.Sleep

        MessageBox.Show(
            "The duck is sleeping.",
            "Duck",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub MakeSound() Implements IAnimal.MakeSound

        MessageBox.Show(
            "QUACK!",
            "Duck",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Swim() Implements ISwimmable.Swim

        MessageBox.Show(
            "The duck is swimming.",
            "Duck",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Fly() Implements IFlyer.Fly

        MessageBox.Show(
            "The duck is flying.",
            "Duck",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

End Class



' =========================================================
' FISH
' =========================================================

Public Class Fish

    Implements ISwimmable


    Public Sub Swim() Implements ISwimmable.Swim

        MessageBox.Show(
            "The fish is swimming.",
            "Fish",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

End Class



' =========================================================
' EAGLE
' =========================================================

Public Class Eagle

    Implements IAnimal
    Implements IFlyer


    Public Sub Feed() Implements IAnimal.Feed

        MessageBox.Show(
            "The eagle is eating.",
            "Eagle",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Sleep() Implements IAnimal.Sleep

        MessageBox.Show(
            "The eagle is resting.",
            "Eagle",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub MakeSound() Implements IAnimal.MakeSound

        MessageBox.Show(
            "The eagle makes a sharp call!",
            "Eagle",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub


    Public Sub Fly() Implements IFlyer.Fly

        MessageBox.Show(
            "The eagle is flying.",
            "Eagle",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

End Class