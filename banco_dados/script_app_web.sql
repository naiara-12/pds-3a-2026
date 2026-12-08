


IF DB_ID('pds_app_web') IS NULL
BEGIN
    EXEC('CREATE DATABASE pds_app_web');
END;
GO

USE pds_app_web;
GO

CREATE TABLE processos (
    id_pro INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    numero_pro VARCHAR(200) NOT NULL,
    data_pro DATE NOT NULL,
    interessado_pro VARCHAR(200) NOT NULL,
    assunto_pro VARCHAR(300) NOT NULL,
    descricao_pro TEXT NULL,
    situacao_pro VARCHAR(50) NOT NULL DEFAULT 'Aberto',

    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =====================================================
-- CADASTRO DE PROCESSOS
-- =====================================================

INSERT INTO processos
    (numero_pro, data_pro, interessado_pro, assunto_pro, descricao_pro, situacao_pro)
VALUES
    ('PROC-2026-001', '2026-01-10', 'Joao da Silva', 'Solicitacao de licenca', 'Pedido de licenca para funcionamento comercial.', 'Aberto'),
    ('PROC-2026-002', '2026-01-18', 'Maria Oliveira', 'Regularizacao cadastral', 'Atualizacao dos dados cadastrais da interessada.', 'Em analise'),
    ('PROC-2026-003', '2026-02-03', 'Empresa Alfa Ltda.', 'Renovacao de alvara', 'Solicitacao de renovacao do alvara de funcionamento.', 'Concluido'),
    ('PROC-2026-004', '2026-02-15', 'Carlos Pereira', 'Recurso administrativo', 'Recurso referente a decisao administrativa anterior.', 'Pendente'),
    ('PROC-2026-005', '2026-03-01', 'Associacao Comunitaria Esperanca', 'Solicitacao de apoio', 'Pedido de apoio para realizacao de evento comunitario.', 'Aberto'),
    ('PROC-2026-006', '2026-03-12', 'Ana Souza', 'Emissao de certidao', 'Solicitacao de emissao de certidao negativa.', 'Concluido'),
    ('PROC-2026-007', '2026-04-05', 'Construtora Horizonte S.A.', 'Aprovacao de projeto', 'Analise e aprovacao de projeto de construcao civil.', 'Em analise'),
    ('PROC-2026-008', '2026-04-20', 'Pedro Almeida', 'Denuncia administrativa', 'Registro de denuncia sobre irregularidade em estabelecimento.', 'Aberto'),
    ('PROC-2026-009', '2026-05-08', 'Instituto Novo Futuro', 'Convenio institucional', NULL, 'Pendente'),
    ('PROC-2026-010', '2026-05-25', 'Comercio Central Ltda.', 'Baixa de inscricao', 'Solicitacao de encerramento e baixa da inscricao municipal.', 'Arquivado');
GO

-- =====================================================
-- TABELA: VEICULOS
-- =====================================================

CREATE TABLE veiculos (
    id_vei INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    placa_vei VARCHAR(8) NULL,
    marca_vei VARCHAR(100) NOT NULL,
    modelo_vei VARCHAR(100) NOT NULL,
    ano_vei INT NOT NULL,
    cor_vei VARCHAR(50) NOT NULL,
    combustivel_vei VARCHAR(30) NOT NULL DEFAULT 'Flex',
    quilometragem_vei INT NOT NULL DEFAULT 0,
    valor_vei DECIMAL(12,2) NOT NULL,

    created_at DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT uk_placa_vei UNIQUE (placa_vei)
);
GO


INSERT INTO veiculos
    (placa_vei, marca_vei, modelo_vei, ano_vei, cor_vei, combustivel_vei, quilometragem_vei, valor_vei)
VALUES
    ('ABC1D23', 'Fiat', 'Uno', 2015, 'Branco', 'Flex', 98000, 28500.00),
    ('BRA2E19', 'Volkswagen', 'Gol', 2018, 'Prata', 'Flex', 65000, 42000.00),
    ('DEF4G56', 'Chevrolet', 'Onix', 2020, 'Preto', 'Flex', 38000, 62900.00),
    ('GHI7J89', 'Toyota', 'Corolla', 2021, 'Cinza', 'Gasolina', 27000, 125000.00),
    ('JKL0M12', 'Honda', 'Civic', 2019, 'Branco', 'Gasolina', 51000, 98000.00),
    ('MNO3P45', 'Ford', 'Ranger', 2017, 'Vermelho', 'Diesel', 120000, 135000.00),
    ('PQR6S78', 'Hyundai', 'HB20', 2022, 'Azul', 'Flex', 15000, 74500.00),
    ('STU9V01', 'Renault', 'Kwid', 2023, 'Laranja', 'Flex', 8000, 58000.00),
    ('VWX2Y34', 'Nissan', 'Kicks', 2021, 'Prata', 'Flex', 33000, 99900.00),
    ('YZA5B67', 'Toyota', 'Hilux', 2016, 'Branco', 'Diesel', 145000, 158000.00);
GO



SELECT * FROM processos;
SELECT * FROM veiculos;
GO
