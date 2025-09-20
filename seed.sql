CREATE DATABASE IF NOT EXISTS emsdb;
USE emsdb;

CREATE TABLE IF NOT EXISTS Users (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Username VARCHAR(100) NOT NULL UNIQUE,
  PasswordHash VARCHAR(500) NOT NULL,
  Role VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS Employees (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  FirstName VARCHAR(100) NOT NULL,
  LastName VARCHAR(100),
  Email VARCHAR(200),
  Department VARCHAR(100),
  DateOfJoining DATE,
  Role VARCHAR(100),
  Salary DECIMAL(18,2)
);

CREATE TABLE IF NOT EXISTS Attendance (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  EmployeeId INT NOT NULL,
  Date DATE NOT NULL,
  Status VARCHAR(20) NOT NULL,
  FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
);

INSERT IGNORE INTO Users (Username, PasswordHash, Role) VALUES
  ('admin', '$2a$12$CqH1l0f1kJpQ0ZQY6mYv0uW0QJZ1w0QxQ9xYyYzYzYzYzYzYzYz', 'Admin');

INSERT INTO Employees (FirstName, LastName, Email, Department, DateOfJoining, Role, Salary)
VALUES ('Virendra','Verma','virendra@example.com','Engineering',CURDATE(),'Developer',30000.00);
