-- MySQL 8.0.16+
CREATE DATABASE IF NOT EXISTS festifydb
    CHARACTER SET utf8mb4;
USE festifydb;
SET SESSION default_storage_engine = InnoDB;

CREATE TABLE IF NOT EXISTS person (
    PersonID INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(120) NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Role VARCHAR(15) NOT NULL CHECK (Role IN ('Performer', 'Crew', 'Vendor'))
);

CREATE TABLE IF NOT EXISTS performer (
    PersonID INT PRIMARY KEY,
    Fee DECIMAL(12,2) NOT NULL CHECK (Fee >= 0),
    FOREIGN KEY (PersonID) REFERENCES person (PersonID) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS department (
    DepartmentName VARCHAR(30) PRIMARY KEY,
    SortOrder INT NOT NULL
);

INSERT INTO department (DepartmentName, SortOrder) VALUES
    ('Stage', 1), ('Sound', 2), ('Lighting', 3), ('Security', 4), ('Volunteer', 5)
ON DUPLICATE KEY UPDATE SortOrder = department.SortOrder;

CREATE TABLE IF NOT EXISTS crew (
    PersonID INT PRIMARY KEY,
    Department VARCHAR(30) NOT NULL,
    HourlyRate DECIMAL(12,2) NOT NULL CHECK (HourlyRate >= 0),
    EmploymentType VARCHAR(10) NOT NULL,
    WeeklyHours TINYINT NOT NULL,
    CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    ),
    FOREIGN KEY (PersonID) REFERENCES person (PersonID) ON DELETE CASCADE,
    FOREIGN KEY (Department) REFERENCES department (DepartmentName)
);

CREATE TABLE IF NOT EXISTS vendor (
    PersonID INT PRIMARY KEY,
    VendorName VARCHAR(150) NOT NULL CHECK (TRIM(VendorName) <> ''),
    FOREIGN KEY (PersonID) REFERENCES person (PersonID) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS genre (
    GenreID INT AUTO_INCREMENT PRIMARY KEY,
    GenreName VARCHAR(100) NOT NULL UNIQUE CHECK (TRIM(GenreName) <> '')
);

CREATE TABLE IF NOT EXISTS performergenre (
    PersonID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (PersonID, GenreID),
    FOREIGN KEY (PersonID) REFERENCES performer (PersonID) ON DELETE CASCADE,
    FOREIGN KEY (GenreID) REFERENCES genre (GenreID)
);

CREATE TABLE IF NOT EXISTS productcategory (
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE CHECK (TRIM(CategoryName) <> '')
);

CREATE TABLE IF NOT EXISTS vendorcategory (
    PersonID INT NOT NULL,
    CategoryID INT NOT NULL,
    PRIMARY KEY (PersonID, CategoryID),
    FOREIGN KEY (PersonID) REFERENCES vendor (PersonID) ON DELETE CASCADE,
    FOREIGN KEY (CategoryID) REFERENCES productcategory (CategoryID)
);
