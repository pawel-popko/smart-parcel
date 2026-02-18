USE ParcelIntegrationDb;
GO

CREATE OR ALTER PROCEDURE parcel.GenerateCityRecords
    @Cities NVARCHAR(MAX),
    @RecordsPerCity INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @RecordsPerCity IS NULL OR @RecordsPerCity <= 0
        THROW 50001, 'RecordsPerCity must be greater than 0.', 1;

    WITH Cities AS
    (
        SELECT LTRIM(RTRIM([value])) AS City
        FROM STRING_SPLIT(@Cities, ',')
        WHERE LTRIM(RTRIM([value])) <> ''
    ),
    Nums AS
    (
        SELECT TOP (@RecordsPerCity)
               ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects
    )
    INSERT INTO parcel.GeneratedCityRecords (City, RandomName)
    SELECT c.City,
           CONCAT(N'random', n.n, N' ', CONVERT(NVARCHAR(36), NEWID()))
    FROM Cities c
    CROSS JOIN Nums n;
END
GO

