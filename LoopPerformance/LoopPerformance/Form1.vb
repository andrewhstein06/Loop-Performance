Option Strict On

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim result As MsgBoxResult
        Dim strInternet As String
        Dim dblInternet As Double
        Dim dblTotalInternet As Double
        Dim intCounter As Int32

        Do
            strInternet = InputBox("Please enter your internet speed")
            If strInternet = "" Then
                result = MsgBox("Did you mean to press cancel?", MsgBoxStyle.YesNo, "Yes or No?")
            ElseIf IsNumeric(strInternet) = False OrElse Convert.ToDouble(strInternet) > 0 Then
                MsgBox("Please enter valid data")
            Else
                dblInternet = Convert.ToDouble(strInternet)
                'internet.Items.Add("Your download speed is: " & dblInternet)
                dblTotalInternet += dblInternet
                intCounter += 1
            End If
        Loop Until intCounter = 10 OrElse result = MsgBoxResult.Yes

        Dim dblAverage As Double
        dblAverage = dblTotalInternet / Convert.ToDouble(intCounter)

        'Label2.Text = dblAverage.ToString("N")








        `
    End Sub
End Class
