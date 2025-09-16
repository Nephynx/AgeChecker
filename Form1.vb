Imports System.Net
Imports System.Threading
Imports System.Timers
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Current Date
        Dim dateNow As Integer = Now.Day
        Dim monthNow As Integer = Now.Month
        Dim yearNow As Integer = Now.Year
        'Uses Built in Date Time Calendar 
        Dim selectedDate As DateTime = BirthDatePicker.Value
        Dim birthDate As Integer = selectedDate.Day
        Dim birthMonth As Integer = selectedDate.Month
        Dim birthYear As Integer = selectedDate.Year
        'Conditioning for birthday
        Dim dayDiff = dateNow - birthDate
        Dim monthDiff = monthNow - birthMonth
        Dim yearDiff = yearNow - birthYear
        'Conditioning
        If (monthDiff > 0) Then
            lblResult.Text = ($"Age: {yearDiff}") '12 - 11 = 1 (YearDiff)
        ElseIf (monthDiff = 0) Then '12 - 12 & 31 - 32 (yearDiff - 1)
            If (dayDiff < 0) Then
                Dim age = yearDiff - 1
                lblResult.Text = ($"Age: {age}")
            Else
                lblResult.Text = ($"Age: {yearDiff}") 'YearDiff (2025 - yyyy)
            End If
        Else
            Dim age As Integer = yearDiff - 1
            lblResult.Text = ($"Age: {age}") 'YearDiff - 1 ((2025 - yyyy) - 1)
        End If
    End Sub
End Class

