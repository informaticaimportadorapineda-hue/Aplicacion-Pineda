<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Facturacion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.GroupControles = New System.Windows.Forms.GroupBox()
        Me.BtnImprimir = New System.Windows.Forms.Button()
        Me.BtnLimpiar = New System.Windows.Forms.Button()
        Me.BtnAgregar = New System.Windows.Forms.Button()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.BtnEliminar = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DGridDetalle = New System.Windows.Forms.DataGridView()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dtFecha = New System.Windows.Forms.DateTimePicker()
        Me.txtTipoP = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.txtGiro = New System.Windows.Forms.TextBox()
        Me.txtNrc = New System.Windows.Forms.TextBox()
        Me.txtNit = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.txtCodCli = New System.Windows.Forms.TextBox()
        Me.txtDoc = New System.Windows.Forms.TextBox()
        Me.txtDocEntry = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GroupTotales = New System.Windows.Forms.GroupBox()
        Me.txtCantidadLetras = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.txtRetencion = New System.Windows.Forms.TextBox()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.txtIva = New System.Windows.Forms.TextBox()
        Me.txtAntesDesc = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupControles.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DGridDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupTotales.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControles
        '
        Me.GroupControles.Controls.Add(Me.BtnImprimir)
        Me.GroupControles.Controls.Add(Me.BtnLimpiar)
        Me.GroupControles.Controls.Add(Me.BtnAgregar)
        Me.GroupControles.Controls.Add(Me.BtnBuscar)
        Me.GroupControles.Controls.Add(Me.BtnEliminar)
        Me.GroupControles.Location = New System.Drawing.Point(251, 12)
        Me.GroupControles.Name = "GroupControles"
        Me.GroupControles.Size = New System.Drawing.Size(478, 100)
        Me.GroupControles.TabIndex = 0
        Me.GroupControles.TabStop = False
        Me.GroupControles.Text = "CONTROLES"
        '
        'BtnImprimir
        '
        Me.BtnImprimir.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.documento
        Me.BtnImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnImprimir.Location = New System.Drawing.Point(358, 19)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.Size = New System.Drawing.Size(60, 60)
        Me.BtnImprimir.TabIndex = 4
        Me.ToolTip1.SetToolTip(Me.BtnImprimir, "Imprimir")
        Me.BtnImprimir.UseVisualStyleBackColor = True
        '
        'BtnLimpiar
        '
        Me.BtnLimpiar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.cepillar
        Me.BtnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnLimpiar.Location = New System.Drawing.Point(278, 19)
        Me.BtnLimpiar.Name = "BtnLimpiar"
        Me.BtnLimpiar.Size = New System.Drawing.Size(60, 60)
        Me.BtnLimpiar.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.BtnLimpiar, "Limpiar")
        Me.BtnLimpiar.UseVisualStyleBackColor = True
        '
        'BtnAgregar
        '
        Me.BtnAgregar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.expediente
        Me.BtnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnAgregar.Location = New System.Drawing.Point(123, 19)
        Me.BtnAgregar.Name = "BtnAgregar"
        Me.BtnAgregar.Size = New System.Drawing.Size(60, 60)
        Me.BtnAgregar.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.BtnAgregar, "Agregar")
        Me.BtnAgregar.UseVisualStyleBackColor = True
        '
        'BtnBuscar
        '
        Me.BtnBuscar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.lupa
        Me.BtnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnBuscar.Location = New System.Drawing.Point(47, 19)
        Me.BtnBuscar.Name = "BtnBuscar"
        Me.BtnBuscar.Size = New System.Drawing.Size(60, 60)
        Me.BtnBuscar.TabIndex = 0
        Me.ToolTip1.SetToolTip(Me.BtnBuscar, "Buscar")
        Me.BtnBuscar.UseVisualStyleBackColor = True
        '
        'BtnEliminar
        '
        Me.BtnEliminar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.borrar_archivo
        Me.BtnEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.BtnEliminar.Location = New System.Drawing.Point(201, 19)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Size = New System.Drawing.Size(60, 60)
        Me.BtnEliminar.TabIndex = 2
        Me.ToolTip1.SetToolTip(Me.BtnEliminar, "Eliminar")
        Me.BtnEliminar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(70, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "DOCENTRY"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(70, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(128, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "NUMERO DOCUMENTO"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(70, 90)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "FECHA"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DGridDetalle)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 353)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(960, 316)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DETALLE"
        '
        'DGridDetalle
        '
        Me.DGridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGridDetalle.Location = New System.Drawing.Point(6, 30)
        Me.DGridDetalle.Name = "DGridDetalle"
        Me.DGridDetalle.Size = New System.Drawing.Size(948, 265)
        Me.DGridDetalle.TabIndex = 25
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dtFecha)
        Me.GroupBox2.Controls.Add(Me.txtTipoP)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.txtDireccion)
        Me.GroupBox2.Controls.Add(Me.txtGiro)
        Me.GroupBox2.Controls.Add(Me.txtNrc)
        Me.GroupBox2.Controls.Add(Me.txtNit)
        Me.GroupBox2.Controls.Add(Me.txtNombre)
        Me.GroupBox2.Controls.Add(Me.txtCodCli)
        Me.GroupBox2.Controls.Add(Me.txtDoc)
        Me.GroupBox2.Controls.Add(Me.txtDocEntry)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 128)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(960, 223)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ENCABEZADO"
        '
        'dtFecha
        '
        Me.dtFecha.Enabled = False
        Me.dtFecha.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtFecha.Location = New System.Drawing.Point(207, 87)
        Me.dtFecha.Name = "dtFecha"
        Me.dtFecha.Size = New System.Drawing.Size(104, 20)
        Me.dtFecha.TabIndex = 25
        '
        'txtTipoP
        '
        Me.txtTipoP.Location = New System.Drawing.Point(207, 177)
        Me.txtTipoP.Name = "txtTipoP"
        Me.txtTipoP.ReadOnly = True
        Me.txtTipoP.Size = New System.Drawing.Size(104, 20)
        Me.txtTipoP.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(70, 180)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(65, 13)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "TIPO PAGO"
        '
        'txtDireccion
        '
        Me.txtDireccion.Location = New System.Drawing.Point(580, 148)
        Me.txtDireccion.Multiline = True
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.ReadOnly = True
        Me.txtDireccion.Size = New System.Drawing.Size(309, 45)
        Me.txtDireccion.TabIndex = 18
        '
        'txtGiro
        '
        Me.txtGiro.Location = New System.Drawing.Point(580, 87)
        Me.txtGiro.Multiline = True
        Me.txtGiro.Name = "txtGiro"
        Me.txtGiro.ReadOnly = True
        Me.txtGiro.Size = New System.Drawing.Size(309, 45)
        Me.txtGiro.TabIndex = 17
        '
        'txtNrc
        '
        Me.txtNrc.Location = New System.Drawing.Point(580, 59)
        Me.txtNrc.Name = "txtNrc"
        Me.txtNrc.ReadOnly = True
        Me.txtNrc.Size = New System.Drawing.Size(150, 20)
        Me.txtNrc.TabIndex = 16
        '
        'txtNit
        '
        Me.txtNit.Location = New System.Drawing.Point(580, 29)
        Me.txtNit.Name = "txtNit"
        Me.txtNit.ReadOnly = True
        Me.txtNit.Size = New System.Drawing.Size(150, 20)
        Me.txtNit.TabIndex = 15
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(207, 148)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.ReadOnly = True
        Me.txtNombre.Size = New System.Drawing.Size(248, 20)
        Me.txtNombre.TabIndex = 14
        '
        'txtCodCli
        '
        Me.txtCodCli.Location = New System.Drawing.Point(207, 116)
        Me.txtCodCli.Name = "txtCodCli"
        Me.txtCodCli.ReadOnly = True
        Me.txtCodCli.Size = New System.Drawing.Size(104, 20)
        Me.txtCodCli.TabIndex = 13
        '
        'txtDoc
        '
        Me.txtDoc.Location = New System.Drawing.Point(207, 29)
        Me.txtDoc.Name = "txtDoc"
        Me.txtDoc.Size = New System.Drawing.Size(104, 20)
        Me.txtDoc.TabIndex = 11
        '
        'txtDocEntry
        '
        Me.txtDocEntry.Location = New System.Drawing.Point(207, 59)
        Me.txtDocEntry.Name = "txtDocEntry"
        Me.txtDocEntry.ReadOnly = True
        Me.txtDocEntry.Size = New System.Drawing.Size(104, 20)
        Me.txtDocEntry.TabIndex = 10
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(504, 151)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(66, 13)
        Me.Label9.TabIndex = 9
        Me.Label9.Text = "DIRECCIÓN"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(504, 90)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(34, 13)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "GIRO"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(504, 62)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(30, 13)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "NRC"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(504, 32)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(25, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "NIT"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(70, 151)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(54, 13)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "NOMBRE"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(70, 119)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "COD. CLIENTE"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(70, 19)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(151, 13)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "TOTAL ANTES DESCUENTO"
        '
        'GroupTotales
        '
        Me.GroupTotales.Controls.Add(Me.txtCantidadLetras)
        Me.GroupTotales.Controls.Add(Me.Label18)
        Me.GroupTotales.Controls.Add(Me.txtTotal)
        Me.GroupTotales.Controls.Add(Me.txtRetencion)
        Me.GroupTotales.Controls.Add(Me.txtSubTotal)
        Me.GroupTotales.Controls.Add(Me.txtIva)
        Me.GroupTotales.Controls.Add(Me.txtAntesDesc)
        Me.GroupTotales.Controls.Add(Me.Label17)
        Me.GroupTotales.Controls.Add(Me.Label16)
        Me.GroupTotales.Controls.Add(Me.Label15)
        Me.GroupTotales.Controls.Add(Me.Label14)
        Me.GroupTotales.Controls.Add(Me.Label13)
        Me.GroupTotales.Location = New System.Drawing.Point(18, 670)
        Me.GroupTotales.Name = "GroupTotales"
        Me.GroupTotales.Size = New System.Drawing.Size(954, 106)
        Me.GroupTotales.TabIndex = 6
        Me.GroupTotales.TabStop = False
        Me.GroupTotales.Text = "TOTALES"
        '
        'txtCantidadLetras
        '
        Me.txtCantidadLetras.Location = New System.Drawing.Point(434, 74)
        Me.txtCantidadLetras.Name = "txtCantidadLetras"
        Me.txtCantidadLetras.ReadOnly = True
        Me.txtCantidadLetras.Size = New System.Drawing.Size(424, 20)
        Me.txtCantidadLetras.TabIndex = 18
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(321, 77)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(107, 13)
        Me.Label18.TabIndex = 17
        Me.Label18.Text = "CANTIDAD LETRAS"
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(434, 44)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(70, 20)
        Me.txtTotal.TabIndex = 16
        '
        'txtRetencion
        '
        Me.txtRetencion.Location = New System.Drawing.Point(434, 16)
        Me.txtRetencion.Name = "txtRetencion"
        Me.txtRetencion.ReadOnly = True
        Me.txtRetencion.Size = New System.Drawing.Size(70, 20)
        Me.txtRetencion.TabIndex = 15
        '
        'txtSubTotal
        '
        Me.txtSubTotal.Location = New System.Drawing.Point(227, 74)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.ReadOnly = True
        Me.txtSubTotal.Size = New System.Drawing.Size(67, 20)
        Me.txtSubTotal.TabIndex = 12
        '
        'txtIva
        '
        Me.txtIva.Location = New System.Drawing.Point(227, 44)
        Me.txtIva.Name = "txtIva"
        Me.txtIva.ReadOnly = True
        Me.txtIva.Size = New System.Drawing.Size(67, 20)
        Me.txtIva.TabIndex = 11
        '
        'txtAntesDesc
        '
        Me.txtAntesDesc.Location = New System.Drawing.Point(227, 16)
        Me.txtAntesDesc.Name = "txtAntesDesc"
        Me.txtAntesDesc.ReadOnly = True
        Me.txtAntesDesc.Size = New System.Drawing.Size(67, 20)
        Me.txtAntesDesc.TabIndex = 7
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(321, 49)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(42, 13)
        Me.Label17.TabIndex = 10
        Me.Label17.Text = "TOTAL"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(321, 19)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(70, 13)
        Me.Label16.TabIndex = 9
        Me.Label16.Text = "RETENCION"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(70, 77)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(64, 13)
        Me.Label15.TabIndex = 8
        Me.Label15.Text = "SUBTOTAL"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(70, 47)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(24, 13)
        Me.Label14.TabIndex = 7
        Me.Label14.Text = "IVA"
        '
        'Facturacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 788)
        Me.Controls.Add(Me.GroupTotales)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupControles)
        Me.Name = "Facturacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FACTURACION"
        Me.GroupControles.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.DGridDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupTotales.ResumeLayout(False)
        Me.GroupTotales.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupControles As GroupBox
    Friend WithEvents BtnBuscar As Button
    Friend WithEvents BtnLimpiar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnAgregar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtDocEntry As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtCodCli As TextBox
    Friend WithEvents txtDoc As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtGiro As TextBox
    Friend WithEvents txtNrc As TextBox
    Friend WithEvents txtNit As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtCodCliOrigen As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtTipoP As TextBox
    Friend WithEvents txtNombreOrigen As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents DGridDetalle As DataGridView
    Friend WithEvents GroupTotales As GroupBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtAntesDesc As TextBox
    Friend WithEvents txtSubTotal As TextBox
    Friend WithEvents txtIva As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtRetencion As TextBox
    Friend WithEvents BtnImprimir As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents dtFecha As DateTimePicker
    Friend WithEvents txtCantidadLetras As TextBox
    Friend WithEvents Label18 As Label
End Class
