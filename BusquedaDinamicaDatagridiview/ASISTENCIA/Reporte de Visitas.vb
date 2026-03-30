Imports CrystalDecisions.Shared
Public Class Reporte_de_Visitas


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Abrir()

        Dim cr As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        Dim crCon As New CrystalDecisions.Shared.ConnectionInfo
        Dim crtableLogoninfos As New CrystalDecisions.Shared.TableLogOnInfos
        Dim crtableLogoninfo As New CrystalDecisions.Shared.TableLogOnInfo
        Dim CrTables As CrystalDecisions.CrystalReports.Engine.Tables
        Dim CrTable As CrystalDecisions.CrystalReports.Engine.Table

        cr = New Visitas_de_clientes

        With crCon
            .ServerName = "10.10.0.2\MSSQL2019"
            .UserID = "ventas"
            .Password = "Pineda2017"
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

        ParamIni.Value = Me.fechaInicio.Text 'Aqui indicas de donde va a tomar el valor para el parametro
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

        Cerrar()
    End Sub

    Private Sub Reporte_de_Visitas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub fechaInicio_ValueChanged(sender As Object, e As EventArgs) Handles fechaInicio.ValueChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub fechaFin_ValueChanged(sender As Object, e As EventArgs) Handles fechaFin.ValueChanged

    End Sub
End Class