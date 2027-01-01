-- Full backup of the database to a .bak file (path as seen by the SQL Server machine).
--   sqlcmd -S localhost -E -C -b -v DB="QLDKMH_THUHP" FILE="C:\Backup\qldkmh.bak" -i database\backup.sql
BACKUP DATABASE [$(DB)] TO DISK = N'$(FILE)' WITH INIT, CHECKSUM;
GO
RESTORE VERIFYONLY FROM DISK = N'$(FILE)' WITH CHECKSUM;
GO
