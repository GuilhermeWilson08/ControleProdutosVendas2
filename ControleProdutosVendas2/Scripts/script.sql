/*
    Teste Técnico - Programador Trainee
    Sistema de Controle de Produtos e Vendas

    Este script contém:
    1. Criação do banco de dados
    2. Criação da tabela Produtos
    3. Inserção de três registros de exemplo
    4. SELECT
    5. INSERT
    6. UPDATE
    7. DELETE
*/

-- =====================================================
-- CRIAÇÃO DO BANCO DE DADOS
-- =====================================================

IF DB_ID('ControleProdutosVendas2DbLocal') IS NULL
BEGIN
    CREATE DATABASE ControleProdutosVendas2DbLocal;
END;
GO

USE ControleProdutosVendas2DbLocal;
GO

-- =====================================================
-- CRIAÇÃO DA TABELA PRODUTOS
-- =====================================================

IF OBJECT_ID('dbo.Produtos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Produtos
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Nome NVARCHAR(100) NOT NULL,
        CodigoBarras NVARCHAR(50) NOT NULL,
        PrecoUnitario DECIMAL(18,2) NOT NULL,
        QuantidadeEstoque INT NOT NULL,
        DataValidade DATE NOT NULL,

        CONSTRAINT PK_Produtos
            PRIMARY KEY (Id),

        CONSTRAINT UQ_Produtos_CodigoBarras
            UNIQUE (CodigoBarras),

        CONSTRAINT CK_Produtos_PrecoUnitario
            CHECK (PrecoUnitario > 0),

        CONSTRAINT CK_Produtos_QuantidadeEstoque
            CHECK (QuantidadeEstoque >= 0)
    );
END;
GO

-- =====================================================
-- INSERÇÃO DE TRÊS PRODUTOS DE EXEMPLO
-- =====================================================

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Produtos
    WHERE CodigoBarras = '7891000000001'
)
BEGIN
    INSERT INTO dbo.Produtos
    (
        Nome,
        CodigoBarras,
        PrecoUnitario,
        QuantidadeEstoque,
        DataValidade
    )
    VALUES
    (
        'Teclado Gamer',
        '7891000000001',
        150.00,
        10,
        '2030-01-17'
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Produtos
    WHERE CodigoBarras = '7891000000002'
)
BEGIN
    INSERT INTO dbo.Produtos
    (
        Nome,
        CodigoBarras,
        PrecoUnitario,
        QuantidadeEstoque,
        DataValidade
    )
    VALUES
    (
        'Mouse Gamer',
        '7891000000002',
        99.90,
        15,
        '2030-02-20'
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Produtos
    WHERE CodigoBarras = '7891000000003'
)
BEGIN
    INSERT INTO dbo.Produtos
    (
        Nome,
        CodigoBarras,
        PrecoUnitario,
        QuantidadeEstoque,
        DataValidade
    )
    VALUES
    (
        'Headset USB',
        '7891000000003',
        249.90,
        8,
        '2030-03-25'
    );
END;
GO

-- =====================================================
-- SELECT: LISTAR TODOS OS PRODUTOS
-- =====================================================

SELECT
    Id,
    Nome,
    CodigoBarras,
    PrecoUnitario,
    QuantidadeEstoque,
    DataValidade
FROM dbo.Produtos
ORDER BY Nome;
GO

-- =====================================================
-- INSERT: ADICIONAR UM NOVO PRODUTO
-- =====================================================

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.Produtos
    WHERE CodigoBarras = '7891000000004'
)
BEGIN
    INSERT INTO dbo.Produtos
    (
        Nome,
        CodigoBarras,
        PrecoUnitario,
        QuantidadeEstoque,
        DataValidade
    )
    VALUES
    (
        'Monitor LED',
        '7891000000004',
        899.90,
        5,
        '2030-04-30'
    );
END;
GO

-- =====================================================
-- UPDATE: ALTERAR O PREÇO DE UM PRODUTO
-- =====================================================

UPDATE dbo.Produtos
SET PrecoUnitario = 129.90
WHERE CodigoBarras = '7891000000002';
GO

-- =====================================================
-- DELETE: REMOVER UM PRODUTO
-- =====================================================

DELETE FROM dbo.Produtos
WHERE CodigoBarras = '7891000000004';
GO

-- =====================================================
-- CONSULTA FINAL
-- =====================================================

SELECT
    Id,
    Nome,
    CodigoBarras,
    PrecoUnitario,
    QuantidadeEstoque,
    DataValidade
FROM dbo.Produtos
ORDER BY Id;
GO