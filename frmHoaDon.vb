Imports System.Data.SqlClient

Public Class frmHoaDon
    Inherits Form

    ' Lập hóa đơn (demo)
    Private Sub btnLapHoaDon_Click(sender As Object, e As EventArgs) Handles btnLapHoaDon.Click
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim sql = "INSERT INTO HoaDon (MaKH, NgayLap, TongTien) VALUES (@MaKH, GETDATE(), @TongTien)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaKH", CInt(txtMaKH.Text))
                cmd.Parameters.AddWithValue("@TongTien", CDec(txtTongTien.Text))
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Hóa đơn đã lập thành công!")
    End Sub
End Class
