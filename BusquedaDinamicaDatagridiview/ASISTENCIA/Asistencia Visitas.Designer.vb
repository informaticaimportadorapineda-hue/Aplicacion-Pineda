<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Asistencia_Visitas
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
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.dvgVisitas = New System.Windows.Forms.DataGridView()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnReporte = New System.Windows.Forms.Button()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.btnCrear = New System.Windows.Forms.Button()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.txtFacturado = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtComentario = New System.Windows.Forms.TextBox()
        Me.cboVentas = New System.Windows.Forms.ComboBox()
        Me.cboEstado = New System.Windows.Forms.ComboBox()
        Me.cboArea = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDoc = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.btnNuevoCli = New System.Windows.Forms.Button()
        Me.btnBuscarCli = New System.Windows.Forms.Button()
        Me.btnCancelarCli = New System.Windows.Forms.Button()
        Me.btnCrearCli = New System.Windows.Forms.Button()
        Me.btnEliminarCli = New System.Windows.Forms.Button()
        Me.btnActualizarCli = New System.Windows.Forms.Button()
        Me.txtNomBuscar = New System.Windows.Forms.TextBox()
        Me.txtDocBuscar = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.dvgClientes = New System.Windows.Forms.DataGridView()
        Me.txtTelefonoCli = New System.Windows.Forms.TextBox()
        Me.txtApeCliente = New System.Windows.Forms.TextBox()
        Me.txtNomCliente = New System.Windows.Forms.TextBox()
        Me.txtDocCliente = New System.Windows.Forms.TextBox()
        Me.txtIdCliente = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        CType(Me.dvgVisitas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dvgClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1100, 689)
        Me.TabControl1.TabIndex = 3
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.dvgVisitas)
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Controls.Add(Me.GroupBox1)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1092, 663)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Visitas"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'dvgVisitas
        '
        Me.dvgVisitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgVisitas.Location = New System.Drawing.Point(22, 244)
        Me.dvgVisitas.Name = "dvgVisitas"
        Me.dvgVisitas.Size = New System.Drawing.Size(1048, 405)
        Me.dvgVisitas.TabIndex = 4
        '
        'GroupBox2
        '
        Me.GroupBox2.Location = New System.Drawing.Point(16, 226)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1060, 434)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "VISITAS"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnReporte)
        Me.GroupBox1.Controls.Add(Me.CheckBox2)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.btnEliminar)
        Me.GroupBox1.Controls.Add(Me.txtTelefono)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.btnCancelar)
        Me.GroupBox1.Controls.Add(Me.btnActualizar)
        Me.GroupBox1.Controls.Add(Me.btnCrear)
        Me.GroupBox1.Controls.Add(Me.btnBuscar)
        Me.GroupBox1.Controls.Add(Me.txtFacturado)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtComentario)
        Me.GroupBox1.Controls.Add(Me.cboVentas)
        Me.GroupBox1.Controls.Add(Me.cboEstado)
        Me.GroupBox1.Controls.Add(Me.cboArea)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtDoc)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtApellido)
        Me.GroupBox1.Controls.Add(Me.txtNombre)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 7)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1060, 203)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "DATOS"
        '
        'btnReporte
        '
        Me.btnReporte.Location = New System.Drawing.Point(853, 25)
        Me.btnReporte.Name = "btnReporte"
        Me.btnReporte.Size = New System.Drawing.Size(75, 23)
        Me.btnReporte.TabIndex = 5
        Me.btnReporte.Text = "Reporte"
        Me.btnReporte.UseVisualStyleBackColor = True
        '
        'CheckBox2
        '
        Me.CheckBox2.AutoSize = True
        Me.CheckBox2.Location = New System.Drawing.Point(336, 25)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(68, 17)
        Me.CheckBox2.TabIndex = 27
        Me.CheckBox2.Text = "No Sabe"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(460, 171)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(33, 13)
        Me.Label10.TabIndex = 26
        Me.Label10.Text = "Hora:"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Enabled = False
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.DateTimePicker1.Location = New System.Drawing.Point(527, 166)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.ShowUpDown = True
        Me.DateTimePicker1.Size = New System.Drawing.Size(103, 20)
        Me.DateTimePicker1.TabIndex = 25
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(763, 142)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(75, 23)
        Me.btnEliminar.TabIndex = 3
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(195, 105)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.ReadOnly = True
        Me.txtTelefono.Size = New System.Drawing.Size(118, 20)
        Me.txtTelefono.TabIndex = 24
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(125, 112)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 13)
        Me.Label9.TabIndex = 23
        Me.Label9.Text = "Telefono:"
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(763, 113)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 23)
        Me.btnCancelar.TabIndex = 22
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'btnActualizar
        '
        Me.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnActualizar.Location = New System.Drawing.Point(763, 84)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(75, 23)
        Me.btnActualizar.TabIndex = 21
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.UseVisualStyleBackColor = True
        '
        'btnCrear
        '
        Me.btnCrear.Location = New System.Drawing.Point(763, 55)
        Me.btnCrear.Name = "btnCrear"
        Me.btnCrear.Size = New System.Drawing.Size(75, 23)
        Me.btnCrear.TabIndex = 20
        Me.btnCrear.Text = "Crear"
        Me.btnCrear.UseVisualStyleBackColor = True
        '
        'btnBuscar
        '
        Me.btnBuscar.Location = New System.Drawing.Point(763, 25)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(75, 23)
        Me.btnBuscar.TabIndex = 19
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = True
        '
        'txtFacturado
        '
        Me.txtFacturado.Location = New System.Drawing.Point(527, 139)
        Me.txtFacturado.Name = "txtFacturado"
        Me.txtFacturado.ReadOnly = True
        Me.txtFacturado.Size = New System.Drawing.Size(206, 20)
        Me.txtFacturado.TabIndex = 18
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(460, 142)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Facturado:"
        '
        'txtComentario
        '
        Me.txtComentario.Location = New System.Drawing.Point(527, 79)
        Me.txtComentario.Multiline = True
        Me.txtComentario.Name = "txtComentario"
        Me.txtComentario.ReadOnly = True
        Me.txtComentario.Size = New System.Drawing.Size(206, 54)
        Me.txtComentario.TabIndex = 16
        '
        'cboVentas
        '
        Me.cboVentas.Enabled = False
        Me.cboVentas.FormattingEnabled = True
        Me.cboVentas.Location = New System.Drawing.Point(527, 52)
        Me.cboVentas.Name = "cboVentas"
        Me.cboVentas.Size = New System.Drawing.Size(206, 21)
        Me.cboVentas.TabIndex = 15
        '
        'cboEstado
        '
        Me.cboEstado.Enabled = False
        Me.cboEstado.FormattingEnabled = True
        Me.cboEstado.Location = New System.Drawing.Point(527, 25)
        Me.cboEstado.Name = "cboEstado"
        Me.cboEstado.Size = New System.Drawing.Size(206, 21)
        Me.cboEstado.TabIndex = 14
        '
        'cboArea
        '
        Me.cboArea.Enabled = False
        Me.cboArea.FormattingEnabled = True
        Me.cboArea.Location = New System.Drawing.Point(195, 138)
        Me.cboArea.Name = "cboArea"
        Me.cboArea.Size = New System.Drawing.Size(181, 21)
        Me.cboArea.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(460, 83)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(63, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Comentario:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(460, 55)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(43, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Ventas:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(460, 28)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Estado:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(125, 141)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Area:"
        '
        'txtDoc
        '
        Me.txtDoc.Location = New System.Drawing.Point(195, 23)
        Me.txtDoc.Name = "txtDoc"
        Me.txtDoc.Size = New System.Drawing.Size(118, 20)
        Me.txtDoc.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(125, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Documento:"
        '
        'txtApellido
        '
        Me.txtApellido.Location = New System.Drawing.Point(195, 78)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.ReadOnly = True
        Me.txtApellido.Size = New System.Drawing.Size(181, 20)
        Me.txtApellido.TabIndex = 3
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(195, 51)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.ReadOnly = True
        Me.txtNombre.Size = New System.Drawing.Size(181, 20)
        Me.txtNombre.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(125, 81)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Apellidos:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(125, 54)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombres:"
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox3)
        Me.TabPage1.Controls.Add(Me.txtNomBuscar)
        Me.TabPage1.Controls.Add(Me.txtDocBuscar)
        Me.TabPage1.Controls.Add(Me.Label17)
        Me.TabPage1.Controls.Add(Me.Label16)
        Me.TabPage1.Controls.Add(Me.dvgClientes)
        Me.TabPage1.Controls.Add(Me.txtTelefonoCli)
        Me.TabPage1.Controls.Add(Me.txtApeCliente)
        Me.TabPage1.Controls.Add(Me.txtNomCliente)
        Me.TabPage1.Controls.Add(Me.txtDocCliente)
        Me.TabPage1.Controls.Add(Me.txtIdCliente)
        Me.TabPage1.Controls.Add(Me.Label15)
        Me.TabPage1.Controls.Add(Me.Label14)
        Me.TabPage1.Controls.Add(Me.Label13)
        Me.TabPage1.Controls.Add(Me.Label12)
        Me.TabPage1.Controls.Add(Me.Label11)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1092, 663)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Clientes"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnNuevoCli)
        Me.GroupBox3.Controls.Add(Me.btnBuscarCli)
        Me.GroupBox3.Controls.Add(Me.btnCancelarCli)
        Me.GroupBox3.Controls.Add(Me.btnCrearCli)
        Me.GroupBox3.Controls.Add(Me.btnEliminarCli)
        Me.GroupBox3.Controls.Add(Me.btnActualizarCli)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(769, 29)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(125, 207)
        Me.GroupBox3.TabIndex = 18
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Controles"
        '
        'btnNuevoCli
        '
        Me.btnNuevoCli.Location = New System.Drawing.Point(20, 56)
        Me.btnNuevoCli.Name = "btnNuevoCli"
        Me.btnNuevoCli.Size = New System.Drawing.Size(86, 29)
        Me.btnNuevoCli.TabIndex = 20
        Me.btnNuevoCli.Text = "Nuevo"
        Me.btnNuevoCli.UseVisualStyleBackColor = True
        '
        'btnBuscarCli
        '
        Me.btnBuscarCli.Location = New System.Drawing.Point(20, 21)
        Me.btnBuscarCli.Name = "btnBuscarCli"
        Me.btnBuscarCli.Size = New System.Drawing.Size(86, 29)
        Me.btnBuscarCli.TabIndex = 19
        Me.btnBuscarCli.Text = "Buscar"
        Me.btnBuscarCli.UseVisualStyleBackColor = True
        '
        'btnCancelarCli
        '
        Me.btnCancelarCli.Enabled = False
        Me.btnCancelarCli.Location = New System.Drawing.Point(20, 165)
        Me.btnCancelarCli.Name = "btnCancelarCli"
        Me.btnCancelarCli.Size = New System.Drawing.Size(86, 30)
        Me.btnCancelarCli.TabIndex = 19
        Me.btnCancelarCli.Text = "Cancelar"
        Me.btnCancelarCli.UseVisualStyleBackColor = True
        '
        'btnCrearCli
        '
        Me.btnCrearCli.Location = New System.Drawing.Point(20, 56)
        Me.btnCrearCli.Name = "btnCrearCli"
        Me.btnCrearCli.Size = New System.Drawing.Size(86, 29)
        Me.btnCrearCli.TabIndex = 15
        Me.btnCrearCli.Text = "Crear"
        Me.btnCrearCli.UseVisualStyleBackColor = True
        '
        'btnEliminarCli
        '
        Me.btnEliminarCli.Enabled = False
        Me.btnEliminarCli.Location = New System.Drawing.Point(20, 127)
        Me.btnEliminarCli.Name = "btnEliminarCli"
        Me.btnEliminarCli.Size = New System.Drawing.Size(86, 32)
        Me.btnEliminarCli.TabIndex = 17
        Me.btnEliminarCli.Text = "Eliminar"
        Me.btnEliminarCli.UseVisualStyleBackColor = True
        '
        'btnActualizarCli
        '
        Me.btnActualizarCli.Enabled = False
        Me.btnActualizarCli.Location = New System.Drawing.Point(20, 91)
        Me.btnActualizarCli.Name = "btnActualizarCli"
        Me.btnActualizarCli.Size = New System.Drawing.Size(86, 30)
        Me.btnActualizarCli.TabIndex = 16
        Me.btnActualizarCli.Text = "Actualizar"
        Me.btnActualizarCli.UseVisualStyleBackColor = True
        '
        'txtNomBuscar
        '
        Me.txtNomBuscar.Location = New System.Drawing.Point(492, 255)
        Me.txtNomBuscar.Name = "txtNomBuscar"
        Me.txtNomBuscar.Size = New System.Drawing.Size(394, 20)
        Me.txtNomBuscar.TabIndex = 14
        '
        'txtDocBuscar
        '
        Me.txtDocBuscar.Location = New System.Drawing.Point(264, 255)
        Me.txtDocBuscar.Name = "txtDocBuscar"
        Me.txtDocBuscar.Size = New System.Drawing.Size(135, 20)
        Me.txtDocBuscar.TabIndex = 13
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(439, 258)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(47, 13)
        Me.Label17.TabIndex = 12
        Me.Label17.Text = "Nombre:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(196, 258)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(65, 13)
        Me.Label16.TabIndex = 11
        Me.Label16.Text = "Documento:"
        '
        'dvgClientes
        '
        Me.dvgClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgClientes.Location = New System.Drawing.Point(158, 278)
        Me.dvgClientes.Name = "dvgClientes"
        Me.dvgClientes.Size = New System.Drawing.Size(765, 376)
        Me.dvgClientes.TabIndex = 10
        '
        'txtTelefonoCli
        '
        Me.txtTelefonoCli.Enabled = False
        Me.txtTelefonoCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTelefonoCli.Location = New System.Drawing.Point(292, 182)
        Me.txtTelefonoCli.Name = "txtTelefonoCli"
        Me.txtTelefonoCli.Size = New System.Drawing.Size(128, 23)
        Me.txtTelefonoCli.TabIndex = 9
        '
        'txtApeCliente
        '
        Me.txtApeCliente.Enabled = False
        Me.txtApeCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtApeCliente.Location = New System.Drawing.Point(292, 144)
        Me.txtApeCliente.Name = "txtApeCliente"
        Me.txtApeCliente.Size = New System.Drawing.Size(393, 23)
        Me.txtApeCliente.TabIndex = 8
        '
        'txtNomCliente
        '
        Me.txtNomCliente.Enabled = False
        Me.txtNomCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomCliente.Location = New System.Drawing.Point(292, 105)
        Me.txtNomCliente.Name = "txtNomCliente"
        Me.txtNomCliente.Size = New System.Drawing.Size(393, 23)
        Me.txtNomCliente.TabIndex = 7
        '
        'txtDocCliente
        '
        Me.txtDocCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDocCliente.Location = New System.Drawing.Point(292, 67)
        Me.txtDocCliente.Name = "txtDocCliente"
        Me.txtDocCliente.Size = New System.Drawing.Size(393, 23)
        Me.txtDocCliente.TabIndex = 6
        '
        'txtIdCliente
        '
        Me.txtIdCliente.Enabled = False
        Me.txtIdCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIdCliente.Location = New System.Drawing.Point(292, 29)
        Me.txtIdCliente.Name = "txtIdCliente"
        Me.txtIdCliente.Size = New System.Drawing.Size(100, 23)
        Me.txtIdCliente.TabIndex = 5
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(199, 185)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 17)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Telefono:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(199, 147)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(69, 17)
        Me.Label14.TabIndex = 3
        Me.Label14.Text = "Apellidos:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(199, 108)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(69, 17)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Nombres:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(199, 70)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(84, 17)
        Me.Label12.TabIndex = 1
        Me.Label12.Text = "Documento:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(199, 32)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(23, 17)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "Id:"
        '
        'Asistencia_Visitas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1099, 688)
        Me.Controls.Add(Me.TabControl1)
        Me.Name = "Asistencia_Visitas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Asistencia Visitas"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        CType(Me.dvgVisitas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dvgClientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents dvgVisitas As DataGridView
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents Label10 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents btnEliminar As Button
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents btnCancelar As Button
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnCrear As Button
    Friend WithEvents btnBuscar As Button
    Friend WithEvents txtFacturado As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtComentario As TextBox
    Friend WithEvents cboVentas As ComboBox
    Friend WithEvents cboEstado As ComboBox
    Friend WithEvents cboArea As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDoc As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtNomCliente As TextBox
    Friend WithEvents txtDocCliente As TextBox
    Friend WithEvents txtIdCliente As TextBox
    Friend WithEvents txtApeCliente As TextBox
    Friend WithEvents txtTelefonoCli As TextBox
    Friend WithEvents dvgClientes As DataGridView
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtDocBuscar As TextBox
    Friend WithEvents txtNomBuscar As TextBox
    Friend WithEvents btnEliminarCli As Button
    Friend WithEvents btnActualizarCli As Button
    Friend WithEvents btnCrearCli As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnCancelarCli As Button
    Friend WithEvents btnBuscarCli As Button
    Friend WithEvents btnNuevoCli As Button
    Friend WithEvents btnReporte As Button
End Class
