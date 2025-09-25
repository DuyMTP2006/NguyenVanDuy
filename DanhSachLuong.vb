Imports System.Data.SqlClient

Public Class DanhSachLuong
    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Close()
        Main.Show()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub

    Private Sub DanhSachLuong_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Dim connection As New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM Luong"
        Dim adapter As New SqlDataAdapter(query, connection)
        Dim table As New DataTable()

        Try
            connection.Open()
            adapter.Fill(table)
            DataGridView2.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub

    Private Sub ButtonCHINHSUA_Click(sender As Object, e As EventArgs) Handles ButtonCHINHSUA.Click
        Me.Hide()
        ChinhSuaLuong.Show()
    End Sub


End Class