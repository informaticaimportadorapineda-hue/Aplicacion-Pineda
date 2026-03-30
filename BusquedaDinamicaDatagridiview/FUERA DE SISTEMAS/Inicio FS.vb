Public Class Inicio_FS
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ArticulosFS.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MovimientosFS.Show()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Etiquetado_FS.Show()

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        ArticulosFS.Show()
        Me.Close()

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        MovimientosFS.Show()
        Me.Close()

    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        Etiquetas_Fs.Show()
        Me.Close()

    End Sub
End Class