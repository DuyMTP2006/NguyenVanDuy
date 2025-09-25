Imports System.Data.SqlClient

Public Class themnhanvien

    ' 1. Chuỗi kết nối vào SQL Server 
    Private ReadOnly connectionString As String =
        "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

    Private Sub ButtonTHEMNHANVIEN_Click(sender As Object, e As EventArgs) Handles ButtonTHEMNHANVIEN.Click
        ' 2. Xác thực mã Admin
        Dim maAdmin As String = InputBox("Vui lòng nhập mã Admin để xác nhận:", "Xác nhận quyền quản trị")
        If maAdmin.Trim().ToUpper() <> "MTP" Then
            MessageBox.Show("Mã admin không hợp lệ. Không thể thêm nhân viên.",
                            "Xác nhận thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 3. Kiểm tra dữ liệu đầu vào cơ bản
        If String.IsNullOrWhiteSpace(txt_TenNhanVien.Text) OrElse
           String.IsNullOrWhiteSpace(txt_sodienthoai.Text) OrElse
           String.IsNullOrWhiteSpace(txt_email.Text) Then

            MessageBox.Show("Bạn phải nhập ít nhất: Tên, SĐT và Email!",
                            "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 4. Thêm nhân viên mới
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Chỉ insert những cột hiện có trong table:
                Dim sql As String =
                    "INSERT INTO NhanVien " &
                    "(TenNhanVien, SoDienThoai, Email, NgaySinh, GioiTinh, NgayVaoLam) " &
                    "VALUES (@TenNhanVien, @SoDienThoai, @Email, @NgaySinh, @GioiTinh, @NgayVaoLam)"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@TenNhanVien", txt_TenNhanVien.Text.Trim())
                    cmd.Parameters.AddWithValue("@SoDienThoai", txt_sodienthoai.Text.Trim())
                    cmd.Parameters.AddWithValue("@Email", txt_email.Text.Trim())
                    cmd.Parameters.AddWithValue("@NgaySinh", dtp_ngaysinh.Value.Date)
                    cmd.Parameters.AddWithValue("@GioiTinh", txt_gioitinh.Text.Trim())
                    cmd.Parameters.AddWithValue("@NgayVaoLam", dtp_ngayvaolam.Value.Date)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Thêm nhân viên thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm nhân viên: " & ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonTROLAI_Click(sender As Object, e As EventArgs) Handles ButtonTROLAI.Click
        Me.Close()
        Main.Show()
    End Sub

End Class