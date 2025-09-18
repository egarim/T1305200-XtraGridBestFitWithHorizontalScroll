Imports System.ComponentModel
Imports System.Text


Partial Public Class Form1
    Public Sub New()
        InitializeComponent()
        gridControl1.DataSource = GetDataTable()

    End Sub

    Private Function GetDataTable(Optional count As Integer = 100) As DataTable
        Dim dataTable = New DataTable()
        dataTable.Columns.Add("Int Int Int Int", GetType(Object))
        dataTable.Columns.Add("String String String String ----------------------------------------------------------------", GetType(String))
        dataTable.Columns.Add("DateTime", GetType(Date))
        dataTable.Columns.Add("Boolean", GetType(Boolean))

        For i = 0 To count - 1
            dataTable.Rows.Add(Nothing, "", Date.Now.AddDays(i - count / 2), i Mod 2 = 0)
        Next
        dataTable.AcceptChanges()

        Return dataTable
    End Function

    Private Sub simpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        GridView1.OptionsView.ColumnAutoWidth = False
        GridView1.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Full
        GridView1.BestFitColumns()
    End Sub

End Class
