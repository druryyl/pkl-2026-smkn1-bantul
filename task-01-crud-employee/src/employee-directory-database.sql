--CREATE DATABASE EmployeeDirectory;
--USE EmployeeDirectory;

--CREATE TABLE Employees
--(
--Id INT IDENTITY(1,1) PRIMARY KEY,
--EmployeeCode VARCHAR(20) NOT NULL UNIQUE,
--FullName NVARCHAR(100) NOT NULL,
--Email VARCHAR(100) NOT NULL,
--Department NVARCHAR(50) NOT NULL,
--CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
--);

--INSERT INTO Employees
--(EmployeeCode, FullName, Email, Department)
--VALUES
--('EMP001', 'Budi Santoso', 'budi@example.com', 'IT'),
--('EMP002', 'Siti Aminah', 'siti@example.com', 'Finance'),
--('EMP003', 'Andi Wijaya', 'andi@example.com', 'HR'),
--('EMP004', 'Dewi Lestari', 'dewi@example.com', 'Marketing'),
--('EMP005', 'Rudi Hartono', 'rudi@example.com', 'IT');

--USE EmployeeDirectory;
--GO

--SELECT * FROM Employees;

--SELECT * FROM Employees
--order by Id DESC;

--insert into Employess
--(Employesscode, FullName, Email, Department)
--values ('EMP006', 'Agus Setiawan', 'agus@example.com', 'IT');

--update Employees
--set FullName = 'Agus Setiawan Putra'
--where EmployeeCode = 'EMP006';

--delete from Employees
--where employeeCode = 'EMP006'

--INSERT INTO Employees
--(EmployeeCode, FullName, Email, Departement)
--values ('EMP006', 'Agus Setiawan', 'agus@example.com', 'IT');

--SELECT * FROM Employees ORDER BY Id DESC;

--UPDATE Employees
--SET FullName = 'Agus Setiawan Putra'
--WHERE EmployeeCode = 'EMP006';

--DELETE FROM Employees
--WHERE EmployeeCode = 'EMP006';

--USE EmployeeDirectory;
--GO

--SELECT * FROM Employee;

--drop table Employee;