-- OVERWRITES the database with the content of a .bak file made by backup.sql. Stop the web app first.
--   sqlcmd -S localhost -E -C -b -v DB="QLDKMH_THUHP" FILE="C:\Backup\qldkmh.bak" -i database\restore.sql
USE master;
GO
BEGIN TRY
    -- A damaged or missing file stops here, before the database is touched.
    RESTORE VERIFYONLY FROM DISK = N'$(FILE)' WITH CHECKSUM;
    IF DB_ID(N'$(DB)') IS NOT NULL
        ALTER DATABASE [$(DB)] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    RESTORE DATABASE [$(DB)] FROM DISK = N'$(FILE)' WITH REPLACE, CHECKSUM;
    ALTER DATABASE [$(DB)] SET MULTI_USER;
END TRY
BEGIN CATCH
    -- A failed restore must not leave the old database locked in single-user mode.
    IF DATABASEPROPERTYEX(N'$(DB)', 'Status') = 'ONLINE'
        ALTER DATABASE [$(DB)] SET MULTI_USER;
    THROW;
END CATCH
GO
