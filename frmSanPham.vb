Imports System.Data.SqlClient

Public Class frmSanPham
    Inherits Form

    ' Nút thêm sản phẩm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim sql = "INSERT INTO SanPham (TenSP, LoaiSP, SoLuong, GiaNhap, GiaBan) VALUES (@Ten, @Loai, @SL, @GiaNhap, @GiaBan)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Ten", txtTen.Text)
                cmd.Parameters.AddWithValue("@Loai", txtLoai.Text)
                cmd.Parameters.AddWithValue("@SL", CInt(txtSoLuong.Text))
                cmd.Parameters.AddWithValue("@GiaNhap", CDec(txtGiaNhap.Text))
                cmd.Parameters.AddWithValue("@GiaBan", CDec(txtGiaBan.Text))
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Thêm sản phẩm thành công!")
    End Sub
End Class
