Imports System.Data.SqlClient
Public Class login
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim con As SqlConnection = New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=ARTICULOS;User ID=sa;Password=PI$7102FE")
        Dim cmd As SqlCommand = New SqlCommand("Select * from tbl_usuarios where user_name ='" & txtUsuario.Text & "' and password = '" & txtPassword.Text & "'", con)
        Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Dim dt As DataTable = New DataTable
        da.Fill(dt)

        If (dt.Rows.Count > 0) Then
            MessageBox.Show("Login Correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Asistencia_Visitas.Show()
            Me.Close()
            Inicio_Sistemas.Close()
        Else
            MessageBox.Show("Usuario o Contraseña no existe", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "*"
    End Sub

    Private Sub txtUsuario_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsuario.KeyPress
        If Asc(e.KeyChar) = 13 Then
            btnLogin_Click(sender, e)
        End If
    End Sub

    Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If Asc(e.KeyChar) = 13 Then
            btnLogin_Click(sender, e)
        End If
    End Sub
End Class