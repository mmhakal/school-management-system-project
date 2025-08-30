Public Class frmPaymentUpdate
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
    Friend WithEvents OleDbSelectCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbInsertCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbUpdateCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbDeleteCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents objdsPayment As dsPayment
    Friend WithEvents OleDbConnection1 As System.Data.OleDb.OleDbConnection
    Friend WithEvents OleDbDataAdapter1 As System.Data.OleDb.OleDbDataAdapter
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnCancelAll As System.Windows.Forms.Button
    Friend WithEvents lblSTUDNO As System.Windows.Forms.Label
    Friend WithEvents lblCLASS As System.Windows.Forms.Label
    Friend WithEvents lblTERM As System.Windows.Forms.Label
    Friend WithEvents editSTUDNO As System.Windows.Forms.TextBox
    Friend WithEvents editCLASS As System.Windows.Forms.TextBox
    Friend WithEvents editTERM As System.Windows.Forms.TextBox
    Friend WithEvents lblAMOUNT As System.Windows.Forms.Label
    Friend WithEvents lblDP As System.Windows.Forms.Label
    Friend WithEvents editAMOUNT As System.Windows.Forms.TextBox
    Friend WithEvents editDP As System.Windows.Forms.TextBox
    Friend WithEvents btnNavFirst As System.Windows.Forms.Button
    Friend WithEvents btnNavPrev As System.Windows.Forms.Button
    Friend WithEvents lblNavLocation As System.Windows.Forms.Label
    Friend WithEvents btnNavNext As System.Windows.Forms.Button
    Friend WithEvents btnLast As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.OleDbSelectCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.OleDbInsertCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.OleDbUpdateCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.OleDbDeleteCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.objdsPayment = New dsPayment()
        Me.OleDbConnection1 = New System.Data.OleDb.OleDbConnection()
        Me.OleDbDataAdapter1 = New System.Data.OleDb.OleDbDataAdapter()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnCancelAll = New System.Windows.Forms.Button()
        Me.lblSTUDNO = New System.Windows.Forms.Label()
        Me.lblCLASS = New System.Windows.Forms.Label()
        Me.lblTERM = New System.Windows.Forms.Label()
        Me.editSTUDNO = New System.Windows.Forms.TextBox()
        Me.editCLASS = New System.Windows.Forms.TextBox()
        Me.editTERM = New System.Windows.Forms.TextBox()
        Me.lblAMOUNT = New System.Windows.Forms.Label()
        Me.lblDP = New System.Windows.Forms.Label()
        Me.editAMOUNT = New System.Windows.Forms.TextBox()
        Me.editDP = New System.Windows.Forms.TextBox()
        Me.btnNavFirst = New System.Windows.Forms.Button()
        Me.btnNavPrev = New System.Windows.Forms.Button()
        Me.lblNavLocation = New System.Windows.Forms.Label()
        Me.btnNavNext = New System.Windows.Forms.Button()
        Me.btnLast = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        CType(Me.objdsPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OleDbSelectCommand1
        '
        Me.OleDbSelectCommand1.CommandText = "SELECT STUDNO, CLASS, TERM, AMOUNT, DP FROM PAYMENTS"
        Me.OleDbSelectCommand1.Connection = Me.OleDbConnection1
        '
        'OleDbInsertCommand1
        '
        Me.OleDbInsertCommand1.CommandText = "INSERT INTO PAYMENTS(STUDNO, CLASS, TERM, AMOUNT, DP) VALUES (?, ?, ?, ?, ?)"
        Me.OleDbInsertCommand1.Connection = Me.OleDbConnection1
        Me.OleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("STUDNO", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "STUDNO", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("CLASS", System.Data.OleDb.OleDbType.VarChar, 2, "CLASS"))
        Me.OleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("TERM", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(1, Byte), CType(0, Byte), "TERM", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("AMOUNT", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("DP", System.Data.OleDb.OleDbType.DBTimeStamp, 0, "DP"))
        '
        'OleDbUpdateCommand1
        '
        Me.OleDbUpdateCommand1.CommandText = "UPDATE PAYMENTS SET STUDNO = ?, CLASS = ?, TERM = ?, AMOUNT = ?, DP = ? WHERE (CL" & _
        "ASS = ?) AND (STUDNO = ?) AND (TERM = ?) AND (AMOUNT = ? OR ? IS NULL AND AMOUNT" & _
        " IS NULL) AND (DP = ? OR ? IS NULL AND DP IS NULL)"
        Me.OleDbUpdateCommand1.Connection = Me.OleDbConnection1
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("STUDNO", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "STUDNO", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("CLASS", System.Data.OleDb.OleDbType.VarChar, 2, "CLASS"))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("TERM", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(1, Byte), CType(0, Byte), "TERM", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("AMOUNT", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Current, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("DP", System.Data.OleDb.OleDbType.DBTimeStamp, 0, "DP"))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_CLASS", System.Data.OleDb.OleDbType.VarChar, 2, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "CLASS", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_STUDNO", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "STUDNO", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_TERM", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(1, Byte), CType(0, Byte), "TERM", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_AMOUNT", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_AMOUNT1", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_DP", System.Data.OleDb.OleDbType.DBTimeStamp, 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "DP", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_DP1", System.Data.OleDb.OleDbType.DBTimeStamp, 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "DP", System.Data.DataRowVersion.Original, Nothing))
        '
        'OleDbDeleteCommand1
        '
        Me.OleDbDeleteCommand1.CommandText = "DELETE FROM PAYMENTS WHERE (CLASS = ?) AND (STUDNO = ?) AND (TERM = ?) AND (AMOUN" & _
        "T = ? OR ? IS NULL AND AMOUNT IS NULL) AND (DP = ? OR ? IS NULL AND DP IS NULL)"
        Me.OleDbDeleteCommand1.Connection = Me.OleDbConnection1
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_CLASS", System.Data.OleDb.OleDbType.VarChar, 2, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "CLASS", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_STUDNO", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "STUDNO", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_TERM", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(1, Byte), CType(0, Byte), "TERM", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_AMOUNT", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_AMOUNT1", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(5, Byte), CType(0, Byte), "AMOUNT", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_DP", System.Data.OleDb.OleDbType.DBTimeStamp, 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "DP", System.Data.DataRowVersion.Original, Nothing))
        Me.OleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_DP1", System.Data.OleDb.OleDbType.DBTimeStamp, 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "DP", System.Data.DataRowVersion.Original, Nothing))
        '
        'objdsPayment
        '
        Me.objdsPayment.DataSetName = "dsPayment"
        Me.objdsPayment.Locale = New System.Globalization.CultureInfo("en-US")
        Me.objdsPayment.Namespace = "http://www.tempuri.org/dsPayment.xsd"
        '
        'OleDbConnection1
        '
        Me.OleDbConnection1.ConnectionString = "Provider=MSDAORA.1;Password=sm;User ID=sm"
        '
        'OleDbDataAdapter1
        '
        Me.OleDbDataAdapter1.DeleteCommand = Me.OleDbDeleteCommand1
        Me.OleDbDataAdapter1.InsertCommand = Me.OleDbInsertCommand1
        Me.OleDbDataAdapter1.SelectCommand = Me.OleDbSelectCommand1
        Me.OleDbDataAdapter1.TableMappings.AddRange(New System.Data.Common.DataTableMapping() {New System.Data.Common.DataTableMapping("Table", "PAYMENTS", New System.Data.Common.DataColumnMapping() {New System.Data.Common.DataColumnMapping("STUDNO", "STUDNO"), New System.Data.Common.DataColumnMapping("CLASS", "CLASS"), New System.Data.Common.DataColumnMapping("TERM", "TERM"), New System.Data.Common.DataColumnMapping("AMOUNT", "AMOUNT"), New System.Data.Common.DataColumnMapping("DP", "DP")})})
        Me.OleDbDataAdapter1.UpdateCommand = Me.OleDbUpdateCommand1
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(10, 10)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.TabIndex = 0
        Me.btnLoad.Text = "&Load"
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(365, 10)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.TabIndex = 1
        Me.btnUpdate.Text = "&Update"
        '
        'btnCancelAll
        '
        Me.btnCancelAll.Location = New System.Drawing.Point(365, 43)
        Me.btnCancelAll.Name = "btnCancelAll"
        Me.btnCancelAll.TabIndex = 2
        Me.btnCancelAll.Text = "Ca&ncel All"
        '
        'lblSTUDNO
        '
        Me.lblSTUDNO.Location = New System.Drawing.Point(10, 76)
        Me.lblSTUDNO.Name = "lblSTUDNO"
        Me.lblSTUDNO.TabIndex = 3
        Me.lblSTUDNO.Text = "STUDNO"
        '
        'lblCLASS
        '
        Me.lblCLASS.Location = New System.Drawing.Point(10, 109)
        Me.lblCLASS.Name = "lblCLASS"
        Me.lblCLASS.TabIndex = 4
        Me.lblCLASS.Text = "CLASS"
        '
        'lblTERM
        '
        Me.lblTERM.Location = New System.Drawing.Point(10, 142)
        Me.lblTERM.Name = "lblTERM"
        Me.lblTERM.TabIndex = 5
        Me.lblTERM.Text = "TERM"
        '
        'editSTUDNO
        '
        Me.editSTUDNO.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.objdsPayment, "PAYMENTS.STUDNO"))
        Me.editSTUDNO.Location = New System.Drawing.Point(120, 76)
        Me.editSTUDNO.Name = "editSTUDNO"
        Me.editSTUDNO.TabIndex = 6
        Me.editSTUDNO.Text = ""
        '
        'editCLASS
        '
        Me.editCLASS.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.objdsPayment, "PAYMENTS.CLASS"))
        Me.editCLASS.Location = New System.Drawing.Point(120, 109)
        Me.editCLASS.Name = "editCLASS"
        Me.editCLASS.TabIndex = 7
        Me.editCLASS.Text = ""
        '
        'editTERM
        '
        Me.editTERM.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.objdsPayment, "PAYMENTS.TERM"))
        Me.editTERM.Location = New System.Drawing.Point(120, 142)
        Me.editTERM.Name = "editTERM"
        Me.editTERM.TabIndex = 8
        Me.editTERM.Text = ""
        '
        'lblAMOUNT
        '
        Me.lblAMOUNT.Location = New System.Drawing.Point(230, 76)
        Me.lblAMOUNT.Name = "lblAMOUNT"
        Me.lblAMOUNT.TabIndex = 9
        Me.lblAMOUNT.Text = "AMOUNT"
        '
        'lblDP
        '
        Me.lblDP.Location = New System.Drawing.Point(230, 109)
        Me.lblDP.Name = "lblDP"
        Me.lblDP.TabIndex = 10
        Me.lblDP.Text = "DP"
        '
        'editAMOUNT
        '
        Me.editAMOUNT.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.objdsPayment, "PAYMENTS.AMOUNT"))
        Me.editAMOUNT.Location = New System.Drawing.Point(340, 76)
        Me.editAMOUNT.Name = "editAMOUNT"
        Me.editAMOUNT.TabIndex = 11
        Me.editAMOUNT.Text = ""
        '
        'editDP
        '
        Me.editDP.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.objdsPayment, "PAYMENTS.DP"))
        Me.editDP.Location = New System.Drawing.Point(340, 109)
        Me.editDP.Name = "editDP"
        Me.editDP.TabIndex = 12
        Me.editDP.Text = ""
        '
        'btnNavFirst
        '
        Me.btnNavFirst.Location = New System.Drawing.Point(195, 175)
        Me.btnNavFirst.Name = "btnNavFirst"
        Me.btnNavFirst.Size = New System.Drawing.Size(40, 23)
        Me.btnNavFirst.TabIndex = 13
        Me.btnNavFirst.Text = "<<"
        '
        'btnNavPrev
        '
        Me.btnNavPrev.Location = New System.Drawing.Point(235, 175)
        Me.btnNavPrev.Name = "btnNavPrev"
        Me.btnNavPrev.Size = New System.Drawing.Size(35, 23)
        Me.btnNavPrev.TabIndex = 14
        Me.btnNavPrev.Text = "<"
        '
        'lblNavLocation
        '
        Me.lblNavLocation.BackColor = System.Drawing.Color.White
        Me.lblNavLocation.Location = New System.Drawing.Point(270, 175)
        Me.lblNavLocation.Name = "lblNavLocation"
        Me.lblNavLocation.Size = New System.Drawing.Size(95, 23)
        Me.lblNavLocation.TabIndex = 15
        Me.lblNavLocation.Text = "No Records"
        Me.lblNavLocation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnNavNext
        '
        Me.btnNavNext.Location = New System.Drawing.Point(365, 175)
        Me.btnNavNext.Name = "btnNavNext"
        Me.btnNavNext.Size = New System.Drawing.Size(35, 23)
        Me.btnNavNext.TabIndex = 16
        Me.btnNavNext.Text = ">"
        '
        'btnLast
        '
        Me.btnLast.Location = New System.Drawing.Point(400, 175)
        Me.btnLast.Name = "btnLast"
        Me.btnLast.Size = New System.Drawing.Size(40, 23)
        Me.btnLast.TabIndex = 17
        Me.btnLast.Text = ">>"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(195, 208)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.TabIndex = 18
        Me.btnAdd.Text = "&Add"
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(280, 208)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.TabIndex = 19
        Me.btnDelete.Text = "&Delete"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(365, 208)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.TabIndex = 20
        Me.btnCancel.Text = "&Cancel"
        '
        'frmPaymentUpdate
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(506, 239)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.btnLoad, Me.btnUpdate, Me.btnCancelAll, Me.lblSTUDNO, Me.lblCLASS, Me.lblTERM, Me.editSTUDNO, Me.editCLASS, Me.editTERM, Me.lblAMOUNT, Me.lblDP, Me.editAMOUNT, Me.editDP, Me.btnNavFirst, Me.btnNavPrev, Me.lblNavLocation, Me.btnNavNext, Me.btnLast, Me.btnAdd, Me.btnDelete, Me.btnCancel})
        Me.Name = "frmPaymentUpdate"
        Me.Text = "frmPaymentUpdate"
        CType(Me.objdsPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.BindingContext(objdsPayment, "PAYMENTS").CancelCurrentEdit()
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If (Me.BindingContext(objdsPayment, "PAYMENTS").Count > 0) Then
            Me.BindingContext(objdsPayment, "PAYMENTS").RemoveAt(Me.BindingContext(objdsPayment, "PAYMENTS").Position)
            Me.objdsPayment_PositionChanged()
        End If

    End Sub
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Try
            'Clear out the current edits
            Me.BindingContext(objdsPayment, "PAYMENTS").EndCurrentEdit()
            Me.BindingContext(objdsPayment, "PAYMENTS").AddNew()
        Catch eEndEdit As System.Exception
            System.Windows.Forms.MessageBox.Show(eEndEdit.Message)
        End Try
        Me.objdsPayment_PositionChanged()
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            'Attempt to update the datasource.
            Me.UpdateDataSet()
        Catch eUpdate As System.Exception
            'Add your error handling code here.
            'Display error message, if any.
            System.Windows.Forms.MessageBox.Show(eUpdate.Message)
        End Try
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        Try
            'Attempt to load the dataset.
            Me.LoadDataSet()
        Catch eLoad As System.Exception
            'Add your error handling code here.
            'Display error message, if any.
            System.Windows.Forms.MessageBox.Show(eLoad.Message)
        End Try
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnNavFirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNavFirst.Click
        Me.BindingContext(objdsPayment, "PAYMENTS").Position = 0
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnLast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLast.Click
        Me.BindingContext(objdsPayment, "PAYMENTS").Position = (Me.objdsPayment.Tables("PAYMENTS").Rows.Count - 1)
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnNavPrev_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNavPrev.Click
        Me.BindingContext(objdsPayment, "PAYMENTS").Position = (Me.BindingContext(objdsPayment, "PAYMENTS").Position - 1)
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub btnNavNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNavNext.Click
        Me.BindingContext(objdsPayment, "PAYMENTS").Position = (Me.BindingContext(objdsPayment, "PAYMENTS").Position + 1)
        Me.objdsPayment_PositionChanged()

    End Sub
    Private Sub objdsPayment_PositionChanged()
        Me.lblNavLocation.Text = (((Me.BindingContext(objdsPayment, "PAYMENTS").Position + 1).ToString + " of  ") _
                    + Me.BindingContext(objdsPayment, "PAYMENTS").Count.ToString)

    End Sub
    Private Sub btnCancelAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelAll.Click
        Me.objdsPayment.RejectChanges()

    End Sub
    Public Sub UpdateDataSet()
        'Create a new dataset to hold the changes that have been made to the main dataset.
        Dim objDataSetChanges As dsPayment = New dsPayment()
        'Stop any current edits.
        Me.BindingContext(objdsPayment, "PAYMENTS").EndCurrentEdit()
        'Get the changes that have been made to the main dataset.
        objDataSetChanges = CType(objdsPayment.GetChanges, dsPayment)
        'Check to see if any changes have been made.
        If (Not (objDataSetChanges) Is Nothing) Then
            Try
                'There are changes that need to be made, so attempt to update the datasource by
                'calling the update method and passing the dataset and any parameters.
                Me.UpdateDataSource(objDataSetChanges)
                objdsPayment.Merge(objDataSetChanges)
                objdsPayment.AcceptChanges()
            Catch eUpdate As System.Exception
                'Add your error handling code here.
                Throw eUpdate
            End Try
            'Add your code to check the returned dataset for any errors that may have been
            'pushed into the row object's error.
        End If

    End Sub
    Public Sub LoadDataSet()
        'Create a new dataset to hold the records returned from the call to FillDataSet.
        'A temporary dataset is used because filling the existing dataset would
        'require the databindings to be rebound.
        Dim objDataSetTemp As dsPayment
        objDataSetTemp = New dsPayment()
        Try
            'Attempt to fill the temporary dataset.
            Me.FillDataSet(objDataSetTemp)
        Catch eFillDataSet As System.Exception
            'Add your error handling code here.
            Throw eFillDataSet
        End Try
        Try
            'Empty the old records from the dataset.
            objdsPayment.Clear()
            'Merge the records into the main dataset.
            objdsPayment.Merge(objDataSetTemp)
        Catch eLoadMerge As System.Exception
            'Add your error handling code here.
            Throw eLoadMerge
        End Try

    End Sub
    Public Sub UpdateDataSource(ByVal ChangedRows As dsPayment)
        Try
            'The data source only needs to be updated if there are changes pending.
            If (Not (ChangedRows) Is Nothing) Then
                'Open the connection.
                Me.OleDbConnection1.Open()
                'Attempt to update the data source.
                OleDbDataAdapter1.Update(ChangedRows)
            End If
        Catch updateException As System.Exception
            'Add your error handling code here.
            Throw updateException
        Finally
            'Close the connection whether or not the exception was thrown.
            Me.OleDbConnection1.Close()
        End Try

    End Sub
    Public Sub FillDataSet(ByVal dataSet As dsPayment)
        'Turn off constraint checking before the dataset is filled.
        'This allows the adapters to fill the dataset without concern
        'for dependencies between the tables.
        dataSet.EnforceConstraints = False
        Try
            'Open the connection.
            Me.OleDbConnection1.Open()
            'Attempt to fill the dataset through the OleDbDataAdapter1.
            Me.OleDbDataAdapter1.Fill(dataSet)
        Catch fillException As System.Exception
            'Add your error handling code here.
            Throw fillException
        Finally
            'Turn constraint checking back on.
            dataSet.EnforceConstraints = True
            'Close the connection whether or not the exception was thrown.
            Me.OleDbConnection1.Close()
        End Try

    End Sub
End Class
