Imports System.Data.SqlClient

Public Class ChinhSuaLuong
    Private Sub ButtonLUU_Click(sender As Object, e As EventArgs) Handles ButtonLUU.Click
        ' Chuỗi kết nối SQL Server
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Using connection As New SqlConnection(connectionString)
            Try
                connection.Open()

                ' Câu lệnh cập nhật thông tin nhân viên dựa trên Email
                Dim query As String = "UPDATE Luong SET " &
                      "MaNhanVien = @MaNhanVien, " &
                      "LuongCoBan = @LuongCoBan, " &
                      "Thuong = @Thuong, " &
                      "PhuCap = @PhuCap, " &
                      "KhauTru_BHXH = @KhauTru_BHXH, " &
                      "KhauTru_TNCN = @KhauTru_TNCN " &
                      "WHERE MaLuong = @MaLuong"


                Using command As New SqlCommand(query, connection)
                    ' Thêm các tham số từ form vào câu lệnh SQL
                    command.Parameters.AddWithValue("@MaLuong", Convert.ToInt32(txt_MALUONG.Text))
                    command.Parameters.AddWithValue("@MaNhanVien", Convert.ToInt32(txt_MANHANVIEN.Text))
                    command.Parameters.AddWithValue("@LuongCoBan", Convert.ToDecimal(txt_LUONGCOBAN.Text))
                    command.Parameters.AddWithValue("@Thuong", Convert.ToDecimal(txt_THUONG.Text))
                    command.Parameters.AddWithValue("@PhuCap", Convert.ToDecimal(txt_PHUCAP.Text))
                    command.Parameters.AddWithValue("@KhauTru_BHXH", Convert.ToDecimal(txt_BHXH.Text))
                    command.Parameters.AddWithValue("@KhauTru_TNCN", Convert.ToDecimal(txt_TNCN.Text))



                    ' Thực thi câu lệnh cập nhật
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Sửa thông tin thành công.")
                    Else
                        MessageBox.Show("Không tìm thấy mã lương này.")
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub





    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Hide()
        DanhSachLuong.Show()
    End Sub
End Class