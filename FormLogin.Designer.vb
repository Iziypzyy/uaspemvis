<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        pnlBackground = New Panel()
        pnlCard = New Panel()
        pnlHeader = New Panel()
        lblLoginTitle = New Label()
        lblUserSub = New Label()
        txtUsername = New TextBox()
        lblPassSub = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        pnlBackground.SuspendLayout()
        pnlCard.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlBackground
        ' 
        pnlBackground.BackColor = Color.FromArgb(CByte(28), CByte(33), CByte(53))
        pnlBackground.Controls.Add(pnlCard)
        pnlBackground.Dock = DockStyle.Fill
        pnlBackground.Location = New Point(0, 0)
        pnlBackground.Name = "pnlBackground"
        pnlBackground.Size = New Size(800, 500)
        pnlBackground.TabIndex = 0
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.White
        pnlCard.Controls.Add(pnlHeader)
        pnlCard.Controls.Add(lblLoginTitle)
        pnlCard.Controls.Add(lblUserSub)
        pnlCard.Controls.Add(txtUsername)
        pnlCard.Controls.Add(lblPassSub)
        pnlCard.Controls.Add(txtPassword)
        pnlCard.Controls.Add(btnLogin)
        pnlCard.Location = New Point(225, 81)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(350, 359)
        pnlCard.TabIndex = 0
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(63), CByte(81), CByte(181))
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(350, 10)
        pnlHeader.TabIndex = 0
        ' 
        ' lblLoginTitle
        ' 
        lblLoginTitle.Font = New Font("Segoe UI Semibold", 18F)
        lblLoginTitle.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        lblLoginTitle.Location = New Point(0, 35)
        lblLoginTitle.Name = "lblLoginTitle"
        lblLoginTitle.Size = New Size(350, 54)
        lblLoginTitle.TabIndex = 1
        lblLoginTitle.Text = "XYZ ACADEMIC"
        lblLoginTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUserSub
        ' 
        lblUserSub.Location = New Point(40, 105)
        lblUserSub.Name = "lblUserSub"
        lblUserSub.Size = New Size(100, 23)
        lblUserSub.TabIndex = 2
        lblUserSub.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 12F)
        txtUsername.Location = New Point(40, 130)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(270, 39)
        txtUsername.TabIndex = 3
        ' 
        ' lblPassSub
        ' 
        lblPassSub.Location = New Point(40, 185)
        lblPassSub.Name = "lblPassSub"
        lblPassSub.Size = New Size(100, 23)
        lblPassSub.TabIndex = 4
        lblPassSub.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.Location = New Point(40, 210)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "●"c
        txtPassword.Size = New Size(270, 39)
        txtPassword.TabIndex = 5
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(63), CByte(81), CByte(181))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(40, 290)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(270, 45)
        btnLogin.TabIndex = 6
        btnLogin.Text = "SIGN IN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 500)
        Controls.Add(pnlBackground)
        FormBorderStyle = FormBorderStyle.None
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterScreen
        pnlBackground.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        pnlCard.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBackground As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblLoginTitle As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblUserSub As Label
    Friend WithEvents lblPassSub As Label
End Class