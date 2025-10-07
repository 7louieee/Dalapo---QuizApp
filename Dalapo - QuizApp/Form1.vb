Public Class Form1
    Dim questions() As String = {
        "What is the capital of France?",
        "Which planet is known as the Red Planet?",
        "Who wrote 'Romeo and Juliet'?",
        "What is 6 + 7?",
        "What is 9 + 10?",
        "What is the largest mammal?",
        "Which country invented pizza?",
        "What is the square root of 81?",
        "Who painted the Mona Lisa?",
        "What is the boiling point of water in Celsius?"
    }

    Dim answers() As String = {
        "Paris",
        "Mars",
        "Shakespeare",
        "13",
        "21",
        "Blue Whale",
        "Italy",
        "9",
        "Da Vinci",
        "100"
    }

    Dim currentQuestion As Integer = 0
    Dim score As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowQuestion()
    End Sub

    Private Sub ShowQuestion()
        If currentQuestion < questions.Length Then
            lblQuestion.Text = "Q" & (currentQuestion + 1) & ": " & questions(currentQuestion)
            txtAnswer.Text = ""
            lblFeedback.Text = ""
        Else
            lblQuestion.Text = "Quiz finished!"
            txtAnswer.Enabled = False
            btnSubmit.Enabled = False
            btnNext.Enabled = False
            MessageBox.Show("Final Score: " & score & " out of " & questions.Length, "Quiz Result")
        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        For i As Integer = currentQuestion To currentQuestion
            If String.Equals(txtAnswer.Text.Trim(), answers(i), StringComparison.OrdinalIgnoreCase) Then
                lblFeedback.Text = "Correct!"
                score += 1
            Else
                lblFeedback.Text = "Wrong! Correct answer: " & answers(i)
            End If
        Next

        lblScore.Text = "Score: " & score
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentQuestion += 1
        ShowQuestion()
    End Sub

End Class
