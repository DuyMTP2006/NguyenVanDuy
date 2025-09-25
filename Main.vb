Public Class Main

    Private Sub toolstripThoat_Click(sender As Object, e As EventArgs) Handles toolstripThoat.Click
        Dim thoat As DialogResult = MessageBox.Show(
            "Bạn có chắc chắn muốn thoát chương trình?",
            "Xác nhận thoát",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If thoat = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub ToolstripDangXuat_Click(sender As Object, e As EventArgs) Handles ToolstripDangXuat.Click
        Dim dangxuat As DialogResult = MessageBox.Show(
            "Bạn có chắc chắn muốn đăng xuất tài khoản?",
            "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If dangxuat = DialogResult.Yes Then
            Me.Hide()
            Form1.Show()
        End If
    End Sub


    Private Sub toolstripDANHSACHNHANVIEN_Click(sender As Object, e As EventArgs) Handles toolstripDANHSACHNHANVIEN.Click
        Me.Hide()
        DanhSach.Show()
    End Sub

    Private Sub toolstripTHEMNHANVIEN_Click(sender As Object, e As EventArgs) Handles toolstripTHEMNHANVIEN.Click
        Me.Hide()
        themnhanvien.Show()
    End Sub

    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub toolstripSUATHONGTIN_Click(sender As Object, e As EventArgs) Handles toolstripSUATHONGTIN.Click
        Me.Hide()
        suathongtinnhanvien.Show()
    End Sub

    Private Sub BảngLươngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BảngLươngToolStripMenuItem.Click
        Me.Hide()
        DanhSachLuong.Show()
    End Sub

    Private Sub QuảngLýPhòngBanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảngLýPhòngBanToolStripMenuItem.Click
        Me.Hide()
        QuanLyPhongBan.Show()
    End Sub
End Class


