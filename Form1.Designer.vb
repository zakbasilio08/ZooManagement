Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1

    Inherits System.Windows.Forms.Form


    Private components As System.ComponentModel.IContainer


    Private pnlHeader As Panel

    Private lblTitle As Label

    Private lblSubtitle As Label

    Private pnlCards As FlowLayoutPanel

    Private pnlSelection As Panel

    Private lblSelectAnimal As Label

    Private WithEvents cmbAnimal As ComboBox

    Private pnlActions As Panel

    Private WithEvents btnFeed As Button

    Private WithEvents btnSleep As Button

    Private WithEvents btnSound As Button

    Private WithEvents btnSwim As Button

    Private WithEvents btnFly As Button

    Private WithEvents btnRunAll As Button

    Private WithEvents btnClear As Button

    Private lblActivity As Label

    Private WithEvents rtbLog As RichTextBox


    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        Me.pnlHeader = New Panel()

        Me.lblTitle = New Label()

        Me.lblSubtitle = New Label()

        Me.pnlCards = New FlowLayoutPanel()

        Me.pnlSelection = New Panel()

        Me.lblSelectAnimal = New Label()

        Me.cmbAnimal = New ComboBox()

        Me.pnlActions = New Panel()

        Me.btnFeed = New Button()

        Me.btnSleep = New Button()

        Me.btnSound = New Button()

        Me.btnSwim = New Button()

        Me.btnFly = New Button()

        Me.btnRunAll = New Button()

        Me.btnClear = New Button()

        Me.lblActivity = New Label()

        Me.rtbLog = New RichTextBox()


        Me.pnlHeader.SuspendLayout()

        Me.pnlSelection.SuspendLayout()

        Me.pnlActions.SuspendLayout()

        Me.SuspendLayout()


        ' =====================================================
        ' FORM
        ' =====================================================

        Me.AutoScaleDimensions =
            New SizeF(
                7.0!,
                15.0!
            )

        Me.AutoScaleMode =
            AutoScaleMode.Font


        Me.BackColor =
            Color.FromArgb(
                245,
                246,
                248
            )


        Me.ClientSize =
            New Size(
                1100,
                750
            )


        Me.MinimumSize =
            New Size(
                1000,
                650
            )


        Me.StartPosition =
            FormStartPosition.CenterScreen


        Me.Text =
            "Zoo Management System"


        Me.Name =
            "Form1"


        ' =====================================================
        ' HEADER
        ' =====================================================

        Me.pnlHeader.BackColor =
            Color.FromArgb(
                31,
                41,
                55
            )


        Me.pnlHeader.Dock =
            DockStyle.Top


        Me.pnlHeader.Height =
            105


        Me.pnlHeader.Controls.Add(
            Me.lblSubtitle
        )


        Me.pnlHeader.Controls.Add(
            Me.lblTitle
        )


        ' =====================================================
        ' TITLE
        ' =====================================================

        Me.lblTitle.AutoSize =
            True


        Me.lblTitle.Font =
            New Font(
                "Segoe UI Semibold",
                24.0!,
                FontStyle.Bold
            )


        Me.lblTitle.ForeColor =
            Color.White


        Me.lblTitle.Location =
            New Point(
                28,
                18
            )


        Me.lblTitle.Text =
            "ZOO MANAGEMENT"


        ' =====================================================
        ' SUBTITLE
        ' =====================================================

        Me.lblSubtitle.AutoSize =
            True


        Me.lblSubtitle.Font =
            New Font(
                "Segoe UI",
                10.0!
            )


        Me.lblSubtitle.ForeColor =
            Color.FromArgb(
                209,
                213,
                219
            )


        Me.lblSubtitle.Location =
            New Point(
                30,
                65
            )


        Me.lblSubtitle.Text =
            "Interfaces • Contracts • VB.NET Practice"


        ' =====================================================
        ' CARDS
        ' =====================================================

        Me.pnlCards.Dock =
            DockStyle.Top


        Me.pnlCards.Height =
            155


        Me.pnlCards.Padding =
            New Padding(
                20,
                12,
                20,
                8
            )


        Me.pnlCards.FlowDirection =
            FlowDirection.LeftToRight


        Me.pnlCards.WrapContents =
            False


        Me.pnlCards.AutoScroll =
            True


        Me.pnlCards.BackColor =
            Color.FromArgb(
                245,
                246,
                248
            )


        ' =====================================================
        ' SELECTION PANEL
        ' =====================================================

        Me.pnlSelection.Dock =
            DockStyle.Top


        Me.pnlSelection.Height =
            82


        Me.pnlSelection.BackColor =
            Color.White


        Me.pnlSelection.Controls.Add(
            Me.cmbAnimal
        )


        Me.pnlSelection.Controls.Add(
            Me.lblSelectAnimal
        )


        ' =====================================================
        ' SELECT LABEL
        ' =====================================================

        Me.lblSelectAnimal.AutoSize =
            True


        Me.lblSelectAnimal.Font =
            New Font(
                "Segoe UI Semibold",
                10.0!,
                FontStyle.Bold
            )


        Me.lblSelectAnimal.ForeColor =
            Color.FromArgb(
                31,
                41,
                55
            )


        Me.lblSelectAnimal.Location =
            New Point(
                25,
                12
            )


        Me.lblSelectAnimal.Text =
            "SELECT ANIMAL"


        ' =====================================================
        ' COMBOBOX
        ' =====================================================

        Me.cmbAnimal.DropDownStyle =
            ComboBoxStyle.DropDownList


        Me.cmbAnimal.Font =
            New Font(
                "Segoe UI",
                10.0!
            )


        Me.cmbAnimal.Location =
            New Point(
                25,
                38
            )


        Me.cmbAnimal.Size =
            New Size(
                220,
                30
            )


        ' =====================================================
        ' ACTION PANEL
        ' =====================================================

        Me.pnlActions.Dock =
            DockStyle.Top


        Me.pnlActions.Height =
            75


        Me.pnlActions.BackColor =
            Color.White


        ' =====================================================
        ' BUTTONS
        ' =====================================================

        ConfigureDesignerButton(
            Me.btnFeed,
            "FEED",
            270
        )


        ConfigureDesignerButton(
            Me.btnSleep,
            "SLEEP",
            380
        )


        ConfigureDesignerButton(
            Me.btnSound,
            "SOUND",
            490
        )


        ConfigureDesignerButton(
            Me.btnSwim,
            "SWIM",
            600
        )


        ConfigureDesignerButton(
            Me.btnFly,
            "FLY",
            710
        )


        ConfigureDesignerButton(
            Me.btnRunAll,
            "RUN ALL",
            820
        )


        ConfigureDesignerButton(
            Me.btnClear,
            "CLEAR LOG",
            930
        )


        Me.pnlActions.Controls.Add(
            Me.btnClear
        )


        Me.pnlActions.Controls.Add(
            Me.btnRunAll
        )


        Me.pnlActions.Controls.Add(
            Me.btnFly
        )


        Me.pnlActions.Controls.Add(
            Me.btnSwim
        )


        Me.pnlActions.Controls.Add(
            Me.btnSound
        )


        Me.pnlActions.Controls.Add(
            Me.btnSleep
        )


        Me.pnlActions.Controls.Add(
            Me.btnFeed
        )


        ' =====================================================
        ' ACTIVITY LABEL
        ' =====================================================

        Me.lblActivity.Dock =
            DockStyle.Top


        Me.lblActivity.Height =
            35


        Me.lblActivity.Padding =
            New Padding(
                25,
                10,
                0,
                0
            )


        Me.lblActivity.Font =
            New Font(
                "Segoe UI Semibold",
                10.0!,
                FontStyle.Bold
            )


        Me.lblActivity.ForeColor =
            Color.FromArgb(
                31,
                41,
                55
            )


        Me.lblActivity.Text =
            "ACTIVITY LOG"


        ' =====================================================
        ' LOG
        ' =====================================================

        Me.rtbLog.Dock =
            DockStyle.Fill


        Me.rtbLog.BackColor =
            Color.FromArgb(
                250,
                250,
                250
            )


        Me.rtbLog.BorderStyle =
            BorderStyle.None


        Me.rtbLog.Font =
            New Font(
                "Consolas",
                9.0!
            )


        Me.rtbLog.ReadOnly =
            True


        Me.rtbLog.ScrollBars =
            RichTextBoxScrollBars.Vertical


        ' =====================================================
        ' ADD FORM CONTROLS
        ' =====================================================

        Me.Controls.Add(
            Me.rtbLog
        )


        Me.Controls.Add(
            Me.lblActivity
        )


        Me.Controls.Add(
            Me.pnlActions
        )


        Me.Controls.Add(
            Me.pnlSelection
        )


        Me.Controls.Add(
            Me.pnlCards
        )


        Me.Controls.Add(
            Me.pnlHeader
        )


        Me.pnlHeader.ResumeLayout(
            False
        )


        Me.pnlHeader.PerformLayout()


        Me.pnlSelection.ResumeLayout(
            False
        )


        Me.pnlSelection.PerformLayout()


        Me.pnlActions.ResumeLayout(
            False
        )


        Me.ResumeLayout(
            False
        )

    End Sub


    ' =========================================================
    ' DESIGNER BUTTON CONFIGURATION
    ' =========================================================

    Private Sub ConfigureDesignerButton(
        button As Button,
        text As String,
        x As Integer
    )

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
                9.0!,
                FontStyle.Bold
            )


        button.Location =
            New Point(
                x,
                18
            )


        button.Size =
            New Size(
                100,
                38
            )


        button.Text =
            text


        button.UseVisualStyleBackColor =
            False

    End Sub


    Protected Overrides Sub Dispose(
        disposing As Boolean
    )

        If disposing AndAlso
           components IsNot Nothing Then

            components.Dispose()

        End If


        MyBase.Dispose(
            disposing
        )

    End Sub

End Class