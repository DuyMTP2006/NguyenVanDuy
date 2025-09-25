Imports System.Data.SqlClient

Public Class DanhSach

    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Close()
        Main.Show()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub danhsachnhanvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Dim connection As New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM NhanVien"
        Dim adapter As New SqlDataAdapter(query, connection)
        Dim table As New DataTable()

        Try
            connection.Open()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub

    Private Sub ButtonXOANHANVIEN_Click(sender As Object, e As EventArgs) Handles ButtonXOANHANVIEN.Click
        ' Yêu cầu nhập mật khẩu
        Dim password As String = InputBox("Nhập mật khẩu để xác nhận xóa:", "Xác thực")
        If password <> "MTP" Then
            MessageBox.Show("Sai mật khẩu. Không thể xóa nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Kiểm tra xem có dòng nào được chọn không
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Vui lòng chọn ít nhất một nhân viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Xác nhận trước khi xóa
        If MessageBox.Show("Bạn có chắc chắn muốn xóa những nhân viên đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Try
                For Each row As DataGridViewRow In DataGridView1.SelectedRows
                    If Not row.IsNewRow Then
                        Dim TenNhanVien As String = row.Cells("TenNhanVien").Value.ToString()
                        Dim emailNV As String = row.Cells("Email").Value.ToString()
                        Dim deleteQuery As String = "DELETE FROM NhanVien WHERE TenNhanVien = @TenNhanVien OR Email = @Email"

                        Using command As New SqlCommand(deleteQuery, connection)
                            command.Parameters.AddWithValue("@TenNhanVien", TenNhanVien)
                            command.Parameters.AddWithValue("@Email", emailNV)
                            command.ExecuteNonQuery()
                        End Using
                    End If
                Next

                MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Load lại dữ liệu sau khi xóa
                Dim query As String = "SELECT * FROM NhanVien"
                Dim adapter As New SqlDataAdapter(query, connection)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table

            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa nhân viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub


End Class