Imports System.Data.SqlClient
Public Class Pagos
    Private dv As New DataView
    Private idDgvPagos As Integer
    Private totalDoc As Decimal
    Private Sub Pagos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarProveedor()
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

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub Facturas_pendientes(ByVal dgv As DataGridView)
        Abrir()
        Try
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "usp_Facturas_pendientes"
            cmd.Parameters.AddWithValue("@CodProveedor", cboProveedor.SelectedValue)

            Dim da As New SqlDataAdapter(cmd)

            dt = New DataTable
            da.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
        Cerrar()
        cmd.Parameters.Clear()
    End Sub

    Sub MostrarSaldoPendiente()
        Abrir()
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "saldo_pendiente"
        cmd.Parameters.AddWithValue("@Proveedor", cboProveedor.SelectedValue)

        Try
            dr = cmd.ExecuteReader
            If dr.Read Then
                lbSaldo.Text = "$ " + (dr.Item("saldo").ToString)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        dr.Close()
        Cerrar()
        cmd.Parameters.Clear()
    End Sub

    Sub Limpiar()
        cboProveedor.SelectedIndex = 0
        txtFecha.Value = DateTime.Now
        txtTotal.Text = ""
        txtDescuento.Text = ""
        txtConcepto.Text = ""
        lbSaldo.Text = ""
        CheckBox1.Checked = False
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        Limpiar()
        cboProveedor.Focus()
        BtnNuevo.Enabled = False
        BtnGuardar.Enabled = True
    End Sub

    Private Sub cboProveedor_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboProveedor.SelectionChangeCommitted
        MostrarSaldoPendiente()
        Facturas_pendientes(dgvFactPag)
        totalDoc = 0.00
        'facturasPendientes(cboProveedor.SelectedValue, dgvFactPag)
        'Label2.Text = cboProveedor.SelectedValue
        dgvFactPag.Columns(0).Width = 30
        dgvFactPag.Columns(1).Width = 70
        dgvFactPag.Columns(2).Width = 200
        dgvFactPag.Columns(3).Width = 70
        dgvFactPag.Columns(4).Width = 80
        dgvFactPag.Columns(5).Width = 80
        dgvFactPag.Columns(6).Width = 80
        dgvFactPag.Columns(7).Width = 100
    End Sub

    Private Sub dgvFactPag_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFactPag.CellContentClick, dgvFactPag.CellClick
        Dim fila_seleccionada As Double = (Me.dgvFactPag.CurrentCell.RowIndex)

        Label2.Text = Me.dgvFactPag.Rows(fila_seleccionada).Cells(4).Value.ToString
        idDgvPagos = Me.dgvFactPag.Rows(fila_seleccionada).Cells(0).Value.ToString
        totalDoc = Me.dgvFactPag.Rows(fila_seleccionada).Cells(5).Value.ToString
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If cboProveedor.SelectedIndex <= 0 Then
            MsgBox("Por Favor Seleccione Proveedor", 16, "Aviso")
            cboProveedor.Focus()
            Exit Sub
        End If

        If txtFecha.Text = "" Then
            MsgBox("Por Favor Ingrese Fecha", 16, "Aviso")
            txtFecha.Focus()
            Exit Sub
        End If

        If txtTotal.Text = "" And CheckBox1.Checked = False Then
            MsgBox("Por Favor Ingrese Cantidad", 16, "Aviso")
            txtTotal.Focus()
            Exit Sub
        End If
        If txtDescuento.Text = "" And CheckBox1.Checked = True Then
            MsgBox("Por Favor Ingrese Descuento", 16, "Aviso")
            txtDescuento.Focus()
            Exit Sub
        End If
        If txtConcepto.Text = "" Then
            MsgBox("Por Favor Ingrese Concepto", 16, "Aviso")
            txtConcepto.Focus()
            Exit Sub
        End If


        Dim seleccionar As Int32
        seleccionar = dgvFactPag.SelectedRows.Count 'cantidad de filas seleccionadas
        If seleccionar = 0 Then

            MsgBox("Seleccionar Registro", MsgBoxStyle.Information, "::SISTEMA PINEDA::")
        Else
            If txtTotal.Text > totalDoc Then
                MsgBox("El monto de Pago debe de ser menor o igual al monto de la factura", MsgBoxStyle.Information, "::SISTEMA PINEDA::")
                txtTotal.Focus()
            Else
                Abrir()
                'INSERTAMOS LA COMPRA
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandText = "usp_PagoCreate"
                cmd.Parameters.AddWithValue("@IdDocumentoPorPagar", idDgvPagos)
                cmd.Parameters.AddWithValue("@Fecha", Format(txtFecha.Value, "dd-MM-yyyy"))
                cmd.Parameters.AddWithValue("@Proveedor", cboProveedor.Text)
                cmd.Parameters.AddWithValue("@NomProveedor", cboProveedor.DisplayMember)
                cmd.Parameters.AddWithValue("@Total", txtTotal.Text)
                If CheckBox1.Checked = False Then
                    cmd.Parameters.AddWithValue("@Descuento", 0.00)
                Else
                    cmd.Parameters.AddWithValue("@Descuento", txtDescuento.Text)
                End If
                cmd.Parameters.AddWithValue("@Concepto", txtConcepto.Text.Trim())


                    cmd.ExecuteNonQuery()
                    cmd.Parameters.Clear()

                    MessageBox.Show("Registo Guardado Exitosamente")

                    Limpiar()
                    BtnNuevo.Enabled = True
                    BtnGuardar.Enabled = False
                    Cerrar()
                    Facturas_pendientes(dgvFactPag)

                End If

            End If
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Limpiar()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            txtDescuento.Visible = True
            txtTotal.Enabled = False
            txtTotal.Text = "0.00"
        Else
            txtDescuento.Visible = False
            txtTotal.Enabled = True
        End If
    End Sub

    Private Sub cboProveedor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cboProveedor.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtFecha.Focus()
        End If
    End Sub

    Private Sub txtFecha_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtFecha.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtTotal.Focus()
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
        If Asc(e.KeyChar) = 13 And CheckBox1.Checked = True Then
            txtDescuento.Focus()
        ElseIf Asc(e.KeyChar) = 13 And CheckBox1.Checked = False Then
            txtConcepto.Focus()
        End If
    End Sub

    Private Sub txtDescuento_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDescuento.KeyPress
        If Asc(e.KeyChar) = 13 Then
            txtConcepto.Focus()
        End If
    End Sub


End Class