Imports System.Data.SqlClient

Public Class frmKhachHang
    Inherits Form

    ' Nút thêm khách hàng
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim sql = "INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi) VALUES (@Ten, @SDT, @DiaChi)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Ten", txtTenKH.Text)
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Thêm khách hàng thành công!")
    End Sub
End Class
