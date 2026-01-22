Public Class Form1
    Private Golongan_A() As String
    Private Golongan_B() As String
    Private Golongan_C() As String
    Private Pilihanitem As String

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim karyawan As String
        Dim choice As String

        ListBox1.Items.Clear()
        choice = txt_gol.Text

            If choice = "A" Then
                lbl_gol.Text = "Golongan A, Gaji Pokok 6.500.000"
                For Each karyawan In Golongan_A
                Me.ListBox1.Items.Add(karyawan)
                Next
            ElseIf choice = "B" Then
                lbl_gol.Text = "Golongan B, Gaji pokok 4.500.000"
                For Each karyawan In Golongan_B
                    Me.ListBox1.Items.Add(karyawan)
                Next
            ElseIf choice = "C" Then
                lbl_gol.Text = "Golongan C, Gaji pokok 3.000.000"
                For Each karyawan In Golongan_C
                    Me.ListBox1.Items.Add(karyawan)
                Next
            Else
                lbl_gol.Text = ""
                MsgBox("Masukkan golongan yang benar")
            End If
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListBox1.SelectedIndexChanged
        Golongan_A = {"Na Jaemin", "Lee jeno", "Lee Haechan", "Park Jisung", "Huang Renjun", "Zhong Chenle", "Mark Lee"}
        Golongan_B = {"Gojo Satoru", "Nanami Kento", "Itadori Yuji", "Inumaki Toge", "Panda", "Utahime", "Megumi fushiguro"}
        Golongan_C = {"Doraemon", "Shizuka", "Nobita", "Saputri", "Naila", "Syifa", "Nabila"}
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Pilihanitem = ListBox1.SelectedItem
        txt_nama.Text = Pilihanitem

        If Golongan_A.Contains(Pilihanitem) Then
            txt_gaji_pokok.Text = (65000000)
        ElseIf Golongan_B.Contains(Pilihanitem) Then
            txt_gaji_pokok.Text = (45000000)
        ElseIf Golongan_C.Contains(Pilihanitem) Then
            txt_gaji_pokok.Text = (30000000)
        Else
            txt_gaji_pokok.Text = (0)
        End If

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim hasil, jam_kerja, lembur, makan, alfa, total As Integer
        Dim pajak As String
        jam_kerja = txt_jam_kerja.Text
        lembur = txt_lembur.Text
        alfa = txt_alfa.Text

        If Golongan_A.Contains(Pilihanitem) Then
            hasil = (65000000)
        ElseIf Golongan_B.Contains(Pilihanitem) Then
            hasil = (45000000)
        ElseIf Golongan_C.Contains(Pilihanitem) Then
            hasil = (30000000)
        Else
            MsgBox("Silahkan pilih karyawan dari listbox")
        End If

        makan = (jam_kerja * 10000)
        jam_kerja *= 15000
        lembur *= 10000
        alfa *= -100000
        total = ((hasil) + (jam_kerja) + (lembur) + (alfa))

        If hasil > 5000000 Then
            pajak = hasil * 0.12
            txt_pajak.Text = pajak
        Else
            pajak = 0
        End If

        txt_total.Text = total - pajak
        txt_pajak.Text = CDbl(txt_pajak.Text).ToString("Rp #,##0,00")
        txt_total.Text = CDbl(txt_total.Text).ToString("Rp #,##0,00")

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.Refresh()
        txt_gol.Text = ""
        txt_gol.Text = ""
        txt_nama.Text = ""
        txt_gaji_pokok.Text = "0"
        txt_jam_kerja.Text = "0"
        txt_lembur.Text = "0"
        txt_alfa.Text = "0"
        txt_pajak.Text = "0"
        txt_total.Text = "0"
        Me.ListBox1.Items.Clear()
    End Sub
End Class
