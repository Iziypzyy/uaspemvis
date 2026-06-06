<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLaporan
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlTopNav = New Panel()
        lblTitleNav = New Label()
        TabControlLaporan = New TabControl()
        TabNilai = New TabPage()
        dgvLaporanNilai = New DataGridView()
        btnCetakNilai = New Button()
        btnTampilNilai = New Button()
        lblTahunAjaran = New Label()
        lblSemester = New Label()
        cmbTahunAjaran = New ComboBox()
        cmbSemester = New ComboBox()
        TabLog = New TabPage()
        dgvLaporanLog = New DataGridView()
        btnCetakLog = New Button()
        btnTampilLog = New Button()
        lblTahunLog = New Label()
        lblBulan = New Label()
        txtTahunLog = New TextBox()
        cmbBulan = New ComboBox()
        pnlTopNav.SuspendLayout()
        TabControlLaporan.SuspendLayout()
        TabNilai.SuspendLayout()
        CType(dgvLaporanNilai, ComponentModel.ISupportInitialize).BeginInit()
        TabLog.SuspendLayout()
        CType(dgvLaporanLog, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopNav
        ' 
        pnlTopNav.BackColor = Color.FromArgb(CByte(63), CByte(81), CByte(181))
        pnlTopNav.Controls.Add(lblTitleNav)
        pnlTopNav.Dock = DockStyle.Top
        pnlTopNav.Location = New Point(0, 0)
        pnlTopNav.Name = "pnlTopNav"
        pnlTopNav.Size = New Size(950, 60)
        pnlTopNav.TabIndex = 0
        ' 
        ' lblTitleNav
        ' 
        lblTitleNav.AutoSize = True
        lblTitleNav.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        lblTitleNav.ForeColor = Color.White
        lblTitleNav.Location = New Point(20, 12)
        lblTitleNav.Name = "lblTitleNav"
        lblTitleNav.Size = New Size(242, 38)
        lblTitleNav.TabIndex = 0
        lblTitleNav.Text = "Laporan & Aktifitas"
        ' 
        ' TabControlLaporan
        ' 
        TabControlLaporan.Controls.Add(TabNilai)
        TabControlLaporan.Controls.Add(TabLog)
        TabControlLaporan.Location = New Point(20, 80)
        TabControlLaporan.Name = "TabControlLaporan"
        TabControlLaporan.SelectedIndex = 0
        TabControlLaporan.Size = New Size(910, 560)
        TabControlLaporan.TabIndex = 1
        ' 
        ' TabNilai
        ' 
        TabNilai.BackColor = Color.White
        TabNilai.Controls.Add(dgvLaporanNilai)
        TabNilai.Controls.Add(btnCetakNilai)
        TabNilai.Controls.Add(btnTampilNilai)
        TabNilai.Controls.Add(lblTahunAjaran)
        TabNilai.Controls.Add(lblSemester)
        TabNilai.Controls.Add(cmbTahunAjaran)
        TabNilai.Controls.Add(cmbSemester)
        TabNilai.Location = New Point(4, 34)
        TabNilai.Name = "TabNilai"
        TabNilai.Padding = New Padding(3)
        TabNilai.Size = New Size(902, 522)
        TabNilai.TabIndex = 0
        TabNilai.Text = " Laporan Nilai "
        ' 
        ' dgvLaporanNilai
        ' 
        dgvLaporanNilai.BackgroundColor = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        dgvLaporanNilai.BorderStyle = BorderStyle.None
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvLaporanNilai.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvLaporanNilai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvLaporanNilai.DefaultCellStyle = DataGridViewCellStyle2
        dgvLaporanNilai.Location = New Point(20, 90)
        dgvLaporanNilai.Name = "dgvLaporanNilai"
        dgvLaporanNilai.RowHeadersWidth = 62
        dgvLaporanNilai.Size = New Size(860, 410)
        dgvLaporanNilai.TabIndex = 6
        ' 
        ' btnCetakNilai
        ' 
        btnCetakNilai.BackColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        btnCetakNilai.FlatAppearance.BorderSize = 0
        btnCetakNilai.FlatStyle = FlatStyle.Flat
        btnCetakNilai.ForeColor = Color.White
        btnCetakNilai.Location = New Point(700, 23)
        btnCetakNilai.Name = "btnCetakNilai"
        btnCetakNilai.Size = New Size(110, 40)
        btnCetakNilai.TabIndex = 5
        btnCetakNilai.Text = "Cetak Pdf"
        btnCetakNilai.UseVisualStyleBackColor = False
        ' 
        ' btnTampilNilai
        ' 
        btnTampilNilai.BackColor = Color.FromArgb(CByte(23), CByte(162), CByte(184))
        btnTampilNilai.FlatAppearance.BorderSize = 0
        btnTampilNilai.FlatStyle = FlatStyle.Flat
        btnTampilNilai.ForeColor = Color.White
        btnTampilNilai.Location = New Point(580, 23)
        btnTampilNilai.Name = "btnTampilNilai"
        btnTampilNilai.Size = New Size(110, 40)
        btnTampilNilai.TabIndex = 4
        btnTampilNilai.Text = "Tampilkan"
        btnTampilNilai.UseVisualStyleBackColor = False
        ' 
        ' lblTahunAjaran
        ' 
        lblTahunAjaran.AutoSize = True
        lblTahunAjaran.Location = New Point(280, 30)
        lblTahunAjaran.Name = "lblTahunAjaran"
        lblTahunAjaran.Size = New Size(113, 25)
        lblTahunAjaran.TabIndex = 2
        lblTahunAjaran.Text = "Tahun Ajaran"
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Location = New Point(20, 30)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(85, 25)
        lblSemester.TabIndex = 0
        lblSemester.Text = "Semester"
        ' 
        ' cmbTahunAjaran
        ' 
        cmbTahunAjaran.Location = New Point(400, 27)
        cmbTahunAjaran.Name = "cmbTahunAjaran"
        cmbTahunAjaran.Size = New Size(140, 33)
        cmbTahunAjaran.TabIndex = 3
        ' 
        ' cmbSemester
        ' 
        cmbSemester.Items.AddRange(New Object() {"Ganjil", "Genap"})
        cmbSemester.Location = New Point(120, 27)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(140, 33)
        cmbSemester.TabIndex = 1
        ' 
        ' TabLog
        ' 
        TabLog.BackColor = Color.White
        TabLog.Controls.Add(dgvLaporanLog)
        TabLog.Controls.Add(btnCetakLog)
        TabLog.Controls.Add(btnTampilLog)
        TabLog.Controls.Add(lblTahunLog)
        TabLog.Controls.Add(lblBulan)
        TabLog.Controls.Add(txtTahunLog)
        TabLog.Controls.Add(cmbBulan)
        TabLog.Location = New Point(4, 34)
        TabLog.Name = "TabLog"
        TabLog.Padding = New Padding(3)
        TabLog.Size = New Size(902, 522)
        TabLog.TabIndex = 1
        TabLog.Text = " Log Sistem "
        ' 
        ' dgvLaporanLog
        ' 
        dgvLaporanLog.BackgroundColor = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        dgvLaporanLog.BorderStyle = BorderStyle.None
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvLaporanLog.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvLaporanLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = SystemColors.Window
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle4.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvLaporanLog.DefaultCellStyle = DataGridViewCellStyle4
        dgvLaporanLog.Location = New Point(20, 90)
        dgvLaporanLog.Name = "dgvLaporanLog"
        dgvLaporanLog.RowHeadersWidth = 62
        dgvLaporanLog.Size = New Size(860, 410)
        dgvLaporanLog.TabIndex = 6
        ' 
        ' btnCetakLog
        ' 
        btnCetakLog.BackColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        btnCetakLog.FlatAppearance.BorderSize = 0
        btnCetakLog.FlatStyle = FlatStyle.Flat
        btnCetakLog.ForeColor = Color.White
        btnCetakLog.Location = New Point(580, 23)
        btnCetakLog.Name = "btnCetakLog"
        btnCetakLog.Size = New Size(110, 40)
        btnCetakLog.TabIndex = 5
        btnCetakLog.Text = "Cetak Pdf"
        btnCetakLog.UseVisualStyleBackColor = False
        ' 
        ' btnTampilLog
        ' 
        btnTampilLog.BackColor = Color.FromArgb(CByte(23), CByte(162), CByte(184))
        btnTampilLog.FlatAppearance.BorderSize = 0
        btnTampilLog.FlatStyle = FlatStyle.Flat
        btnTampilLog.ForeColor = Color.White
        btnTampilLog.Location = New Point(460, 23)
        btnTampilLog.Name = "btnTampilLog"
        btnTampilLog.Size = New Size(110, 40)
        btnTampilLog.TabIndex = 4
        btnTampilLog.Text = "Tampilkan"
        btnTampilLog.UseVisualStyleBackColor = False
        ' 
        ' lblTahunLog
        ' 
        lblTahunLog.AutoSize = True
        lblTahunLog.Location = New Point(230, 30)
        lblTahunLog.Name = "lblTahunLog"
        lblTahunLog.Size = New Size(58, 25)
        lblTahunLog.TabIndex = 2
        lblTahunLog.Text = "Tahun"
        ' 
        ' lblBulan
        ' 
        lblBulan.AutoSize = True
        lblBulan.Location = New Point(20, 30)
        lblBulan.Name = "lblBulan"
        lblBulan.Size = New Size(55, 25)
        lblBulan.TabIndex = 0
        lblBulan.Text = "Bulan"
        ' 
        ' txtTahunLog
        ' 
        txtTahunLog.Location = New Point(300, 27)
        txtTahunLog.Name = "txtTahunLog"
        txtTahunLog.Size = New Size(120, 31)
        txtTahunLog.TabIndex = 3
        ' 
        ' cmbBulan
        ' 
        cmbBulan.Items.AddRange(New Object() {"01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12"})
        cmbBulan.Location = New Point(90, 27)
        cmbBulan.Name = "cmbBulan"
        cmbBulan.Size = New Size(120, 33)
        cmbBulan.TabIndex = 1
        ' 
        ' FormLaporan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(242), CByte(245))
        ClientSize = New Size(950, 660)
        Controls.Add(TabControlLaporan)
        Controls.Add(pnlTopNav)
        Font = New Font("Segoe UI", 9F)
        Name = "FormLaporan"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Laporan & Log"
        pnlTopNav.ResumeLayout(False)
        pnlTopNav.PerformLayout()
        TabControlLaporan.ResumeLayout(False)
        TabNilai.ResumeLayout(False)
        TabNilai.PerformLayout()
        CType(dgvLaporanNilai, ComponentModel.ISupportInitialize).EndInit()
        TabLog.ResumeLayout(False)
        TabLog.PerformLayout()
        CType(dgvLaporanLog, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTopNav As System.Windows.Forms.Panel
    Friend WithEvents lblTitleNav As System.Windows.Forms.Label
    Friend WithEvents TabControlLaporan As System.Windows.Forms.TabControl
    Friend WithEvents TabNilai As System.Windows.Forms.TabPage
    Friend WithEvents TabLog As System.Windows.Forms.TabPage
    Friend WithEvents cmbSemester As System.Windows.Forms.ComboBox
    Friend WithEvents lblSemester As System.Windows.Forms.Label
    Friend WithEvents lblTahunAjaran As System.Windows.Forms.Label
    Friend WithEvents cmbTahunAjaran As System.Windows.Forms.ComboBox
    Friend WithEvents btnTampilNilai As System.Windows.Forms.Button
    Friend WithEvents btnCetakNilai As System.Windows.Forms.Button
    Friend WithEvents dgvLaporanNilai As System.Windows.Forms.DataGridView
    Friend WithEvents cmbBulan As System.Windows.Forms.ComboBox
    Friend WithEvents txtTahunLog As System.Windows.Forms.TextBox
    Friend WithEvents lblBulan As System.Windows.Forms.Label
    Friend WithEvents lblTahunLog As System.Windows.Forms.Label
    Friend WithEvents btnTampilLog As System.Windows.Forms.Button
    Friend WithEvents btnCetakLog As System.Windows.Forms.Button
    Friend WithEvents dgvLaporanLog As System.Windows.Forms.DataGridView
End Class