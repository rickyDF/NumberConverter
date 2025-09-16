Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim s = TextBox1.Text.Trim().ToLower()
        Dim n As Integer

        If Integer.TryParse(s, n) Then
            Label1.Text = $"You entered: {n}"
            Label1.ForeColor = Color.Green
            Return
        End If

        Try
            Label1.Text = $"You entered: {ParseWords(s)}"
            Label1.ForeColor = Color.Green
        Catch
            Label1.Text = "Invalid input!"
            Label1.ForeColor = Color.Red
        End Try
    End Sub

    Private Function ParseWords(text As String) As Integer
        Dim dict = New Dictionary(Of String, Integer) From {
            {"zero", 0}, {"one", 1}, {"two", 2}, {"three", 3}, {"four", 4}, {"five", 5},
            {"six", 6}, {"seven", 7}, {"eight", 8}, {"nine", 9}, {"ten", 10}, {"eleven", 11},
            {"twelve", 12}, {"thirteen", 13}, {"fourteen", 14}, {"fifteen", 15},
            {"sixteen", 16}, {"seventeen", 17}, {"eighteen", 18}, {"nineteen", 19},
            {"twenty", 20}, {"thirty", 30}, {"forty", 40}, {"fifty", 50},
            {"sixty", 60}, {"seventy", 70}, {"eighty", 80}, {"ninety", 90},
            {"hundred", 100}, {"thousand", 1000}
        }

        Dim res = 0, cur = 0

        For Each w In text.Split({" ", "-"}, StringSplitOptions.RemoveEmptyEntries)
            If dict.ContainsKey(w) Then
                Dim val = dict(w)
                If val = 100 Or val = 1000 Then
                    cur = If(cur = 0, 1, cur) * val
                    res += cur
                    cur = 0
                Else
                    cur += val
                End If
            Else
                Throw New Exception()
            End If
        Next

        Return res + cur
    End Function



End Class

