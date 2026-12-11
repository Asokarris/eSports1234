-- ============================================================================
-- OBJETIVO: Cria uma cópia de segurança (backup) com data/hora em 'C:\SQLBackups\'
--           e apaga todos os registos das tabelas existentes.
--
-- PORQUÊ DESTA FORMA?
--   Se executar o 'insert_data.sql' diretamente sobre dados antigos, ocorrerá
--   um erro de chaves primárias duplicadas (PRIMARY KEY). As tabelas são limpas
--   pela ordem inversa das dependências para não violar as chaves estrangeiras.
--
-- QUANDO EXECUTAR:
--   Execute este ficheiro ANTES do 'insert_data.sql' ao atualizar dados numa
--   base de dados já existente. (Não é necessário se acabou de executar o
--   'schema.sql', pois as tabelas já foram criadas vazias).
--
-- COMO ATUALIZAR ESTE FICHEIRO (quando novas tabelas forem criadas):
--   1. Onde ver as tabelas existentes:
--      - No SSMS: Object Explorer -> Databases -> eSports -> Tables.
--      - No Visual Studio: SQL Server Object Explorer -> Databases -> eSports -> Tables.
--      - Ou consulte o ficheiro 'schema.sql' (procure por 'CREATE TABLE').
--   2. Adicione 'DELETE FROM [dbo].[NomeDaTabela];' na lista abaixo:
--      - Tabelas dependentes (que contêm FOREIGN KEY / pasta 'Keys') vão no TOPO.
--      - Tabelas independentes (principais, sem dependências) vão no FUNDO.
-- ============================================================================

USE [master];
GO

-- 1. Cria a pasta de backups no disco C caso ainda não exista
EXEC master.dbo.xp_create_subdir N'C:\SQLBackups';
GO

-- 2. Guarda uma cópia de segurança com data e hora antes de limpar os dados
DECLARE @BackupPath NVARCHAR(500);
SET @BackupPath = N'C:\SQLBackups\eSports_backup_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + N'.bak';

BACKUP DATABASE [eSports]
TO DISK = @BackupPath
WITH INIT, NAME = N'Auto-backup before clearing data';
GO

-- 3. Limpa todas as tabelas pela ordem inversa das dependências (filhas primeiro, pais por último)
USE [eSports];
GO

DELETE FROM [dbo].[Championship];
DELETE FROM [dbo].[Tournament];
DELETE FROM [dbo].[Team];
DELETE FROM [dbo].[Match];
DELETE FROM [dbo].[Player];
DELETE FROM [dbo].[User];
GO
