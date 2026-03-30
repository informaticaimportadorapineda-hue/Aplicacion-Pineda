Imports System.Data.SqlClient
Imports System.IO.StreamWriter
Public Class ubicaciones

    Private Sub ubicaciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarCodigos()

        btnNuevo.Enabled = False
        btnGuardar.Enabled = False
        cboUbi1.Enabled = False
        cboUbi2.Enabled = False
        txtpos1.ReadOnly = True
        txtpos2.ReadOnly = True
    End Sub

    Sub Limpiar()
        txtDescripcion.Text = ""
        txtDocenaje.Text = ""
        txtRack1.Text = ""
        txtRack2.Text = ""
        btnNuevo.Enabled = False
        btnGuardar.Enabled = False
        cboUbi1.Enabled = False
        cboUbi2.Enabled = False
        cboUbi1.Text = ""
        cboUbi2.Text = ""
        txtpos1.ReadOnly = True
        txtpos2.ReadOnly = True
        txtpos1.Text = ""
        txtpos2.Text = ""
        cboCodigo.Text = ""
        btnBuscarN.Enabled = True
    End Sub

    Sub MostrarCodigos()
        Abrir()
        Try

            Dim da As New SqlDataAdapter("list_codigos_pineda", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            cboCodigo.DataSource = dt
            cboCodigo.DisplayMember = "ItemCode"
            cboCodigo.ValueMember = "ItemCode"

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Sub MostrarRack1()
        Abrir()
        Try

            Dim da As New SqlDataAdapter("list_Rack", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            cboUbi1.DataSource = dt
            cboUbi1.DisplayMember = "Name"
            cboUbi1.ValueMember = "Code"

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub
    Sub MostrarRack2()
        Abrir()
        Try

            Dim da As New SqlDataAdapter("list_Rack", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            cboUbi2.DataSource = dt
            cboUbi2.DisplayMember = "Name"
            cboUbi2.ValueMember = "Code"

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCodigo.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Abrir()
        Try
            Dim Comando As New SqlCommand("busqueda_articulos", cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = cboCodigo.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()

            If drd.Read() Then
                Me.txtDescripcion.Text = drd.Item("Descripcion").ToString
                Me.txtDocenaje.Text = drd.Item("Docenaje").ToString
                Me.txtRack1.Text = drd.Item("Ubicacion1").ToString
                Me.txtRack2.Text = drd.Item("Ubicacion2").ToString


                btnNuevo.Enabled = True

            Else
                MsgBox("Este código no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")

            End If
            drd.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        btnGuardar.Enabled = True
        cboUbi1.Enabled = True
        cboUbi2.Enabled = True
        txtpos1.Text = ""
        txtpos2.Text = ""
        txtpos1.ReadOnly = False
        txtpos2.ReadOnly = False
        btnNuevo.Enabled = False
        btnBuscarN.Enabled = False

        MostrarRack1()
        MostrarRack2()
    End Sub

    Private Sub cboCodigo_MouseClick(sender As Object, e As MouseEventArgs) Handles cboCodigo.MouseClick
        Limpiar()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If cboUbi1.SelectedIndex <= 0 And cboUbi1.SelectedIndex <= 0 Then
            MsgBox("Por Favor Seleccione Ubicaion", 16, "Aviso")
            cboUbi1.Focus()
            Exit Sub
        End If

        If txtpos1.Text = "" And txtpos2.Text = "" Then
            MsgBox("Por Favor Ingrese Posicion", 16, "Aviso")
            txtpos1.Focus()
            Exit Sub
        End If

        Abrir()
        'INSERTAMOS LA UBICACION
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandText = "usp_ubicaciones"
        cmd.Parameters.AddWithValue("@Codigo", cboCodigo.Text)
        cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text)
        cmd.Parameters.AddWithValue("@docenaje", txtDocenaje.Text)
        cmd.Parameters.AddWithValue("@ubicacion1", cboUbi1.Text)
        cmd.Parameters.AddWithValue("@posicion1", txtpos1.Text)
        cmd.Parameters.AddWithValue("@ubicacion2", cboUbi2.Text)
        cmd.Parameters.AddWithValue("@posicion2", txtpos2.Text)
        cmd.ExecuteNonQuery()
        cmd.Parameters.Clear()

        MessageBox.Show("Registo Guardado Exitosamente")

        Cerrar()

        Limpiar()
    End Sub

    Private Sub cboCodigo_Leave(sender As Object, e As EventArgs) Handles cboCodigo.Leave
        Dim strvalue As String = cboCodigo.Text
        cboCodigo.Text = strvalue.ToUpper
    End Sub

    Private Sub btnBuscarN_Click(sender As Object, e As EventArgs) Handles btnBuscarN.Click
        Abrir()
        Try
            Dim Comando As New SqlCommand("busqueda_ubicaciones_nuevas", cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = cboCodigo.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()

            If drd.Read() Then
                Me.cboUbi1.Text = drd.Item("ubicacion1").ToString
                Me.txtpos1.Text = drd.Item("posicion1").ToString
                Me.cboUbi2.Text = drd.Item("ubicacion2").ToString
                Me.txtpos2.Text = drd.Item("posicion2").ToString

            Else
                MsgBox("No existe ubicación nueva para este articulo", MsgBoxStyle.Information, " ::Sistema Pineda::")

            End If
            drd.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub

    Private Sub btnExportar_Click(sender As Object, e As EventArgs) Handles btnExportar.Click
        Try

            Dim adapter As New SqlDataAdapter("Select codigo as ItemCode,ubicacion1 as U_ubicacion_rack,
             posicion1 as U_posicion_rack,ubicacion2 as U_ubicacion_rack1,posicion2 as U_posicion_rack1 
             from tbl_ubicaciones where fecha ='" & Format(dtFecha.Value, "yyyy-MM-dd") & "' and empresa = 1", cn)
            'Cargamos el resultado al DataTable
            adapter.Fill(dt)

            'Ruta con el nombre del archivo a crear
            Using sw As New System.IO.StreamWriter("\\10.10.0.2\ImagenesSAP\Ubicaciones\ubicacionespi.txt")

                'Escribe los nombres de las columnas (x.ColumnName o x.Caption)
                sw.WriteLine(String.Join(",", dt.Columns.OfType(Of DataColumn).
                                            Select(Function(x) x.ColumnName).ToArray()))

                'Recorremos las filas y las agregamos.
                dt.Rows.OfType(Of DataRow).ToList().
                        ForEach(Sub(x) sw.WriteLine(String.Join(",", x.ItemArray)))

            End Using

            MessageBox.Show("Archivo creado!")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub
End Class