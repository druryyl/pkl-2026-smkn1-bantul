IF DB_ID(N'db_pkl') IS NULL
BEGIN
    CREATE DATABASE db_pkl;
END
GO

USE db_pkl;
GO

IF OBJECT_ID(N'dbo.Motor', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Motor
    (
        Id        INT IDENTITY(1,1) NOT NULL,
        NoPolisi  VARCHAR(15)       NOT NULL,
        Merek     VARCHAR(50)       NOT NULL,
        Tipe      VARCHAR(50)       NOT NULL,
        Tahun     INT               NOT NULL,
        Warna     VARCHAR(30)       NOT NULL,
        TarifSewa DECIMAL(18,2)     NOT NULL,
        Status    VARCHAR(20)       NOT NULL CONSTRAINT DF_Motor_Status DEFAULT (N'Tersedia'),
        CreatedAt DATETIME2         NOT NULL CONSTRAINT DF_Motor_CreatedAt DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT PK_Motor PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Motor_NoPolisi UNIQUE (NoPolisi),
        CONSTRAINT CK_Motor_TarifSewa_Positive CHECK (TarifSewa > 0),
        CONSTRAINT CK_Motor_Status_Valid CHECK (Status IN (N'Tersedia', N'Disewa'))
    );
END
GO

;WITH SeedData AS (
    SELECT * FROM (VALUES
        (N'AB 1234 CD', N'Honda',  N'Beat',      2023, N'Hitam', CAST(75000.00  AS DECIMAL(18,2)), N'Tersedia'),
        (N'AB 2345 EF', N'Honda',  N'Vario 125', 2024, N'Merah', CAST(100000.00 AS DECIMAL(18,2)), N'Tersedia'),
        (N'AB 3456 GH', N'Yamaha', N'NMAX',      2023, N'Hitam', CAST(150000.00 AS DECIMAL(18,2)), N'Disewa'),
        (N'AB 4567 J',  N'Yamaha', N'Aerox',     2024, N'Biru',  CAST(125000.00 AS DECIMAL(18,2)), N'Tersedia'),
        (N'AB 5678 KL', N'Honda',  N'Scoopy',    2022, N'Putih', CAST(90000.00  AS DECIMAL(18,2)), N'Disewa')
    ) AS v(NoPolisi, Merek, Tipe, Tahun, Warna, TarifSewa, Status)
)
INSERT INTO dbo.Motor (NoPolisi, Merek, Tipe, Tahun, Warna, TarifSewa, Status)
SELECT s.NoPolisi, s.Merek, s.Tipe, s.Tahun, s.Warna, s.TarifSewa, s.Status
FROM SeedData s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Motor m WHERE m.NoPolisi = s.NoPolisi
);
GO