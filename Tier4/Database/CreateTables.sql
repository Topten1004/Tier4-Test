-- SQL Script to create Patient and Test tables
-- This script is provided for reference. The application uses DatabaseHelper.cs to create tables automatically.

-- Create Patient table
CREATE TABLE IF NOT EXISTS Patient (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender TEXT NOT NULL
);

-- Create Test table
CREATE TABLE IF NOT EXISTS Test (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PatientId INTEGER NOT NULL,
    TestName TEXT NOT NULL,
    TestDate DATE NOT NULL,
    Result NUMERIC NOT NULL,
    IsWithinThreshold INTEGER NOT NULL,
    FOREIGN KEY (PatientId) REFERENCES Patient(Id) ON DELETE CASCADE
);

