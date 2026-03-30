Public Class Inicio_Sistemas
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        InicioPineda.Show()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        InicioMiFe.Show()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        InicioFS.Show()

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        InicioPineda.Show()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        InicioMiFe.Show()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        InicioFS.Show()
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Application.Exit()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Etiquetado_Descuentos.Show()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs)
        Etiquetado_Descuentos_Mi_Fe.Show()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        login.Show()
    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Etiquetas_WP.Show()
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PicturFactura.Click
        InicioImp.Show()
    End Sub

    Private Sub Inicio_Sistemas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class