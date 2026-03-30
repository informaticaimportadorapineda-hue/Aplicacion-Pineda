Imports System.Data.SqlClient
Public Class Asistencia_Visitas

    Dim bd As New BDN()
    Sub MostrarArea()
        Abrir()
        Try

                Dim da As New SqlDataAdapter("list_area", cn)
                Dim dt As New DataTable

                da.Fill(dt)
                cboArea.DataSource = dt
                cboArea.DisplayMember = "nom_area"
                cboArea.ValueMember = "codarea"

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
            cboArea.SelectedIndex = 0
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub MostrarEstado()
        Abrir()
        Try

                Dim da As New SqlDataAdapter("list_estado", cn)
                Dim dt As New DataTable

                da.Fill(dt)
                cboEstado.DataSource = dt
                cboEstado.DisplayMember = "nom_estado"
                cboEstado.ValueMember = "codestado"

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        'cboEstado.SelectedIndex = 0
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub MostrarEmpleado()
        Abrir()
        Try

                Dim da As New SqlDataAdapter("list_empleados", cn)
                Dim dt As New DataTable

                da.Fill(dt)
                cboVentas.DataSource = dt
                cboVentas.DisplayMember = "nom_empleado"
                cboVentas.ValueMember = "idempleado"

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
            cboVentas.SelectedIndex = 0
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub LlenarGrillaVisitas()
        Abrir()
        Try
            Dim da As New SqlDataAdapter("llenar_grilla_visitas", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            dvgVisitas.DataSource = dt

            For Each fila As DataGridViewRow In dvgVisitas.Rows
                If fila.Cells("nom_estado").Value = "YA SALIO" Then
                    fila.Cells("nom_estado").Style.BackColor = Color.White
                ElseIf fila.Cells("nom_estado").Value = "MAYOREO" Then
                    fila.Cells("nom_estado").Style.BackColor = Color.Yellow
                Else
                    fila.Cells("nom_estado").Style.BackColor = Color.Red
                End If
                If fila.Cells("nom_empleado").Value = "En espera de Asignacion de Ventas" Then
                    fila.Cells("nom_empleado").Style.BackColor = Color.Green
                Else
                    fila.Cells("nom_empleado").Style.BackColor = Color.White
                End If
            Next


        Catch ex As Exception
                MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
            End Try
        Cerrar()
    End Sub

    Sub ActualizarGrillaVisitas()

        Try
            Dim da As New SqlDataAdapter("llenar_grilla_visitas", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            dvgVisitas.DataSource = dt

            For Each fila As DataGridViewRow In dvgVisitas.Rows
                If fila.Cells("nom_estado").Value = "YA SALIO" Then
                    fila.Cells("nom_estado").Style.BackColor = Color.White
                ElseIf fila.Cells("nom_estado").Value = "MAYOREO" Then
                    fila.Cells("nom_estado").Style.BackColor = Color.Yellow
                Else
                    fila.Cells("nom_estado").Style.BackColor = Color.Red
                End If
                If fila.Cells("nom_empleado").Value = "En espera de Asignacion de Ventas" Then
                    fila.Cells("nom_empleado").Style.BackColor = Color.Green
                Else
                    fila.Cells("nom_empleado").Style.BackColor = Color.White
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error al actualizar la grilla: " + ex.ToString)
        End Try

    End Sub
    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click

        'Try
        'Abrir()

        'cmd.CommandType = CommandType.StoredProcedure
        'cmd.CommandText = "usp_buscar_clientes"

        'cmd.Parameters.AddWithValue("@documento", txtDoc.Text)
        'cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = txtDoc.Text
        'cmd.ExecuteNonQuery()

        'dr = cmd.ExecuteReader()
        'If dr.Read() Then
        'Me.txtNombre.Text = dr.Item("nom_cliente").ToString
        'Me.txtApellido.Text = dr.Item("apell_cliente").ToString

        'HabilitarElementos()
        'Else
        'MsgBox("Este cliente no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")
        'End If

        'dr.Close()
        'Cerrar()
        'Catch ex As Exception
        'MessageBox.Show(ex.Message)
        'End Try



        Using con As New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=ARTICULOS;User ID=sa;Password=PI$7102FE")
            con.Open()
            Dim cmd As New SqlCommand("Exec [dbo].[usp_buscar_clientes] @documento", con)
            cmd.Parameters.AddWithValue("@documento", Me.txtDoc.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader

            Try

                If reader.Read Then
                    Me.txtNombre.Text = reader("nom_cliente").ToString()
                    Me.txtApellido.Text = reader("apell_cliente").ToString()
                    Me.txtTelefono.Text = reader("telefono").ToString
                    HabilitarElementos()
                    CheckBox2.Enabled = False
                    DateTimePicker1.Value = DateTime.Now
                Else
                    If txtDoc.Text = "" Then
                        MsgBox("Por favor ingrese el numero de documento", 16, "Aviso")
                    Else
                        Dim result = MessageBox.Show("Este numero de documento no existe, Desea crear un nuevo cliente?",
                         "Confirmación de Inserción", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If result = DialogResult.Yes Then
                            clientes.Show()
                        End If
                    End If
                End If

            Catch ex As Exception

            End Try
            con.Close()
        End Using

    End Sub

    Private Sub Asistencia_Visitas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LlenarGrillaVisitas()
        MostrarArea()
        MostrarEstado()
        MostrarEmpleado()
        ElementosInicio()

        Me.txtDoc.Select()
        dvgVisitas.AllowUserToAddRows = False
        'DateTimePicker1.CustomFormat = "HH:mm"


        LlenarGrillaClientes()

        dvgClientes.Columns(0).Width = 100
        dvgClientes.Columns(1).Width = 267
        dvgClientes.Columns(2).Width = 267
        dvgClientes.Columns(3).Width = 70
    End Sub

    Sub HabilitarElementos()
        txtDoc.ReadOnly = True
        cboArea.Enabled = True
        cboEstado.Enabled = True
        cboVentas.Enabled = True
        txtComentario.ReadOnly = False
        txtFacturado.ReadOnly = False
        DateTimePicker1.Enabled = True
        btnBuscar.Enabled = False
        btnCrear.Enabled = True
        btnCancelar.Enabled = True

    End Sub

    Sub ElementosInicio()
        btnActualizar.Enabled = False
        btnCrear.Enabled = False
        btnCancelar.Enabled = False
        btnEliminar.Enabled = False

    End Sub

    Sub Limpiar()
        txtDoc.ReadOnly = False
        txtDoc.Text = ""
        txtNombre.Text = ""
        txtApellido.Text = ""
        txtTelefono.Text = ""
        cboArea.Text = ""
        cboEstado.Text = ""
        cboVentas.Text = ""
        txtComentario.Text = ""
        txtFacturado.Text = ""

        txtNombre.ReadOnly = True
        txtApellido.ReadOnly = True
        txtTelefono.ReadOnly = True
        CheckBox2.Checked = False
        cboArea.Enabled = False
        cboEstado.Enabled = False
        cboVentas.Enabled = False
        txtComentario.ReadOnly = True
        txtFacturado.ReadOnly = True
        DateTimePicker1.Enabled = False

        btnBuscar.Enabled = True
        btnCrear.Enabled = False
        btnCancelar.Enabled = False
        btnActualizar.Enabled = False
        btnEliminar.Enabled = False

        Me.txtDoc.Select()
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Limpiar()
        CheckBox2.Enabled = True
        Cerrar()
    End Sub

    Private Sub btnCrear_Click(sender As Object, e As EventArgs) Handles btnCrear.Click

        If cboArea.Text = "" Then
            MsgBox("Por Favor Ingrese el Area", 16, "Aviso")
            cboArea.Focus()
            Exit Sub
        End If

        If cboEstado.Text = "" Then
            MsgBox("Por Favor Ingrese el Estado", 16, "Aviso")
            cboEstado.Focus()
            Exit Sub
        End If

        If cboVentas.Text = "" Then
            MsgBox("Por Favor Ingrese el Empleado de Ventas", 16, "Aviso")
            cboVentas.Focus()
            Exit Sub
        End If

        Abrir()
        'INSERTAMOS LA VISITA
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_visita"
        cmd.Parameters.AddWithValue("@nombres", txtNombre.Text.Trim())
        cmd.Parameters.AddWithValue("@apellidos", txtApellido.Text.Trim())
        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim())
        cmd.Parameters.AddWithValue("@idarea", cboArea.SelectedValue)
        cmd.Parameters.AddWithValue("@idempleado", cboVentas.SelectedValue)
        cmd.Parameters.AddWithValue("@estado", cboEstado.SelectedValue)
        cmd.Parameters.AddWithValue("@comentarios", txtComentario.Text.Trim())
        cmd.Parameters.AddWithValue("@facturado", txtFacturado.Text.Trim())
        cmd.Parameters.AddWithValue("@documento", txtDoc.Text.Trim())
        cmd.Parameters.AddWithValue("@hora", DateTimePicker1.Value)


        cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        MessageBox.Show("Registo Guardado Exitosamente")

        dvgVisitas.Update()
        dvgVisitas.Refresh()
        ActualizarGrillaVisitas()

        Limpiar()
        btnCrear.Enabled = False
        btnBuscar.Enabled = True
        btnCancelar.Enabled = False
        Cerrar()
        'Facturas_pendientes(dgvFactPag)

    End Sub

    Private Sub dvgVisitas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgVisitas.CellContentClick, dvgVisitas.CellClick

        Dim fila_seleccionada As Double = (Me.dvgVisitas.CurrentCell.RowIndex)

        txtDoc.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(0).Value.ToString
        txtNombre.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(1).Value.ToString
        txtApellido.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(2).Value.ToString
        txtTelefono.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(3).Value.ToString
        cboArea.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(4).Value.ToString
        cboEstado.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(6).Value.ToString
        cboVentas.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(5).Value.ToString
        txtComentario.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(7).Value.ToString
        txtFacturado.Text = Me.dvgVisitas.Rows(fila_seleccionada).Cells(8).Value.ToString
        DateTimePicker1.Value.ToString("HH:mm:ss")
        DateTimePicker1.Value = Me.dvgVisitas.Rows(fila_seleccionada).Cells(10).Value

        btnActualizar.Enabled = True
        btnEliminar.Enabled = True
        btnBuscar.Enabled = False
        btnCrear.Enabled = False
        btnCancelar.Enabled = True
        txtDoc.ReadOnly = True
        txtTelefono.ReadOnly = True
        DateTimePicker1.Enabled = False

        cboArea.Enabled = True
        cboEstado.Enabled = True
        cboVentas.Enabled = True
        txtComentario.ReadOnly = False
        txtFacturado.ReadOnly = False
        CheckBox2.Checked = False
        CheckBox2.Enabled = False

    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        Abrir()
        'ACTUALIZAMOS LA VISITA
        Try
            Dim fila_seleccionada As Double = (Me.dvgVisitas.CurrentCell.RowIndex)

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "usp_update_visita"
            cmd.Parameters.AddWithValue("@id", Me.dvgVisitas.Rows(fila_seleccionada).Cells(9).Value.ToString)
            cmd.Parameters.AddWithValue("@nombres", txtNombre.Text.Trim())
            cmd.Parameters.AddWithValue("@apellidos", txtApellido.Text.Trim())
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim())
            cmd.Parameters.AddWithValue("@idarea", cboArea.SelectedValue)
            cmd.Parameters.AddWithValue("@idempleado", cboVentas.SelectedValue)
            cmd.Parameters.AddWithValue("@estado", cboEstado.SelectedValue)
            cmd.Parameters.AddWithValue("@comentarios", txtComentario.Text.Trim())
            cmd.Parameters.AddWithValue("@facturado", txtFacturado.Text.Trim())
            cmd.Parameters.AddWithValue("@documento", txtDoc.Text.Trim())

            If txtDoc.Text = "" Then
                MessageBox.Show("No se puede actualizar el registro sin el numero de documento del cliente")
            Else
                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()

                MessageBox.Show("Registo Actualizado Exitosamente")

                dvgVisitas.Update()
                dvgVisitas.Refresh()
                ActualizarGrillaVisitas()

                Limpiar()
                btnActualizar.Enabled = False
                btnBuscar.Enabled = True
                btnCancelar.Enabled = False
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Cerrar()
        'Facturas_pendientes(dgvFactPag)
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click

        'Using con As New SqlConnection("Data Source=10.10.0.2;Initial Catalog=ARTICULOS;User ID=sa;Password=Pineda2017")
        'con.Open()

        'Dim fila_seleccionada As Double = (Me.dvgVisitas.CurrentCell.RowIndex)
        'Dim cmd As New SqlCommand("Exec [dbo].[usp_delete_visita] @id", con)
        'cmd.Parameters.AddWithValue("@id", Me.dvgVisitas.Rows(fila_seleccionada).Cells(9).Value.ToString)

        'ELIMINAMOS LA VISITA
        'Try

        'Dim result = MessageBox.Show("Está seguro de eliminar el registro seleccionado ?",
        '"Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        'Si presiona 'SI'
        'If result = DialogResult.Yes Then
        ' cmd.ExecuteNonQuery()
        ' cmd.Parameters.Clear()

        ' MessageBox.Show("Registo Eliminado Exitosamente")

        'dvgVisitas.Update()
        'dvgVisitas.Refresh()
        'ActualizarGrillaVisitas()

        ' Limpiar()
        ' btnActualizar.Enabled = False
        'btnEliminar.Enabled = False
        ' btnBuscar.Enabled = True
        ' btnCancelar.Enabled = False
        'End If

        'Catch ex As Exception
        ' MessageBox.Show(ex.Message)
        'End Try
        'con.Close()
        ' End Using

        Abrir()
        'ELIMINAMOS LA VISITA
        Try
            Dim fila_seleccionada As Double = (Me.dvgVisitas.CurrentCell.RowIndex)

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "usp_delete_visita"
            cmd.Parameters.AddWithValue("@id", Me.dvgVisitas.Rows(fila_seleccionada).Cells(9).Value.ToString)

            Dim result = MessageBox.Show("Está seguro de eliminar el registro seleccionado ?",
                    "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            'Si presiona 'SI'
            If result = DialogResult.Yes Then
                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()

                MessageBox.Show("Registo Eliminado Exitosamente")

                dvgVisitas.Update()
                dvgVisitas.Refresh()
                ActualizarGrillaVisitas()

                Limpiar()
                btnActualizar.Enabled = False
                btnEliminar.Enabled = False
                btnBuscar.Enabled = True
                btnCancelar.Enabled = False

            ElseIf result = DialogResult.No Then
                cmd.Parameters.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Cerrar()
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            txtNombre.ReadOnly = False
            txtApellido.ReadOnly = False
            txtTelefono.ReadOnly = False
            cboArea.Enabled = True
            cboEstado.Enabled = True
            cboVentas.Enabled = True
            txtComentario.ReadOnly = False
            txtFacturado.ReadOnly = False
            DateTimePicker1.Enabled = True
            btnBuscar.Enabled = False
            btnCrear.Enabled = True
            btnCancelar.Enabled = True

            DateTimePicker1.Value = DateTime.Now
        Else
            Limpiar()
        End If
    End Sub

    Private Sub txtDoc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDoc.KeyPress
        If Asc(e.KeyChar) = 13 Then
            btnBuscar_Click(sender, e)
        End If
    End Sub

    Sub LimpiarCliente()

        txtIdCliente.Text = ""
        txtDocCliente.Text = ""
        txtNomCliente.Text = ""
        txtApeCliente.Text = ""
        txtTelefonoCli.Text = ""

        txtNomCliente.Enabled = False
        txtApeCliente.Enabled = False
        txtTelefonoCli.Enabled = False

        btnBuscarCli.Enabled = True
        btnNuevoCli.Enabled = True
        btnNuevoCli.Visible = True
        btnActualizarCli.Enabled = False
        btnEliminarCli.Enabled = False
        btnCancelarCli.Enabled = False

        Me.txtDocCliente.Select()
    End Sub

    Private Sub btnBuscarCli_Click(sender As Object, e As EventArgs) Handles btnBuscarCli.Click

        Using con As New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=ARTICULOS;User ID=sa;Password=PI$7102FE")
            con.Open()
            Dim cmd As New SqlCommand("Exec [dbo].[usp_buscar_clientes] @documento", con)
            cmd.Parameters.AddWithValue("@documento", Me.txtDocCliente.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader

            Try

                If reader.Read Then
                    Me.txtIdCliente.Text = reader("idcliente").ToString()
                    Me.txtNomCliente.Text = reader("nom_cliente").ToString()
                    Me.txtApeCliente.Text = reader("apell_cliente").ToString()
                    Me.txtTelefonoCli.Text = reader("telefono").ToString

                    txtNomCliente.Enabled = True
                    txtApeCliente.Enabled = True
                    txtTelefonoCli.Enabled = True

                    btnBuscarCli.Enabled = False
                    btnCrearCli.Enabled = False
                    btnNuevoCli.Enabled = False
                    btnActualizarCli.Enabled = True
                    btnEliminarCli.Enabled = True
                    btnCancelarCli.Enabled = True

                Else
                    If txtDoc.Text = "" Then
                        MsgBox("Por favor ingrese el numero de documento", 16, "Aviso")
                    Else
                        MsgBox("Este numero de documento no existe, Ingrse uno correcto.", 16, "Aviso")

                    End If
                End If

            Catch ex As Exception

            End Try
            con.Close()
        End Using
    End Sub

    Private Sub btnActualizarCli_Click(sender As Object, e As EventArgs) Handles btnActualizarCli.Click
        Abrir()
        'ACTUALIZAMOS LA VISITA
        Try

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "usp_update_cliente"
            cmd.Parameters.AddWithValue("@id", txtIdCliente.Text)
            cmd.Parameters.AddWithValue("@nombres", txtNomCliente.Text.Trim())
            cmd.Parameters.AddWithValue("@apellidos", txtApeCliente.Text.Trim())
            cmd.Parameters.AddWithValue("@telefono", txtTelefonoCli.Text.Trim())
            cmd.Parameters.AddWithValue("@documento", txtDocCliente.Text.Trim())

            If txtDocCliente.Text = "" Then
                MessageBox.Show("No se puede actualizar el registro sin el numero de documento del cliente")
            Else
                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()

                MessageBox.Show("Registo Actualizado Exitosamente")

                dvgClientes.Update()
                dvgClientes.Refresh()
                ActualizarGrillaClientes()

                LimpiarCliente()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Cerrar()
    End Sub

    Private Sub btnCancelarCli_Click(sender As Object, e As EventArgs) Handles btnCancelarCli.Click
        LimpiarCliente()
    End Sub

    Private Sub btnNuevoCli_Click(sender As Object, e As EventArgs) Handles btnNuevoCli.Click
        LimpiarCliente()

        txtNomCliente.Enabled = True
        txtApeCliente.Enabled = True
        txtTelefonoCli.Enabled = True

        btnBuscarCli.Enabled = False
        If btnCancelarCli.Enabled = False Then
            btnCancelarCli.Enabled = True
        End If

        If btnNuevoCli.Enabled = True Then
            btnNuevoCli.Enabled = False
            btnNuevoCli.Visible = False
            btnCrearCli.Enabled = True
        End If
    End Sub

    Sub LlenarGrillaClientes()
        Abrir()
        Try
            Dim da As New SqlDataAdapter("llenar_grilla_clientes", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            dvgClientes.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
        End Try
        Cerrar()
    End Sub

    Sub ActualizarGrillaClientes()

        Try
            Dim da As New SqlDataAdapter("llenar_grilla_clientes", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            dvgClientes.DataSource = dt


        Catch ex As Exception
            MessageBox.Show("Error al actualizar la grilla: " + ex.ToString)
        End Try

    End Sub

    Private Sub btnCrearCli_Click(sender As Object, e As EventArgs) Handles btnCrearCli.Click
        If txtDocCliente.Text = "" Then
            MsgBox("Por Favor Ingrese el Numero de Documento", 16, "Aviso")
            txtDocCliente.Focus()
            Exit Sub
        End If

        If txtNomCliente.Text = "" Then
            MsgBox("Por Favor Ingrese el Nombre", 16, "Aviso")
            txtNomCliente.Focus()
            Exit Sub
        End If

        If txtApeCliente.Text = "" Then
            MsgBox("Por Favor Ingrese el Apellido", 16, "Aviso")
            txtApeCliente.Focus()
            Exit Sub
        End If

        If txtTelefonoCli.Text = "" Then
            MsgBox("Por Favor Ingrese el Telefono", 16, "Aviso")
            txtTelefonoCli.Focus()
            Exit Sub
        End If

        Abrir()
        'INSERTAMOS LA VISITA
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_cliente"
        cmd.Parameters.AddWithValue("@nombres", txtNomCliente.Text.Trim())
        cmd.Parameters.AddWithValue("@apellidos", txtApeCliente.Text.Trim())
        cmd.Parameters.AddWithValue("@telefono", txtTelefonoCli.Text.Trim())
        cmd.Parameters.AddWithValue("@documento", txtDocCliente.Text.Trim())


        cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        MessageBox.Show("Registo Guardado Exitosamente")

        dvgClientes.Update()
        dvgClientes.Refresh()
        ActualizarGrillaClientes()
        LimpiarCliente()

        LimpiarCliente()
        btnCrear.Enabled = False
        Cerrar()
        'Facturas_pendientes(dgvFactPag)

    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub btnEliminarCli_Click(sender As Object, e As EventArgs) Handles btnEliminarCli.Click
        Abrir()
        'ELIMINAMOS LA VISITA
        Try
            Dim fila_seleccionada As Double = (Me.dvgVisitas.CurrentCell.RowIndex)

            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "usp_delete_cliente"
            cmd.Parameters.AddWithValue("@id", txtIdCliente.Text)

            Dim result = MessageBox.Show("Está seguro de eliminar el registro seleccionado ?",
                    "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            'Si presiona 'SI'
            If result = DialogResult.Yes Then
                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()

                MessageBox.Show("Registo Eliminado Exitosamente")

                dvgClientes.Update()
                dvgClientes.Refresh()
                ActualizarGrillaClientes()

                LimpiarCliente()

            ElseIf result = DialogResult.No Then
                cmd.Parameters.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Cerrar()
    End Sub

    Private Sub txtDocBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtDocBuscar.TextChanged
        Abrir()
        Try
            adaptador = New SqlDataAdapter("Select documento, nom_cliente,apell_cliente, telefono
            from clientes where documento like '" & "%" + txtDocBuscar.Text + "%" & "'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dvgClientes.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
        Cerrar()
    End Sub

    Private Sub txtNomBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtNomBuscar.TextChanged
        Abrir()
        Try
            adaptador = New SqlDataAdapter("Select documento, nom_cliente,apell_cliente, telefono
            from clientes where nom_cliente like '" & "%" + txtNomBuscar.Text + "%" & "'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dvgClientes.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
        Cerrar()
    End Sub

    Private Sub btnReporte_Click(sender As Object, e As EventArgs) Handles btnReporte.Click
        Reporte_de_Visitas.Show()
    End Sub
End Class