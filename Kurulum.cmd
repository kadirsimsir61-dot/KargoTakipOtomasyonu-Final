:setup
@echo off
chcp 65001 > nul
setlocal

set SERVER=localhost

echo ===============================================
echo   Kargo Takip DB Kurulumu
echo   Server: %SERVER%
echo ===============================================
echo.

where sqlcmd >nul 2>nul
if errorlevel 1 (
  echo [HATA] sqlcmd bulunamadi. SQL Server Command Line Utilities yukleyin.
  echo https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility
  pause
  exit /b 1
)

echo [1/6] Veritabani olusturuluyor...
sqlcmd -S %SERVER% -E -C -d master -i "Database\01_CreateDatabase.sql"
if errorlevel 1 goto :err

echo [2/6] Tablolar olusturuluyor...
sqlcmd -S %SERVER% -E -C -d KargoTakipDB -i "Database\02_Tables.sql"
if errorlevel 1 goto :err

echo [3/6] Ornek veriler yukleniyor...
sqlcmd -S %SERVER% -E -C -d KargoTakipDB -i "Database\03_SeedData.sql"
if errorlevel 1 goto :err

echo [4/6] Stored procedure'ler olusturuluyor...
sqlcmd -S %SERVER% -E -C -d KargoTakipDB -i "Database\04_StoredProcedures.sql"
if errorlevel 1 goto :err

echo [5/6] Trigger olusturuluyor...
sqlcmd -S %SERVER% -E -C -d KargoTakipDB -i "Database\05_Trigger.sql"
if errorlevel 1 goto :err

echo [6/6] Demo log adimi calistiriliyor...
sqlcmd -S %SERVER% -E -C -d KargoTakipDB -i "Database\06_DemoLog.sql"
if errorlevel 1 goto :err

echo.
echo [OK] Kurulum tamamlandi.
echo.
pause
exit /b 0

:err
echo.
echo [HATA] Kurulum sirasinda bir hata olustu. Mesajlari kontrol edin.
pause
exit /b 1

