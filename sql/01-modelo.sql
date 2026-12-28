-- Execute em um banco FreteSim vazio. As três tabelas são criadas juntas.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.Transportadoras (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Nome nvarchar(100) NOT NULL UNIQUE,
    TarifaBase decimal(10,2) NOT NULL CHECK (TarifaBase >= 0),
    ValorPorKg decimal(10,2) NOT NULL CHECK (ValorPorKg >= 0),
    PrazoBaseDias int NOT NULL CHECK (PrazoBaseDias > 0),
    Ativa bit NOT NULL DEFAULT 1,
    CONSTRAINT CK_Transportadoras_Nome CHECK (LEN(TRIM(Nome)) > 0),
    CONSTRAINT CK_Transportadoras_Tarifas CHECK (TarifaBase > 0 OR ValorPorKg > 0)
);

CREATE TABLE dbo.Cotacoes (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CriadaEmUtc datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
    CepOrigem varchar(8) NOT NULL,
    CepDestino varchar(8) NOT NULL,
    PesoKg decimal(9,3) NOT NULL CHECK (PesoKg > 0),
    AlturaCm decimal(7,2) NOT NULL CHECK (AlturaCm > 0),
    LarguraCm decimal(7,2) NOT NULL CHECK (LarguraCm > 0),
    ComprimentoCm decimal(7,2) NOT NULL CHECK (ComprimentoCm > 0),
    CONSTRAINT CK_Cotacoes_Origem CHECK (LEN(CepOrigem) = 8 AND CepOrigem NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_Cotacoes_Destino CHECK (LEN(CepDestino) = 8 AND CepDestino NOT LIKE '%[^0-9]%')
);

CREATE TABLE dbo.ResultadosCotacoes (
    Id int IDENTITY(1,1) PRIMARY KEY,
    CotacaoId int NOT NULL REFERENCES dbo.Cotacoes(Id),
    TransportadoraId int NOT NULL REFERENCES dbo.Transportadoras(Id),
    -- Estes dados representam a oferta no momento da simulação.
    NomeTransportadora nvarchar(100) NOT NULL CHECK (LEN(TRIM(NomeTransportadora)) > 0),
    ValorFrete decimal(18,2) NOT NULL CHECK (ValorFrete > 0),
    PrazoDias int NOT NULL CHECK (PrazoDias > 0),
    CONSTRAINT UQ_Resultados_Oferta UNIQUE (CotacaoId, TransportadoraId)
);

INSERT INTO dbo.Transportadoras (Nome, TarifaBase, ValorPorKg, PrazoBaseDias)
VALUES
    (N'Rota Serena',  8.50, 2.10, 7),
    (N'Via Cedro',   12.00, 1.60, 5),
    (N'Ponte Azul',  15.00, 2.80, 3),
    (N'Vento Sul',   22.00, 3.20, 2);

COMMIT TRANSACTION;
