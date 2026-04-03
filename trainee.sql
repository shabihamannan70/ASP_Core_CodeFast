use TraineeDb
go

CREATE PROCEDURE InsertInstructor
    @Name NVARCHAR(50),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100),
    @Photo NVARCHAR(100),
    @CourseId INT
AS
BEGIN
    INSERT INTO Instructors (Name, Phone, Email, Photo, CourseId)
    VALUES (@Name, @Phone, @Email, @Photo, @CourseId);
END

GO
CREATE PROCEDURE UpdateInstructor
    @InstructorId INT,
    @Name NVARCHAR(50),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100),
    @Photo NVARCHAR(100),
    @CourseId INT
AS
BEGIN
    UPDATE Instructors
    SET Name = @Name,
        Phone = @Phone,
        Email = @Email,
        Photo = @Photo,
        CourseId = @CourseId
    WHERE InstructorId = @InstructorId;
END
GO

CREATE PROCEDURE DeleteInstructor
    @InstructorId INT
AS
BEGIN
    DELETE FROM Instructors
    WHERE InstructorId = @InstructorId;
END
GO


