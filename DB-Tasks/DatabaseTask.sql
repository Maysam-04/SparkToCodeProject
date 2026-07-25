IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CompanyDB' )
BEGIN
     CREATE DATABASE CompanyDB;
END 
GO

USE CompanyDB;
GO

IF OBJECT_ID('Employee','U') IS NOT NULL
AND EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Employee_Department'
)
BEGIN
    ALTER TABLE Employee
    DROP CONSTRAINT FK_Employee_Department;
END
GO

IF OBJECT_ID('Employee','U') IS NOT NULL
AND EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Employee_Supervisor'
)
BEGIN
    ALTER TABLE Employee
    DROP CONSTRAINT FK_Employee_Supervisor;
END
GO

IF OBJECT_ID('Department','U') IS NOT NULL
AND EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Department_Manager'
)
BEGIN
    ALTER TABLE Department
    DROP CONSTRAINT FK_Department_Manager;
END
GO

DROP TABLE IF EXISTS Dependents;
GO
DROP TABLE IF EXISTS Works_on;
GO
DROP TABLE IF EXISTS Project;
GO
DROP TABLE IF EXISTS Dep_Locations;
GO
DROP TABLE IF EXISTS Employee;
GO
DROP TABLE IF EXISTS Department;
GO
CREATE TABLE Employee
(
    Fname NVARCHAR(20)NOT NULL,
    Minit CHAR(1),
    Lname NVARCHAR(20)NOT NULL,
    SSN INT PRIMARY KEY,
    Bdate DATE,
    Employee_Address NVARCHAR(30)NOT NULL,
    Gender CHAR(1) CHECK (Gender IN ('M','F')),
    Employee_Salary DECIMAL(10,2),
    Sup_ssn INT,
    D_num INT NOT NULL,
    CONSTRAINT FK_Employee_Supervisor
     FOREIGN KEY (Sup_ssn) REFERENCES Employee (SSN)
);
GO

CREATE TABLE Department
(
    Dep_Name NVARCHAR(30)NOT NULL,
    Dep_Number INT IDENTITY(1,1)PRIMARY KEY,
    Mgr_ssn INT,
    Mgr_Start_Date DATE,
CONSTRAINT FK_Department_Manager
 FOREIGN KEY (Mgr_ssn)REFERENCES Employee(SSN)
        
);
GO

CREATE TABLE Dep_Locations
(
    Dep_Number INT,
    Dep_Locations NVARCHAR(10) NOT NULL,
    PRIMARY KEY(Dep_Number,Dep_Locations),
    FOREIGN KEY (Dep_Number) REFERENCES Department (Dep_Number)
);
GO

CREATE TABLE Project
(
    Proj_name NVARCHAR(50) NOT NULL,
    Proj_number INT IDENTITY(1,1)PRIMARY KEY,
    Proj_location NVARCHAR(18)NOT NULL,
    D_num INT,
 FOREIGN KEY (D_num) REFERENCES Department (Dep_Number)
);
GO

CREATE TABLE Works_on
(
    Essn INT,
    Pno INT,
    Hours INT,
     PRIMARY KEY(Essn,Pno),
    FOREIGN KEY (Essn) REFERENCES Employee(SSN),
    FOREIGN KEY (Pno) REFERENCES Project(Proj_number)
);
GO

CREATE TABLE Dependents
(
   Essn INT,
   Dependent_name NVARCHAR(30)NOT NULL,
   Gender NVARCHAR(6)NOT NULL,
   Bdate DATE,
   Relationship NVARCHAR(25) NOT NULL,
   PRIMARY KEY(Essn,Dependent_name),
 FOREIGN KEY (Essn) REFERENCES Employee(SSN)
);
GO

INSERT INTO Department (Dep_Name, Mgr_ssn, Mgr_Start_Date)
VALUES
('Research', NULL, '2026-06-02'),
('Administration', NULL, '2026-05-01'),
('Headquarters', NULL, '2026-02-08');
GO

INSERT INTO Employee (SSN,Fname,Lname,Minit,Bdate,Gender,Employee_Address,Employee_Salary,Sup_ssn,D_num)
VALUES
(123567950, 'Adam', 'AlHarthi' ,'M','1997-02-01','F','Muscat',500,NULL,1),

(202020202, 'Molham', 'AlKharusi' ,'M','1994-01-01','M','Awabi',200,123567950,1),

(394999900, 'Noor', 'AlMaskari' ,'N','2009-04-02','F','Nizwa',100,123567950,2);
GO

UPDATE Department SET Mgr_ssn = 123567950 WHERE Dep_Number = 1;

UPDATE Department SET Mgr_ssn = 202020202 WHERE Dep_Number = 2;

UPDATE Department SET Mgr_ssn = 394999900 WHERE Dep_Number = 3;
GO

ALTER table Employee
ADD CONSTRAINT FK_Employee_Department
FOREIGN KEY (D_num)REFERENCES Department(Dep_number);
GO

INSERT INTO Dep_Locations
VALUES
(1,'Muscat'),

(1,'Nizwa'),

(2,'Salalah'),

(3,'Ibra');
GO

INSERT INTO Project (Proj_name, Proj_location, D_num)
VALUES
('Project X','Muscat',1),

('Project Y','Sohar',1),

('ProjectZ','Ibra',2);
GO

INSERT INTO Works_on (Essn, Pno, Hours)
VALUES
(123567950, 1, 30),
(202020202, 2, 10),
(394999900, 3, 15);
GO

INSERT INTO Dependents (Essn, Dependent_name, Gender, Bdate, Relationship)
VALUES
(123567950, 'Judy', 'F', '2010-04-24', 'Daughter'),
(202020202, 'Noor', 'F', '2013-06-03', 'Daughter'),
(394999900, 'Adham', 'M', '2005-10-10', 'Son');
GO


UPDATE Employee SET Employee_Salary = 800.00 WHERE SSN = 123567950;

UPDATE Employee SET Employee_Address = 'Salalah' WHERE SSN = 202020202;

UPDATE Dep_Locations SET Dep_Locations = 'Sohar' WHERE Dep_Number = 1 AND Dep_Locations = 'Muscat';

UPDATE Project SET Proj_location = 'Nizwa' WHERE Proj_number = 1;
GO

UPDATE Project SET Proj_name = 'Cyber Security Project' WHERE Proj_number = 2;

DELETE FROM Works_on WHERE Essn = 202020202 AND Pno = 2;

DELETE FROM Works_on WHERE Pno = 3;

DELETE FROM Dependents WHERE Essn = 394999900 AND Dependent_name = 'Adham';

DELETE FROM Project WHERE Proj_number = 3;

DELETE FROM Dep_Locations WHERE Dep_Number = 3 AND Dep_Locations = 'Ibra';
GO

SELECT * FROM Employee;

SELECT * FROM Department;

SELECT * FROM Project;

SELECT * FROM Dep_Locations;

SELECT * FROM Works_on;

SELECT * FROM Dependents;




