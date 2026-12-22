/*
  KargoTakipDB - Tek seferde kurulum (SSMS'te SQLCMD Mode açıkken çalıştırın)
  Menü: Query -> SQLCMD Mode
*/
:setvar path "Database"

:r $(path)\01_CreateDatabase.sql
:r $(path)\02_Tables.sql
:r $(path)\03_SeedData.sql
:r $(path)\04_StoredProcedures.sql
:r $(path)\05_Trigger.sql
:r $(path)\06_DemoLog.sql

PRINT N'Kurulum tamamlandı.';
GO
