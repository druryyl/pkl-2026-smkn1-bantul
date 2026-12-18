/*SELECT DB_NAME() AS CurrentDatabase;
GO*/

/*
USE db_pkl;
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books (
        Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        ISBN VARCHAR(20) NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(150) NOT NULL,
        Publisher NVARCHAR(150) NULL,
        PublishedYear INT NULL,
        Category NVARCHAR(80) NOT NULL,
        Stock INT NOT NULL CONSTRAINT DF_Books_Stock DEFAULT (0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Books_CreatedAt DEFAULT (SYSDATETIME()),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_Books_ISBN UNIQUE (ISBN),
        CONSTRAINT CK_Books_Stock CHECK (Stock >= 0),
        CONSTRAINT CK_Books_PublishedYear
            CHECK (PublishedYear IS NULL OR PublishedYear BETWEEN 1000 AND 2100)
    );
END;
GO
*/

/*
USE db_pkl;
GO

INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
SELECT '9786020324784', 'Laskar Pelangi', 'Andrea Hirata', 'Bentang Pustaka', 2005, 'Novel', 5
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = '9786020324784');

INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
SELECT '9789793062792', 'Bumi Manusia', 'Pramoedya Ananta Toer', 'Lentera Dipantara', 1980, 'Novel', 3
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = '9789793062792');

INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
SELECT '9786020332956', 'Filosofi Teras', 'Henry Manampiring', 'Kompas', 2018, 'Pengembangan Diri', 4
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = '9786020332956');

INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
SELECT '9786230012345', 'Belajar SQL Server', 'Budi Santoso', 'Informatika', 2022, 'Teknologi', 2
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = '9786230012345');

INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
SELECT '9786020453218', 'Pemrograman Web', 'Abdul Kadir', 'Andi Publisher', 2021, 'Teknologi', 6
WHERE NOT EXISTS (SELECT 1 FROM dbo.Books WHERE ISBN = '9786020453218');
GO
*/

/*SELECT * FROM dbo.Books ORDER BY Id;*/
/*SELECT * FROM dbo.Books;*/

/*
INSERT INTO dbo.Books (ISBN, Title, Author, Publisher, PublishedYear, Category, Stock)
VALUES ('9780000000001', 'Contoh Buku', 'Nama Penulis', 'Penerbit Contoh', 2024, 'Teknologi', 2);
*/

/*
UPDATE dbo.Books
SET Stock = 5, UpdatedAt = SYSDATETIME()
WHERE ISBN = '9780000000001';
*/

/*
DELETE FROM dbo.Books
WHERE ISBN = '9780000000001';
*/
