Public Class Form1

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    'розрахування суми ряду при натисканні на кнопку почати розрахунок
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim x As Double = 1.1
        Dim S As Double = 0

        For i As Integer = 0 To 19
            Dim power As Integer = 2 * i + 1
            S += Math.Pow(x, power)
        Next

        MessageBox.Show("Результат = " & S.ToString(), "Сума ряду")
    End Sub

    'закрытие формы при нажатии на кнопку Закінчити 
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

End Class

