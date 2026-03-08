<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnTambah = New Button()
        btnHapus = New Button()
        dgvListBuku = New DataGridView()
        txtTambahjudul = New TextBox()
        txtTambahGenre = New TextBox()
        txtHapusJudul = New TextBox()
        lblTambah = New Label()
        lblTambahJudul = New Label()
        lblTambahGenre = New Label()
        lblHapusJudul = New Label()
        lblList = New Label()
        lblHapus = New Label()
        CType(dgvListBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(295, 137)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 34)
        btnTambah.TabIndex = 0
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(295, 288)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(112, 34)
        btnHapus.TabIndex = 1
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' dgvListBuku
        ' 
        dgvListBuku.BackgroundColor = SystemColors.ControlLightLight
        dgvListBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvListBuku.Location = New Point(447, 37)
        dgvListBuku.Name = "dgvListBuku"
        dgvListBuku.RowHeadersWidth = 62
        dgvListBuku.Size = New Size(341, 401)
        dgvListBuku.TabIndex = 2
        ' 
        ' txtTambahjudul
        ' 
        txtTambahjudul.Location = New Point(161, 48)
        txtTambahjudul.Name = "txtTambahjudul"
        txtTambahjudul.Size = New Size(246, 31)
        txtTambahjudul.TabIndex = 3
        ' 
        ' txtTambahGenre
        ' 
        txtTambahGenre.Location = New Point(161, 91)
        txtTambahGenre.Name = "txtTambahGenre"
        txtTambahGenre.Size = New Size(246, 31)
        txtTambahGenre.TabIndex = 4
        ' 
        ' txtHapusJudul
        ' 
        txtHapusJudul.Location = New Point(161, 240)
        txtHapusJudul.Name = "txtHapusJudul"
        txtHapusJudul.Size = New Size(246, 31)
        txtHapusJudul.TabIndex = 5
        ' 
        ' lblTambah
        ' 
        lblTambah.AutoSize = True
        lblTambah.Location = New Point(12, 9)
        lblTambah.Name = "lblTambah"
        lblTambah.Size = New Size(118, 25)
        lblTambah.TabIndex = 6
        lblTambah.Text = "Tambah Buku"
        ' 
        ' lblTambahJudul
        ' 
        lblTambahJudul.AutoSize = True
        lblTambahJudul.Location = New Point(12, 51)
        lblTambahJudul.Name = "lblTambahJudul"
        lblTambahJudul.Size = New Size(97, 25)
        lblTambahJudul.TabIndex = 7
        lblTambahJudul.Text = "Judul Buku"
        ' 
        ' lblTambahGenre
        ' 
        lblTambahGenre.AutoSize = True
        lblTambahGenre.Location = New Point(12, 94)
        lblTambahGenre.Name = "lblTambahGenre"
        lblTambahGenre.Size = New Size(102, 25)
        lblTambahGenre.TabIndex = 8
        lblTambahGenre.Text = "Genre Buku"
        ' 
        ' lblHapusJudul
        ' 
        lblHapusJudul.AutoSize = True
        lblHapusJudul.Location = New Point(12, 243)
        lblHapusJudul.Name = "lblHapusJudul"
        lblHapusJudul.Size = New Size(97, 25)
        lblHapusJudul.TabIndex = 9
        lblHapusJudul.Text = "Judul Buku"
        ' 
        ' lblList
        ' 
        lblList.AutoSize = True
        lblList.Location = New Point(447, 9)
        lblList.Name = "lblList"
        lblList.Size = New Size(82, 25)
        lblList.TabIndex = 10
        lblList.Text = "List Buku"
        ' 
        ' lblHapus
        ' 
        lblHapus.AutoSize = True
        lblHapus.Location = New Point(12, 194)
        lblHapus.Name = "lblHapus"
        lblHapus.Size = New Size(107, 25)
        lblHapus.TabIndex = 11
        lblHapus.Text = "Hapus Buku"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(800, 450)
        Controls.Add(lblHapus)
        Controls.Add(lblList)
        Controls.Add(lblHapusJudul)
        Controls.Add(lblTambahGenre)
        Controls.Add(lblTambahJudul)
        Controls.Add(lblTambah)
        Controls.Add(txtHapusJudul)
        Controls.Add(txtTambahGenre)
        Controls.Add(txtTambahjudul)
        Controls.Add(dgvListBuku)
        Controls.Add(btnHapus)
        Controls.Add(btnTambah)
        Name = "Form1"
        Text = "Posttest2"
        CType(dgvListBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnTambah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents dgvListBuku As DataGridView
    Friend WithEvents txtTambahjudul As TextBox
    Friend WithEvents txtTambahGenre As TextBox
    Friend WithEvents txtHapusJudul As TextBox
    Friend WithEvents lblTambah As Label
    Friend WithEvents lblHapusJudul As Label
    Friend WithEvents lblList As Label
    Friend WithEvents lblHapus As Label
    Friend WithEvents lblTambahGenre As Label
    Friend WithEvents lblTambahJudul As Label

End Class
