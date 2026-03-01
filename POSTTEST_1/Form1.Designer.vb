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
        lblSemester = New Label()
        lblKumulatif = New Label()
        lblPredikat = New Label()
        txtSemester = New TextBox()
        txtKumulatif = New TextBox()
        btnTambah = New Button()
        btnReset = New Button()
        SuspendLayout()
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Location = New Point(200, 167)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(105, 25)
        lblSemester.TabIndex = 0
        lblSemester.Text = "IP Semester"
        ' 
        ' lblKumulatif
        ' 
        lblKumulatif.AutoSize = True
        lblKumulatif.Location = New Point(200, 260)
        lblKumulatif.Name = "lblKumulatif"
        lblKumulatif.Size = New Size(107, 25)
        lblKumulatif.TabIndex = 1
        lblKumulatif.Text = "IP Kumulatif"
        ' 
        ' lblPredikat
        ' 
        lblPredikat.AutoSize = True
        lblPredikat.Location = New Point(313, 304)
        lblPredikat.Name = "lblPredikat"
        lblPredikat.Size = New Size(76, 25)
        lblPredikat.TabIndex = 2
        lblPredikat.Text = "Predikat"
        ' 
        ' txtSemester
        ' 
        txtSemester.Location = New Point(313, 161)
        txtSemester.Name = "txtSemester"
        txtSemester.Size = New Size(230, 31)
        txtSemester.TabIndex = 3
        ' 
        ' txtKumulatif
        ' 
        txtKumulatif.Location = New Point(313, 257)
        txtKumulatif.Name = "txtKumulatif"
        txtKumulatif.ReadOnly = True
        txtKumulatif.Size = New Size(230, 31)
        txtKumulatif.TabIndex = 4
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(313, 207)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 34)
        btnTambah.TabIndex = 5
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(431, 207)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(112, 34)
        btnReset.TabIndex = 6
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnReset)
        Controls.Add(btnTambah)
        Controls.Add(txtKumulatif)
        Controls.Add(txtSemester)
        Controls.Add(lblPredikat)
        Controls.Add(lblKumulatif)
        Controls.Add(lblSemester)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblSemester As Label
    Friend WithEvents lblKumulatif As Label
    Friend WithEvents lblPredikat As Label
    Friend WithEvents txtKumulatif As TextBox
    Friend WithEvents txtSemester As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnReset As Button

End Class
