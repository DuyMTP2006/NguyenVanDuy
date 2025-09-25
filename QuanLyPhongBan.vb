Imports System.Data.SqlClient

Public Class QuanLyPhongBan
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub QuanLyPhongBan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connectionString As String = "Data Source=MTP\DUYMTP;Initial Catalog=qlnhanvien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

        Dim connection As New SqlConnection(connectionString)
        Dim query As String = "SELECT * FROM QuanLyPhongBan"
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

    Private Sub ButtonTROVE_Click(sender As Object, e As EventArgs) Handles ButtonTROVE.Click
        Me.Hide()
        Main.Show()
    End Sub

    Private Sub ButtonCHINHSUA_Click(sender As Object, e As EventArgs) Handles ButtonCHINHSUA.Click
        Me.Hide()
        ChinhSuaqlPhongBan.Show()
    End Sub
End Class