'Author: Ingrid Rodriguez
'Este programa se utiliza un picture box que al presionarlo 


Public Class Form1
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles picLuffy.Click
        lblName.Visible = True   'Hace que el label sea visible
        lblName.Text = "Luffy"
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        MessageBox.Show("Goodbye...”)
        Me.Close()
    End Sub
End Class
