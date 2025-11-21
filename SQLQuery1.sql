USE CMCS;
GO

-- Clear all data from tables
DELETE FROM Documents;
DELETE FROM Claims;
DELETE FROM Users;

-- Reset the identity counters (so new IDs start from 1)
DBCC CHECKIDENT ('Documents', RESEED, 0);
DBCC CHECKIDENT ('Claims', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);

PRINT 'All tables cleared and ready for new data!';