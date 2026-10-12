
-- Процедура 1: выборка студентов по минимальному возрасту
CREATE PROCEDURE GetStudentsByMinAge
    @MinAge INT
AS
BEGIN
    SELECT ID, Name, Age, GroupName
    FROM Students
    WHERE Age >= @MinAge;
END;
