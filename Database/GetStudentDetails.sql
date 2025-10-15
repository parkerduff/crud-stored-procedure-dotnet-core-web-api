CREATE PROCEDURE GetStudentDetails
    @Action VARCHAR(50),
    @Id INT = NULL,
    @Name NVARCHAR(100) = NULL,
    @Email NVARCHAR(100) = NULL,
    @Password NVARCHAR(100) = NULL,
    @DateofBirth DATETIME = NULL,
    @DateofJoining DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Age INT;
    DECLARE @IsAdult BIT;
    DECLARE @EnrollmentStatus NVARCHAR(50);
    DECLARE @DaysSinceJoining INT;
    
    IF @Action = 'StudentDetails'
    BEGIN
        SELECT 
            Id,
            Name,
            Email,
            Password,
            DateofBirth,
            DateofJoining,
            DATEDIFF(YEAR, DateofBirth, GETDATE()) AS Age,
            CASE 
                WHEN DATEDIFF(YEAR, DateofBirth, GETDATE()) >= 18 THEN 'Adult'
                ELSE 'Minor'
            END AS AgeCategory,
            DATEDIFF(DAY, DateofJoining, GETDATE()) AS DaysSinceJoining,
            CASE 
                WHEN DATEDIFF(DAY, DateofJoining, GETDATE()) < 30 THEN 'New'
                WHEN DATEDIFF(DAY, DateofJoining, GETDATE()) < 365 THEN 'Active'
                ELSE 'Veteran'
            END AS EnrollmentStatus
        FROM StudentDetails
        ORDER BY DateofJoining DESC;
    END
    
    ELSE IF @Action = 'StudentData'
    BEGIN
        SELECT 
            Id,
            Name,
            Email,
            Password,
            DateofBirth,
            DateofJoining,
            DATEDIFF(YEAR, DateofBirth, GETDATE()) AS Age,
            CASE 
                WHEN DATEDIFF(YEAR, DateofBirth, GETDATE()) >= 18 THEN 'Adult'
                ELSE 'Minor'
            END AS AgeCategory,
            DATEDIFF(DAY, DateofJoining, GETDATE()) AS DaysSinceJoining
        FROM StudentDetails
        WHERE Id = @Id;
    END
    
    ELSE IF @Action = 'AddStudent'
    BEGIN
        SET @Age = DATEDIFF(YEAR, @DateofBirth, GETDATE());
        
        IF @Age < 16
        BEGIN
            RAISERROR('Student must be at least 16 years old to enroll', 16, 1);
            RETURN;
        END
        
        IF EXISTS (SELECT 1 FROM StudentDetails WHERE Email = @Email)
        BEGIN
            RAISERROR('Email already exists in the system', 16, 1);
            RETURN;
        END
        
        IF @DateofJoining > GETDATE()
        BEGIN
            RAISERROR('Date of joining cannot be in the future', 16, 1);
            RETURN;
        END
        
        INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
        VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining);
    END
    
    ELSE IF @Action = 'UpdateStudent'
    BEGIN
        SET @Age = DATEDIFF(YEAR, @DateofBirth, GETDATE());
        
        IF @Age < 16
        BEGIN
            RAISERROR('Student must be at least 16 years old', 16, 1);
            RETURN;
        END
        
        IF EXISTS (SELECT 1 FROM StudentDetails WHERE Email = @Email AND Id != @Id)
        BEGIN
            RAISERROR('Email already exists for another student', 16, 1);
            RETURN;
        END
        
        DECLARE @CurrentDateofJoining DATETIME;
        SELECT @CurrentDateofJoining = DateofJoining FROM StudentDetails WHERE Id = @Id;
        
        IF @CurrentDateofJoining IS NOT NULL AND @DateofJoining != @CurrentDateofJoining
        BEGIN
            SET @DaysSinceJoining = DATEDIFF(DAY, @CurrentDateofJoining, GETDATE());
            IF @DaysSinceJoining > 30
            BEGIN
                RAISERROR('Cannot modify joining date for students enrolled more than 30 days ago', 16, 1);
                RETURN;
            END
        END
        
        UPDATE StudentDetails
        SET Name = @Name,
            Email = @Email,
            Password = @Password,
            DateofBirth = @DateofBirth,
            DateofJoining = @DateofJoining
        WHERE Id = @Id;
    END
    
    ELSE IF @Action = 'DeleteStudent'
    BEGIN
        SELECT @DaysSinceJoining = DATEDIFF(DAY, DateofJoining, GETDATE())
        FROM StudentDetails
        WHERE Id = @Id;
        
        IF @DaysSinceJoining < 7
        BEGIN
            RAISERROR('Cannot delete students who joined within the last 7 days', 16, 1);
            RETURN;
        END
        
        DELETE FROM StudentDetails WHERE Id = @Id;
    END
END
