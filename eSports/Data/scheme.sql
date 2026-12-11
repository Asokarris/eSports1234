-- ============================================================================
-- OBJETIVO: Guarda um backup da base de dados 'eSports' (se já existir),
--           apaga a versão antiga e cria uma nova com a estrutura atualizada.
--
-- PORQUÊ DESTA FORMA?
--   Apagar e recriar a BD inteira evita erros de tabelas duplicadas ou conflitos
--   de chaves estrangeiras quando a estrutura muda. O backup automático garante
--   que nenhum dado local seja perdido acidentalmente.
--
-- QUANDO EXECUTAR:
--   1. Na primeira configuração do projeto num computador novo.
--   2. Após fazer 'git pull' quando houver alterações nas tabelas ou colunas.
--   (Nota: Execute o 'insert_data.sql' logo a seguir para inserir os dados).
--
-- COMO ATUALIZAR ESTE FICHEIRO (quando a estrutura mudar):
--   1. No SSMS: Clique com o botão direito em 'eSports' -> Tasks -> Generate Scripts...
--   2. Choose Objects: Selecione apenas 'Tables' (NÃO selecione a BD toda, para
--      não incluir caminhos de disco locais nem configurações específicas do seu PC).
--   3. Clique em 'Advanced' -> defina 'Types of data to script' como 'Schema only'.
--   4. Copie os blocos CREATE TABLE e ALTER TABLE gerados e cole-os
--      ABAIXO da linha 'SET QUOTED_IDENTIFIER ON;' neste ficheiro.
--   5. Se adicionou uma nova tabela, lembre-se de a incluir no 'clear_data.sql'.
-- ============================================================================

USE [master];
GO

-- Se a base de dados eSports já existir, guarda um backup e apaga-a por completo
IF DB_ID('eSports') IS NOT NULL
BEGIN
    -- 1. Cria a pasta e guarda uma cópia de segurança antes de apagar a BD
    EXEC master.dbo.xp_create_subdir N'C:\SQLBackups';
    
    DECLARE @BackupPath NVARCHAR(500);
    SET @BackupPath = N'C:\SQLBackups\eSports_schema_backup_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + N'.bak';
    
    BACKUP DATABASE [eSports]
    TO DISK = @BackupPath
    WITH INIT, NAME = N'Auto-backup before recreating schema';

    -- 2. Fecha as ligações ativas (ex: Visual Studio) e apaga a base de dados antiga
    ALTER DATABASE [eSports] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [eSports];
END
GO

-- Cria uma nova base de dados limpa com a estrutura mais recente
CREATE DATABASE [eSports];
GO

USE [eSports];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- COLE O ESQUEMA GERADO (CREATE TABLE / ALTER TABLE) ABAIXO DESTA LINHA
-- ============================================================================

CREATE TABLE [dbo].[Championship](
	[Id] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Year] [date] NOT NULL,
	[Tournament] [int] NULL,
	[Teams] [int] NULL,
 CONSTRAINT [PK_Championship] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Match](
	[Id] [int] NOT NULL,
	[Date] [date] NOT NULL,
	[IdTeamA] [int] NOT NULL,
	[IdTeamB] [int] NOT NULL,
	[ResultA] [int] NULL,
	[ResultB] [int] NULL,
 CONSTRAINT [PK_Match] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Player](
	[Id] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Nickname] [varchar](50) NOT NULL,
	[Age] [int] NOT NULL,
	[Points] [nvarchar](max) NULL,
 CONSTRAINT [PK_Player] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Team](
	[Id] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Country] [varchar](50) NOT NULL,
	[Players] [int] NOT NULL,
 CONSTRAINT [PK_Team] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Tournament](
	[Id] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Game] [varchar](50) NOT NULL,
	[Teams] [int] NULL,
	[Matches] [int] NULL,
 CONSTRAINT [PK_Tournament] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[User](
	[Id] [int] NULL,
	[Name] [varchar](50) NULL,
	[Email] [varchar](50) NULL,
	[Password] [varchar](50) NULL,
	[IsLogin] [bit] NULL
);
GO

ALTER TABLE [dbo].[Championship] WITH CHECK ADD CONSTRAINT [FK_Championship_Team] FOREIGN KEY([Teams])
REFERENCES [dbo].[Team] ([Id]);
GO
ALTER TABLE [dbo].[Championship] CHECK CONSTRAINT [FK_Championship_Team];
GO

ALTER TABLE [dbo].[Championship] WITH CHECK ADD CONSTRAINT [FK_Championship_Tournament] FOREIGN KEY([Tournament])
REFERENCES [dbo].[Tournament] ([Id]);
GO
ALTER TABLE [dbo].[Championship] CHECK CONSTRAINT [FK_Championship_Tournament];
GO

ALTER TABLE [dbo].[Championship] WITH CHECK ADD CONSTRAINT [FK_Championship_Tournament1] FOREIGN KEY([Teams])
REFERENCES [dbo].[Tournament] ([Id]);
GO
ALTER TABLE [dbo].[Championship] CHECK CONSTRAINT [FK_Championship_Tournament1];
GO

ALTER TABLE [dbo].[Team] WITH CHECK ADD CONSTRAINT [FK_Team_Player] FOREIGN KEY([Players])
REFERENCES [dbo].[Player] ([Id]);
GO
ALTER TABLE [dbo].[Team] CHECK CONSTRAINT [FK_Team_Player];
GO

ALTER TABLE [dbo].[Tournament] WITH CHECK ADD CONSTRAINT [FK_Tournament_Match] FOREIGN KEY([Matches])
REFERENCES [dbo].[Match] ([Id]);
GO
ALTER TABLE [dbo].[Tournament] CHECK CONSTRAINT [FK_Tournament_Match];
GO
