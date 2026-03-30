Imports System.Data.SqlClient
Public Class Viñetas_Pineda

    Dim obj As New BaseDeDatos
    Dim obj1 As New BaseDeDatosFE
    Dim row(3) As String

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

    Private Sub Viñetas_Pineda_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MostrarEmpresa()

        DataGridView1.ColumnCount = 3
        DataGridView1.Columns(0).Name = "Codigo"
        DataGridView1.Columns(1).Name = "Descripcion"
        DataGridView1.Columns(2).Name = "Docenaje"


        DataGridView1.Columns(0).Width = 100
        DataGridView1.Columns(1).Width = 250
        DataGridView1.Columns(2).Width = 100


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

    Private Sub btnLlenar_Click(sender As Object, e As EventArgs) Handles btnLlenar.Click
        If cboEmpresa.SelectedIndex = 0 Then
            Dim Comando As New SqlCommand("viñetas_pequeñas_bodega", obj.cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = ComboBox1.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()

            If drd.Read() Then
                Me.txtDescripcion.Text = drd.Item("articulo").ToString
                Me.txtFactor.Text = drd.Item("docenaje").ToString

                btnInsertar.Enabled = True
            Else
                MsgBox("Este código no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")
            End If

            drd.Close()
        ElseIf cboEmpresa.SelectedIndex = 1 Then
            Dim Comando As New SqlCommand("viñetas_pequeñas_bodega", obj1.cn)

            Comando.CommandType = CommandType.StoredProcedure
            Comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = ComboBox1.Text

            Dim drd As SqlDataReader = Comando.ExecuteReader()

            If drd.Read() Then
                Me.txtDescripcion.Text = drd.Item("articulo").ToString
                Me.txtFactor.Text = drd.Item("docenaje").ToString

                btnInsertar.Enabled = True
            Else
                MsgBox("Este código no existe", MsgBoxStyle.Information, " ::Sistema Pineda::")

            End If

            drd.Close()
        End If
    End Sub

    Private Sub btnInsertar_Click(sender As Object, e As EventArgs) Handles btnInsertar.Click
        Dim valor As String
        Dim i As Integer = 0
        Dim dd As Integer

        valor = Me.ComboBox1.Text

        If txtCantidad.Text = "" Then
            MsgBox("Por Favor Ingrese la cantidad de viñetas", 16, "Aviso")
            txtCantidad.Focus()
            Exit Sub
        End If

        Dim existe As Boolean = DataGridView1.Rows.Cast(Of DataGridViewRow).Any(Function(x) (x.Cells("Codigo").Value) = valor)

        dd = Convert.ToInt32(txtCantidad.Text)
        If Not existe Then

            While i < dd


                row(0) = ComboBox1.Text
                row(1) = txtDescripcion.Text
                row(2) = txtFactor.Text
                Dim rowToSave As String() = New String() {row(1), row(2)}
                DataGridView1.Rows.Add(row)

                i += 1
            End While

            ComboBox1.Text = ""
            txtDescripcion.Text = ""
            txtFactor.Text = ""
            txtCantidad.Text = ""

            btnEliminar.Enabled = True
            btnInsertar.Enabled = False

        Else

            Dim result = MessageBox.Show("Está seguro que desea agregar un registro duplicado ?",
                    "Confirmación de Inserción", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            'Si presiona 'SI'
            If result = DialogResult.Yes Then

                While i < dd


                    row(0) = ComboBox1.Text
                    row(1) = txtDescripcion.Text
                    row(2) = txtFactor.Text
                    Dim rowToSave As String() = New String() {row(1), row(2)}
                    DataGridView1.Rows.Add(row)

                    i += 1
                End While

                ComboBox1.Text = ""
                txtDescripcion.Text = ""
                txtFactor.Text = ""
                txtCantidad.Text = ""

                btnEliminar.Enabled = True
                btnInsertar.Enabled = False

            End If

        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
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
            .Columns.Add("Descripcion")
            .Columns.Add("Docenaje")
        End With

        For Each dr As DataGridViewRow In Me.DataGridView1.Rows
            dt.Rows.Add(dr.Cells("Codigo").Value,
            dr.Cells("Descripcion").Value,
            dr.Cells("Docenaje").Value)
        Next

        Dim rptdoc As CrystalDecisions.CrystalReports.Engine.ReportDocument
        rptdoc = New viñetas
        rptdoc.SetDataSource(dt)
        Me.CrystalReportViewer1.ReportSource = rptdoc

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

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles txtCantidad.TextChanged

    End Sub
End Class