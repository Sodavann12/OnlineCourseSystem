/* =====================================================================
   IT Online Course Selling Management System  -  SQL Server script
   Run the whole file in SSMS (Ctrl+A, then F5). It is safe to re-run:
   it drops and recreates the database, so all data is reset.

   UML class  ->  table
   ---------------------------------------------------------------
   User (abstract) + Admin + Instructor + Student  ->  Users (Role column)
   Category    ->  Categories
   Course      ->  Courses
   Lesson      ->  Lessons        (deleted automatically with its Course)
   Enrollment  ->  Enrollments
   Payment     ->  Payments       (one payment per enrollment)
   Review      ->  Reviews
   EnrollmentStatus / PaymentStatus enums  ->  CHECK constraints

   Sample logins (password is stored as a SHA-256 hash):
     admin01    / admin123
     teacher01  / teacher123   (teacher02, teacher03 the same)
     student01  / student123   (student01 ... student06 the same)

   C# side: hash the typed password the same way before comparing:
     Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)))
   ===================================================================== */

USE master;
GO

IF DB_ID(N'OnlineCourseDB') IS NOT NULL
BEGIN
    ALTER DATABASE OnlineCourseDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE OnlineCourseDB;
END
GO

CREATE DATABASE OnlineCourseDB;
GO

USE OnlineCourseDB;
GO

/* ---------------------------------------------------------------------
   1. TABLES
   --------------------------------------------------------------------- */

-- One table for the abstract User and its three subclasses.
-- Phone/Email are used by Student, Specialty by Instructor (NULL otherwise).
CREATE TABLE Users (
    UserID        INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Username      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash  NVARCHAR(128) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL
                  CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Instructor', N'Student')),
    Phone         NVARCHAR(20)  NULL,
    Email         NVARCHAR(100) NULL,
    Specialty     NVARCHAR(100) NULL
);
GO

CREATE TABLE Categories (
    CategoryID    INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    CategoryName  NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
GO

CREATE TABLE Courses (
    CourseID      INT IDENTITY(1,1) CONSTRAINT PK_Courses PRIMARY KEY,
    CourseName    NVARCHAR(150)  NOT NULL,
    Description   NVARCHAR(1000) NULL,
    Price         DECIMAL(10,2)  NOT NULL CONSTRAINT CK_Courses_Price CHECK (Price >= 0),
    InstructorID  INT NOT NULL CONSTRAINT FK_Courses_Instructor REFERENCES Users(UserID),
    CategoryID    INT NOT NULL CONSTRAINT FK_Courses_Category   REFERENCES Categories(CategoryID)
);
GO

-- Composition: a lesson cannot exist without its course.
CREATE TABLE Lessons (
    LessonID      INT IDENTITY(1,1) CONSTRAINT PK_Lessons PRIMARY KEY,
    Title         NVARCHAR(150)  NOT NULL,
    Content       NVARCHAR(2000) NULL,
    CourseID      INT NOT NULL
                  CONSTRAINT FK_Lessons_Course REFERENCES Courses(CourseID) ON DELETE CASCADE,
    VideoUrl      NVARCHAR(300)  NULL
);
GO

CREATE TABLE Enrollments (
    EnrollmentID    INT IDENTITY(1,1) CONSTRAINT PK_Enrollments PRIMARY KEY,
    StudentID       INT NOT NULL CONSTRAINT FK_Enrollments_Student REFERENCES Users(UserID),
    CourseID        INT NOT NULL CONSTRAINT FK_Enrollments_Course  REFERENCES Courses(CourseID),
    EnrollmentDate  DATETIME NOT NULL CONSTRAINT DF_Enrollments_Date DEFAULT (GETDATE()),
    Status          NVARCHAR(20) NOT NULL CONSTRAINT DF_Enrollments_Status DEFAULT (N'Pending')
                    CONSTRAINT CK_Enrollments_Status CHECK (Status IN (N'Pending', N'Active', N'Cancelled')),
    CONSTRAINT UQ_Enrollments_Student_Course UNIQUE (StudentID, CourseID)   -- no double purchase
);
GO

-- UNIQUE on EnrollmentID gives the 1-to-1 link Enrollment - Payment.
CREATE TABLE Payments (
    PaymentID       INT IDENTITY(1,1) CONSTRAINT PK_Payments PRIMARY KEY,
    EnrollmentID    INT NOT NULL,
    Amount          DECIMAL(10,2) NOT NULL CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
    PaymentDate     DATETIME NOT NULL CONSTRAINT DF_Payments_Date DEFAULT (GETDATE()),
    PaymentStatus   NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'Pending')
                    CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN (N'Pending', N'Paid', N'Failed')),
    CONSTRAINT FK_Payments_Enrollment FOREIGN KEY (EnrollmentID) REFERENCES Enrollments(EnrollmentID),
    CONSTRAINT UQ_Payments_Enrollment UNIQUE (EnrollmentID)
);
GO

CREATE TABLE Reviews (
    ReviewID      INT IDENTITY(1,1) CONSTRAINT PK_Reviews PRIMARY KEY,
    StudentID     INT NOT NULL CONSTRAINT FK_Reviews_Student REFERENCES Users(UserID),
    CourseID      INT NOT NULL CONSTRAINT FK_Reviews_Course  REFERENCES Courses(CourseID),
    Rating        INT NOT NULL CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5),
    Comment       NVARCHAR(500) NULL,
    CONSTRAINT UQ_Reviews_Student_Course UNIQUE (StudentID, CourseID)       -- one review per course
);
GO

/* ---------------------------------------------------------------------
   2. SAMPLE DATA
   The database was just created, so identity values start at 1 and the
   numeric IDs below are predictable.
   --------------------------------------------------------------------- */

-- Users: 1 = admin, 2-4 = instructors, 5-10 = students
INSERT INTO Users (FullName, Username, PasswordHash, Role, Phone, Email, Specialty) VALUES
(N'System Admin',    N'admin01',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'),   2), N'Admin',      NULL,          NULL,                     NULL),
(N'Chan Sophea',     N'teacher01', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'teacher123'), 2), N'Instructor', N'012 111 222', N'sophea@example.com',    N'Web Development'),
(N'Keo Vannak',      N'teacher02', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'teacher123'), 2), N'Instructor', N'012 333 444', N'vannak@example.com',    N'Databases and Programming'),
(N'Lim Sreyneang',   N'teacher03', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'teacher123'), 2), N'Instructor', N'012 555 666', N'sreyneang@example.com', N'Networking and Security'),
(N'Sok Dara',        N'student01', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 001', N'dara@example.com',      NULL),
(N'Chea Sreymom',    N'student02', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 002', N'sreymom@example.com',   NULL),
(N'Meas Piseth',     N'student03', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 003', N'piseth@example.com',    NULL),
(N'Ly Kunthea',      N'student04', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 004', N'kunthea@example.com',   NULL),
(N'Heng Vibol',      N'student05', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 005', N'vibol@example.com',     NULL),
(N'Sam Nita',        N'student06', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'student123'), 2), N'Student',    N'096 100 006', N'nita@example.com',      NULL);
GO

INSERT INTO Categories (CategoryName) VALUES
(N'Web Development'),          -- 1
(N'Mobile Development'),       -- 2
(N'Database'),                 -- 3
(N'Networking'),               -- 4
(N'Programming Fundamentals'), -- 5
(N'Cyber Security');           -- 6
GO

-- Courses: (name, description, price, InstructorID, CategoryID)
INSERT INTO Courses (CourseName, Description, Price, InstructorID, CategoryID) VALUES
(N'HTML, CSS and JavaScript Basics',  N'Build your first responsive websites from scratch.',           29.99, 2, 1), -- 1
(N'Vue.js for Beginners',             N'Components, routing and state management with Vue 3.',         39.99, 2, 1), -- 2
(N'ASP.NET Core Web API',             N'Create REST APIs with C# and SQL Server.',                     49.99, 2, 1), -- 3
(N'SQL Server Fundamentals',          N'Tables, queries, joins and stored procedures.',                34.99, 3, 3), -- 4
(N'Database Design and Normalization',N'ERD, keys and normal forms explained with examples.',          24.99, 3, 3), -- 5
(N'C# Programming for Beginners',     N'Variables, OOP, collections and Windows Forms.',               29.99, 3, 5), -- 6
(N'Flutter Mobile App Development',   N'Build Android and iOS apps with Flutter and Dart.',            44.99, 2, 2), -- 7
(N'Computer Networking Essentials',   N'IP addressing, routing, switching and troubleshooting.',       39.99, 4, 4), -- 8
(N'Network Security Basics',          N'Firewalls, VPNs and common attacks and defences.',             44.99, 4, 6), -- 9
(N'Python Programming',               N'Python syntax, functions, files and small projects.',          29.99, 3, 5); -- 10
GO

-- Lessons: (title, content, CourseID, VideoUrl)
INSERT INTO Lessons (Title, Content, CourseID, VideoUrl) VALUES
(N'Introduction to HTML',       N'Tags, elements and page structure.',      1, N'https://example.com/videos/html-01'),
(N'Styling with CSS',           N'Selectors, box model and flexbox.',       1, N'https://example.com/videos/html-02'),
(N'JavaScript Basics',          N'Variables, functions and the DOM.',       1, N'https://example.com/videos/html-03'),
(N'Setting Up Vue 3',           N'Project setup and first component.',      2, N'https://example.com/videos/vue-01'),
(N'Props and Events',           N'Passing data between components.',        2, N'https://example.com/videos/vue-02'),
(N'Building a Web API',         N'Controllers, routes and DTOs.',           3, N'https://example.com/videos/api-01'),
(N'Your First Database',        N'Create a database and tables.',           4, N'https://example.com/videos/sql-01'),
(N'SELECT and WHERE',           N'Reading and filtering data.',             4, N'https://example.com/videos/sql-02'),
(N'JOINs Explained',            N'INNER, LEFT and RIGHT joins.',            4, N'https://example.com/videos/sql-03'),
(N'Entity Relationship Diagram',N'Entities, attributes and relationships.', 5, N'https://example.com/videos/db-01'),
(N'Classes and Objects',        N'Defining and using classes in C#.',       6, N'https://example.com/videos/cs-01'),
(N'Inheritance and Polymorphism',N'Base classes, override and abstract.',   6, N'https://example.com/videos/cs-02'),
(N'Windows Forms Basics',       N'Controls, events and DataGridView.',      6, N'https://example.com/videos/cs-03'),
(N'Dart Language Tour',         N'Dart syntax for Flutter developers.',     7, N'https://example.com/videos/flutter-01'),
(N'The OSI Model',              N'Seven layers and how data travels.',      8, N'https://example.com/videos/net-01'),
(N'Firewall Fundamentals',      N'Rules, zones and logging.',               9, N'https://example.com/videos/sec-01'),
(N'Python Setup and Syntax',    N'Install Python and write your first script.', 10, N'https://example.com/videos/py-01');
GO

-- Enrollments: (StudentID, CourseID, date, status)
INSERT INTO Enrollments (StudentID, CourseID, EnrollmentDate, Status) VALUES
(5, 1,  '2026-08-03', N'Active'),     -- 1
(5, 4,  '2026-08-10', N'Active'),     -- 2
(6, 1,  '2026-08-12', N'Active'),     -- 3
(6, 2,  '2026-09-15', N'Pending'),    -- 4
(7, 6,  '2026-08-18', N'Active'),     -- 5
(7, 4,  '2026-08-25', N'Active'),     -- 6
(8, 2,  '2026-08-28', N'Active'),     -- 7
(8, 8,  '2026-09-02', N'Cancelled'),  -- 8
(9, 6,  '2026-09-16', N'Pending'),    -- 9
(9, 10, '2026-09-05', N'Active'),     -- 10
(10, 7, '2026-09-08', N'Active'),     -- 11
(10, 1, '2026-09-10', N'Active');     -- 12
GO

-- Payments: (EnrollmentID, Amount, date, status). Amount = course price.
INSERT INTO Payments (EnrollmentID, Amount, PaymentDate, PaymentStatus) VALUES
(1,  29.99, '2026-08-03', N'Paid'),
(2,  34.99, '2026-08-10', N'Paid'),
(3,  29.99, '2026-08-12', N'Paid'),
(4,  39.99, '2026-09-15', N'Pending'),
(5,  29.99, '2026-08-18', N'Paid'),
(6,  34.99, '2026-08-25', N'Paid'),
(7,  39.99, '2026-08-28', N'Paid'),
(8,  39.99, '2026-09-02', N'Failed'),
(9,  29.99, '2026-09-16', N'Pending'),
(10, 29.99, '2026-09-05', N'Paid'),
(11, 44.99, '2026-09-08', N'Paid'),
(12, 29.99, '2026-09-10', N'Paid');
GO

-- Reviews: (StudentID, CourseID, rating, comment) - only from students who are enrolled
INSERT INTO Reviews (StudentID, CourseID, Rating, Comment) VALUES
(5, 1, 5, N'Very clear for beginners.'),
(5, 4, 4, N'Good examples, I wanted more exercises.'),
(6, 1, 4, N'Nice pace and easy to follow.'),
(7, 6, 5, N'Helped me a lot with my OOP assignment.'),
(8, 2, 4, N'Great intro to Vue.'),
(10, 7, 5, N'Flutter made simple.');
GO

/* ---------------------------------------------------------------------
   3. HANDY QUERIES  (copy the SQL text into your C# code with parameters)
   --------------------------------------------------------------------- */

/* Login check
   SELECT UserID, FullName, Role FROM Users
   WHERE Username = @username AND PasswordHash = @passwordHash;

   Search courses by name or category
   SELECT c.CourseID, c.CourseName, c.Price, cat.CategoryName, u.FullName AS Instructor
   FROM Courses c
   JOIN Categories cat ON cat.CategoryID = c.CategoryID
   JOIN Users u        ON u.UserID       = c.InstructorID
   WHERE c.CourseName LIKE '%' + @keyword + '%' OR cat.CategoryName LIKE '%' + @keyword + '%';

   Courses a student is enrolled in
   SELECT c.CourseName, e.EnrollmentDate, e.Status
   FROM Enrollments e JOIN Courses c ON c.CourseID = e.CourseID
   WHERE e.StudentID = @studentId;

   Revenue per course (paid only)
   SELECT c.CourseName, SUM(p.Amount) AS Revenue
   FROM Payments p
   JOIN Enrollments e ON e.EnrollmentID = p.EnrollmentID
   JOIN Courses c     ON c.CourseID     = e.CourseID
   WHERE p.PaymentStatus = N'Paid'
   GROUP BY c.CourseName ORDER BY Revenue DESC;
*/

-- Quick check: row counts (expected 10, 6, 10, 17, 12, 12, 6)
SELECT
    (SELECT COUNT(*) FROM Users)       AS Users,
    (SELECT COUNT(*) FROM Categories)  AS Categories,
    (SELECT COUNT(*) FROM Courses)     AS Courses,
    (SELECT COUNT(*) FROM Lessons)     AS Lessons,
    (SELECT COUNT(*) FROM Enrollments) AS Enrollments,
    (SELECT COUNT(*) FROM Payments)    AS Payments,
    (SELECT COUNT(*) FROM Reviews)     AS Reviews;
GO
