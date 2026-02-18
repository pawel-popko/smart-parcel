USE ParcelIntegrationDb;
GO

CREATE OR ALTER PROCEDURE parcel.GetCityCountsPivot
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @cols NVARCHAR(MAX);

    SELECT @cols = STRING_AGG(QUOTENAME(City), ',')
    FROM (
        SELECT DISTINCT City
        FROM parcel.GeneratedCityRecords
    ) c;

    IF @cols IS NULL
        THROW 50002, 'No city records found.', 1;

    DECLARE @sql NVARCHAR(MAX) = N'
        SELECT ' + @cols + '
        FROM
        (
            SELECT City, 1 AS Cnt
            FROM parcel.GeneratedCityRecords
        ) src
        PIVOT
        (
            COUNT(Cnt) FOR City IN (' + @cols + ')
        ) p;';

    EXEC sp_executesql @sql;
END
GO
