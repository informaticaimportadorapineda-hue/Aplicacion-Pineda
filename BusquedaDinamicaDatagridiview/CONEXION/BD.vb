Imports System.Data.SqlClient
Imports System.Data

Module BD

    Public cn As New SqlConnection
    Public cmd As New SqlCommand
    Public dr As SqlDataReader
    Public dt As New DataTable
    Public da As New SqlDataAdapter

    Public Sub Abrir()
        cn.ConnectionString = "Data Source=10.10.0.2\MSSQL2019;Initial Catalog=ARTICULOS;User ID=sa;Password=PI$7102FE"
        cmd.Connection = cn
        cn.Open()
    End Sub

    Public Sub Cerrar()
        cn.Dispose()
        cn.Close()
        SqlConnection.ClearAllPools()
    End Sub

    Sub facturasPendientes(ByVal idProveedor As String, ByVal dgv As DataGridView)
        Try
            Abrir()
            da = New SqlDataAdapter("SELECT t0.IdDocumentoPorPagar as ID,t0.Fecha, t1.CardName as PROVEEDOR, t0.Numero as NUMERO, 
	            t0.Total as TOTAL, t2.NomConcepto as CONCEPTO, t0.Comentario as COMENTARIO
                FROM   tbl_FacturasCXP t0
	            inner join tbl_concepto t2 on t0.Concepto = t2.CodConcepto
	            inner join IMPINEDA.dbo.OCRD t1 on t0.CodProveedor = t1.CardCode
	            COLLATE SQL_Latin1_General_CP850_CI_AS
	            where CodProveedor ='" + idProveedor + "' and Anulado = 0", cn)
            dt = New DataTable
            da.Fill(dt)
            dgv.DataSource = dt
            Cerrar()
        Catch ex As Exception
            MessageBox.Show("Error realizar la consulta dinamica en la grilla: " + ex.ToString)
        End Try
    End Sub

End Module
