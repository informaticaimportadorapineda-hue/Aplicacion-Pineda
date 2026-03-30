Imports System.Data.Sql
Imports System.Data.SqlClient
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource

Public Class BaseDeDatos

    Public cn As SqlConnection
    Public adaptador As SqlDataAdapter
    Public dt As DataTable
    Public dr As SqlDataReader

    Sub New()
        Try
            cn = New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=IMPINEDA;User ID=sa;Password=PI$7102FE")
            cn.Open()
        Catch ex As Exception
            MessageBox.Show("Error en la conexion: " + ex.ToString)
        End Try
    End Sub

    'Public Sub ConsultaEtiquetas(ByVal id As String)

    'Dim sqlcomando As Object = cn.CreateCommand
    'sqlcomando.commandText = "etiquetado"
    'sqlcomando.commandType = CommandType.StoredProcedure

    'sqlcomando.Parameters.Add("@COodigo", SqlDbType.NVarChar, 50)
    'sqlcomando.Parameters("@Codigo").Value = id

    'sqlcomando.ExecuteNonQuery
    'End Sub'

    Sub llenarGrilla(ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO,
            (T0.OnHand-T0.IsCommited) as EXISTENCIA,
			CASE WHEN T0.U_tipo_pro = 'WP' THEN CONVERT(decimal(18, 2),(T2.Price)*1.13) 
                 WHEN t0.U_tipo_pro is null or t0.U_tipo_pro = ' ' then CONVERT(decimal(18, 2),(T2.Price/T0.U_docenaje)*1.13) end as PRECIO,
            T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION,  
            ('\\10.10.0.2\Imagenes\Albumes\'+ PicturName) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode WHERE validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaCodigo(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CASE WHEN T0.U_tipo_pro = 'WP' THEN CONVERT(decimal(18, 2),(T2.Price)*1.13) 
                 WHEN t0.U_tipo_pro is null or t0.U_tipo_pro = ' ' then CONVERT(decimal(18, 2),(T2.Price/T0.U_docenaje)*1.13) end as PRECIO,
            T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\Albumes\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.ItemCode like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultarBarra(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CASE WHEN T0.U_tipo_pro = 'WP' THEN CONVERT(decimal(18, 2),(T2.Price)*1.13) 
                 WHEN t0.U_tipo_pro is null or t0.U_tipo_pro = ' ' then CONVERT(decimal(18, 2),(T2.Price/T0.U_docenaje)*1.13) end as PRECIO,
            T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\Albumes\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.CodeBars like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaNombre(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CASE WHEN T0.U_tipo_pro = 'WP' THEN CONVERT(decimal(18, 2),(T2.Price)*1.13) 
                 WHEN t0.U_tipo_pro is null or t0.U_tipo_pro = ' ' then CONVERT(decimal(18, 2),(T2.Price/T0.U_docenaje)*1.13) end as PRECIO,
            T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\Albumes\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where ItemName like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' ", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub MovimientosPineda(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select  T0.ItemCode as Codigo, T2.ItemName as Articulo,'SALDO INICIAL 2021' as Cliente, 'SI' as Documento,'10000000' as DocNum, 
  T2.AvgPrice as PrecioCaja, CONVERT(decimal(18, 2),(T2.AvgPrice/T2.U_docenaje)) as PrecioUni, '01/01/2021' as Fecha,
   SUM (InQty) - SUM (OutQty) as Cantidad, '10000000' as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from OINM T0 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' and t0.DocDate < '20210101'
 group by T0.ItemCode, T2.U_cod_por_prov,T2.ItemName,T2.AvgPrice,T2.U_docenaje,T2.U_fecha_vencimiento
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY 8, 5"

            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

    Sub MovimientosPinedaBarra(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select  T0.ItemCode as Codigo, T2.ItemName as Articulo,'SALDO INICIAL 2021' as Cliente, 'SI' as Documento,'10000000' as DocNum, 
  T2.AvgPrice as PrecioCaja, CONVERT(decimal(18, 2),(T2.AvgPrice/T2.U_docenaje)) as PrecioUni, '01/01/2021' as Fecha,
   SUM (InQty) - SUM (OutQty) as Cantidad, '10000000' as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from OINM T0 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' and t0.DocDate < '20210101'
 group by T0.ItemCode, T2.U_cod_por_prov,T2.ItemName,T2.AvgPrice,T2.U_docenaje,T2.U_fecha_vencimiento
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY 8, 5"

            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

End Class

Public Class BaseDeDatosFE

    Public cn As SqlConnection
    Public adaptador As SqlDataAdapter
    Public dt As DataTable

    Sub New()
        Try
            cn = New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=IMPMIFE;User ID=sa;Password=PI$7102FE")
            cn.Open()
        Catch ex As Exception
            MessageBox.Show("Error en la conexion: " + ex.ToString)
        End Try
    End Sub

    Sub llenarGrilla(ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO,
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesMiFe\'+ PicturName) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode WHERE validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaCodigo(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesMiFe\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.ItemCode like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' ", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaBarra(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesMiFe\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.CodeBars like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' ", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaNombre(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T0.OnHand-T0.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesMiFe\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where ItemName like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub MovimientosFe(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select  T0.ItemCode as Codigo, T2.ItemName as Articulo,'SALDO INICIAL 2021' as Cliente, 'SI' as Documento,'10000000' as DocNum, 
  T2.AvgPrice as PrecioCaja, CONVERT(decimal(18, 2),(T2.AvgPrice/T2.U_docenaje)) as PrecioUni, '01/01/2021' as Fecha, 
   SUM (InQty) - SUM (OutQty) as Cantidad, '10000000' as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from OINM T0 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' and t0.DocDate < '20210101'
 group by T0.ItemCode, T2.U_cod_por_prov,T2.ItemName,T2.AvgPrice,T2.U_docenaje,T2.U_fecha_vencimiento
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor, '' as FechaVenc
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor, '' as FechaVenc
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY 8, 5"


            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

    Sub MovimientosFeBarra(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select  T0.ItemCode as Codigo, T2.ItemName as Articulo,'SALDO INICIAL 2021' as Cliente, 'SI' as Documento,'10000000' as DocNum, 
  T2.AvgPrice as PrecioCaja, CONVERT(decimal(18, 2),(T2.AvgPrice/T2.U_docenaje)) as PrecioUni, '01/01/2021' as Fecha, 
   SUM (InQty) - SUM (OutQty) as Cantidad, '10000000' as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from OINM T0 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' and t0.DocDate < '20210101'
 group by T0.ItemCode, T2.U_cod_por_prov,T2.ItemName,T2.AvgPrice,T2.U_docenaje,T2.U_fecha_vencimiento
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor, T2.U_fecha_vencimiento as FechaVenc
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor, T0.U_fecha_vencimiento as FechaVenc
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.DocDate >= '20210101' and T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY 8, 5"


            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

End Class

Public Class BaseDeDatosFS

    Public cn As SqlConnection
    Public adaptador As SqlDataAdapter
    Public dt As DataTable

    Sub New()
        Try
            cn = New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=FS;User ID=sa;Password=PI$7102FE")
            cn.Open()
        Catch ex As Exception
            MessageBox.Show("Error en la conexion: " + ex.ToString)
        End Try
    End Sub

    Sub llenarGrilla(ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T1.OnHand-T1.IsCommited) as EXISTENCIA,
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesFS\'+ PicturName) as FOTO
            from OITM T0 INNER JOIN OITW T1 ON T1.ItemCode = T0.ItemCode INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode WHERE validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' AND T1.WhsCode = 'BGR'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al llenar la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaCodigo(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T1.OnHand-T1.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesFS\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN OITW T1 ON T1.ItemCode = T0.ItemCode INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.ItemCode like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' AND T1.WhsCode = 'BGR'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaBarra(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T1.OnHand-T1.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesFS\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN OITW T1 ON T1.ItemCode = T0.ItemCode INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where T0.CodeBars like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' AND T1.WhsCode = 'BGR'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub consultaNombre(ByVal id As String, ByVal dgv As DataGridView)
        Try
            adaptador = New SqlDataAdapter("Select DISTINCT T0.ItemCode as CODIGO, T0.ItemName as ARTICULO, 
            (T1.OnHand-T1.IsCommited) as EXISTENCIA, 
            CONVERT(decimal(10, 2),(T2.Price/T0.U_docenaje)*1.13) as PRECIO, T0.U_docenaje as DOCENAJE,  T0.U_tipo_contenido as CONTENIDO, 
            U_ubicacion_rack +' '+ U_posicion_rack + ' '+ 
            CASE 
            WHEN U_ubicacion_rack1 is null then '' else U_ubicacion_rack1 end +' '+ 
            CASE 
            WHEN U_posicion_rack1 is null then '' else U_posicion_rack1 end As UBICACION, 
            ('\\10.10.0.2\Imagenes\AlbunesFS\'+ [PicturName]) as FOTO
            from OITM T0 INNER JOIN OITW T1 ON T1.ItemCode = T0.ItemCode INNER JOIN ITM1 T2 ON T2.ItemCode = T0.ItemCode where ItemName like '" & "%" + id + "%" & "' and validFor = 'Y' and substring(T0.ItemCode,1,2) != 'AF' AND T1.WhsCode = 'BGR'", cn)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

    Sub MovimientosFS(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select T0.ItemCode as Codigo,T2.ItemName as Articulo, T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '310000001' THEN 'SI' END, T1.DocNum,
T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
  t1.Reference as Contenedor
 from IQI1 T0 INNER JOIN OIQI T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' 
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL' and T1.DocStatus = 'O'
  union all
   select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '13' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from inv1 T0 INNER JOIN OINV T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T0.ItemCode = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY DocDate, DocNum"


            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

    Sub MovimientosFSBarra(valueToSearch As String, ByVal dgvMovimientos As DataGridView)
        Try

            Dim searchquery As String = "select T0.ItemCode as Codigo,T2.ItemName as Articulo, T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '310000001' THEN 'SI' END, T1.DocNum,
T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha, T0.Quantity as Cantidad, 
  t1.Reference as Contenedor
 from IQI1 T0 INNER JOIN OIQI T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' 
 union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '17' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from rdr1 T0 INNER JOIN ORDR T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL' and T1.DocStatus = 'O'
  union all
   select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '13' THEN 'PED' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from inv1 T0 INNER JOIN OINV T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N' AND substring(T1.U_tipo_doc,1,3) != 'ANL'
  union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '20' THEN 'ENT' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
   t1.U_num_doc as Contenedor
 from pdn1 T0 INNER JOIN OPDN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
  union all
 select T0.ItemCode as Codigo, T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '59' THEN 'EAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad,  
   t1.U_num_doc as Contenedor
 from ign1 T0 INNER JOIN OIGN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
    union all
 select T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.Comments as Cliente,Documento = CASE T1.ObjType WHEN '60' THEN 'SAJ' END,  T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T0.DocDate as Fecha,  T0.Quantity as Cantidad, 
  t1.U_num_doc as Contenedor
 from igE1 T0 INNER JOIN OIGE T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   union all
 select  T0.ItemCode as Codigo,T2.ItemName as Articulo,T1.CardName as Cliente,Documento = CASE T1.ObjType WHEN '14' THEN 'DEV' END, T1.DocNum,
 T0.Price as PrecioCaja,CONVERT(decimal(18, 2),(T0.Price/T2.U_docenaje)) as PrecioUni,T1.DocDate as Fecha,  T0.Quantity as Cantidad, 
 t1.U_num_doc as Contenedor
 from rin1 T0 INNER JOIN ORIN T1 ON T1.DocEntry=T0.DocEntry 
 INNER JOIN OITM T2 ON T2.ItemCode = T0.ItemCode
  WHERE T2.CodeBars = '" & valueToSearch & "' AND T1.CANCELED = 'N'
   ORDER BY DocDate, DocNum"


            Dim command As New SqlCommand(searchquery, cn)
            Dim adapater As New SqlDataAdapter(command)

            dt = New DataTable
            adapater.Fill(dt)
            dgvMovimientos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try

    End Sub

End Class
