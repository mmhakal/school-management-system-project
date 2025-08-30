Public Class frmStudPayment
    Inherits System.Windows.Forms.Form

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
    Friend WithEvents OleDbDataAdapter1 As System.Data.OleDb.OleDbDataAdapter
    Friend WithEvents OleDbSelectCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbConnection1 As System.Data.OleDb.OleDbConnection
    Friend WithEvents OleDbDataAdapter2 As System.Data.OleDb.OleDbDataAdapter
    Friend WithEvents OleDbSelectCommand2 As System.Data.OleDb.OleDbCommand
    Friend WithEvents DsStudPayments1 As dsStudPayments
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.OleDbDataAdapter1 = New System.Data.OleDb.OleDbDataAdapter()
        Me.OleDbSelectCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.OleDbConnection1 = New System.Data.OleDb.OleDbConnection()
        Me.OleDbDataAdapter2 = New System.Data.OleDb.OleDbDataAdapter()
        Me.OleDbSelectCommand2 = New System.Data.OleDb.OleDbCommand()
        Me.DsStudPayments1 = New dsStudPayments()
        Me.DataGrid1 = New System.Windows.Forms.DataGrid()
        CType(Me.DsStudPayments1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OleDbDataAdapter1
        '
        Me.OleDbDataAdapter1.SelectCommand = Me.OleDbSelectCommand1
        Me.OleDbDataAdapter1.TableMappings.AddRange(New System.Data.Common.DataTableMapping() {New System.Data.Common.DataTableMapping("Table", "STUDENTS", New System.Data.Common.DataColumnMapping() {New System.Data.Common.DataColumnMapping("STUDNO", "STUDNO"), New System.Data.Common.DataColumnMapping("NAME", "NAME")})})
        '
        'OleDbSelectCommand1
        '
        Me.OleDbSelectCommand1.CommandText = "SELECT STUDNO, NAME FROM STUDENTS"
        Me.OleDbSelectCommand1.Connection = Me.OleDbConnection1
        '
        'OleDbConnection1
        '
        Me.OleDbConnection1.ConnectionString = "Provider=MSDAORA.1;Password=sm;User ID=sm"
        '
        'OleDbDataAdapter2
        '
        Me.OleDbDataAdapter2.SelectCommand = Me.OleDbSelectCommand2
        Me.OleDbDataAdapter2.TableMappings.AddRange(New System.Data.Common.DataTableMapping() {New System.Data.Common.DataTableMapping("Table", "PAYMENTS", New System.Data.Common.DataColumnMapping() {New System.Data.Common.DataColumnMapping("STUDNO", "STUDNO"), New System.Data.Common.DataColumnMapping("CLASS", "CLASS"), New System.Data.Common.DataColumnMapping("TERM", "TERM"), New System.Data.Common.DataColumnMapping("AMOUNT", "AMOUNT"), New System.Data.Common.DataColumnMapping("DP", "DP")})})
        '
        'OleDbSelectCommand2
        '
        Me.OleDbSelectCommand2.CommandText = "SELECT STUDNO, CLASS, TERM, AMOUNT, DP FROM PAYMENTS"
        Me.OleDbSelectCommand2.Connection = Me.OleDbConnection1
        '
        'DsStudPayments1
        '
        Me.DsStudPayments1.DataSetName = "dsStudPayments"
        Me.DsStudPayments1.Locale = New System.Globalization.CultureInfo("en-US")
        Me.DsStudPayments1.Namespace = "http://www.tempuri.org/dsStudPayments.xsd"
        '
        'DataGrid1
        '
        Me.DataGrid1.DataMember = "STUDENTS"
        Me.DataGrid1.DataSource = Me.DsStudPayments1
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.Size = New System.Drawing.Size(388, 232)
        Me.DataGrid1.TabIndex = 0
        '
        'frmStudPayment
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(391, 256)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.DataGrid1})
        Me.Name = "frmStudPayment"
        Me.Text = "frmStudPayment"
        CType(Me.DsStudPayments1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmStudPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        OleDbDataAdapter1.Fill(DsStudPayments1, "Students")
        OleDbDataAdapter2.Fill(DsStudPayments1, "Payments")

    End Sub
End Class
