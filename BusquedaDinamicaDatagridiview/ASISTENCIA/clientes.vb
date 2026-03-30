Public Class clientes
    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub

    Private Sub btnCrear_Click(sender As Object, e As EventArgs) Handles btnCrear.Click
        Abrir()
        'INSERTAMOS LA VISITA
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_create_cliente"
        cmd.Parameters.AddWithValue("@documento", txtDoc.Text.Trim())
        cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim())
        cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text.Trim())
        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim())

        cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        MessageBox.Show("Registo Guardado Exitosamente")
        Cerrar()

        Me.Close()

    End Sub

End Class