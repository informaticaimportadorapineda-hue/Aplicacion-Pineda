Imports System.Data.SqlClient
Public Class Compras
    Private dv As New DataView

    Private Sub Compras_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarProveedor()
        MostrarConcepto()
        llenarGrillaCxP()
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Limpiar()
        cboProveedor.Focus()
        BtnNuevo.Enabled = False
        BtnGuardar.Enabled = True
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click

        If cboProveedor.SelectedIndex <= 0 Then
            MsgBox("Por Favor Seleccione Proveedor", 16, "Aviso")
            cboProveedor.Focus()
            Exit Sub
        End If
        If txtNumero.Text = "" Then
            MsgBox("Por Favor Ingrese Numero", 16, "Aviso")
            txtNumero.Focus()

            Exit Sub
        End If
        If dtFecha.Text = "" Then
            MsgBox("Por Favor Ingrese Fecha", 16, "Aviso")
            dtFecha.Focus()
            Exit Sub
        End If

        If txtTotal.Text = "" Then
            MsgBox("Por Favor Ingrese Cantidad", 16, "Aviso")
            txtTotal.Focus()
            Exit Sub
        End If
        If cbConcepto.SelectedIndex <= 0 Then
            MsgBox("Por Favor Ingrese Concepto", 16, "Aviso")
            cbConcepto.Focus()
            Exit Sub
        End If
        If txtComentario.Text = "" Then
            MsgBox("Por Favor Ingrese Comentario", 16, "Aviso")
            txtComentario.Focus()
            Exit Sub
        End If

        Abrir()

        'INSERTAMOS LA COMPRA
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_CxPCreate"
        cmd.Parameters.AddWithValue("@Numero", txtNumero.Text)
        cmd.Parameters.AddWithValue("@Fecha", Format(dtFecha.Value, "dd-MM-yyyy"))
        cmd.Parameters.AddWithValue("@Proveedor", cboProveedor.Text)
        cmd.Parameters.AddWithValue("@Total", txtTotal.Text)
        cmd.Parameters.AddWithValue("@Concepto", cbConcepto.Text.Trim())
        cmd.Parameters.AddWithValue("@Comentario", txtComentario.Text)
        cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        MessageBox.Show("Registo Guardado Exitosamente")
        Cerrar()
        llenarGrillaCxP()

        cboProveedor.SelectedIndex = 0
        txtNumero.Text = ""
        dtFecha.Value = DateTime.Now
        txtTotal.Text = ""
        cbConcepto.SelectedIndex = 0
        txtComentario.Text = ""
        BtnNuevo.Enabled = True
        BtnGuardar.Enabled = False
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Limpiar()
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Abrir()
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_BuscarCxP"
        cmd.Parameters.AddWithValue("@Proveedor", cboProveedor.Text)
        cmd.Parameters.AddWithValue("@Numero", txtNumero.Text)

        Try
            dr = cmd.ExecuteReader()
            If (dr.Read()) Then
                dtFecha.Text = dr("fecha").ToString()
                txtTotal.Text = dr("Total").ToString()
                cbConcepto.Text = dr("Concepto").ToString()
                txtComentario.Text = dr("Comentario").ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        dr.Close()
        Cerrar()
    End Sub

    Sub MostrarProveedor()
        Abrir()
        Try
            Dim da As New SqlDataAdapter("list_proveedores", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            cboProveedor.DataSource = dt
            cboProveedor.DisplayMember = "CardName"
            cboProveedor.ValueMember = "CardCode"

            'cmd.CommandType = CommandType.StoredProcedure
            'cmd.CommandText = "list_proveedores"

            'dr = cmd.ExecuteReader
            'While dr.Read
            'cboProveedor.Items.Add(dr("CardName"))
            'End While
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub MostrarConcepto()
        Abrir()
        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "list_concepto"

            dr = cmd.ExecuteReader
            While dr.Read
                cbConcepto.Items.Add(dr("NomConcepto"))
            End While
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        cbConcepto.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub Limpiar()
        cboProveedor.Text = ""
        txtNumero.Text = ""
        txtTotal.Text = ""
        txtComentario.Text = ""
        cbConcepto.Text = ""

    End Sub

    Sub llenarGrillaCxP()
        Abrir()
        Try
            Dim cmd As New SqlCommand("usp_BuscarCxP", cn)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet

            da.Fill(ds)
            dv.Table = ds.Tables(0)
            dgvFacturas.DataSource = dv
            dgvFacturas.ReadOnly = True
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Catch ex As Exception
            MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
        End Try

        dgvFacturas.Columns(0).Width = 20
        dgvFacturas.Columns(1).Width = 70
        dgvFacturas.Columns(2).Width = 200
        dgvFacturas.Columns(3).Width = 50
        dgvFacturas.Columns(4).Width = 80
        dgvFacturas.Columns(5).Width = 150
        dgvFacturas.Columns(6).Width = 200

        Cerrar()
    End Sub

    Sub AnularCxP()
        Abrir()
        Dim fila_seleccionada As Double = (Me.dgvFacturas.CurrentCell.RowIndex)

        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_AnularCxP"
        cmd.Parameters.AddWithValue("@ID", Val(Me.dgvFacturas.Rows(fila_seleccionada).Cells(0).Value.ToString))
        cmd.ExecuteNonQuery()
        Cerrar()
        cmd.Parameters.Clear()
        llenarGrillaCxP()
    End Sub

    Private Sub txtNumero_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNumero.KeyPress
        If Char.IsNumber(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsSeparator(e.KeyChar) Then
            e.Handled = True
        Else
            e.Handled = True
        End If
        If Asc(e.KeyChar) = 13 Then
            txtTotal.Focus()
        End If
    End Sub

    Private Sub cboProveedor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cboProveedor.KeyPress
        If Asc(e.KeyChar) = 13 Then
            dtFecha.Focus()
        End If
    End Sub

    Private Sub dtFecha_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dtFecha.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtNumero.Focus()
        End If
    End Sub

    Private Sub txtTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotal.KeyPress
        If Char.IsNumber(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsSeparator(e.KeyChar) Then
            e.Handled = True
        Else
            e.Handled = True
        End If
        If Asc(e.KeyChar) = 13 Then
            cbConcepto.Focus()
        End If
    End Sub

    Private Sub cbConcepto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbConcepto.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtComentario.Focus()
        End If
    End Sub

    Private Sub txtBuscador_TextChanged(sender As Object, e As EventArgs) Handles txtBuscador.TextChanged
        dv.RowFilter = String.Format("Proveedor like '%{0}%' or Numero like '%{0}%'", txtBuscador.Text)
    End Sub

    Private Sub btnAnular_Click(sender As Object, e As EventArgs) Handles btnAnular.Click
        AnularCxP()
    End Sub

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        llenarGrillaCxP()
    End Sub

    Private Sub cbConcepto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbConcepto.SelectedIndexChanged

    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged

    End Sub
End Class