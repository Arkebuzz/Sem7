
-- Процедура 2: выборка студентов конкретной группы
CREATE PROCEDURE GetStudentsByGroup
    @GroupName NVARCHAR(20)
AS
BEGIN
    SELECT ID, Name, Age, GroupName
    FROM Students
    WHERE GroupName = @GroupName;
END;
