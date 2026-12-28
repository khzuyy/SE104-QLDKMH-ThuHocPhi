-- OVERWRITES the database with the content of a .bak file made by backup.sql. Stop the web app first.
--   sqlcmd -S localhost -E -C -b -v DB="QLDKMH_THUHP" FILE="C:\Backup\qldkmh.bak" -i database\restore.sql
USE master;
GO
IF DB_ID(N'$(DB)') IS NOT NULL
    ALTER DATABASE [$(DB)] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
RESTORE DATABASE [$(DB)] FROM DISK = N'$(FILE)' WITH REPLACE, CHECKSUM;
GO
ALTER DATABASE [$(DB)] SET MULTI_USER;
GO
