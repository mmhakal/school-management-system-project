Imports System.Data.OleDb
Public Class frmPayment
    Inherits System.Windows.Forms.Form
    Dim classname As String
    Dim amount As Integer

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
    Friend WithEvents txtDetails As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents cmbTerm As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dtpDP As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnDone As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStudno = New System.Windows.Forms.TextBox()
        Me.txtDetails = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider()
        Me.cmbTerm = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dtpDP = New System.Windows.Forms.DateTimePicker()
        Me.btnDone = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student No."
        '
        'txtStudno
        '
        Me.txtStudno.Location = New System.Drawing.Point(126, 13)
        Me.txtStudno.Name = "txtStudno"
        Me.txtStudno.TabIndex = 1
        Me.txtStudno.Text = ""
        '
        'txtDetails
        '
        Me.txtDetails.Location = New System.Drawing.Point(126, 42)
        Me.txtDetails.Name = "txtDetails"
        Me.txtDetails.ReadOnly = True
        Me.txtDetails.Size = New System.Drawing.Size(370, 20)
        Me.txtDetails.TabIndex = 3
        Me.txtDetails.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 42)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Details"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.DataMember = Nothing
        '
        'cmbTerm
        '
        Me.cmbTerm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTerm.Items.AddRange(New Object() {"1st ", "2nd", "3rd", "4th"})
        Me.cmbTerm.Location = New System.Drawing.Point(126, 72)
        Me.cmbTerm.Name = "cmbTerm"
        Me.cmbTerm.Size = New System.Drawing.Size(68, 21)
        Me.cmbTerm.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(42, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 14)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Term "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(217, 77)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Due Amount"
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(292, 73)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.ReadOnly = True
        Me.txtAmount.Size = New System.Drawing.Size(52, 20)
        Me.txtAmount.TabIndex = 7
        Me.txtAmount.Text = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(351, 77)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Pay Date"
        '
        'dtpDP
        '
        Me.dtpDP.CustomFormat = "dd-MMM-yy"
        Me.dtpDP.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDP.Location = New System.Drawing.Point(407, 73)
        Me.dtpDP.Name = "dtpDP"
        Me.dtpDP.Size = New System.Drawing.Size(88, 20)
        Me.dtpDP.TabIndex = 9
        '
        'btnDone
        '
        Me.btnDone.Location = New System.Drawing.Point(93, 113)
        Me.btnDone.Name = "btnDone"
        Me.btnDone.TabIndex = 10
        Me.btnDone.Text = "&Done"
        '
        'btnExit
        '
        Me.btnExit.CausesValidation = False
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.Location = New System.Drawing.Point(338, 113)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.TabIndex = 11
        Me.btnExit.Text = "&Exit"
        '
        'frmPayment
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(509, 153)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnExit, Me.btnDone, Me.dtpDP, Me.Label5, Me.txtAmount, Me.Label4, Me.cmbTerm, Me.Label3, Me.txtDetails, Me.Label2, Me.txtStudno, Me.Label1})
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmPayment"
        Me.Text = "Payment"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub txtStudno_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtStudno.Validating
        If txtStudno.Text.Length = 0 Then
            ErrorProvider1.SetError(txtStudno, "Missing Student No.")
            e.Cancel = True
            Return
        End If

        Dim cmdstr As String
        cmdstr = "select  name,class from  students s, cstudents c where  s.studno = c.studno and s.studno = " & txtStudno.Text
        Dim cmd As New OleDbCommand(cmdstr, con)
        Dim dr As OleDbDataReader

        dr = cmd.ExecuteReader()

        If dr.Read() Then
            txtDetails.Text = dr.Item(0) & "," & dr.Item(1)
            classname = dr.Item(1)
        Else
            ErrorProvider1.SetError(txtStudno, "Sorry. Student Number Is Invalid.")
            e.Cancel = True
        End If
        dr.Close()
    End Sub

    Private Sub txtStudno_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtStudno.Validated
        ErrorProvider1.SetError(txtStudno, "")
    End Sub

    Private Sub cmbTerm_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles cmbTerm.Validating
        Dim cmdstr As String
        cmdstr = "select  amount from  installments where term = " & cmbTerm.SelectedIndex + 1 & " and  class = '" & classname & "'"
        Dim cmd As New OleDbCommand(cmdstr, con)
        amount = cmd.ExecuteScalar()
        If amount = 0 Then
            ErrorProvider1.SetError(cmbTerm, "Sorry. Term is not valid for this student.")
            e.Cancel = True
        End If
        txtAmount.Text = amount
    End Sub

    Private Sub cmbTerm_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbTerm.Validated
        ErrorProvider1.SetError(cmbTerm, "")
    End Sub

    Private Sub btnDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDone.Click
        Dim cmdstr As String
        cmdstr = " insert into payments values (" & txtStudno.Text & ",'" & classname & "'," & cmbTerm.SelectedIndex + 1 & "," & amount & ",'" & dtpDP.Text & "')"

        Try

            Dim cmd As New OleDbCommand(cmdstr, con)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Payment details added successfully.", "Status")
            txtStudno.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error")
        End Try
    End Sub
End Class
