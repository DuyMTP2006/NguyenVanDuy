Imports System.Data.SqlClient
Imports System.Net

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub ButtonDANGNHAP_Click(sender As Object, e As EventArgs) Handles ButtonDANGNHAP.Click
        Dim con As New SqlConnection("Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")
        Dim cmd As New SqlCommand("SELECT * FROM Dangky WHERE Username = @user AND Password = @pass", con)
        cmd.Parameters.AddWithValue("@user", TextUSERNAME.Text.Trim())
        cmd.Parameters.AddWithValue("@pass", TextMATKHAU.Text.Trim())

        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()

        Try
            con.Open()
            da.Fill(dt)

            If dt.Rows.Count > 0 Then
                Dim tenDangNhap As String = dt.Rows(0)("Username").ToString()
                MessageBox.Show("Đăng nhập thành công! Xin chào " & tenDangNhap)

                Dim mainForm As New Main()
                mainForm.Show()
                Me.Hide()
            Else
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub ButtonDANGKY_Click(sender As Object, e As EventArgs) Handles ButtonDANGKY.Click
        Me.Hide()
        Dim formDangKy As New DangKy()
        DangKy.ShowDialog()
        Me.Show()
    End Sub
End Class
