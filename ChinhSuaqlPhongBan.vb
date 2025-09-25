Imports System.Data.SqlClient

Public Class ChinhSuaqlPhongBan
    Private Sub ButtonLUU_Click(sender As Object, e As EventArgs) Handles ButtonLUU.Click
        ' Chuỗi kết nối
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Using connection As New SqlConnection(connectionString)
            Try
                connection.Open()

                ' 1. Kết thúc bản ghi cũ (đang hoạt động)
                Dim query1 As String = "UPDATE QuanLyPhongBan SET NgayKetThuc = @NgayBatDauMoi " &
                                   "WHERE MaNhanVien = @MaNhanVien AND MaPhongBan = @MaPhongBan AND NgayKetThuc IS NULL"

                Using cmd1 As New SqlCommand(query1, connection)
                    cmd1.Parameters.AddWithValue("@MaNhanVien", Convert.ToInt32(txt_MANHANVIEN.Text))
                    cmd1.Parameters.AddWithValue("@MaPhongBan", Convert.ToInt32(txt_MAPHONGBAN.Text))
                    cmd1.Parameters.AddWithValue("@NgayBatDauMoi", dtp_NGAYBATDAU.Value.Date)
                    cmd1.ExecuteNonQuery()
                End Using

                ' 2. Thêm bản ghi mới với thông tin cập nhật
                Dim query2 As String = "INSERT INTO QuanLyPhongBan (MaNhanVien, MaPhongBan, ChucVu, NgayBatDau, NgayKetThuc, GhiChu) " &
                                   "VALUES (@MaNhanVien, @MaPhongBan, @ChucVu, @NgayBatDauMoi, @NgayKetThuc, @GhiChu)"

                Using cmd2 As New SqlCommand(query2, connection)
                    cmd2.Parameters.AddWithValue("@MaNhanVien", Convert.ToInt32(txt_MANHANVIEN.Text))
                    cmd2.Parameters.AddWithValue("@MaPhongBan", Convert.ToInt32(txt_MAPHONGBAN.Text))
                    cmd2.Parameters.AddWithValue("@ChucVu", txt_CHUCVU.Text)
                    cmd2.Parameters.AddWithValue("@NgayBatDauMoi", dtp_NGAYBATDAU.Value.Date)

                    If dtp_NGAYKETTHUC.Checked Then
                        cmd2.Parameters.AddWithValue("@NgayKetThuc", dtp_NGAYKETTHUC.Value.Date)
                    Else
                        cmd2.Parameters.AddWithValue("@NgayKetThuc", DBNull.Value)
                    End If

                    cmd2.Parameters.AddWithValue("@GhiChu", txt_GHICHU.Text)

                    cmd2.ExecuteNonQuery()
                End Using

                MessageBox.Show("Cập nhật thành công và đã lưu lịch sử.")

            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Hide()
        QuanLyPhongBan.Show()
    End Sub
End Class
