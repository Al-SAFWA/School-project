/* منح صلاحيات الجداول الجديدة (إعدادات/ترخيص) لحساب التطبيق — نفّذ بعد 00b */
USE SchoolDB;
GO
GRANT SELECT, INSERT, UPDATE ON dbo.SchoolSettings  TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.DeploymentInfo  TO school_app;
GRANT SELECT, INSERT         ON dbo.SchemaVersions  TO school_app;
DENY  DELETE ON dbo.SchemaVersions TO school_app;
DENY  UPDATE ON dbo.SchemaVersions TO school_app;   -- سجل الترقيم لا يُعدّل
GO
PRINT N'تم منح صلاحيات جداول الإعدادات والترقيم.';
GO
