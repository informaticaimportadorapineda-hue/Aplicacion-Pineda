Imports System.Data.SqlClient
Public Class ArticulosFe
    Dim obj As New BaseDeDatosFE

    Private Sub ArticulosFe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        obj.llenarGrilla(dgvClientes)

        dgvClientes.Columns(0).Width = 100
        dgvClientes.Columns(1).Width = 350
        dgvClientes.Columns(2).Width = 80
        dgvClientes.Columns(3).Width = 70
        dgvClientes.Columns(4).Width = 80
        dgvClientes.Columns(5).Width = 80
        dgvClientes.Columns(6).Width = 120
        dgvClientes.Columns(7).Width = 70
        'dgvClientes.Columns(8).Width = 150

        txtId.Focus()
    End Sub

    Private Sub txtId_TextChanged(sender As Object, e As EventArgs) Handles txtId.TextChanged
        If CheckBox1.Checked = True Then
            obj.consultaBarra(txtId.Text, dgvClientes)
            txbodega.Text = ""
        Else
            obj.consultaCodigo(txtId.Text, dgvClientes)
            txbodega.Text = ""
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        obj.consultaNombre(TextBox1.Text, dgvClientes)
    End Sub

    Private Sub dgvClientes_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellContentClick, dgvClientes.CellClick
        Dim fila_seleccionada As Double = (Me.dgvClientes.CurrentCell.RowIndex)

        txtcod.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(0).Value.ToString
        txtarticulo.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(1).Value.ToString
        txtprecio.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(3).Value.ToString
        txtdocenaje.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(4).Value.ToString
        txtcontenido.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(5).Value.ToString
        txtexistencia.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(2).Value.ToString

        ruta.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(7).Value.ToString
        'txbodega.Text = Me.dgvClientes.Rows(fila_seleccionada).Cells(8).Value.ToString

        If (ruta.Text = "") Then
            MsgBox("NO EXISTE IMAGEN PARA ESTE ARTICULO")
        Else
            PictureBox1.Image = Drawing.Image.FromFile(ruta.Text)
        End If

        txbodega.Text = ""

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub txtId_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtId.KeyPress
        Dim especiales = ("'")

        If (e.KeyChar = especiales) Then
            e.Handled = True

        End If


        'If e.KeyChar.IsDigit(e.KeyChar) Then
        'e.Handled = False  ' Aceptas la introducción de dígitos
        'ElseIf e.KeyChar.IsLetter(e.KeyChar) Then
        'e.Handled = False  ' Aceptas la introducción de letras
        'ElseIf e.KeyChar.IsSeparator(e.KeyChar) Then
        'e.Handled = False  ' Aceptas la introducción de espacios
        'ElseIf e.KeyChar.IsControl(e.KeyChar) Then
        'e.Handled = False
        'Else
        'e.Handled = True
        'End If
    End Sub

    Private Sub btnBodega_Click(sender As Object, e As EventArgs) Handles btnBodega.Click

        Dim SQL As String
        Dim Rs As SqlDataReader
        Dim Com As New SqlCommand

        SQL = "Select DISTINCT 
            CASE WHEN (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BGR') > 0 AND
                     (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BMY') <= 0 THEN 'BODEGA GENERAL'
                 WHEN (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BGR') <= 0 AND
                     (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BMY') > 0 THEN 'BODEGA 2'
                 WHEN (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BGR') > 0 AND
                     (select top 1 b.OnHand-b.IsCommited 
					 from oitm a INNER JOIN OITW b ON b.ItemCode = a.ItemCode 
                     where b.ItemCode = t0.Itemcode and b.WhsCode = 'BMY') > 0 THEN 'BODEGA GENERAL Y BODEGA 2' 
                  ELSE 'SIN BODEGA' END  AS BODEGA
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.ItemCode = '" & txtcod.Text & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'"

        Com = New SqlCommand(SQL, obj.cn)
        Rs = Com.ExecuteReader()

        If txtcod.Text = "" Then
            MessageBox.Show("No se ha encontrado ningun codigo")
        Else
            Rs.Read()
            txbodega.Text = Rs(0)
        End If
        Rs.Close()

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            txtId.Text = ""
            txtId.Focus()
            Label1.Text = "BARRA"
            CheckBox1.Text = "CODIGO"
        ElseIf CheckBox1.Checked = False Then
            txtId.Text = ""
            txtId.Focus()
            Label1.Text = "CODIGO"
            CheckBox1.Text = "BARRA"
        End If
    End Sub

    Private Sub txtcontenido_TextChanged(sender As Object, e As EventArgs) Handles txtcontenido.TextChanged

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub
End Class