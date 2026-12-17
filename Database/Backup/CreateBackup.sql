/*
    Создание полной резервной копии (дампа) базы данных ChudoObuv.
    Запускать в SQL Server Management Studio (F5) после скрипта ChudoObuv.sql.

    По умолчанию файл ChudoObuv.bak создаётся в папке резервных копий SQL Server,
    потому что к ней у службы SQL Server всегда есть доступ.
    Полный путь к файлу выводится в результатах запроса.

    Прежний файл с тем же именем перезаписывается.
*/
USE master;
GO

DECLARE @BackupFile NVARCHAR(260) = N'ChudoObuv.bak';

BEGIN TRY
    IF DB_ID(N'ChudoObuv') IS NULL
    BEGIN
        RAISERROR(N'База данных ChudoObuv не найдена. Сначала выполните скрипт ChudoObuv.sql.', 16, 1);
    END;

    BACKUP DATABASE ChudoObuv
    TO DISK = @BackupFile
    WITH INIT,
         CHECKSUM,
         NAME = N'ChudoObuv: полная резервная копия',
         STATS = 10;

    RESTORE VERIFYONLY
    FROM DISK = @BackupFile
    WITH CHECKSUM;

    SELECT TOP (1)
           bmf.physical_device_name AS [Файл резервной копии],
           bs.backup_finish_date AS [Создана]
    FROM msdb.dbo.backupset AS bs
    INNER JOIN msdb.dbo.backupmediafamily AS bmf ON bmf.media_set_id = bs.media_set_id
    WHERE bs.database_name = N'ChudoObuv'
    ORDER BY bs.backup_set_id DESC;

    PRINT N'Резервная копия создана и проверена.';
END TRY
BEGIN CATCH
    PRINT N'Резервная копия не создана.';
    THROW;
END CATCH;
GO
