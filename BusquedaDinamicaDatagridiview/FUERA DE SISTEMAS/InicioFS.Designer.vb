<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InicioFS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InicioFS))
        Me.MenuVertical = New System.Windows.Forms.Panel()
        Me.btnSalir = New System.Windows.Forms.PictureBox()
        Me.btnEtiquetas = New System.Windows.Forms.Button()
        Me.btnMovimientos = New System.Windows.Forms.Button()
        Me.panelArticulos = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnArticulos = New System.Windows.Forms.Button()
        Me.btnGArticulos = New System.Windows.Forms.Button()
        Me.panelLogo = New System.Windows.Forms.Panel()
        Me.btnMenu = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.BarraTitulo = New System.Windows.Forms.Panel()
        Me.btnRestaurar = New System.Windows.Forms.PictureBox()
        Me.btnMinimizar = New System.Windows.Forms.PictureBox()
        Me.btnMaximizar = New System.Windows.Forms.PictureBox()
        Me.btnCerrar = New System.Windows.Forms.PictureBox()
        Me.Contenedor = New System.Windows.Forms.Panel()
        Me.btnAparecer = New System.Windows.Forms.PictureBox()
        Me.btnOcultar = New System.Windows.Forms.PictureBox()
        Me.tmOcultarMenu = New System.Windows.Forms.Timer(Me.components)
        Me.tmMostrarMenu = New System.Windows.Forms.Timer(Me.components)
        Me.MenuVertical.SuspendLayout()
        CType(Me.btnSalir, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelArticulos.SuspendLayout()
        Me.panelLogo.SuspendLayout()
        CType(Me.btnMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BarraTitulo.SuspendLayout()
        CType(Me.btnRestaurar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnMinimizar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnMaximizar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCerrar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Contenedor.SuspendLayout()
        CType(Me.btnAparecer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOcultar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuVertical
        '
        Me.MenuVertical.AutoScroll = True
        Me.MenuVertical.BackColor = System.Drawing.Color.FromArgb(CType(CType(26, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.MenuVertical.Controls.Add(Me.btnSalir)
        Me.MenuVertical.Controls.Add(Me.btnEtiquetas)
        Me.MenuVertical.Controls.Add(Me.btnMovimientos)
        Me.MenuVertical.Controls.Add(Me.panelArticulos)
        Me.MenuVertical.Controls.Add(Me.btnGArticulos)
        Me.MenuVertical.Controls.Add(Me.panelLogo)
        Me.MenuVertical.Dock = System.Windows.Forms.DockStyle.Left
        Me.MenuVertical.Location = New System.Drawing.Point(0, 35)
        Me.MenuVertical.Name = "MenuVertical"
        Me.MenuVertical.Size = New System.Drawing.Size(200, 685)
        Me.MenuVertical.TabIndex = 4
        '
        'btnSalir
        '
        Me.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSalir.Image = Global.ArticulosVentas2020.My.Resources.Resources.salirfs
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
        Me.btnEtiquetas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal
        Me.btnEtiquetas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEtiquetas.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEtiquetas.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnEtiquetas.Image = Global.ArticulosVentas2020.My.Resources.Resources.esc_2
        Me.btnEtiquetas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEtiquetas.Location = New System.Drawing.Point(0, 293)
        Me.btnEtiquetas.Name = "btnEtiquetas"
        Me.btnEtiquetas.Size = New System.Drawing.Size(200, 43)
        Me.btnEtiquetas.TabIndex = 5
        Me.btnEtiquetas.Text = "Etiquetas"
        Me.btnEtiquetas.UseVisualStyleBackColor = True
        '
        'btnMovimientos
        '
        Me.btnMovimientos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMovimientos.FlatAppearance.BorderSize = 0
        Me.btnMovimientos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal
        Me.btnMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMovimientos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMovimientos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnMovimientos.Image = Global.ArticulosVentas2020.My.Resources.Resources.mov
        Me.btnMovimientos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMovimientos.Location = New System.Drawing.Point(0, 250)
        Me.btnMovimientos.Name = "btnMovimientos"
        Me.btnMovimientos.Size = New System.Drawing.Size(200, 43)
        Me.btnMovimientos.TabIndex = 2
        Me.btnMovimientos.Text = "Movimientos"
        Me.btnMovimientos.UseVisualStyleBackColor = True
        '
        'panelArticulos
        '
        Me.panelArticulos.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.panelArticulos.Controls.Add(Me.Button1)
        Me.panelArticulos.Controls.Add(Me.btnArticulos)
        Me.panelArticulos.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelArticulos.Location = New System.Drawing.Point(0, 192)
        Me.panelArticulos.Name = "panelArticulos"
        Me.panelArticulos.Size = New System.Drawing.Size(200, 58)
        Me.panelArticulos.TabIndex = 14
        '
        'Button1
        '
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(0, 30)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(200, 25)
        Me.Button1.TabIndex = 16
        Me.Button1.Text = "Ubicaciones"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnArticulos
        '
        Me.btnArticulos.FlatAppearance.BorderSize = 0
        Me.btnArticulos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal
        Me.btnArticulos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArticulos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArticulos.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnArticulos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnArticulos.Location = New System.Drawing.Point(0, 0)
        Me.btnArticulos.Name = "btnArticulos"
        Me.btnArticulos.Size = New System.Drawing.Size(200, 25)
        Me.btnArticulos.TabIndex = 15
        Me.btnArticulos.Text = "Articulos"
        Me.btnArticulos.UseVisualStyleBackColor = True
        '
        'btnGArticulos
        '
        Me.btnGArticulos.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnGArticulos.FlatAppearance.BorderSize = 0
        Me.btnGArticulos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Teal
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
        'btnMenu
        '
        Me.btnMenu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMenu.Image = Global.ArticulosVentas2020.My.Resources.Resources.Mobile_Menu_Icon
        Me.btnMenu.Location = New System.Drawing.Point(153, 0)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(47, 39)
        Me.btnMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnMenu.TabIndex = 18
        Me.btnMenu.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ArticulosVentas2020.My.Resources.Resources.Logo_FS11
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(168, 146)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 13
        Me.PictureBox1.TabStop = False
        '
        'BarraTitulo
        '
        Me.BarraTitulo.BackColor = System.Drawing.Color.Teal
        Me.BarraTitulo.Controls.Add(Me.btnRestaurar)
        Me.BarraTitulo.Controls.Add(Me.btnMinimizar)
        Me.BarraTitulo.Controls.Add(Me.btnMaximizar)
        Me.BarraTitulo.Controls.Add(Me.btnCerrar)
        Me.BarraTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.BarraTitulo.Location = New System.Drawing.Point(0, 0)
        Me.BarraTitulo.Name = "BarraTitulo"
        Me.BarraTitulo.Size = New System.Drawing.Size(1000, 35)
        Me.BarraTitulo.TabIndex = 3
        '
        'btnRestaurar
        '
        Me.btnRestaurar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRestaurar.Image = CType(resources.GetObject("btnRestaurar.Image"), System.Drawing.Image)
        Me.btnRestaurar.Location = New System.Drawing.Point(920, 3)
        Me.btnRestaurar.Name = "btnRestaurar"
        Me.btnRestaurar.Size = New System.Drawing.Size(31, 29)
        Me.btnRestaurar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnRestaurar.TabIndex = 3
        Me.btnRestaurar.TabStop = False
        Me.btnRestaurar.Visible = False
        '
        'btnMinimizar
        '
        Me.btnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMinimizar.Image = CType(resources.GetObject("btnMinimizar.Image"), System.Drawing.Image)
        Me.btnMinimizar.Location = New System.Drawing.Point(883, 3)
        Me.btnMinimizar.Name = "btnMinimizar"
        Me.btnMinimizar.Size = New System.Drawing.Size(31, 29)
        Me.btnMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnMinimizar.TabIndex = 2
        Me.btnMinimizar.TabStop = False
        '
        'btnMaximizar
        '
        Me.btnMaximizar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMaximizar.Image = CType(resources.GetObject("btnMaximizar.Image"), System.Drawing.Image)
        Me.btnMaximizar.Location = New System.Drawing.Point(920, 3)
        Me.btnMaximizar.Name = "btnMaximizar"
        Me.btnMaximizar.Size = New System.Drawing.Size(31, 29)
        Me.btnMaximizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnMaximizar.TabIndex = 1
        Me.btnMaximizar.TabStop = False
        '
        'btnCerrar
        '
        Me.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCerrar.Image = CType(resources.GetObject("btnCerrar.Image"), System.Drawing.Image)
        Me.btnCerrar.Location = New System.Drawing.Point(957, 3)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(31, 29)
        Me.btnCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnCerrar.TabIndex = 0
        Me.btnCerrar.TabStop = False
        '
        'Contenedor
        '
        Me.Contenedor.BackColor = System.Drawing.Color.FromArgb(CType(CType(49, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Contenedor.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.Fondo_FS
        Me.Contenedor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Contenedor.Controls.Add(Me.btnAparecer)
        Me.Contenedor.Controls.Add(Me.btnOcultar)
        Me.Contenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Contenedor.Location = New System.Drawing.Point(200, 35)
        Me.Contenedor.Name = "Contenedor"
        Me.Contenedor.Size = New System.Drawing.Size(800, 685)
        Me.Contenedor.TabIndex = 5
        '
        'btnAparecer
        '
        Me.btnAparecer.BackColor = System.Drawing.Color.Transparent
        Me.btnAparecer.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.flecha
        Me.btnAparecer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnAparecer.Location = New System.Drawing.Point(1, 0)
        Me.btnAparecer.Name = "btnAparecer"
        Me.btnAparecer.Size = New System.Drawing.Size(53, 50)
        Me.btnAparecer.TabIndex = 17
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
        Me.btnOcultar.TabIndex = 18
        Me.btnOcultar.TabStop = False
        Me.btnOcultar.Tag = ""
        Me.btnOcultar.Visible = False
        '
        'tmOcultarMenu
        '
        '
        'tmMostrarMenu
        '
        '
        'InicioFS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 720)
        Me.Controls.Add(Me.Contenedor)
        Me.Controls.Add(Me.MenuVertical)
        Me.Controls.Add(Me.BarraTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "InicioFS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "InicioFS"
        Me.MenuVertical.ResumeLayout(False)
        CType(Me.btnSalir, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelArticulos.ResumeLayout(False)
        Me.panelLogo.ResumeLayout(False)
        CType(Me.btnMenu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BarraTitulo.ResumeLayout(False)
        CType(Me.btnRestaurar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnMinimizar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnMaximizar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCerrar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Contenedor.ResumeLayout(False)
        CType(Me.btnAparecer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOcultar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Contenedor As Panel
    Friend WithEvents MenuVertical As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnEtiquetas As Button
    Friend WithEvents btnMovimientos As Button
    Friend WithEvents btnGArticulos As Button
    Friend WithEvents BarraTitulo As Panel
    Friend WithEvents btnRestaurar As PictureBox
    Friend WithEvents btnMinimizar As PictureBox
    Friend WithEvents btnMaximizar As PictureBox
    Friend WithEvents btnCerrar As PictureBox
    Friend WithEvents btnAparecer As PictureBox
    Friend WithEvents btnOcultar As PictureBox
    Friend WithEvents btnSalir As PictureBox
    Friend WithEvents panelArticulos As Panel
    Friend WithEvents btnArticulos As Button
    Friend WithEvents panelLogo As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents btnMenu As PictureBox
    Friend WithEvents tmOcultarMenu As Timer
    Friend WithEvents tmMostrarMenu As Timer
End Class
