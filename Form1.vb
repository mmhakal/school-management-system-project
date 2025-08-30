Public Class Form1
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
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem6 As System.Windows.Forms.MenuItem
    Friend WithEvents mnuInstallment As System.Windows.Forms.MenuItem
    Friend WithEvents mnuPayment As System.Windows.Forms.MenuItem
    Friend WithEvents mnuAdmission As System.Windows.Forms.MenuItem
    Friend WithEvents mnuLeaving As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
    Friend WithEvents mnuStudentQuery As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem5 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem7 As System.Windows.Forms.MenuItem
    Friend WithEvents mnuPaymentMaintenance As System.Windows.Forms.MenuItem
    Friend WithEvents mnuInstMaint As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem8 As System.Windows.Forms.MenuItem
    Friend WithEvents mnuStudReport As System.Windows.Forms.MenuItem
    Friend WithEvents mnuMarksSheet As System.Windows.Forms.MenuItem
    Friend WithEvents mnuStudClass As System.Windows.Forms.MenuItem
    Friend WithEvents mnuGraphClassStudents As System.Windows.Forms.MenuItem
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.MainMenu1 = New System.Windows.Forms.MainMenu()
        Me.MenuItem1 = New System.Windows.Forms.MenuItem()
        Me.mnuAdmission = New System.Windows.Forms.MenuItem()
        Me.mnuLeaving = New System.Windows.Forms.MenuItem()
        Me.MenuItem4 = New System.Windows.Forms.MenuItem()
        Me.mnuStudentQuery = New System.Windows.Forms.MenuItem()
        Me.MenuItem2 = New System.Windows.Forms.MenuItem()
        Me.mnuPayment = New System.Windows.Forms.MenuItem()
        Me.mnuInstallment = New System.Windows.Forms.MenuItem()
        Me.MenuItem5 = New System.Windows.Forms.MenuItem()
        Me.MenuItem3 = New System.Windows.Forms.MenuItem()
        Me.MenuItem6 = New System.Windows.Forms.MenuItem()
        Me.MenuItem7 = New System.Windows.Forms.MenuItem()
        Me.mnuPaymentMaintenance = New System.Windows.Forms.MenuItem()
        Me.mnuInstMaint = New System.Windows.Forms.MenuItem()
        Me.MenuItem8 = New System.Windows.Forms.MenuItem()
        Me.mnuStudReport = New System.Windows.Forms.MenuItem()
        Me.mnuMarksSheet = New System.Windows.Forms.MenuItem()
        Me.mnuStudClass = New System.Windows.Forms.MenuItem()
        Me.mnuGraphClassStudents = New System.Windows.Forms.MenuItem()
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3, Me.MenuItem7, Me.MenuItem8})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuAdmission, Me.mnuLeaving, Me.MenuItem4, Me.mnuStudentQuery})
        Me.MenuItem1.Text = "Students"
        '
        'mnuAdmission
        '
        Me.mnuAdmission.Index = 0
        Me.mnuAdmission.Text = "Admission..."
        '
        'mnuLeaving
        '
        Me.mnuLeaving.Index = 1
        Me.mnuLeaving.Text = "Leaving.."
        '
        'MenuItem4
        '
        Me.MenuItem4.Index = 2
        Me.MenuItem4.Text = "-"
        '
        'mnuStudentQuery
        '
        Me.mnuStudentQuery.Index = 3
        Me.mnuStudentQuery.Text = "Query..."
        '
        'MenuItem2
        '
        Me.MenuItem2.Index = 1
        Me.MenuItem2.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuPayment, Me.mnuInstallment, Me.MenuItem5})
        Me.MenuItem2.Text = "Fees"
        '
        'mnuPayment
        '
        Me.mnuPayment.Index = 0
        Me.mnuPayment.Text = "Payment"
        '
        'mnuInstallment
        '
        Me.mnuInstallment.Index = 1
        Me.mnuInstallment.Text = "Installments..."
        '
        'MenuItem5
        '
        Me.MenuItem5.Index = 2
        Me.MenuItem5.Text = "-"
        '
        'MenuItem3
        '
        Me.MenuItem3.Index = 2
        Me.MenuItem3.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem6})
        Me.MenuItem3.Text = "Marks"
        '
        'MenuItem6
        '
        Me.MenuItem6.Index = 0
        Me.MenuItem6.Text = "Test Result..."
        '
        'MenuItem7
        '
        Me.MenuItem7.Index = 3
        Me.MenuItem7.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuPaymentMaintenance, Me.mnuInstMaint})
        Me.MenuItem7.Text = "Maintenance"
        '
        'mnuPaymentMaintenance
        '
        Me.mnuPaymentMaintenance.Index = 0
        Me.mnuPaymentMaintenance.Text = "Payment"
        '
        'mnuInstMaint
        '
        Me.mnuInstMaint.Index = 1
        Me.mnuInstMaint.Text = "Installment"
        '
        'MenuItem8
        '
        Me.MenuItem8.Index = 4
        Me.MenuItem8.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuStudReport, Me.mnuMarksSheet, Me.mnuStudClass, Me.mnuGraphClassStudents})
        Me.MenuItem8.Text = "Reports"
        '
        'mnuStudReport
        '
        Me.mnuStudReport.Index = 0
        Me.mnuStudReport.Text = "Students Report"
        '
        'mnuMarksSheet
        '
        Me.mnuMarksSheet.Index = 1
        Me.mnuMarksSheet.Text = "Marks Sheet"
        '
        'mnuStudClass
        '
        Me.mnuStudClass.Index = 2
        Me.mnuStudClass.Text = "Students of Class"
        '
        'mnuGraphClassStudents
        '
        Me.mnuGraphClassStudents.Index = 3
        Me.mnuGraphClassStudents.Text = "Graph of Class Students"
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(642, 256)
        Me.Menu = Me.MainMenu1
        Me.Name = "Form1"
        Me.Text = "School Manager"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized

    End Sub

#End Region

    Private Sub mnuInstallment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInstallment.Click
        Dim f As New frmNewInstallment()
        f.ShowDialog()
    End Sub

    Private Sub mnuPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPayment.Click
        Dim f As New frmPayment()
        f.ShowDialog()
    End Sub

    
    Private Sub mnuAdmission_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAdmission.Click
        Dim f As New frmAdmission()
        f.ShowDialog()
    End Sub

    Private Sub mnuLeaving_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLeaving.Click
        Dim f As New frmDeleteStudent()
        f.ShowDialog()
    End Sub

    Private Sub mnuStudentQuery_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStudentQuery.Click
        Dim f As New frmStudentQuery()
        f.ShowDialog()
    End Sub

    Private Sub mnuPaymentMaintenance_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPaymentMaintenance.Click
        Dim f As New frmPaymentUpdate()
        f.ShowDialog()
    End Sub

    Private Sub mnuInstMaint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInstMaint.Click
        Dim f As New frmInstMaint()
        f.ShowDialog()
    End Sub

    Private Sub mnuGraphClassStudents_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGraphClassStudents.Click
        Dim f As New frmClassGraph()
        f.ShowDialog()
    End Sub

    Private Sub mnuStudReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStudReport.Click
        Dim f As New frmStudentsReport()
        f.ShowDialog()
    End Sub

    Private Sub mnuMarksSheet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMarksSheet.Click
        Dim f As New frmMarksSheet()
        f.ShowDialog()
    End Sub

    Private Sub mnuStudClass_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStudClass.Click
        Dim f As New frmClassReport()
        f.ShowDialog()
    End Sub
End Class
