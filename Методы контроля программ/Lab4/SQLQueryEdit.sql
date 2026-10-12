ALTER PROCEDURE GetStudentsByMinAge
    @MinAge INT
AS
BEGIN
    SELECT ID, Name, Age, GroupName
    FROM Students
    WHERE Age >= @MinAge;   -- было >=
END;
GO