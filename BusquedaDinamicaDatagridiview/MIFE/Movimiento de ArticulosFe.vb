Imports System.Data.SqlClient

Public Class Movimiento_de_ArticulosFe
    Dim obj As New BaseDeDatosFE

    Dim cn As New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=IMPMIFE;User ID=sa;Password=PI$7102FE")

    Private Sub Buscar_Click(sender As Object, e As EventArgs) Handles Buscar.Click

        If CheckBox1.Checked = True Then
            ExistenciaFeBarra(txtBarra.Text)
            obj.MovimientosFeBarra(txtBarra.Text, dgvMovimientos)

        ElseIf CheckBox1.Checked = False Then
            ExistenciaFe(txtId.Text)
            obj.MovimientosFe(txtId.Text, dgvMovimientos)
        End If


        dgvMovimientos.Columns(0).Width = 100
        dgvMovimientos.Columns(1).Width = 110
        dgvMovimientos.Columns(2).Width = 110
        dgvMovimientos.Columns(3).Width = 75
        dgvMovimientos.Columns(4).Width = 75
        dgvMovimientos.Columns(5).Width = 75
        dgvMovimientos.Columns(6).Width = 75
        dgvMovimientos.Columns(7).Width = 75
        dgvMovimientos.Columns(8).Width = 75
        dgvMovimientos.Columns(9).Width = 75
        dgvMovimientos.Columns(10).Width = 75




    End Sub

    Public Sub ExistenciaFe(ExistToSearch As String)
        Dim dt As New DataTable
        Dim consulta As String = "select * from oitm where itemcode = '" & txtId.Text & "'"
        Dim comando As New SqlCommand(consulta, cn)
        Dim drd As SqlDataReader
        cn.Open()
        drd = comando.ExecuteReader
        If drd.Read() Then
            'Me.txtId.Text = drd.Item("itemcode").ToString
            Me.TextBox2.Text = (drd.Item("onhand").ToString - drd.Item("iscommited").ToString)
        Else
            MessageBox.Show("No se ha encontrado ningun codigo")
        End If
        drd.Close()
        cn.Close()
    End Sub

    Public Sub ExistenciaFeBarra(ExistToSearch As String)
        Dim dt As New DataTable
        Dim consulta As String = "select * from oitm where codebars = '" & txtBarra.Text & "'"
        Dim comando As New SqlCommand(consulta, cn)
        Dim drd As SqlDataReader
        cn.Open()
        drd = comando.ExecuteReader
        If drd.Read() Then
            'Me.txtId.Text = drd.Item("itemcode").ToString
            Me.TextBox2.Text = (drd.Item("onhand").ToString - drd.Item("iscommited").ToString)
        Else
            MessageBox.Show("No se ha encontrado ningun codigo")
        End If
        drd.Close()
        cn.Close()
    End Sub

    Private Sub Buscar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Buscar.KeyPress

        If (e.KeyChar = Convert.ToChar(Keys.Enter)) Then
            e.Handled = True
            Buscar.PerformClick()
        End If

    End Sub

    Private Sub Movimiento_de_ArticulosFe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtBarra.Visible = False
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            txtBarra.Visible = True
            txtId.Visible = False
            CheckBox1.Text = "CODIGO"
            Label1.Text = "BARRA"
            txtId.Text = ""
            txtBarra.Focus()


        ElseIf CheckBox1.Checked = False Then
            txtBarra.Visible = False
            txtId.Visible = True
            CheckBox1.Text = "BARRA"
            Label1.Text = "CODIGO"
            txtBarra.Text = ""
            txtId.Focus()


        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        dgvMovimientos.DataSource = Nothing
        TextBox2.Text = ""
    End Sub
End Class