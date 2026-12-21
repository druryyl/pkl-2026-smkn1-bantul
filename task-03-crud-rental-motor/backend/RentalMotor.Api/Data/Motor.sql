CREATE TABLE dbo.Motor
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Motor PRIMARY KEY,
    NoPolisi VARCHAR(15) NOT NULL,
    Merek VARCHAR(50) NOT NULL,
    Tipe VARCHAR(50) NOT NULL,
    Tahun INT NOT NULL,
    Warna VARCHAR(30) NOT NULL,
    TarifSewa DECIMAL(18,2) NOT NULL,
    Status VARCHAR(20) NOT NULL CONSTRAINT DF_Motor_Status DEFAULT ('Tersedia'),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Motor_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT UQ_Motor_NoPolisi UNIQUE (NoPolisi),
    CONSTRAINT CK_Motor_TarifSewa CHECK (TarifSewa > 0),
    CONSTRAINT CK_Motor_Status CHECK (Status IN ('Tersedia', 'Disewa')),
    CONSTRAINT CK_Motor_Tahun CHECK (Tahun > 0)
);
