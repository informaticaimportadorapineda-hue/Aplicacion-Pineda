Imports System.Runtime.InteropServices
Public Class InicioPineda

    Dim valor As Boolean = False
    Dim moux As Integer
    Dim mouy As Integer

    Private Sub InicioPineda_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim classResize As New clsResizeForm
        'classResize.ResizeForm(Me, 1366, 768)

        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen
        Dim x As String
        Dim y As String

        'x = pantalla.Bounds.Width.ToString()
        'y = pantalla.Bounds.Height.ToString()

        If (Screen.PrimaryScreen.Bounds.Width >= 1780 And Screen.PrimaryScreen.Bounds.Width <= 1930) Then
            classResize.ResizeForm(Me, 1366, 805)
            Me.CenterToScreen()
        ElseIf (Screen.PrimaryScreen.Bounds.Width >= 1366 And Screen.PrimaryScreen.Bounds.Width <= 1610) Then
            classResize.ResizeForm(Me, 1366, 805)
            Me.CenterToScreen()
        ElseIf (Screen.PrimaryScreen.Bounds.Width < 1366 And Screen.PrimaryScreen.Bounds.Width >= 1024) Then
            classResize.ResizeForm(Me, 1024, 768)
            Me.CenterToScreen()
        ElseIf (Screen.PrimaryScreen.Bounds.Width < 1024) Then
            classResize.ResizeForm(Me, 800, 600)
            Me.CenterToScreen()
        End If

        hideSubmenu()


        'MsgBox(pantalla.Bounds.Width.ToString() + "x" + pantalla.Bounds.Height.ToString())

        'Me.Location = Screen.PrimaryScreen.WorkingArea.Location
        'Me.StartPosition = FormStartPosition.CenterScreen
        'Me.Size = New System.Drawing.Size(CInt(pantalla.Bounds.Width.ToString()), CInt(pantalla.Bounds.Height.ToString()))



    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

    Private Sub btnMaximizar_Click(sender As Object, e As EventArgs) Handles btnMaximizar.Click
        Me.WindowState = 2
        btnMaximizar.Visible = False
        btnRestaurar.Visible = True

        'Me.Location = Screen.PrimaryScreen.WorkingArea.Location
        'Me.Size = Screen.PrimaryScreen.WorkingArea.Size

    End Sub

    Private Sub btnMinimizar_Click(sender As Object, e As EventArgs) Handles btnMinimizar.Click
        Me.WindowState = 1
    End Sub

    Private Sub btnRestaurar_Click(sender As Object, e As EventArgs) Handles btnRestaurar.Click
        Me.WindowState = 0
        Me.CenterToScreen()
        btnRestaurar.Visible = False
        btnMaximizar.Visible = True
    End Sub

    Private Sub btnEtiquetas_Click(sender As Object, e As EventArgs) Handles btnEtiquetas.Click
        showSubmenu(panelEtiquetas)
    End Sub

    Private Sub btnEtiqueta_Click(sender As Object, e As EventArgs) Handles btnEtiqueta.Click
        AddFormInPanel(New Etiquetado_pineda)
        hideSubmenu()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()

    End Sub

    ''Private currentForm As Form = Nothing
    Sub AddFormInPanel(fh As Form)
        'If Me.Contenedor.Controls.Count > 0 Then
        'Me.Contenedor.Controls.RemoveAt(0)
        'End If


        'fh.Dock = DockStyle.Fill
        ''fh.Size = New Size(Contenedor.Size.Width / 1.3, Contenedor.Size.Height / 1)
        'fh.Top = (Contenedor.Height / 2) - (fh.Height / 2)
        'fh.Left = (Contenedor.Width / 2) - (fh.Width / 2)
        'fh.FormBorderStyle = FormBorderStyle.None


        ''If currentForm IsNot Nothing Then currentForm.Close()
        ''currentForm = fh
        fh.TopLevel = False
        'fh.FormBorderStyle = FormBorderStyle.None
        'fh.Dock = DockStyle.Fill
        Contenedor.Controls.Add(fh)
        Contenedor.Tag = fh
        fh.BringToFront()
        fh.Show()

        'fh.TopLevel = False
        'Contenedor.Controls.Add(fh)
        'Contenedor.Tag = fh
        'fh.Show()


    End Sub

    Private Sub hideSubmenu()

        panelEtiquetas.Visible = False
        panelArticulos.Visible = False
        panelReportes.Visible = False

    End Sub

    Private Sub showSubmenu(submenu As Panel)

        If submenu.Visible = False Then
            hideSubmenu()
            submenu.Visible = True
        Else
            submenu.Visible = False
        End If

    End Sub

    Private Sub btnArticulos_Click(sender As Object, e As EventArgs) Handles btnGArticulos.Click
        showSubmenu(panelArticulos)
    End Sub

    Private Sub btnMovimientos_Click(sender As Object, e As EventArgs) Handles btnMovimientos.Click
        AddFormInPanel(New Movimientos_de_Articulo)
        hideSubmenu()
    End Sub

    Private Sub btnPedidos_Click(sender As Object, e As EventArgs) Handles btnPedidos.Click
        AddFormInPanel(New Pedidos_Pineda)
        hideSubmenu()
    End Sub

    Private Sub btnAnulados_Click(sender As Object, e As EventArgs) Handles btnAnulados.Click
        AddFormInPanel(New Pedidos_Anulados_Pineda)
        hideSubmenu()
    End Sub

    Private Sub btnEtiContenedor_Click(sender As Object, e As EventArgs) Handles btnEtiContenedor.Click
        AddFormInPanel(New Etiquetado_Contenedor_Pineda)
        hideSubmenu()
    End Sub

    Private Sub btnCodeBars_Click(sender As Object, e As EventArgs) Handles btnCodeBars.Click
        AddFormInPanel(New CodeBars_Editable)
        hideSubmenu()
    End Sub

    Private Sub btnEtiDetalle_Click(sender As Object, e As EventArgs) Handles btnEtiDetalle.Click
        AddFormInPanel(New Etiquetado_Detalle)
        hideSubmenu()
    End Sub

    Private Sub btnUltFecha_Click(sender As Object, e As EventArgs) Handles btnUltFecha.Click
        AddFormInPanel(New Ult_Compra_y_Venta)
        hideSubmenu()
    End Sub

    Private Sub BarraTitulo_MouseDown(sender As Object, e As MouseEventArgs) Handles BarraTitulo.MouseDown
        valor = True
        moux = Cursor.Position.X - Me.Left
        mouy = Cursor.Position.Y - Me.Top
    End Sub

    Private Sub BarraTitulo_MouseMove(sender As Object, e As MouseEventArgs) Handles BarraTitulo.MouseMove
        If valor = True Then
            Me.Top = Cursor.Position.Y - mouy
            Me.Left = Cursor.Position.X - moux
        End If
    End Sub

    Private Sub BarraTitulo_MouseUp(sender As Object, e As MouseEventArgs) Handles BarraTitulo.MouseUp
        valor = False
    End Sub

    Private Sub btnOcultar_Click(sender As Object, e As EventArgs) Handles btnOcultar.Click
        MenuVertical.Visible = False
        btnOcultar.Visible = False
        btnAparecer.Visible = True

    End Sub

    Private Sub btnAparecer_Click(sender As Object, e As EventArgs) Handles btnAparecer.Click
        MenuVertical.Visible = True
        btnOcultar.Visible = True
        btnAparecer.Visible = False
    End Sub

    Private Sub Contenedor_MouseDown(sender As Object, e As MouseEventArgs) Handles Contenedor.MouseDown
        valor = True
        moux = Cursor.Position.X - Me.Left
        mouy = Cursor.Position.Y - Me.Top
    End Sub

    Private Sub Contenedor_MouseMove(sender As Object, e As MouseEventArgs) Handles Contenedor.MouseMove
        If valor = True Then
            Me.Top = Cursor.Position.Y - mouy
            Me.Left = Cursor.Position.X - moux
        End If
    End Sub

    Private Sub Contenedor_MouseUp(sender As Object, e As MouseEventArgs) Handles Contenedor.MouseUp
        valor = False
    End Sub

    Private Sub MenuVertical_MouseDown(sender As Object, e As MouseEventArgs) Handles MenuVertical.MouseDown
        valor = True
        moux = Cursor.Position.X - Me.Left
        mouy = Cursor.Position.Y - Me.Top
    End Sub

    Private Sub MenuVertical_MouseMove(sender As Object, e As MouseEventArgs) Handles MenuVertical.MouseMove
        If valor = True Then
            Me.Top = Cursor.Position.Y - mouy
            Me.Left = Cursor.Position.X - moux
        End If
    End Sub

    Private Sub MenuVertical_MouseUp(sender As Object, e As MouseEventArgs) Handles MenuVertical.MouseUp
        valor = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnArticulos.Click
        AddFormInPanel(New Articulos)
        hideSubmenu()
    End Sub

    Private Sub btnUbicaciones_Click(sender As Object, e As EventArgs) Handles btnUbicaciones.Click
        AddFormInPanel(New ubicaciones)
        hideSubmenu()
    End Sub

    Private Sub BarraTitulo_Paint(sender As Object, e As PaintEventArgs) Handles BarraTitulo.Paint

    End Sub

    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu.Click
        If MenuVertical.Width = 200 Then
            tmOcultarMenu.Enabled = True
            btnGArticulos.Text = ""
            btnMovimientos.Text = ""
            btnPedidos.Text = ""
            btnAnulados.Text = ""
            btnEtiquetas.Text = ""

            Dim g = btnGArticulos.ImageAlign.MiddleCenter
            Dim m = btnMovimientos.ImageAlign.MiddleCenter
            Dim p = btnPedidos.ImageAlign.MiddleCenter
            Dim a = btnAnulados.ImageAlign.MiddleCenter
            Dim et = btnEtiquetas.ImageAlign.MiddleCenter
            btnGArticulos.ImageAlign = g
            btnMovimientos.ImageAlign = m
            btnPedidos.ImageAlign = p
            btnAnulados.ImageAlign = a
            btnEtiquetas.ImageAlign = et

        ElseIf MenuVertical.Width = 80 Then
            tmMostrarMenu.Enabled = True

            Dim g = btnGArticulos.ImageAlign.MiddleLeft
            Dim m = btnMovimientos.ImageAlign.MiddleLeft
            Dim p = btnPedidos.ImageAlign.MiddleLeft
            Dim a = btnAnulados.ImageAlign.MiddleLeft
            Dim et = btnEtiquetas.ImageAlign.MiddleLeft
            btnGArticulos.ImageAlign = g
            btnMovimientos.ImageAlign = m
            btnPedidos.ImageAlign = p
            btnAnulados.ImageAlign = a
            btnEtiquetas.ImageAlign = et
        End If
    End Sub

    Private Sub tmOcultarMenu_Tick(sender As Object, e As EventArgs) Handles tmOcultarMenu.Tick
        If MenuVertical.Width <= 80 Then
            Me.tmOcultarMenu.Enabled = False
            PictureBox1.Visible = False

        Else
            Me.MenuVertical.Width = MenuVertical.Width - 60
        End If
    End Sub

    Private Sub tmMostrarMenu_Tick(sender As Object, e As EventArgs) Handles tmMostrarMenu.Tick
        If MenuVertical.Width >= 200 Then
            Me.tmMostrarMenu.Enabled = False
            PictureBox1.Visible = True
            btnGArticulos.Text = "Gestión Articulos"
            btnMovimientos.Text = "Movimientos"
            btnPedidos.Text = "Pedidos"
            btnAnulados.Text = "Anulados"
            btnEtiquetas.Text = "Etiquetas"
        Else
            Me.MenuVertical.Width = MenuVertical.Width + 60
        End If
    End Sub

    Private Sub btnEtiquetaDes_Click(sender As Object, e As EventArgs) Handles btnEtiquetaDes.Click
        AddFormInPanel(New Etiquetado_Descuentos)
        hideSubmenu()
    End Sub

    Private Sub btnViñetas_Click(sender As Object, e As EventArgs) Handles btnViñetas.Click
        AddFormInPanel(New Viñetas_Pineda)
        hideSubmenu()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles panelReportes.Paint

    End Sub

    Private Sub Contenedor_Paint(sender As Object, e As PaintEventArgs) Handles Contenedor.Paint

    End Sub

    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        showSubmenu(panelReportes)
    End Sub

    Private Sub btnRepTranferecias_Click(sender As Object, e As EventArgs) Handles btnRepTranferecias.Click
        AddFormInPanel(New Reporte_Transferencias)
        hideSubmenu()
    End Sub
End Class