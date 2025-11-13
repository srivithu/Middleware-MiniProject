create database miniproject;
use miniproject;

CREATE TABLE students (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(50) NOT NULL,
    Address NVARCHAR(100),
    Phone NVARCHAR(20)
);


INSERT INTO students (Id, Name, Address, Phone) VALUES
('f47ac10b-58cc-4372-a567-0e02b2c3d479', 'Vithu', 'Jaffna', '0771234567'),
('a1b2c3d4-1234-5678-90ab-cdef12345678', 'Sarani', 'Jaffna', '0779876543'),
('9f8e7d6c-5432-10ab-cdef-0987654321ab', 'Kithu', 'Jaffna', '0775556666');

select * from students;

drop table students;