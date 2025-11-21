-- Insert users - ALL passwords are "password123"
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, HourlyRate, Role) VALUES
('James', 'Wilson', 'lecturer@test.com', 'qUqP5cyxm6YcTAhz05Hph5gvu9M=', 325.00, 'Lecturer'),
('Sarah', 'Johnson', 'coordinator@test.com', 'qUqP5cyxm6YcTAhz05Hph5gvu9M=', 0, 'Coordinator'),
('Michael', 'Brown', 'manager@test.com', 'qUqP5cyxm6YcTAhz05Hph5gvu9M=', 0, 'Manager');

-- Insert sample claims
INSERT INTO Claims (UserId, Month, Year, TotalHours, TotalAmount, Status, Notes) VALUES
(1, 1, 2025, 40, 13000.00, 'Approved', 'January teaching hours'),
(1, 2, 2025, 35, 11375.00, 'Submitted', 'February lectures'),
(1, 3, 2025, 42, 13650.00, 'Rejected', 'March workshops - missing documents');

-- Insert sample documents
INSERT INTO Documents (ClaimId, FileName, FilePath) VALUES
(1, 'timesheet_january.pdf', 'documents/timesheet_january.pdf'),
(1, 'contract_agreement.docx', 'documents/contract_agreement.docx'),
(3, 'workshop_attendance.xlsx', 'documents/workshop_attendance.xlsx');