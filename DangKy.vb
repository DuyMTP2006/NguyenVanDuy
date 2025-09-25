Imports System.Data.SqlClient
Public Class DangKy
    Private Sub ButtonDANGKY_click(sender As Object, e As EventArgs) Handles ButtonDANGKY.Click
        Using conn As New SqlConnection("Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")

            Try
                conn.Open()
                Dim query As String = "INSERT INTO dangky (Username, FullName, Email, Password) VALUES (@username, @fullname, @email, @password)"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", TextUSERNAME.Text)
                cmd.Parameters.AddWithValue("@fullname", TextFULLNAME.Text)
                cmd.Parameters.AddWithValue("@email", TextEMAIL.Text)
                cmd.Parameters.AddWithValue("@password", TextPASSWORD.Text)

                Dim result As Integer = cmd.ExecuteNonQuery()
                If result > 0 Then
                    MessageBox.Show("Đăng ký thành công!", "Thông báo")
                    Me.Close()
                    Form1.Show()
                Else
                    MessageBox.Show("Đăng ký thất bại!", "Lỗi")
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            Finally
                conn.Close()
            End Try
        End Using
    End Sub

    Private Sub LabPASSWORD_CLICK(sender As Object, e As EventArgs) Handles LabPASSWORD.Click

    End Sub

    Private Sub fomr1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Close()
        Form1.Show()
    End Sub


End Class