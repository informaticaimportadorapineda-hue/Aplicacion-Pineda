Imports System.Data.SqlClient
Public Class Facturacion

    Dim bd As New BDN()
    Private Sub Facturacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ElementosInicio()
    End Sub

    Sub ElementosInicio()
        BtnAgregar.Enabled = False
        BtnEliminar.Enabled = False
        BtnLimpiar.Enabled = False
        BtnImprimir.Enabled = False

    End Sub

    Sub HabilitarElementos()
        txtDoc.ReadOnly = True
        BtnBuscar.Enabled = False
        BtnAgregar.Enabled = True
        BtnLimpiar.Enabled = True

    End Sub

    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click

    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click

        Abrir()
        Dim cmd As New SqlCommand("Exec [dbo].[usp_Factura_imporchina] @NumeroDocumento", cn)
        cmd.Parameters.AddWithValue("@NumeroDocumento", Me.txtDoc.Text)

        Dim adapater As New SqlDataAdapter(cmd)

        dt = New DataTable
        adapater.Fill(dt)

        Dim reader As SqlDataReader = cmd.ExecuteReader

        Try

            If reader.Read Then
                Me.txtDocEntry.Text = reader("Docentry").ToString()
                Me.txtCodCli.Text = reader("codCliente").ToString()
                Me.txtNombre.Text = reader("nomCliente").ToString()
                Me.txtTipoP.Text = reader("TipoPago").ToString()
                Me.txtNit.Text = reader("NIT").ToString()
                Me.txtNrc.Text = reader("NRC").ToString()
                Me.txtGiro.Text = reader("Giro").ToString()
                Me.txtDireccion.Text = reader("Direccion").ToString()
                Me.txtAntesDesc.Text = reader("totalAntesDescuento").ToString()
                Me.txtIva.Text = reader("IVA").ToString()
                Me.txtSubTotal.Text = reader("subTotal").ToString()
                Me.txtRetencion.Text = reader("Retencion").ToString()
                Me.txtTotal.Text = reader("totalFactura").ToString()
                Me.txtCantidadLetras.Text = reader("cantidadLetras").ToString()
                HabilitarElementos()
                dtFecha.Value = DateTime.Now

            Else
                If txtDoc.Text = "" Then
                    MsgBox("Por favor ingrese el numero de documento", 16, "Aviso")
                Else
                    MsgBox("Este numero de documento no existe", 16, "Aviso")
                End If
            End If

            If reader.HasRows Then

                DGridDetalle.AutoGenerateColumns = False
                DGridDetalle.Rows.Clear()

                Dim col1 As New DataGridViewTextBoxColumn()
                col1.DataPropertyName = "codArticulo"
                col1.HeaderText = "CODIGO"
                DGridDetalle.Columns.Add(col1)

                Dim col2 As New DataGridViewTextBoxColumn()
                col2.DataPropertyName = "nomArticulo"
                col2.HeaderText = "ARTICULO"
                DGridDetalle.Columns.Add(col2)

                Dim col3 As New DataGridViewTextBoxColumn()
                col3.DataPropertyName = "cantidad"
                col3.HeaderText = "CANTIDAD"
                DGridDetalle.Columns.Add(col3)

                Dim col4 As New DataGridViewTextBoxColumn()
                col4.DataPropertyName = "precioUnitario"
                col4.HeaderText = "PRECIO UNITARIO"
                DGridDetalle.Columns.Add(col4)

                Dim col5 As New DataGridViewTextBoxColumn()
                col5.DataPropertyName = "totalLinea"
                col5.HeaderText = "TOTAL LINEA"
                DGridDetalle.Columns.Add(col5)

                Dim col6 As New DataGridViewTextBoxColumn()
                col6.DataPropertyName = "docenaje"
                col6.HeaderText = "DOCENAJE"
                DGridDetalle.Columns.Add(col6)

                Dim col7 As New DataGridViewTextBoxColumn()
                col7.DataPropertyName = "tipoContenido"
                col7.HeaderText = "TIPO CONTENIDO"
                DGridDetalle.Columns.Add(col7)

                DGridDetalle.DataSource = dt

            End If

        Catch ex As Exception

            End Try
        Cerrar()

    End Sub

    Private Sub Facturacion_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyData = Keys.Tab Then
            InicioImp.Show()
        End If
    End Sub
End Class