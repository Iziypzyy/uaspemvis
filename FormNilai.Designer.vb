<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormNilai
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlTopNav = New System.Windows.Forms.Panel()
        Me.lblTitleNav = New System.Windows.Forms.Label()
        Me.gbInput = New System.Windows.Forms.GroupBox()
        Me.txtKehadiran = New System.Windows.Forms.TextBox()
        Me.lblKehadiran = New System.Windows.Forms.Label()
        Me.txtTugas = New System.Windows.Forms.TextBox()
        Me.lblTugas = New System.Windows.Forms.Label()
        Me.txtUAS = New System.Windows.Forms.TextBox()
        Me.lblUAS = New System.Windows.Forms.Label()
        Me.txtUTS = New System.Windows.Forms.TextBox()
        Me.lblUTS = New System.Windows.Forms.Label()
        Me.txtPraktikum = New System.Windows.Forms.TextBox()
        Me.lblPraktikum = New System.Windows.Forms.Label()
        Me.cmbMatkul = New System.Windows.Forms.ComboBox()
        Me.lblMatkul = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.txtNIM = New System.Windows.Forms.TextBox()
        Me.lblNIM = New System.Windows.Forms.Label()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersih = New System.Windows.Forms.Button()
        Me.dgvNilai = New System.Windows.Forms.DataGridView()
        Me.pnlTopNav.SuspendLayout()
        Me.gbInput.SuspendLayout()
        CType(Me.dgvNilai, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTopNav
        '
        Me.pnlTopNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.pnlTopNav.Controls.Add(Me.lblTitleNav)
        Me.pnlTopNav.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopNav.Location = New System.Drawing.Point(0, 0)
        Me.pnlTopNav.Name = "pnlTopNav"
        Me.pnlTopNav.Size = New System.Drawing.Size(950, 60)
        Me.pnlTopNav.TabIndex = 0
        '
        'lblTitleNav
        '
        Me.lblTitleNav.AutoSize = True
        Me.lblTitleNav.Font = New System.Drawing.Font("Segoe UI Semibold", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitleNav.ForeColor = System.Drawing.Color.White
        Me.lblTitleNav.Location = New System.Drawing.Point(20, 12)
        Me.lblTitleNav.Name = "lblTitleNav"
        Me.lblTitleNav.Size = New System.Drawing.Size(374, 38)
        Me.lblTitleNav.TabIndex = 0
        Me.lblTitleNav.Text = "Pengolahan Nilai Mahasiswa"
        '
        'gbInput
        '
        Me.gbInput.BackColor = System.Drawing.Color.White
        Me.gbInput.Controls.Add(Me.txtKehadiran)
        Me.gbInput.Controls.Add(Me.lblKehadiran)
        Me.gbInput.Controls.Add(Me.txtTugas)
        Me.gbInput.Controls.Add(Me.lblTugas)
        Me.gbInput.Controls.Add(Me.txtUAS)
        Me.gbInput.Controls.Add(Me.lblUAS)
        Me.gbInput.Controls.Add(Me.txtUTS)
        Me.gbInput.Controls.Add(Me.lblUTS)
        Me.gbInput.Controls.Add(Me.txtPraktikum)
        Me.gbInput.Controls.Add(Me.lblPraktikum)
        Me.gbInput.Controls.Add(Me.cmbMatkul)
        Me.gbInput.Controls.Add(Me.lblMatkul)
        Me.gbInput.Controls.Add(Me.txtNama)
        Me.gbInput.Controls.Add(Me.lblNama)
        Me.gbInput.Controls.Add(Me.txtNIM)
        Me.gbInput.Controls.Add(Me.lblNIM)
        Me.gbInput.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.gbInput.Location = New System.Drawing.Point(25, 80)
        Me.gbInput.Name = "gbInput"
        Me.gbInput.Size = New System.Drawing.Size(900, 220)
        Me.gbInput.TabIndex = 1
        Me.gbInput.TabStop = False
        Me.gbInput.Text = "Form Data"
        '
        'Input Controls (NIM, Nama, Matkul)
        '
        Me.lblNIM.AutoSize = True
        Me.lblNIM.Location = New System.Drawing.Point(20, 45)
        Me.lblNIM.Name = "lblNIM"
        Me.lblNIM.Size = New System.Drawing.Size(46, 25)
        Me.lblNIM.TabIndex = 0
        Me.lblNIM.Text = "NIM"
        Me.txtNIM.Location = New System.Drawing.Point(100, 42)
        Me.txtNIM.Name = "txtNIM"
        Me.txtNIM.Size = New System.Drawing.Size(200, 31)
        Me.txtNIM.TabIndex = 1

        Me.lblNama.AutoSize = True
        Me.lblNama.Location = New System.Drawing.Point(20, 95)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(59, 25)
        Me.lblNama.TabIndex = 2
        Me.lblNama.Text = "Nama"
        Me.txtNama.Location = New System.Drawing.Point(100, 92)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(200, 31)
        Me.txtNama.TabIndex = 3

        Me.lblMatkul.AutoSize = True
        Me.lblMatkul.Location = New System.Drawing.Point(20, 145)
        Me.lblMatkul.Name = "lblMatkul"
        Me.lblMatkul.Size = New System.Drawing.Size(65, 25)
        Me.lblMatkul.TabIndex = 4
        Me.lblMatkul.Text = "Matkul"
        Me.cmbMatkul.Location = New System.Drawing.Point(100, 142)
        Me.cmbMatkul.Name = "cmbMatkul"
        Me.cmbMatkul.Size = New System.Drawing.Size(200, 33)
        Me.cmbMatkul.TabIndex = 5
        '
        'Input Controls (Nilai)
        '
        Me.lblPraktikum.AutoSize = True
        Me.lblPraktikum.Location = New System.Drawing.Point(360, 45)
        Me.lblPraktikum.Name = "lblPraktikum"
        Me.lblPraktikum.Size = New System.Drawing.Size(130, 25)
        Me.lblPraktikum.TabIndex = 6
        Me.lblPraktikum.Text = "Praktikum (15)"
        Me.txtPraktikum.Location = New System.Drawing.Point(500, 42)
        Me.txtPraktikum.Name = "txtPraktikum"
        Me.txtPraktikum.Size = New System.Drawing.Size(80, 31)
        Me.txtPraktikum.TabIndex = 7

        Me.lblUTS.AutoSize = True
        Me.lblUTS.Location = New System.Drawing.Point(360, 95)
        Me.lblUTS.Name = "lblUTS"
        Me.lblUTS.Size = New System.Drawing.Size(86, 25)
        Me.lblUTS.TabIndex = 8
        Me.lblUTS.Text = "UTS (25)"
        Me.txtUTS.Location = New System.Drawing.Point(500, 92)
        Me.txtUTS.Name = "txtUTS"
        Me.txtUTS.Size = New System.Drawing.Size(80, 31)
        Me.txtUTS.TabIndex = 9

        Me.lblUAS.AutoSize = True
        Me.lblUAS.Location = New System.Drawing.Point(360, 145)
        Me.lblUAS.Name = "lblUAS"
        Me.lblUAS.Size = New System.Drawing.Size(88, 25)
        Me.lblUAS.TabIndex = 10
        Me.lblUAS.Text = "UAS (30)"
        Me.txtUAS.Location = New System.Drawing.Point(500, 142)
        Me.txtUAS.Name = "txtUAS"
        Me.txtUAS.Size = New System.Drawing.Size(80, 31)
        Me.txtUAS.TabIndex = 11

        Me.lblTugas.AutoSize = True
        Me.lblTugas.Location = New System.Drawing.Point(640, 45)
        Me.lblTugas.Name = "lblTugas"
        Me.lblTugas.Size = New System.Drawing.Size(102, 25)
        Me.lblTugas.TabIndex = 12
        Me.lblTugas.Text = "Tugas (20)"
        Me.txtTugas.Location = New System.Drawing.Point(750, 42)
        Me.txtTugas.Name = "txtTugas"
        Me.txtTugas.Size = New System.Drawing.Size(80, 31)
        Me.txtTugas.TabIndex = 13

        Me.lblKehadiran.AutoSize = True
        Me.lblKehadiran.Location = New System.Drawing.Point(640, 95)
        Me.lblKehadiran.Name = "lblKehadiran"
        Me.lblKehadiran.Size = New System.Drawing.Size(107, 25)
        Me.lblKehadiran.TabIndex = 14
        Me.lblKehadiran.Text = "Hadir (10)"
        Me.txtKehadiran.Location = New System.Drawing.Point(750, 92)
        Me.txtKehadiran.Name = "txtKehadiran"
        Me.txtKehadiran.Size = New System.Drawing.Size(80, 31)
        Me.txtKehadiran.TabIndex = 15
        '
        'Buttons (Simpan, Ubah, Hapus, Bersih)
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.Location = New System.Drawing.Point(25, 320)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(120, 45)
        Me.btnSimpan.TabIndex = 2
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False

        Me.btnUbah.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(193, Byte), Integer), CType(CType(7, Byte), Integer))
        Me.btnUbah.FlatAppearance.BorderSize = 0
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.ForeColor = System.Drawing.Color.Black
        Me.btnUbah.Location = New System.Drawing.Point(165, 320)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(120, 45)
        Me.btnUbah.TabIndex = 3
        Me.btnUbah.Text = "Ubah"
        Me.btnUbah.UseVisualStyleBackColor = False

        Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(53, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.ForeColor = System.Drawing.Color.White
        Me.btnHapus.Location = New System.Drawing.Point(305, 320)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(120, 45)
        Me.btnHapus.TabIndex = 4
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False

        Me.btnBersih.BackColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.btnBersih.FlatAppearance.BorderSize = 0
        Me.btnBersih.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersih.ForeColor = System.Drawing.Color.White
        Me.btnBersih.Location = New System.Drawing.Point(445, 320)
        Me.btnBersih.Name = "btnBersih"
        Me.btnBersih.Size = New System.Drawing.Size(120, 45)
        Me.btnBersih.TabIndex = 5
        Me.btnBersih.Text = "Bersihkan"
        Me.btnBersih.UseVisualStyleBackColor = False
        '
        'dgvNilai
        '
        Me.dgvNilai.BackgroundColor = System.Drawing.Color.White
        Me.dgvNilai.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvNilai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvNilai.Location = New System.Drawing.Point(25, 385)
        Me.dgvNilai.Name = "dgvNilai"
        Me.dgvNilai.RowHeadersWidth = 62
        Me.dgvNilai.Size = New System.Drawing.Size(900, 250)
        Me.dgvNilai.TabIndex = 6
        '
        'FormNilai
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(950, 660)
        Me.Controls.Add(Me.dgvNilai)
        Me.Controls.Add(Me.btnBersih)
        Me.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.btnUbah)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.gbInput)
        Me.Controls.Add(Me.pnlTopNav)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FormNilai"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form Data Nilai"
        Me.pnlTopNav.ResumeLayout(False)
        Me.pnlTopNav.PerformLayout()
        Me.gbInput.ResumeLayout(False)
        Me.gbInput.PerformLayout()
        CType(Me.dgvNilai, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTopNav As System.Windows.Forms.Panel
    Friend WithEvents lblTitleNav As System.Windows.Forms.Label
    Friend WithEvents gbInput As System.Windows.Forms.GroupBox
    Friend WithEvents lblNIM As System.Windows.Forms.Label
    Friend WithEvents txtNIM As System.Windows.Forms.TextBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblMatkul As System.Windows.Forms.Label
    Friend WithEvents cmbMatkul As System.Windows.Forms.ComboBox
    Friend WithEvents lblPraktikum As System.Windows.Forms.Label
    Friend WithEvents txtPraktikum As System.Windows.Forms.TextBox
    Friend WithEvents lblUTS As System.Windows.Forms.Label
    Friend WithEvents txtUTS As System.Windows.Forms.TextBox
    Friend WithEvents lblUAS As System.Windows.Forms.Label
    Friend WithEvents txtUAS As System.Windows.Forms.TextBox
    Friend WithEvents lblTugas As System.Windows.Forms.Label
    Friend WithEvents txtTugas As System.Windows.Forms.TextBox
    Friend WithEvents lblKehadiran As System.Windows.Forms.Label
    Friend WithEvents txtKehadiran As System.Windows.Forms.TextBox
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnBersih As System.Windows.Forms.Button
    Friend WithEvents dgvNilai As System.Windows.Forms.DataGridView
End Class