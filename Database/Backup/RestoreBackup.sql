/*
    Восстановление базы данных ChudoObuv из резервной копии ChudoObuv.bak.
    Запускать в SQL Server Management Studio (F5).

    Файл ChudoObuv.bak должен лежать в папке резервных копий SQL Server.
    Если он в другом месте, укажите в @BackupFile полный путь.

    ВНИМАНИЕ: текущая база ChudoObuv будет заменена данными из резервной копии.
*/
USE master;
GO

DECLARE @BackupFile NVARCHAR(260) = N'ChudoObuv.bak';
DECLARE @DataFile NVARCHAR(260) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(200)) + N'ChudoObuv.mdf';
DECLARE @LogFile NVARCHAR(260) = CAST(SERVERPROPERTY('InstanceDefaultLogPath') AS NVARCHAR(200)) + N'ChudoObuv_log.ldf';

BEGIN TRY
    /* Файл проверяется до отключения пользователей: при ошибке текущая база не затрагивается */
    RESTORE VERIFYONLY
    FROM DISK = @BackupFile
    WITH CHECKSUM;

    IF DB_ID(N'ChudoObuv') IS NOT NULL
    BEGIN
        ALTER DATABASE ChudoObuv SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    END;

    /* MOVE нужен, чтобы копия восстанавливалась и на другом компьютере с другими папками */
    RESTORE DATABASE ChudoObuv
    FROM DISK = @BackupFile
    WITH REPLACE,
         MOVE N'ChudoObuv' TO @DataFile,
         MOVE N'ChudoObuv_log' TO @LogFile,
         STATS = 10;

    ALTER DATABASE ChudoObuv SET MULTI_USER;

    PRINT N'База данных ChudoObuv восстановлена.';
END TRY
BEGIN CATCH
    IF DATABASEPROPERTYEX(N'ChudoObuv', 'Status') = N'ONLINE'
    BEGIN
        ALTER DATABASE ChudoObuv SET MULTI_USER;
    END;

    PRINT N'База данных ChudoObuv не восстановлена.';
    THROW;
END CATCH;
GO
