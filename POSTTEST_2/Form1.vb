Public Class Form1

    Private Sub UpdateTabelBuku()
        dgvListBuku.Rows.Clear()

        For i As Integer = 0 To totalBuku - 1
            dgvListBuku.Rows.Add(judulBuku(i), genreBuku(i))
        Next
    End Sub

    Private Function CariBuku(ByVal judulYangDicari As String) As Integer
        For i As Integer = 0 To totalBuku - 1
            If judulBuku(i).ToLower() = judulYangDicari.ToLower() Then
                Return i
            End If
        Next

        Return -1
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvListBuku.ColumnCount = 2
        dgvListBuku.Columns(0).Name = "Judul Buku"
        dgvListBuku.Columns(1).Name = "Genre"
        dgvListBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvListBuku.AllowUserToAddRows = False

        judulBuku(0) = "The Little Prince"
        genreBuku(0) = "Science Fantasy"
        judulBuku(1) = "Arsene Lupin"
        genreBuku(1) = "Misteri"
        totalBuku = 2

        UpdateTabelBuku()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If txtTambahjudul.Text = "" Or txtTambahGenre.Text = "" Then
            MessageBox.Show("Judul dan Genre buku harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        ElseIf totalBuku >= batasMaksimal Then
            MessageBox.Show("Kapasitas penyimpanan buku sudah penuh!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        Else
            judulBuku(totalBuku) = txtTambahjudul.Text
            genreBuku(totalBuku) = txtTambahGenre.Text
            totalBuku += 1

            UpdateTabelBuku()
            txtTambahjudul.Clear()
            txtTambahGenre.Clear()
            txtTambahjudul.Focus()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        Dim inputJudulHapus As String = txtHapusJudul.Text

        If inputJudulHapus = "" Then
            MessageBox.Show("Masukkan judul buku yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim indeks As Integer = CariBuku(inputJudulHapus)

        If indeks <> -1 Then
            For i As Integer = indeks To totalBuku - 2
                judulBuku(i) = judulBuku(i + 1)
                genreBuku(i) = genreBuku(i + 1)
            Next

            judulBuku(totalBuku - 1) = ""
            genreBuku(totalBuku - 1) = ""
            totalBuku -= 1

            UpdateTabelBuku()
            txtHapusJudul.Clear()
            MessageBox.Show("Buku berhasil dihapus!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Buku tidak ditemukan di dalam daftar!", "Pencarian Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class