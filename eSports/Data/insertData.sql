-- ============================================================================
-- OBJETIVO: Preenche a base de dados 'eSports' com os registos (comandos INSERT).
--
-- PORQUÊ DESTA FORMA?
--   Manter os dados separados da estrutura permite atualizar os registos no Git
--   de forma rápida e limpa, sem mexer na criação das tabelas.
--
-- QUANDO EXECUTAR:
--   1. Após executar o 'schema.sql' numa instalação limpa.
--   2. Após executar o 'clear_data.sql' para carregar dados atualizados do repositório.
--
-- COMO ATUALIZAR ESTE FICHEIRO (quando os dados na BD forem alterados):
--   1. No SSMS: Clique com o botão direito em 'eSports' -> Tasks -> Generate Scripts...
--   2. Choose Objects: Selecione 'Tables'.
--   3. Clique em 'Advanced' -> defina 'Types of data to script' como 'Data only'.
--   4. Guarde e substitua este ficheiro por completo (o SSMS gera os comandos
--      já pela ordem correta das chaves estrangeiras).
-- ============================================================================

USE [eSports];
GO

-- ============================================================================
-- COLE OS DADOS GERADOS (COMANDOS INSERT INTO) ABAIXO DESTA LINHA
-- ============================================================================

GO
