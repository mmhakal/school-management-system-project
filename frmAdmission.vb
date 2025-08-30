Imports System.Data.OleDb
Public Class frmAdmission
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
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtFname As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpDJ As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmbClass As System.Windows.Forms.ComboBox
    Friend WithEvents cmbSection As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtYear As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btnDone As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents txtDB As System.Windows.Forms.TextBox
    Friend WithEvents cmbGender As System.Windows.Forms.ComboBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtDB = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtFname = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDJ = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbGender = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbClass = New System.Windows.Forms.ComboBox()
        Me.cmbSection = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnDone = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(40, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student's Name"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(124, 13)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(176, 20)
        Me.txtName.TabIndex = 1
        Me.txtName.Text = ""
        '
        'txtDB
        '
        Me.txtDB.Location = New System.Drawing.Point(404, 16)
        Me.txtDB.Name = "txtDB"
        Me.txtDB.Size = New System.Drawing.Size(111, 20)
        Me.txtDB.TabIndex = 3
        Me.txtDB.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(322, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Date of Birth"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(322, 47)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Date of Joining"
        '
        'txtFname
        '
        Me.txtFname.Location = New System.Drawing.Point(125, 43)
        Me.txtFname.Name = "txtFname"
        Me.txtFname.Size = New System.Drawing.Size(176, 20)
        Me.txtFname.TabIndex = 5
        Me.txtFname.Text = ""
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(40, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Father's Name"
        '
        'dtpDJ
        '
        Me.dtpDJ.CustomFormat = "dd-MMM-yy"
        Me.dtpDJ.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDJ.Location = New System.Drawing.Point(405, 44)
        Me.dtpDJ.Name = "dtpDJ"
        Me.dtpDJ.Size = New System.Drawing.Size(113, 20)
        Me.dtpDJ.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(40, 74)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(42, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Gender"
        '
        'cmbGender
        '
        Me.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGender.Items.AddRange(New Object() {"Male", "Female"})
        Me.cmbGender.Location = New System.Drawing.Point(126, 73)
        Me.cmbGender.Name = "cmbGender"
        Me.cmbGender.Size = New System.Drawing.Size(121, 21)
        Me.cmbGender.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(322, 77)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(33, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Class"
        '
        'cmbClass
        '
        Me.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClass.Items.AddRange(New Object() {"LKG", "UKG", "1st ", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th", "10th"})
        Me.cmbClass.Location = New System.Drawing.Point(406, 75)
        Me.cmbClass.Name = "cmbClass"
        Me.cmbClass.Size = New System.Drawing.Size(112, 21)
        Me.cmbClass.TabIndex = 11
        '
        'cmbSection
        '
        Me.cmbSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSection.Items.AddRange(New Object() {"A", "B", "C", "D"})
        Me.cmbSection.Location = New System.Drawing.Point(124, 108)
        Me.cmbSection.Name = "cmbSection"
        Me.cmbSection.Size = New System.Drawing.Size(121, 21)
        Me.cmbSection.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(40, 110)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(42, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Section"
        '
        'txtYear
        '
        Me.txtYear.Location = New System.Drawing.Point(406, 110)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(111, 20)
        Me.txtYear.TabIndex = 15
        Me.txtYear.Text = ""
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(322, 111)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(54, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Acd. Year"
        '
        'btnDone
        '
        Me.btnDone.Location = New System.Drawing.Point(100, 148)
        Me.btnDone.Name = "btnDone"
        Me.btnDone.TabIndex = 16
        Me.btnDone.Text = "&Done"
        '
        'btnExit
        '
        Me.btnExit.CausesValidation = False
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.Location = New System.Drawing.Point(351, 150)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.TabIndex = 17
        Me.btnExit.Text = "&Exit"
        '
        'frmAdmission
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(539, 185)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnExit, Me.btnDone, Me.txtYear, Me.Label8, Me.cmbSection, Me.Label7, Me.cmbClass, Me.Label6, Me.cmbGender, Me.Label5, Me.dtpDJ, Me.Label3, Me.txtFname, Me.Label4, Me.txtDB, Me.Label2, Me.txtName, Me.Label1})
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmAdmission"
        Me.Text = "New Admission"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub btnDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDone.Click
        Dim cmdstr As String
        Dim studno As Integer
        Try
            studno = GetStudNo()
            cmdstr = "insert into students values(" & studno & _
                          ",'" & txtName.Text & "','" & txtDB.Text & "','" _
                          & txtFname.Text & "','" & dtpDJ.Text & "','" & _
                          cmbGender.Text.Substring(0, 1) & "')"
            Dim cmd As New OleDbCommand(cmdstr, con)
            cmd.ExecuteNonQuery()

            Dim rollno As Integer
            rollno = GetRollno(GetClassString(cmbClass.SelectedIndex), cmbSection.Text)
            cmdstr = "insert into cstudents values(" & studno & _
                ",'" & GetClassString(cmbClass.SelectedIndex) & "','" & cmbSection.Text & _
                "'," & rollno & "," & txtYear.Text & ")"

            cmd.CommandText = cmdstr
            cmd.ExecuteNonQuery()

            MessageBox.Show("Admission Completed Successfully.", "Status")
            clearform()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error")
        End Try
    End Sub

    Sub clearform()
        txtName.Clear()
        txtFname.Clear()
        txtYear.Text = Now.Year
        txtDB.Clear()
        dtpDJ.Value = Now
        cmbClass.SelectedIndex = 0
        cmbSection.SelectedIndex = 0
        cmbGender.SelectedIndex = 0
        txtName.Focus()
    End Sub
    Private Sub frmAdmission_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        txtYear.Text = Now.Year
    End Sub
End Class
