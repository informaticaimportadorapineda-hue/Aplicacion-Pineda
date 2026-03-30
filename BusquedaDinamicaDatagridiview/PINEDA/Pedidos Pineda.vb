Imports CrystalDecisions.Shared
Public Class Pedidos_Pineda

    Dim obj As New BaseDeDatos

    Private Sub btn_reporte_Click(sender As Object, e As EventArgs) Handles btn_reporte.Click

        Dim cr As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        Dim crCon As New CrystalDecisions.Shared.ConnectionInfo
        Dim crtableLogoninfos As New CrystalDecisions.Shared.TableLogOnInfos
        Dim crtableLogoninfo As New CrystalDecisions.Shared.TableLogOnInfo
        Dim CrTables As CrystalDecisions.CrystalReports.Engine.Tables
        Dim CrTable As CrystalDecisions.CrystalReports.Engine.Table

        cr = New Reporte_de_Pedidos_Pineda

        With crCon
            .ServerName = "10.10.0.2\MSSQL2019"
            .UserID = "ventas"
            .Password = "123456Or"
        End With

        CrTables = cr.Database.Tables
        For Each CrTable In CrTables
            crtableLogoninfo = CrTable.LogOnInfo
            crtableLogoninfo.ConnectionInfo = crCon
            CrTable.ApplyLogOnInfo(crtableLogoninfo)
        Next


        'Imprimir Entradas por Rango de Fecha
        Me.CrystalReportViewer1.ReportSource = Nothing


        Dim ParamIni As New ParameterDiscreteValue
        Dim ParamFin As New ParameterDiscreteValue

        ParamIni.Value = Me.FechaIni.Text 'Aqui indicas de donde va a tomar el valor para el parametro
        ParamFin.Value = Me.FechaFin.Text 'Aqui indicas de donde va a tomar el valor para el parametro

        Dim ParamList As New ParameterFields
        Dim ParamTemp As ParameterField

        ParamTemp = New ParameterField
        ParamTemp1 = New ParameterField
        ParamTemp.ParameterFieldName = "@fecha_ini" 'Aqui asignas el parametro que usas
        ParamTemp1.ParameterFieldName = "@fecha_fin" 'Aqui asignas el parametro que usas
        ParamTemp.CurrentValues.Add(ParamIni)
        ParamTemp1.CurrentValues.Add(ParamFin)
        ParamList.Add(ParamTemp)
        ParamList.Add(ParamTemp1)

        MsgBox("Espere un momento mientras se carga el reporte", MsgBoxStyle.Information, " ::Sistema Pineda::")

        Me.CrystalReportViewer1.ParameterFieldInfo = ParamList
        Me.CrystalReportViewer1.ReportSource = cr 'es el nombre de mi reporte

    End Sub

    Private Sub Pedidos_Pineda_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub FechaIni_ValueChanged(sender As Object, e As EventArgs) Handles FechaIni.ValueChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub FechaFin_ValueChanged(sender As Object, e As EventArgs) Handles FechaFin.ValueChanged

    End Sub

    Private Sub CrystalReportViewer1_Load(sender As Object, e As EventArgs) Handles CrystalReportViewer1.Load

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class