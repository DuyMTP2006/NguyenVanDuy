Imports System.Data.SqlClient

Public Class suathongtinnhanvien

    Private Sub ButtonSUA_Click(sender As Object, e As EventArgs) Handles ButtonSUA.Click
        ' Chuỗi kết nối SQL Server
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Using connection As New SqlConnection(connectionString)
            Try
                connection.Open()

                ' Câu lệnh cập nhật thông tin nhân viên dựa trên Email
                Dim query As String = "
                    UPDATE NhanVien
                    SET TenNhanVien = @TenNhanVien,
                        GioiTinh = @GioiTinh,
                        NgaySinh = @NgaySinh,
                        SoDienThoai = @SoDienThoai,
                        NgayVaoLam = @NgayVaoLam
                    WHERE Email = @Email"

                Using command As New SqlCommand(query, connection)
                    ' Thêm các tham số từ form vào câu lệnh SQL
                    command.Parameters.AddWithValue("@TenNhanVien", txt_TenNhanVien.Text)
                    command.Parameters.AddWithValue("@GioiTinh", txt_GioiTinh.Text)
                    command.Parameters.AddWithValue("@NgaySinh", dtp_ngaysinh.Value)
                    command.Parameters.AddWithValue("@SoDienThoai", txt_sodienthoai.Text)
                    command.Parameters.AddWithValue("@NgayVaoLam", dtp_ngayvaolam.Value)
                    command.Parameters.AddWithValue("@Email", txt_email.Text)

                    ' Thực thi câu lệnh cập nhật
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Sửa thông tin thành công.")
                    Else
                        MessageBox.Show("Không tìm thấy nhân viên với Email này.")
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub suathongtinnhanvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Có thể thêm logic nếu cần
    End Sub

    Private Sub ButtonTROLAI_Click(sender As Object, e As EventArgs) Handles ButtonTROLAI.Click
        Me.Close()
        Main.Show()
    End Sub

End Class