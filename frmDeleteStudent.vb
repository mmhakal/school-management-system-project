Imports System.Data.OleDb
Public Class frmDeleteStudent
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStudno As System.Windows.Forms.TextBox
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnList As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStudno = New System.Windows.Forms.TextBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnList = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(36, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student No."
        '
        'txtStudno
        '
        Me.txtStudno.Location = New System.Drawing.Point(120, 17)
        Me.txtStudno.Name = "txtStudno"
        Me.txtStudno.TabIndex = 1
        Me.txtStudno.Text = ""
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(121, 45)
        Me.txtName.Name = "txtName"
        Me.txtName.ReadOnly = True
        Me.txtName.Size = New System.Drawing.Size(268, 20)
        Me.txtName.TabIndex = 3
        Me.txtName.TabStop = False
        Me.txtName.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(37, 48)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Student Name"
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(55, 84)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "&Delete"
        '
        'btnExit
        '
        Me.btnExit.CausesValidation = False
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.Location = New System.Drawing.Point(329, 84)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "&Exit"
        '
        'btnList
        '
        Me.btnList.CausesValidation = False
        Me.btnList.Location = New System.Drawing.Point(240, 17)
        Me.btnList.Name = "btnList"
        Me.btnList.Size = New System.Drawing.Size(33, 23)
        Me.btnList.TabIndex = 6
        Me.btnList.Text = "..."
        '
        'frmDeleteStudent
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(455, 119)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnList, Me.btnExit, Me.btnDelete, Me.txtName, Me.Label2, Me.txtStudno, Me.Label1})
        Me.Name = "frmDeleteStudent"
        Me.Text = "frmDeleteStudent"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub txtStudno_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtStudno.Validating
        Dim cmdstr As String

        cmdstr = "select  name from students where  studno= " & txtStudno.Text
        Dim name As String
        Dim cmd As New oledbcommand(cmdstr, con)
        name = cmd.ExecuteScalar
        If name Is Nothing Then
            MessageBox.Show("Sorry. Invalid student number.", "Error")
            e.Cancel = True
        Else
            txtName.Text = name
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        ' take confirmation
        If MessageBox.Show("Do you really want to delete current student details?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.No Then
            Return
        End If

        Try
            Dim cmd As New OleDbCommand()

            cmd.Connection = con
            cmd.CommandText = "deletestudent"
            cmd.CommandType = CommandType.StoredProcedure

            Dim p As New OleDbParameter("studno", OleDbType.Integer)

            cmd.Parameters.Add(p)
            p.Value = Int32.Parse(txtStudno.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Student details successfully deleted!", "Feedback")
            txtStudno.Clear()
            txtName.Clear()
            txtStudno.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error")
        End Try

    End Sub

    Private Sub btnList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnList.Click
        Dim f As New frmNamesList()
        f.ShowDialog()
        If f.status = True Then
            txtStudno.Text = f.lstNames.SelectedValue
            txtName.Text = f.lstNames.Text
            btnDelete.Focus()
        End If
    End Sub
End Class
