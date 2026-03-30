<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ArticulosFS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ArticulosFS))
        Me.ruta = New System.Windows.Forms.TextBox()
        Me.txtexistencia = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtcontenido = New System.Windows.Forms.TextBox()
        Me.txtdocenaje = New System.Windows.Forms.TextBox()
        Me.txtprecio = New System.Windows.Forms.TextBox()
        Me.txtarticulo = New System.Windows.Forms.TextBox()
        Me.txtcod = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.dgvClientes = New System.Windows.Forms.DataGridView()
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txbodega = New System.Windows.Forms.TextBox()
        Me.btnBodega = New System.Windows.Forms.Button()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ruta
        '
        Me.ruta.BackColor = System.Drawing.Color.Teal
        Me.ruta.Location = New System.Drawing.Point(126, 226)
        Me.ruta.Name = "ruta"
        Me.ruta.Size = New System.Drawing.Size(121, 20)
        Me.ruta.TabIndex = 55
        Me.ruta.Visible = False
        '
        'txtexistencia
        '
        Me.txtexistencia.BackColor = System.Drawing.Color.Teal
        Me.txtexistencia.Location = New System.Drawing.Point(126, 173)
        Me.txtexistencia.Name = "txtexistencia"
        Me.txtexistencia.ReadOnly = True
        Me.txtexistencia.Size = New System.Drawing.Size(121, 20)
        Me.txtexistencia.TabIndex = 54
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(47, 176)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 13)
        Me.Label8.TabIndex = 53
        Me.Label8.Text = "EXISTENCIA:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(47, 148)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 13)
        Me.Label7.TabIndex = 52
        Me.Label7.Text = "CONTENIDO:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(47, 119)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 51
        Me.Label6.Text = "DOCENAJE:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(47, 90)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 13)
        Me.Label5.TabIndex = 50
        Me.Label5.Text = "PRECIO:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(47, 61)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 13)
        Me.Label4.TabIndex = 49
        Me.Label4.Text = "ARTICULO:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(47, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 48
        Me.Label3.Text = "CODIGO:"
        '
        'txtcontenido
        '
        Me.txtcontenido.BackColor = System.Drawing.Color.Teal
        Me.txtcontenido.Location = New System.Drawing.Point(127, 145)
        Me.txtcontenido.Name = "txtcontenido"
        Me.txtcontenido.ReadOnly = True
        Me.txtcontenido.Size = New System.Drawing.Size(121, 20)
        Me.txtcontenido.TabIndex = 47
        '
        'txtdocenaje
        '
        Me.txtdocenaje.BackColor = System.Drawing.Color.Teal
        Me.txtdocenaje.Location = New System.Drawing.Point(127, 116)
        Me.txtdocenaje.Name = "txtdocenaje"
        Me.txtdocenaje.ReadOnly = True
        Me.txtdocenaje.Size = New System.Drawing.Size(121, 20)
        Me.txtdocenaje.TabIndex = 46
        '
        'txtprecio
        '
        Me.txtprecio.BackColor = System.Drawing.Color.Teal
        Me.txtprecio.Location = New System.Drawing.Point(127, 87)
        Me.txtprecio.Name = "txtprecio"
        Me.txtprecio.ReadOnly = True
        Me.txtprecio.Size = New System.Drawing.Size(121, 20)
        Me.txtprecio.TabIndex = 45
        '
        'txtarticulo
        '
        Me.txtarticulo.BackColor = System.Drawing.Color.Teal
        Me.txtarticulo.Location = New System.Drawing.Point(127, 58)
        Me.txtarticulo.Name = "txtarticulo"
        Me.txtarticulo.ReadOnly = True
        Me.txtarticulo.Size = New System.Drawing.Size(231, 20)
        Me.txtarticulo.TabIndex = 44
        '
        'txtcod
        '
        Me.txtcod.BackColor = System.Drawing.Color.Teal
        Me.txtcod.Location = New System.Drawing.Point(127, 30)
        Me.txtcod.Name = "txtcod"
        Me.txtcod.ReadOnly = True
        Me.txtcod.Size = New System.Drawing.Size(120, 20)
        Me.txtcod.TabIndex = 43
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.ErrorImage = CType(resources.GetObject("PictureBox1.ErrorImage"), System.Drawing.Image)
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(445, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(300, 300)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 42
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(275, 312)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 13)
        Me.Label2.TabIndex = 39
        Me.Label2.Text = "DESCRIPCION:"
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.Teal
        Me.TextBox1.Location = New System.Drawing.Point(362, 306)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(383, 20)
        Me.TextBox1.TabIndex = 38
        '
        'dgvClientes
        '
        Me.dgvClientes.AllowUserToAddRows = False
        Me.dgvClientes.BackgroundColor = System.Drawing.Color.Teal
        Me.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvClientes.Location = New System.Drawing.Point(12, 331)
        Me.dgvClientes.Name = "dgvClientes"
        Me.dgvClientes.Size = New System.Drawing.Size(760, 305)
        Me.dgvClientes.TabIndex = 37
        '
        'txtId
        '
        Me.txtId.BackColor = System.Drawing.Color.Teal
        Me.txtId.Location = New System.Drawing.Point(94, 305)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(141, 20)
        Me.txtId.TabIndex = 36
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(40, 309)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 13)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "CODIGO:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(47, 204)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(55, 13)
        Me.Label9.TabIndex = 56
        Me.Label9.Text = "BODEGA:"
        '
        'txbodega
        '
        Me.txbodega.BackColor = System.Drawing.Color.Teal
        Me.txbodega.Location = New System.Drawing.Point(126, 201)
        Me.txbodega.Name = "txbodega"
        Me.txbodega.ReadOnly = True
        Me.txbodega.Size = New System.Drawing.Size(121, 20)
        Me.txbodega.TabIndex = 57
        '
        'btnBodega
        '
        Me.btnBodega.Location = New System.Drawing.Point(45, 199)
        Me.btnBodega.Name = "btnBodega"
        Me.btnBodega.Size = New System.Drawing.Size(75, 23)
        Me.btnBodega.TabIndex = 58
        Me.btnBodega.Text = "BODEGA"
        Me.btnBodega.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(42, 273)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(63, 17)
        Me.CheckBox1.TabIndex = 60
        Me.CheckBox1.Text = "BARRA"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'ArticulosFS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(784, 666)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.btnBodega)
        Me.Controls.Add(Me.txbodega)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ruta)
        Me.Controls.Add(Me.txtexistencia)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtcontenido)
        Me.Controls.Add(Me.txtdocenaje)
        Me.Controls.Add(Me.txtprecio)
        Me.Controls.Add(Me.txtarticulo)
        Me.Controls.Add(Me.txtcod)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.dgvClientes)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.Label1)
        Me.Name = "ArticulosFS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ARTICULOS FS"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ruta As TextBox
    Friend WithEvents txtexistencia As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtcontenido As TextBox
    Friend WithEvents txtdocenaje As TextBox
    Friend WithEvents txtprecio As TextBox
    Friend WithEvents txtarticulo As TextBox
    Friend WithEvents txtcod As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents txtId As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txbodega As TextBox
    Friend WithEvents btnBodega As Button
    Friend WithEvents CheckBox1 As CheckBox
End Class
