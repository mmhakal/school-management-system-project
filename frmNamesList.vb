Imports System.Data.OleDb
Public Class frmNamesList
    Inherits System.Windows.Forms.Form
    Public status As Boolean = False

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents lstNames As System.Windows.Forms.ListBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.lstNames = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'lstNames
        '
        Me.lstNames.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstNames.Name = "lstNames"
        Me.lstNames.Size = New System.Drawing.Size(275, 173)
        Me.lstNames.TabIndex = 0
        '
        'frmNamesList
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(275, 179)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.lstNames})
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmNamesList"
        Me.Text = "Students List"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmNamesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim da As New OleDbDataAdapter("select name,studno from students order by name", con)
            Dim ds As New DataSet()
            da.Fill(ds, "students")
            lstNames.DisplayMember = "NAME"
            lstNames.ValueMember = "STUDNO"
            lstNames.DataSource = ds.Tables(0)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub lstNames_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstNames.DoubleClick
        status = True
        Me.Hide()
    End Sub
End Class
