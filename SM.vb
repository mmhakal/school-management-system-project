Imports System.Data.OleDb
Module SM
    Public constr As String = "provider=msdaora;user id=sm;password=sm"
    Public con As New OleDbConnection(constr)
    Sub main()
        con.Open()
        Dim f As New Form1()
        f.ShowDialog()
    End Sub

    Public Function GetStudNo() As Integer
        Dim cmd As New OleDbCommand("select  nvl(max(studno),0) + 1 from students", con)
        Dim studno As Integer
        studno = cmd.ExecuteScalar()
        Return studno
    End Function

    Public Function GetRollno(ByVal classname As String, ByVal Section As String) As Integer
        Dim cmd As New OleDbCommand("select  nvl(max(rollno),0) + 1 from cstudents  where  class = '" & classname & "'  and section = '" & Section & "'", con)
        Dim rollno As Integer
        rollno = cmd.ExecuteScalar()
        Return rollno
    End Function


    Public Function GetClassString(ByVal idx As Integer) As String
        Select Case idx
            Case 0
                Return "L"
            Case 1
                Return "U"
            Case Else
                Return Convert.ToString(idx - 1)
        End Select
    End Function
End Module
