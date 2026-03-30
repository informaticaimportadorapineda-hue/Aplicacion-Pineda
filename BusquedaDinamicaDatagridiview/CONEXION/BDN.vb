Imports System.Data.Sql
Imports System.Data.SqlClient
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Public Class BDN

    Public cn As New SqlConnection("Data Source=10.10.0.2\MSSQL2019;Initial Catalog=ARTICULOS;User ID=sa;Password=PI$7102FE")
    Public cmd As New SqlCommand
    Public dr As SqlDataReader
    Public dt As New DataTable
    Public da As New SqlDataAdapter

    Public Function AbrirC() As SqlConnection
        If cn.State = ConnectionState.Closed Then
            cn.Open()
        End If
        Return cn
    End Function

    Public Function CerrarC() As SqlConnection
        If cn.State = ConnectionState.Open Then
            cn.Close()
        End If
        Return cn
    End Function

End Class
