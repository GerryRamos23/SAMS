Public Class AccSet
    Sub childform(ByVal panel As Form)
        PanelAll.Controls.Clear()
        panel.TopLevel = False
        panel.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        panel.Dock = DockStyle.Fill
        PanelAll.Controls.Add(panel)
        panel.Show()
    End Sub

    Private Sub Acc_Click_1(sender As Object, e As EventArgs) Handles Acc.Click
        childform(UpAcc)
    End Sub

    Private Sub Pass_Click_1(sender As Object, e As EventArgs) Handles Pass.Click
        childform(UpPas)
    End Sub

    Private Sub AccSet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        childform(UpAcc)
    End Sub
End Class