<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_gol = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.txt_nama = New System.Windows.Forms.TextBox()
        Me.txt_alfa = New System.Windows.Forms.TextBox()
        Me.txt_pajak = New System.Windows.Forms.TextBox()
        Me.txt_lembur = New System.Windows.Forms.TextBox()
        Me.txt_jam_kerja = New System.Windows.Forms.TextBox()
        Me.txt_gaji_pokok = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_total = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.lbl_gol = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(226, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(329, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "APLIKASI PENGHITUNG GAJI KARYAWAN"
        '
        'txt_gol
        '
        Me.txt_gol.Location = New System.Drawing.Point(56, 87)
        Me.txt_gol.Name = "txt_gol"
        Me.txt_gol.Size = New System.Drawing.Size(205, 26)
        Me.txt_gol.TabIndex = 1
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(56, 142)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(205, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "list golongan"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 20
        Me.ListBox1.Location = New System.Drawing.Point(56, 185)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(205, 164)
        Me.ListBox1.TabIndex = 3
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(56, 378)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(205, 39)
        Me.Button2.TabIndex = 4
        Me.Button2.Text = "pilih"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(314, 93)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(114, 20)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Nama pegawai"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(314, 142)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(84, 20)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Gaji pokok"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(314, 185)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 20)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Jam kerja/jam"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(314, 231)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 20)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "lembur/jam"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(314, 271)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(66, 20)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Absensi"
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(437, 315)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(101, 23)
        Me.Button3.TabIndex = 10
        Me.Button3.Text = "Hitung!"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'txt_nama
        '
        Me.txt_nama.Location = New System.Drawing.Point(437, 87)
        Me.txt_nama.Name = "txt_nama"
        Me.txt_nama.Size = New System.Drawing.Size(308, 26)
        Me.txt_nama.TabIndex = 11
        '
        'txt_alfa
        '
        Me.txt_alfa.Location = New System.Drawing.Point(437, 268)
        Me.txt_alfa.Name = "txt_alfa"
        Me.txt_alfa.Size = New System.Drawing.Size(308, 26)
        Me.txt_alfa.TabIndex = 12
        '
        'txt_pajak
        '
        Me.txt_pajak.Location = New System.Drawing.Point(437, 360)
        Me.txt_pajak.Name = "txt_pajak"
        Me.txt_pajak.Size = New System.Drawing.Size(308, 26)
        Me.txt_pajak.TabIndex = 13
        '
        'txt_lembur
        '
        Me.txt_lembur.Location = New System.Drawing.Point(437, 225)
        Me.txt_lembur.Name = "txt_lembur"
        Me.txt_lembur.Size = New System.Drawing.Size(308, 26)
        Me.txt_lembur.TabIndex = 14
        '
        'txt_jam_kerja
        '
        Me.txt_jam_kerja.Location = New System.Drawing.Point(437, 185)
        Me.txt_jam_kerja.Name = "txt_jam_kerja"
        Me.txt_jam_kerja.Size = New System.Drawing.Size(308, 26)
        Me.txt_jam_kerja.TabIndex = 15
        '
        'txt_gaji_pokok
        '
        Me.txt_gaji_pokok.Location = New System.Drawing.Point(437, 136)
        Me.txt_gaji_pokok.Name = "txt_gaji_pokok"
        Me.txt_gaji_pokok.Size = New System.Drawing.Size(308, 26)
        Me.txt_gaji_pokok.TabIndex = 16
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(314, 360)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(48, 20)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "Pajak"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(314, 423)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(72, 20)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "Total gaji"
        '
        'txt_total
        '
        Me.txt_total.Location = New System.Drawing.Point(437, 423)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.Size = New System.Drawing.Size(308, 26)
        Me.txt_total.TabIndex = 19
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(583, 473)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(109, 34)
        Me.Button4.TabIndex = 20
        Me.Button4.Text = "Exit"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(437, 473)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(118, 34)
        Me.Button5.TabIndex = 21
        Me.Button5.Text = "Refresh"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'lbl_gol
        '
        Me.lbl_gol.AutoSize = True
        Me.lbl_gol.Location = New System.Drawing.Point(63, 116)
        Me.lbl_gol.Name = "lbl_gol"
        Me.lbl_gol.Size = New System.Drawing.Size(198, 20)
        Me.lbl_gol.TabIndex = 22
        Me.lbl_gol.Text = "*Pilih golongan A,B, atau C"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(787, 546)
        Me.Controls.Add(Me.lbl_gol)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.txt_total)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_gaji_pokok)
        Me.Controls.Add(Me.txt_jam_kerja)
        Me.Controls.Add(Me.txt_lembur)
        Me.Controls.Add(Me.txt_pajak)
        Me.Controls.Add(Me.txt_alfa)
        Me.Controls.Add(Me.txt_nama)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txt_gol)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_gol As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents txt_nama As System.Windows.Forms.TextBox
    Friend WithEvents txt_alfa As System.Windows.Forms.TextBox
    Friend WithEvents txt_pajak As System.Windows.Forms.TextBox
    Friend WithEvents txt_lembur As System.Windows.Forms.TextBox
    Friend WithEvents txt_jam_kerja As System.Windows.Forms.TextBox
    Friend WithEvents txt_gaji_pokok As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txt_total As System.Windows.Forms.TextBox
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents lbl_gol As System.Windows.Forms.Label

End Class
