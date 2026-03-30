Imports System.Data.SqlClient


Public Class Etiquetado_pineda

    Dim obj As New BaseDeDatos
    Dim obj1 As New BaseDeDatosFE
    Dim row(6) As String


    Sub MostrarEmpresa()
        Abrir()
        Try

            Dim da As New SqlDataAdapter("empresas", cn)
            Dim dt As New DataTable

            da.Fill(dt)
            cboEmpresa.DataSource = dt
            cboEmpresa.DisplayMember = "nom_empresa"
            cboEmpresa.ValueMember = "id"

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        cboEmpresa.SelectedIndex = 0
        'cboProveedor.SelectedIndex = 0
        Cerrar()
    End Sub
    Private Sub Pedidos_por_Cliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MostrarEmpresa()

        DataGridView1.ColumnCount = 6
        DataGridView1.Columns(0).Name = "Codigo"
        DataGridView1.Columns(1).Name = "Codigo de Barras"
        DataGridView1.Columns(2).Name = "Descripcion"
        DataGridView1.Columns(3).Name = "Factor"
        DataGridView1.Columns(4).Name = "Contenido"
        DataGridView1.Columns(5).Name = "Precio"

        DataGridView1.Columns(0).Width = 100
        DataGridView1.Columns(1).Width = 100
        DataGridView1.Columns(2).Width = 353
        DataGridView1.Columns(3).Width = 50
        DataGridView1.Columns(4).Width = 65
        DataGridView1.Columns(5).Width = 65

        DataGridView1.Rows.Clear()

        btnInsertar.Enabled = False
        btnEliminar.Enabled = False
        DataGridView1.AllowUserToAddRows = False

        Dim Adapter As SqlDataAdapter
        Dim data As DataSet

        Adapter = New SqlDataAdapter("Select itemcode from oitm where validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj.cn)
        data = New DataSet
        Adapter.Fill(data)
        ComboBox1.DataSource = data.Tables(0)
        ComboBox1.DisplayMember = "itemcode"
        ComboBox1.ValueMember = "itemcode"



    End Sub

    Sub CARGARARCHIVO()
        Try
            Me.OPENFILEDIALOG1.SHOWDIALOG()
            If Me.OPENFILEDIALOG1.FILENAME <> "" Then

                ARCHIVO = OPENFILEDIALOG1.FileName
                LECTURAARCHIVO(DataGridView1, ";", ARCHIVO)
            End If
        Catch EX As Exception
        End Try
    End Sub

    Private Sub btnLlenar_Click(sender As Object, e As EventArgs) Handles btnLlenar.Click
        Dim Adapter As SqlDataAdapter
        Dim data As DataSet
        If cboEmpresa.SelectedIndex = 0 And CheckBox1.Checked = True Then
            Adapter = New SqlDataAdapter("Select itemcode from oitm where codeBars ='" & txtCodeBars.Text & "' and  validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj.cn)
            data = New DataSet
            Adapter.Fill(data)
            ComboBox1.DataSource = data.Tables(0)
            ComboBox1.DisplayMember = "itemcode"
            ComboBox1.ValueMember = "itemcode"
        ElseIf cboEmpresa.SelectedIndex = 1 And CheckBox1.Checked = True Then
            Adapter = New SqlDataAdapter("Select itemcode from oitm where codeBars ='" & txtCodeBars.Text & "' and  validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj1.cn)
            data = New DataSet
            Adapter.Fill(data)
            ComboBox1.DataSource = data.Tables(0)
            ComboBox1.DisplayMember = "itemcode"
            ComboBox1.ValueMember = "itemcode"
        End If
        If cboEmpresa.SelectedIndex = 0 Then
            Dim Comando As New SqlCommand("etiquetado", obj.cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = ComboBox1.Text
            Comando.Parameters.Add("@CodBarra", SqlDbType.VarChar).Value = txtCodeBars.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()
            Dim valorRedondeo As Decimal
            Dim FormatoRedondeo As Decimal


            If drd.Read() Then
                Me.txtDescripcion.Text = drd.Item("articulo").ToString
                Me.txtCodeBars.Text = drd.Item("codeBars").ToString
                Me.txtFactor.Text = drd.Item("docenaje").ToString
                Me.txtContenido.Text = drd.Item("tipoDocenaje").ToString
                'Me.txtPrecio.Text = drd.Item("precioUnitario")
                valorRedondeo = CDec(drd.Item("precioUnitario"))
                FormatoRedondeo = Format(valorRedondeo, "#,##0.00")
                Me.txtPrecio.Text = "$" + CStr(FormatoRedondeo)


                btnInsertar.Enabled = True

            Else
                MsgBox("Este código no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")

            End If

            drd.Close()
        ElseIf cboEmpresa.SelectedIndex = 1 Then
            Dim Comando As New SqlCommand("etiquetado", obj1.cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = ComboBox1.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()
            Dim valorRedondeo As Decimal
            Dim FormatoRedondeo As Decimal


            If drd.Read() Then
                Me.txtDescripcion.Text = drd.Item("articulo").ToString
                Me.txtCodeBars.Text = drd.Item("codeBars").ToString
                Me.txtFactor.Text = drd.Item("docenaje").ToString
                Me.txtContenido.Text = drd.Item("tipoDocenaje").ToString
                'Me.txtPrecio.Text = drd.Item("precioUnitario")
                valorRedondeo = CDec(drd.Item("precioUnitario"))
                FormatoRedondeo = Format(valorRedondeo, "#,##0.00")
                Me.txtPrecio.Text = "$" + CStr(FormatoRedondeo)


                btnInsertar.Enabled = True

            Else
                MsgBox("Este código no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")

            End If

            drd.Close()
        End If

    End Sub

    Private Sub btnInsertar_Click(sender As Object, e As EventArgs) Handles btnInsertar.Click

        Dim valor As String

        valor = Me.ComboBox1.Text

        Dim existe As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow).Any(Function(x) (x.Cells("Codigo").Value) = valor)

        If Not existe Then

            row(0) = ComboBox1.Text
            row(1) = txtCodeBars.Text
            row(2) = txtDescripcion.Text
            row(3) = txtFactor.Text
            row(4) = txtContenido.Text
            row(5) = txtPrecio.Text
            Dim rowToSave As String() = New String() {row(1), row(2), row(3), row(4), row(5), row(6)}
            DataGridView1.Rows.Add(row)

            ComboBox1.Text = ""
            txtCodeBars.Text = ""
            txtDescripcion.Text = ""
            txtFactor.Text = ""
            txtContenido.Text = ""
            txtPrecio.Text = ""

            btnEliminar.Enabled = True
            btnInsertar.Enabled = False

        Else

            Dim result = MessageBox.Show("Está seguro que desea agregar un registro duplicado ?",
                    "Confirmación de Inserción", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            'Si presiona 'SI'
            If result = DialogResult.Yes Then

                row(0) = ComboBox1.Text
                row(1) = txtCodeBars.Text
                row(2) = txtDescripcion.Text
                row(3) = txtFactor.Text
                row(4) = txtContenido.Text
                row(5) = txtPrecio.Text
                Dim rowToSave As String() = New String() {row(1), row(2), row(3), row(4), row(5), row(6)}
                DataGridView1.Rows.Add(row)

                ComboBox1.Text = ""
                txtCodeBars.Text = ""
                txtDescripcion.Text = ""
                txtFactor.Text = ""
                txtContenido.Text = ""
                txtPrecio.Text = ""

                btnEliminar.Enabled = True
                btnInsertar.Enabled = False

            End If

        End If



    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        'DataGridView1.Rows.Remove(DataGridView1.CurrentRow)

        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("No existe fila seleccionada")
            Exit Sub 'Salimos
        End If

        Dim result = MessageBox.Show("Está seguro de eliminar el registro seleccionado ?",
                    "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        'Si presiona 'SI'
        If result = DialogResult.Yes Then
            DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
        End If

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MsgBox("No Existen registros para limpiar", MsgBoxStyle.Information, "::Sistema Pineda::")

        Else
            DataGridView1.Rows.Clear()
        End If
    End Sub

    Private Sub btnMostrar_Click(sender As Object, e As EventArgs) Handles btnMostrar.Click

        Dim dt As New DataTable
        With dt
            .Columns.Add("Codigo")
            .Columns.Add("Codigo de Barras")
            .Columns.Add("Descripcion")
            .Columns.Add("Factor")
            .Columns.Add("Contenido")
            .Columns.Add("Precio")
        End With

        For Each dr As DataGridViewRow In Me.DataGridView1.Rows
            dt.Rows.Add(dr.Cells("Codigo").Value,
            dr.Cells("Codigo de Barras").Value,
            dr.Cells("Descripcion").Value,
            dr.Cells("Factor").Value,
            dr.Cells("Contenido").Value,
            dr.Cells("Precio").Value)
        Next

        Dim rptdoc As CrystalDecisions.CrystalReports.Engine.ReportDocument
        rptdoc = New etiquetas_nuevo
        rptdoc.SetDataSource(dt)
        Me.CrystalReportViewer1.ReportSource = rptdoc

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        CARGARARCHIVO()
    End Sub

    Private Sub ComboBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBox1.KeyPress
        If (e.KeyChar = Convert.ToChar(Keys.Enter)) Then
            e.Handled = True
            btnMostrar.PerformClick()
        End If
    End Sub

    Private Sub ComboBox1_Leave(sender As Object, e As EventArgs) Handles ComboBox1.Leave

        Dim strvalue As String = ComboBox1.Text
        ComboBox1.Text = strvalue.ToUpper

    End Sub

    Private Sub cboEmpresa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboEmpresa.SelectedIndexChanged
        Dim Adapter As SqlDataAdapter
        Dim data As DataSet

        If cboEmpresa.SelectedIndex = 1 Then
            Adapter = New SqlDataAdapter("Select itemcode from oitm where validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj1.cn)
            data = New DataSet
            Adapter.Fill(data)
            ComboBox1.DataSource = data.Tables(0)
            ComboBox1.DisplayMember = "itemcode"
            ComboBox1.ValueMember = "itemcode"
        ElseIf cboEmpresa.SelectedIndex = 0 Then
            Adapter = New SqlDataAdapter("Select itemcode from oitm where validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj.cn)
            data = New DataSet
            Adapter.Fill(data)
            ComboBox1.DataSource = data.Tables(0)
            ComboBox1.DisplayMember = "itemcode"
            ComboBox1.ValueMember = "itemcode"
        End If

    End Sub

    Private Sub txtCodeBars_MouseClick(sender As Object, e As MouseEventArgs) Handles txtCodeBars.MouseClick

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        Dim Adapter As SqlDataAdapter
        Dim data As DataSet

        If CheckBox1.Checked = True Then
            txtCodeBars.ReadOnly = False
            ComboBox1.Enabled = False
            CheckBox1.Text = "Codigo"
            txtCodeBars.Focus()

            ComboBox1.Text = ""
            txtCodeBars.Text = ""
            txtDescripcion.Text = ""
            txtFactor.Text = ""
            txtContenido.Text = ""
            txtPrecio.Text = ""
        ElseIf CheckBox1.Checked = False Then
            txtCodeBars.ReadOnly = True
            ComboBox1.Enabled = True
            CheckBox1.Text = "Barra"
            ComboBox1.Focus()

            ComboBox1.Text = ""
            txtCodeBars.Text = ""
            txtDescripcion.Text = ""
            txtFactor.Text = ""
            txtContenido.Text = ""
            txtPrecio.Text = ""

            If cboEmpresa.SelectedIndex = 1 Then
                Adapter = New SqlDataAdapter("Select itemcode from oitm where validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj1.cn)
                data = New DataSet
                Adapter.Fill(data)
                ComboBox1.DataSource = data.Tables(0)
                ComboBox1.DisplayMember = "itemcode"
                ComboBox1.ValueMember = "itemcode"
            ElseIf cboEmpresa.SelectedIndex = 0 Then
                Adapter = New SqlDataAdapter("Select itemcode from oitm where validFor = 'Y' and substring(ItemCode,1,2) != 'AF'", obj.cn)
                data = New DataSet
                Adapter.Fill(data)
                ComboBox1.DataSource = data.Tables(0)
                ComboBox1.DisplayMember = "itemcode"
                ComboBox1.ValueMember = "itemcode"
            End If
        End If
    End Sub
End Class