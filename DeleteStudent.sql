create or replace procedure  deletestudent(sno number) is
begin
    delete from payments where studno = sno;
    delete from marks where studno = sno;
    delete from cstudents where studno = sno;
    delete from students where studno = sno;
    commit;
end;
/
