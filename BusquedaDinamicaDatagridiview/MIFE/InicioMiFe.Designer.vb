<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InicioMiFe
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InicioMiFe))
        Me.btnEtiContenedor = New System.Windows.Forms.Button()
        Me.btnEtiqueta = New System.Windows.Forms.Button()
        Me.btnUltFecha = New System.Windows.Forms.Button()
        Me.MenuVertical = New System.Windows.Forms.Panel()
        Me.panelEtiquetas = New System.Windows.Forms.Panel()
        Me.btnEtiquetasDes = New System.Windows.Forms.Button()
        Me.panelArticulos = New System.Windows.Forms.Panel()
        Me.btnUbicaciones = New System.Windows.Forms.Button()
        Me.btnArticulos = New System.Windows.Forms.Button()
        Me.panelLogo = New System.Windows.Forms.Panel()
        Me.BarraTitulo = New System.Windows.Forms.Panel()
        Me.tmOcultarMenu = New System.Windows.Forms.Timer(Me.components)
        Me.tmMostrarMenu = New System.Windows.Forms.Timer(Me.components)
        Me.Contenedor = New System.Windows.Forms.Panel()
        Me.btnAparecer = New System.Windows.Forms.PictureBox()
        Me.btnOcultar = New System.Windows.Forms.PictureBox()
        Me.btnSalir = New System.Windows.Forms.PictureBox()
        Me.btnEtiquetas = New System.Windows.Forms.Button()
        Me.btnAnulados = New System.Windows.Forms.Button()
        Me.btnPedidos = New System.Windows.Forms.Button()
        Me.btnMovimientos = New System.Windows.Forms.Button()
        Me.btnGArticulos = New System.Windows.Forms.Button()
        Me.btnMenu = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnmaximizarFe = New System.Windows.Forms.PictureBox()
        Me.btnRestaurarFe = New System.Windows.Forms.PictureBox()
        Me.btnMinimizarFe = New System.Windows.Forms.PictureBox()
        Me.btnCerraFe = New System.Windows.Forms.PictureBox()
        Me.btnReportes = New System.Windows.Forms.Button()
        Me.panelReportes = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.MenuVertical.SuspendLayout()
        Me.panelEtiquetas.SuspendLayout()
        Me.panelArticulos.SuspendLayout()
        Me.panelLogo.SuspendLayout()
        Me.BarraTitulo.SuspendLayout()
        Me.Contenedor.SuspendLayout()
        CType(Me.btnAparecer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOcultar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSalir, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnmaximizarFe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnRestaurarFe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnMinimizarFe, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCerraFe, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelReportes.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnEtiContenedor
        '
        Me.btnEtiContenedor.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEtiContenedor.FlatAppearance.BorderSize = 0
        Me.btnEtiContenedor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnEtiContenedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEtiContenedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEtiContenedor.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEtiContenedor.Location = New System.Drawing.Point(0, 25)
        Me.btnEtiContenedor.Name = "btnEtiContenedor"
        Me.btnEtiContenedor.Size = New System.Drawing.Size(200, 25)
        Me.btnEtiContenedor.TabIndex = 14
        Me.btnEtiContenedor.Text = "Etiquetas Contenedor"
        Me.btnEtiContenedor.UseVisualStyleBackColor = True
        '
        'btnEtiqueta
        '
        Me.btnEtiqueta.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEtiqueta.FlatAppearance.BorderSize = 0
        Me.btnEtiqueta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnEtiqueta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEtiqueta.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEtiqueta.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEtiqueta.Location = New System.Drawing.Point(0, 0)
        Me.btnEtiqueta.Name = "btnEtiqueta"
        Me.btnEtiqueta.Size = New System.Drawing.Size(200, 25)
        Me.btnEtiqueta.TabIndex = 12
        Me.btnEtiqueta.Text = "Etiquetado"
        Me.btnEtiqueta.UseVisualStyleBackColor = True
        '
        'btnUltFecha
        '
        Me.btnUltFecha.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnUltFecha.FlatAppearance.BorderSize = 0
        Me.btnUltFecha.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnUltFecha.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUltFecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUltFecha.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUltFecha.Location = New System.Drawing.Point(0, 50)
        Me.btnUltFecha.Name = "btnUltFecha"
        Me.btnUltFecha.Size = New System.Drawing.Size(200, 25)
        Me.btnUltFecha.TabIndex = 20
        Me.btnUltFecha.Text = "Ult. Compra y Venta"
        Me.btnUltFecha.UseVisualStyleBackColor = True
        '
        'MenuVertical
        '
        Me.MenuVertical.AutoScroll = True
        Me.MenuVertical.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.MenuVertical.Controls.Add(Me.panelReportes)
        Me.MenuVertical.Controls.Add(Me.btnReportes)
        Me.MenuVertical.Controls.Add(Me.btnSalir)
        Me.MenuVertical.Controls.Add(Me.panelEtiquetas)
        Me.MenuVertical.Controls.Add(Me.btnEtiquetas)
        Me.MenuVertical.Controls.Add(Me.btnAnulados)
        Me.MenuVertical.Controls.Add(Me.btnPedidos)
        Me.MenuVertical.Controls.Add(Me.btnMovimientos)
        Me.MenuVertical.Controls.Add(Me.panelArticulos)
        Me.MenuVertical.Controls.Add(Me.btnGArticulos)
        Me.MenuVertical.Controls.Add(Me.panelLogo)
        Me.MenuVertical.Dock = System.Windows.Forms.DockStyle.Left
        Me.MenuVertical.Location = New System.Drawing.Point(0, 35)
        Me.MenuVertical.Name = "MenuVertical"
        Me.MenuVertical.Size = New System.Drawing.Size(200, 715)
        Me.MenuVertical.TabIndex = 1
        '
        'panelEtiquetas
        '
        Me.panelEtiquetas.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.panelEtiquetas.Controls.Add(Me.btnEtiquetasDes)
        Me.panelEtiquetas.Controls.Add(Me.btnUltFecha)
        Me.panelEtiquetas.Controls.Add(Me.btnEtiContenedor)
        Me.panelEtiquetas.Controls.Add(Me.btnEtiqueta)
        Me.panelEtiquetas.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelEtiquetas.Location = New System.Drawing.Point(0, 423)
        Me.panelEtiquetas.Name = "panelEtiquetas"
        Me.panelEtiquetas.Size = New System.Drawing.Size(200, 107)
        Me.panelEtiquetas.TabIndex = 11
        Me.panelEtiquetas.Visible = False
        '
        'btnEtiquetasDes
        '
        Me.btnEtiquetasDes.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEtiquetasDes.FlatAppearance.BorderSize = 0
        Me.btnEtiquetasDes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnEtiquetasDes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEtiquetasDes.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEtiquetasDes.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEtiquetasDes.Location = New System.Drawing.Point(0, 75)
        Me.btnEtiquetasDes.Name = "btnEtiquetasDes"
        Me.btnEtiquetasDes.Size = New System.Drawing.Size(200, 25)
        Me.btnEtiquetasDes.TabIndex = 21
        Me.btnEtiquetasDes.Text = "Etiqueta Descuentos"
        Me.btnEtiquetasDes.UseVisualStyleBackColor = True
        '
        'panelArticulos
        '
        Me.panelArticulos.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.panelArticulos.Controls.Add(Me.btnUbicaciones)
        Me.panelArticulos.Controls.Add(Me.btnArticulos)
        Me.panelArticulos.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelArticulos.Location = New System.Drawing.Point(0, 192)
        Me.panelArticulos.Name = "panelArticulos"
        Me.panelArticulos.Size = New System.Drawing.Size(200, 59)
        Me.panelArticulos.TabIndex = 22
        '
        'btnUbicaciones
        '
        Me.btnUbicaciones.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnUbicaciones.FlatAppearance.BorderSize = 0
        Me.btnUbicaciones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnUbicaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbicaciones.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUbicaciones.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUbicaciones.Location = New System.Drawing.Point(0, 25)
        Me.btnUbicaciones.Name = "btnUbicaciones"
        Me.btnUbicaciones.Size = New System.Drawing.Size(200, 25)
        Me.btnUbicaciones.TabIndex = 22
        Me.btnUbicaciones.Text = "Ubicaciones"
        Me.btnUbicaciones.UseVisualStyleBackColor = True
        '
        'btnArticulos
        '
        Me.btnArticulos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnArticulos.FlatAppearance.BorderSize = 0
        Me.btnArticulos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnArticulos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArticulos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArticulos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnArticulos.Location = New System.Drawing.Point(0, 0)
        Me.btnArticulos.Name = "btnArticulos"
        Me.btnArticulos.Size = New System.Drawing.Size(200, 25)
        Me.btnArticulos.TabIndex = 21
        Me.btnArticulos.Text = "Articulos"
        Me.btnArticulos.UseVisualStyleBackColor = True
        '
        'panelLogo
        '
        Me.panelLogo.Controls.Add(Me.btnMenu)
        Me.panelLogo.Controls.Add(Me.PictureBox1)
        Me.panelLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelLogo.Location = New System.Drawing.Point(0, 0)
        Me.panelLogo.Name = "panelLogo"
        Me.panelLogo.Size = New System.Drawing.Size(200, 149)
        Me.panelLogo.TabIndex = 13
        '
        'BarraTitulo
        '
        Me.BarraTitulo.BackColor = System.Drawing.Color.MediumVioletRed
        Me.BarraTitulo.Controls.Add(Me.btnmaximizarFe)
        Me.BarraTitulo.Controls.Add(Me.btnRestaurarFe)
        Me.BarraTitulo.Controls.Add(Me.btnMinimizarFe)
        Me.BarraTitulo.Controls.Add(Me.btnCerraFe)
        Me.BarraTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.BarraTitulo.Location = New System.Drawing.Point(0, 0)
        Me.BarraTitulo.Name = "BarraTitulo"
        Me.BarraTitulo.Size = New System.Drawing.Size(1000, 35)
        Me.BarraTitulo.TabIndex = 0
        '
        'tmOcultarMenu
        '
        '
        'tmMostrarMenu
        '
        '
        'Contenedor
        '
        Me.Contenedor.BackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Contenedor.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.Logo_Importadora_Mi_Fe
        Me.Contenedor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Contenedor.Controls.Add(Me.btnAparecer)
        Me.Contenedor.Controls.Add(Me.btnOcultar)
        Me.Contenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Contenedor.Location = New System.Drawing.Point(200, 35)
        Me.Contenedor.Name = "Contenedor"
        Me.Contenedor.Size = New System.Drawing.Size(800, 715)
        Me.Contenedor.TabIndex = 2
        '
        'btnAparecer
        '
        Me.btnAparecer.BackColor = System.Drawing.Color.Transparent
        Me.btnAparecer.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.flecha
        Me.btnAparecer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnAparecer.Location = New System.Drawing.Point(0, 0)
        Me.btnAparecer.Name = "btnAparecer"
        Me.btnAparecer.Size = New System.Drawing.Size(53, 50)
        Me.btnAparecer.TabIndex = 15
        Me.btnAparecer.TabStop = False
        Me.btnAparecer.Visible = False
        '
        'btnOcultar
        '
        Me.btnOcultar.BackColor = System.Drawing.Color.Transparent
        Me.btnOcultar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.atras
        Me.btnOcultar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnOcultar.Location = New System.Drawing.Point(0, 0)
        Me.btnOcultar.Name = "btnOcultar"
        Me.btnOcultar.Size = New System.Drawing.Size(53, 50)
        Me.btnOcultar.TabIndex = 16
        Me.btnOcultar.TabStop = False
        Me.btnOcultar.Tag = ""
        Me.btnOcultar.Visible = False
        '
        'btnSalir
        '
        Me.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSalir.Image = Global.ArticulosVentas2020.My.Resources.Resources.salir1
        Me.btnSalir.Location = New System.Drawing.Point(0, 605)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(77, 80)
        Me.btnSalir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnSalir.TabIndex = 12
        Me.btnSalir.TabStop = False
        '
        'btnEtiquetas
        '
        Me.btnEtiquetas.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEtiquetas.FlatAppearance.BorderSize = 0
        Me.btnEtiquetas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnEtiquetas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEtiquetas.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEtiquetas.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEtiquetas.Image = Global.ArticulosVentas2020.My.Resources.Resources.esc_2
        Me.btnEtiquetas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEtiquetas.Location = New System.Drawing.Point(0, 380)
        Me.btnEtiquetas.Name = "btnEtiquetas"
        Me.btnEtiquetas.Size = New System.Drawing.Size(200, 43)
        Me.btnEtiquetas.TabIndex = 5
        Me.btnEtiquetas.Text = "Etiquetas"
        Me.btnEtiquetas.UseVisualStyleBackColor = True
        '
        'btnAnulados
        '
        Me.btnAnulados.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnAnulados.FlatAppearance.BorderSize = 0
        Me.btnAnulados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnAnulados.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAnulados.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAnulados.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnAnulados.Image = Global.ArticulosVentas2020.My.Resources.Resources.recha
        Me.btnAnulados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAnulados.Location = New System.Drawing.Point(0, 337)
        Me.btnAnulados.Name = "btnAnulados"
        Me.btnAnulados.Size = New System.Drawing.Size(200, 43)
        Me.btnAnulados.TabIndex = 4
        Me.btnAnulados.Text = "Anulados"
        Me.btnAnulados.UseVisualStyleBackColor = True
        '
        'btnPedidos
        '
        Me.btnPedidos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnPedidos.FlatAppearance.BorderSize = 0
        Me.btnPedidos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnPedidos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPedidos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPedidos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPedidos.Image = Global.ArticulosVentas2020.My.Resources.Resources.ped
        Me.btnPedidos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPedidos.Location = New System.Drawing.Point(0, 294)
        Me.btnPedidos.Name = "btnPedidos"
        Me.btnPedidos.Size = New System.Drawing.Size(200, 43)
        Me.btnPedidos.TabIndex = 3
        Me.btnPedidos.Text = "Pedidos"
        Me.btnPedidos.UseVisualStyleBackColor = True
        '
        'btnMovimientos
        '
        Me.btnMovimientos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMovimientos.FlatAppearance.BorderSize = 0
        Me.btnMovimientos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMovimientos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMovimientos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnMovimientos.Image = Global.ArticulosVentas2020.My.Resources.Resources.mov
        Me.btnMovimientos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMovimientos.Location = New System.Drawing.Point(0, 251)
        Me.btnMovimientos.Name = "btnMovimientos"
        Me.btnMovimientos.Size = New System.Drawing.Size(200, 43)
        Me.btnMovimientos.TabIndex = 2
        Me.btnMovimientos.Text = "Movimientos"
        Me.btnMovimientos.UseVisualStyleBackColor = True
        '
        'btnGArticulos
        '
        Me.btnGArticulos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnGArticulos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnGArticulos.FlatAppearance.BorderSize = 0
        Me.btnGArticulos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnGArticulos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGArticulos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGArticulos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnGArticulos.Image = Global.ArticulosVentas2020.My.Resources.Resources.pro1
        Me.btnGArticulos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnGArticulos.Location = New System.Drawing.Point(0, 149)
        Me.btnGArticulos.Name = "btnGArticulos"
        Me.btnGArticulos.Size = New System.Drawing.Size(200, 43)
        Me.btnGArticulos.TabIndex = 1
        Me.btnGArticulos.Text = "Gestión Articulos"
        Me.btnGArticulos.UseVisualStyleBackColor = True
        '
        'btnMenu
        '
        Me.btnMenu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMenu.Image = Global.ArticulosVentas2020.My.Resources.Resources.Mobile_Menu_Icon
        Me.btnMenu.Location = New System.Drawing.Point(151, 1)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(47, 39)
        Me.btnMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnMenu.TabIndex = 17
        Me.btnMenu.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ArticulosVentas2020.My.Resources.Resources.LOGO_fe_blanco
        Me.PictureBox1.Location = New System.Drawing.Point(0, 10)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(180, 132)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 13
        Me.PictureBox1.TabStop = False
        '
        'btnmaximizarFe
        '
        Me.btnmaximizarFe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnmaximizarFe.Image = CType(resources.GetObject("btnmaximizarFe.Image"), System.Drawing.Image)
        Me.btnmaximizarFe.Location = New System.Drawing.Point(920, 3)
        Me.btnmaximizarFe.Name = "btnmaximizarFe"
        Me.btnmaximizarFe.Size = New System.Drawing.Size(31, 29)
        Me.btnmaximizarFe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnmaximizarFe.TabIndex = 7
        Me.btnmaximizarFe.TabStop = False
        '
        'btnRestaurarFe
        '
        Me.btnRestaurarFe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRestaurarFe.Image = CType(resources.GetObject("btnRestaurarFe.Image"), System.Drawing.Image)
        Me.btnRestaurarFe.Location = New System.Drawing.Point(920, 3)
        Me.btnRestaurarFe.Name = "btnRestaurarFe"
        Me.btnRestaurarFe.Size = New System.Drawing.Size(31, 29)
        Me.btnRestaurarFe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnRestaurarFe.TabIndex = 6
        Me.btnRestaurarFe.TabStop = False
        Me.btnRestaurarFe.Visible = False
        '
        'btnMinimizarFe
        '
        Me.btnMinimizarFe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMinimizarFe.Image = CType(resources.GetObject("btnMinimizarFe.Image"), System.Drawing.Image)
        Me.btnMinimizarFe.Location = New System.Drawing.Point(883, 3)
        Me.btnMinimizarFe.Name = "btnMinimizarFe"
        Me.btnMinimizarFe.Size = New System.Drawing.Size(31, 29)
        Me.btnMinimizarFe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnMinimizarFe.TabIndex = 5
        Me.btnMinimizarFe.TabStop = False
        '
        'btnCerraFe
        '
        Me.btnCerraFe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCerraFe.Image = CType(resources.GetObject("btnCerraFe.Image"), System.Drawing.Image)
        Me.btnCerraFe.Location = New System.Drawing.Point(957, 3)
        Me.btnCerraFe.Name = "btnCerraFe"
        Me.btnCerraFe.Size = New System.Drawing.Size(31, 29)
        Me.btnCerraFe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnCerraFe.TabIndex = 4
        Me.btnCerraFe.TabStop = False
        '
        'btnReportes
        '
        Me.btnReportes.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnReportes.FlatAppearance.BorderSize = 0
        Me.btnReportes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReportes.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReportes.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnReportes.Image = Global.ArticulosVentas2020.My.Resources.Resources.grafico_de_barras
        Me.btnReportes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReportes.Location = New System.Drawing.Point(0, 530)
        Me.btnReportes.Name = "btnReportes"
        Me.btnReportes.Size = New System.Drawing.Size(200, 43)
        Me.btnReportes.TabIndex = 23
        Me.btnReportes.Text = "Reportes"
        Me.btnReportes.UseVisualStyleBackColor = True
        '
        'panelReportes
        '
        Me.panelReportes.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.panelReportes.Controls.Add(Me.Button2)
        Me.panelReportes.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelReportes.Location = New System.Drawing.Point(0, 573)
        Me.panelReportes.Name = "panelReportes"
        Me.panelReportes.Size = New System.Drawing.Size(200, 30)
        Me.panelReportes.TabIndex = 24
        '
        'Button2
        '
        Me.Button2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumVioletRed
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button2.Location = New System.Drawing.Point(0, 0)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(200, 25)
        Me.Button2.TabIndex = 21
        Me.Button2.Text = "Reporte Tranferencias"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'InicioMiFe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 750)
        Me.Controls.Add(Me.Contenedor)
        Me.Controls.Add(Me.MenuVertical)
        Me.Controls.Add(Me.BarraTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "InicioMiFe"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "InicioMiFe"
        Me.MenuVertical.ResumeLayout(False)
        Me.panelEtiquetas.ResumeLayout(False)
        Me.panelArticulos.ResumeLayout(False)
        Me.panelLogo.ResumeLayout(False)
        Me.BarraTitulo.ResumeLayout(False)
        Me.Contenedor.ResumeLayout(False)
        CType(Me.btnAparecer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOcultar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSalir, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnMenu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnmaximizarFe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnRestaurarFe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnMinimizarFe, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCerraFe, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelReportes.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnSalir As PictureBox
    Friend WithEvents btnEtiContenedor As Button
    Friend WithEvents btnEtiqueta As Button
    Friend WithEvents btnEtiquetas As Button
    Friend WithEvents btnAnulados As Button
    Friend WithEvents btnPedidos As Button
    Friend WithEvents btnMovimientos As Button
    Friend WithEvents btnGArticulos As Button
    Friend WithEvents btnUltFecha As Button
    Friend WithEvents MenuVertical As Panel
    Friend WithEvents panelEtiquetas As Panel
    Friend WithEvents Contenedor As Panel
    Friend WithEvents btnCerraFe As PictureBox
    Friend WithEvents btnMinimizarFe As PictureBox
    Friend WithEvents btnRestaurarFe As PictureBox
    Friend WithEvents btnmaximizarFe As PictureBox
    Friend WithEvents BarraTitulo As Panel
    Friend WithEvents btnAparecer As PictureBox
    Friend WithEvents btnOcultar As PictureBox
    Friend WithEvents panelArticulos As Panel
    Friend WithEvents btnArticulos As Button
    Friend WithEvents panelLogo As Panel
    Friend WithEvents btnUbicaciones As Button
    Friend WithEvents btnMenu As PictureBox
    Friend WithEvents tmOcultarMenu As Timer
    Friend WithEvents tmMostrarMenu As Timer
    Friend WithEvents btnEtiquetasDes As Button
    Friend WithEvents btnReportes As Button
    Friend WithEvents panelReportes As Panel
    Friend WithEvents Button2 As Button
End Class
