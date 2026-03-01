Public Class Form1
    Private totalIP As Double = 0
    Private jumlahSemester As Integer = 0

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim inputIP As String = txtSemester.Text.Replace(",", ".")
        Dim ipSemester As Double

        If Double.TryParse(inputIP, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, ipSemester) Then

            If ipSemester >= 0 AndAlso ipSemester <= 4.0 Then
                totalIP += ipSemester
                jumlahSemester += 1

                Dim ipk As Double = totalIP / jumlahSemester

                txtKumulatif.Text = ipk.ToString("0.00")

                If ipk >= 3.01 Then
                    lblPredikat.Text = "Sangat Memuaskan"
                ElseIf ipk >= 2.76 Then
                    lblPredikat.Text = "Memuaskan"
                ElseIf ipk >= 2.0 Then
                    lblPredikat.Text = "Cukup"
                End If

                txtSemester.Clear()
                txtSemester.Focus()
            Else
                MessageBox.Show("Nilai IP harus berada di antara 0.00 hingga 4.00!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Else
            MessageBox.Show("Masukkan format angka yang valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        totalIP = 0
        jumlahSemester = 0

        txtSemester.Clear()
        txtKumulatif.Clear()
        lblPredikat.Text = ""

        txtSemester.Focus()
    End Sub

End Class