


INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    101,
    'Alex Young',
    'alex.young@test.com',
    'pass123',
    DATEADD(YEAR, -16, DATEADD(DAY, -1, GETDATE())),
    DATEADD(DAY, -200, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    102,
    'Beth Minor',
    'beth.minor@test.com',
    'pass456',
    DATEADD(YEAR, -17, GETDATE()),
    DATEADD(DAY, -100, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    103,
    'Charlie Adult',
    'charlie.adult@test.com',
    'pass789',
    DATEADD(YEAR, -18, GETDATE()),
    DATEADD(DAY, -500, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    104,
    'Diana Recent',
    'diana.recent@test.com',
    'pass321',
    DATEADD(YEAR, -20, GETDATE()),
    DATEADD(DAY, -3, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    105,
    'Ethan NewEnroll',
    'ethan.newenroll@test.com',
    'pass654',
    DATEADD(YEAR, -22, GETDATE()),
    DATEADD(DAY, -15, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    106,
    'Fiona Boundary',
    'fiona.boundary@test.com',
    'pass987',
    DATEADD(YEAR, -23, GETDATE()),
    DATEADD(DAY, -30, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    107,
    'George Active',
    'george.active@test.com',
    'pass111',
    DATEADD(YEAR, -25, GETDATE()),
    DATEADD(DAY, -150, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    108,
    'Hannah Yearold',
    'hannah.yearold@test.com',
    'pass222',
    DATEADD(YEAR, -26, GETDATE()),
    DATEADD(DAY, -365, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    109,
    'Ian Veteran',
    'ian.veteran@test.com',
    'pass333',
    DATEADD(YEAR, -30, GETDATE()),
    DATEADD(DAY, -500, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    110,
    'Julia Unique',
    'julia.unique@test.com',
    'pass444',
    DATEADD(YEAR, -28, GETDATE()),
    DATEADD(DAY, -400, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    111,
    'Kevin Test',
    'kevin.test@test.com',
    'pass555',
    DATEADD(YEAR, -24, GETDATE()),
    DATEADD(DAY, -45, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    112,
    'Laura Sevenday',
    'laura.sevenday@test.com',
    'pass666',
    DATEADD(YEAR, -21, GETDATE()),
    DATEADD(DAY, -7, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    113,
    'Mike Updatable',
    'mike.updatable@test.com',
    'pass777',
    DATEADD(YEAR, -19, GETDATE()),
    DATEADD(DAY, -10, GETDATE())
);

INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
VALUES (
    114,
    'Nancy Senior',
    'nancy.senior@test.com',
    'pass888',
    DATEADD(YEAR, -35, GETDATE()),
    DATEADD(DAY, -800, GETDATE())
);

EXEC GetStudentDetails @Action = 'StudentDetails';
