<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ubicacionesfe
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
        Me.btnBuscarN = New System.Windows.Forms.Button()
        Me.btnNuevo = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cboUbi2 = New System.Windows.Forms.ComboBox()
        Me.cboUbi1 = New System.Windows.Forms.ComboBox()
        Me.txtpos2 = New System.Windows.Forms.TextBox()
        Me.txtpos1 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtRack2 = New System.Windows.Forms.TextBox()
        Me.txtRack1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDocenaje = New System.Windows.Forms.TextBox()
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboCodigo = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtFecha = New System.Windows.Forms.DateTimePicker()
        Me.btnExportar = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnBuscarN
        '
        Me.btnBuscarN.BackColor = System.Drawing.Color.PaleVioletRed
        Me.btnBuscarN.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.buscar_ubicacion
        Me.btnBuscarN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnBuscarN.Location = New System.Drawing.Point(101, 256)
        Me.btnBuscarN.Name = "btnBuscarN"
        Me.btnBuscarN.Size = New System.Drawing.Size(75, 53)
        Me.btnBuscarN.TabIndex = 25
        Me.ToolTip1.SetToolTip(Me.btnBuscarN, "BUSCAR NUEVAS UBICACIONES")
        Me.btnBuscarN.UseVisualStyleBackColor = False
        '
        'btnNuevo
        '
        Me.btnNuevo.BackColor = System.Drawing.Color.PaleVioletRed
        Me.btnNuevo.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.agregar_ubicacion
        Me.btnNuevo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnNuevo.Location = New System.Drawing.Point(182, 256)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(75, 53)
        Me.btnNuevo.TabIndex = 24
        Me.ToolTip1.SetToolTip(Me.btnNuevo, "AGREGAR UBICACION")
        Me.btnNuevo.UseVisualStyleBackColor = False
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.PaleVioletRed
        Me.btnGuardar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.guardar
        Me.btnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnGuardar.Location = New System.Drawing.Point(263, 256)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(75, 53)
        Me.btnGuardar.TabIndex = 23
        Me.ToolTip1.SetToolTip(Me.btnGuardar, "GUARDAR")
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'btnBuscar
        '
        Me.btnBuscar.BackColor = System.Drawing.Color.PaleVioletRed
        Me.btnBuscar.BackgroundImage = Global.ArticulosVentas2020.My.Resources.Resources.buscar
        Me.btnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnBuscar.Location = New System.Drawing.Point(20, 256)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(75, 53)
        Me.btnBuscar.TabIndex = 22
        Me.ToolTip1.SetToolTip(Me.btnBuscar, "BUSCAR")
        Me.btnBuscar.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboUbi2)
        Me.GroupBox2.Controls.Add(Me.cboUbi1)
        Me.GroupBox2.Controls.Add(Me.txtpos2)
        Me.GroupBox2.Controls.Add(Me.txtpos1)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Location = New System.Drawing.Point(359, 224)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(387, 138)
        Me.GroupBox2.TabIndex = 21
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "UBICACIONES NUEVAS"
        '
        'cboUbi2
        '
        Me.cboUbi2.FormattingEnabled = True
        Me.cboUbi2.Location = New System.Drawing.Point(91, 92)
        Me.cboUbi2.Name = "cboUbi2"
        Me.cboUbi2.Size = New System.Drawing.Size(100, 21)
        Me.cboUbi2.TabIndex = 20
        '
        'cboUbi1
        '
        Me.cboUbi1.FormattingEnabled = True
        Me.cboUbi1.Location = New System.Drawing.Point(91, 32)
        Me.cboUbi1.Name = "cboUbi1"
        Me.cboUbi1.Size = New System.Drawing.Size(100, 21)
        Me.cboUbi1.TabIndex = 12
        '
        'txtpos2
        '
        Me.txtpos2.Location = New System.Drawing.Point(225, 92)
        Me.txtpos2.Name = "txtpos2"
        Me.txtpos2.Size = New System.Drawing.Size(132, 20)
        Me.txtpos2.TabIndex = 19
        '
        'txtpos1
        '
        Me.txtpos1.Location = New System.Drawing.Point(225, 32)
        Me.txtpos1.Name = "txtpos1"
        Me.txtpos1.Size = New System.Drawing.Size(132, 20)
        Me.txtpos1.TabIndex = 17
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(11, 95)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "UBICACION 2"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(11, 35)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "UBICACION 1"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtRack2)
        Me.GroupBox1.Controls.Add(Me.txtRack1)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Location = New System.Drawing.Point(359, 68)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(387, 138)
        Me.GroupBox1.TabIndex = 20
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "UBICACIONES SAP"
        '
        'txtRack2
        '
        Me.txtRack2.Location = New System.Drawing.Point(91, 93)
        Me.txtRack2.Name = "txtRack2"
        Me.txtRack2.ReadOnly = True
        Me.txtRack2.Size = New System.Drawing.Size(266, 20)
        Me.txtRack2.TabIndex = 14
        '
        'txtRack1
        '
        Me.txtRack1.Location = New System.Drawing.Point(91, 33)
        Me.txtRack1.Name = "txtRack1"
        Me.txtRack1.ReadOnly = True
        Me.txtRack1.Size = New System.Drawing.Size(266, 20)
        Me.txtRack1.TabIndex = 12
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(11, 96)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(74, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "UBICACION 2"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(11, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 13)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "UBICACION 1"
        '
        'txtDocenaje
        '
        Me.txtDocenaje.Location = New System.Drawing.Point(127, 196)
        Me.txtDocenaje.Name = "txtDocenaje"
        Me.txtDocenaje.ReadOnly = True
        Me.txtDocenaje.Size = New System.Drawing.Size(201, 20)
        Me.txtDocenaje.TabIndex = 19
        '
        'txtDescripcion
        '
        Me.txtDescripcion.Location = New System.Drawing.Point(127, 157)
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.ReadOnly = True
        Me.txtDescripcion.Size = New System.Drawing.Size(201, 20)
        Me.txtDescripcion.TabIndex = 18
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(38, 199)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "DOCENAJE:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 160)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "DESCRIPCION:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 124)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "CODIGO:"
        '
        'cboCodigo
        '
        Me.cboCodigo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCodigo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCodigo.FormattingEnabled = True
        Me.cboCodigo.Location = New System.Drawing.Point(125, 121)
        Me.cboCodigo.Name = "cboCodigo"
        Me.cboCodigo.Size = New System.Drawing.Size(203, 21)
        Me.cboCodigo.TabIndex = 14
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(98, 417)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(144, 13)
        Me.Label8.TabIndex = 28
        Me.Label8.Text = "EXPORTAR UBICACIONES:"
        '
        'dtFecha
        '
        Me.dtFecha.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaption
        Me.dtFecha.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtFecha.Location = New System.Drawing.Point(263, 412)
        Me.dtFecha.Name = "dtFecha"
        Me.dtFecha.Size = New System.Drawing.Size(94, 20)
        Me.dtFecha.TabIndex = 27
        '
        'btnExportar
        '
        Me.btnExportar.Location = New System.Drawing.Point(369, 412)
        Me.btnExportar.Name = "btnExportar"
        Me.btnExportar.Size = New System.Drawing.Size(75, 20)
        Me.btnExportar.TabIndex = 26
        Me.btnExportar.Text = "EXPORTAR"
        Me.btnExportar.UseVisualStyleBackColor = True
        '
        'ubicacionesfe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleVioletRed
        Me.ClientSize = New System.Drawing.Size(784, 450)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.dtFecha)
        Me.Controls.Add(Me.btnExportar)
        Me.Controls.Add(Me.btnBuscarN)
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.btnBuscar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtDocenaje)
        Me.Controls.Add(Me.txtDescripcion)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboCodigo)
        Me.Name = "ubicacionesfe"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "UBICACIONES MI FE"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnBuscarN As Button
    Friend WithEvents btnNuevo As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnBuscar As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cboUbi2 As ComboBox
    Friend WithEvents cboUbi1 As ComboBox
    Friend WithEvents txtpos2 As TextBox
    Friend WithEvents txtpos1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtRack2 As TextBox
    Friend WithEvents txtRack1 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDocenaje As TextBox
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cboCodigo As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents dtFecha As DateTimePicker
    Friend WithEvents btnExportar As Button
    Friend WithEvents ToolTip1 As ToolTip
End Class
