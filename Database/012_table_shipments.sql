USE ParcelIntegrationDb;
GO

IF OBJECT_ID(N'parcel.Shipments', N'U') IS NULL
BEGIN
    CREATE TABLE parcel.Shipments
    (
        Id BIGINT IDENTITY(1,1) NOT NULL 
            CONSTRAINT PK_Shipments PRIMARY KEY,

        ParcelNumber BIGINT NULL 
            CONSTRAINT UQ_Shipments_ParcelNumber UNIQUE,

        -- Partner authentication data (coming from request)
        PartnerId  NVARCHAR(50)  NOT NULL,
        PartnerKey NVARCHAR(100) NOT NULL,

        -- Destination points / parcel parameters
        DestinationCode            NVARCHAR(50)  NOT NULL,
        AlternativeDestinationCode NVARCHAR(50)  NULL,

        BoxSize   NVARCHAR(20)  NULL,
        PackValue NVARCHAR(50)  NULL,
        CashOnDelivery NVARCHAR(10) NULL,
        AmountCashOnDelivery NVARCHAR(50) NULL,
        Insurance NVARCHAR(10) NULL,

        -- Receiver details
        ReceiverEmail       NVARCHAR(256) NULL,
        ReceiverFirstName   NVARCHAR(100) NULL,
        ReceiverLastName    NVARCHAR(100) NULL,
        ReceiverCompanyName NVARCHAR(200) NULL,

        ReceiverStreetName     NVARCHAR(200) NULL,
        ReceiverBuildingNumber NVARCHAR(50)  NULL,
        ReceiverFlatNumber     NVARCHAR(50)  NULL,
        ReceiverCity           NVARCHAR(100) NULL,
        ReceiverPostCode       NVARCHAR(20)  NULL,
        ReceiverPhoneNumber    NVARCHAR(30)  NULL,

        -- Sender details
        SenderEmail       NVARCHAR(256) NULL,
        SenderFirstName   NVARCHAR(100) NULL,
        SenderLastName    NVARCHAR(100) NULL,
        SenderCompanyName NVARCHAR(200) NULL,

        SenderStreetName     NVARCHAR(200) NULL,
        SenderBuildingNumber NVARCHAR(50)  NULL,
        SenderFlatNumber     NVARCHAR(50)  NULL,
        SenderCity           NVARCHAR(100) NULL,
        SenderPostCode       NVARCHAR(20)  NULL,
        SenderPhoneNumber    NVARCHAR(30)  NULL,

        SenderOrders NVARCHAR(200) NULL,

        -- Return shipment details (if applicable)
        ReturnDestinationCode NVARCHAR(50)  NULL,
        ReturnEmail           NVARCHAR(256) NULL,
        ReturnFirstName       NVARCHAR(100) NULL,
        ReturnLastName        NVARCHAR(100) NULL,
        ReturnCompanyName     NVARCHAR(200) NULL,
        ReturnStreetName      NVARCHAR(200) NULL,
        ReturnBuildingNumber  NVARCHAR(50)  NULL,
        ReturnFlatNumber      NVARCHAR(50)  NULL,
        ReturnCity            NVARCHAR(100) NULL,
        ReturnPostCode        NVARCHAR(20)  NULL,
        ReturnPhoneNumber     NVARCHAR(30)  NULL,
        ReturnPack            NVARCHAR(50)  NULL,

        -- Additional metadata
        TransferDescription NVARCHAR(500) NULL,
        PrintAdress         NVARCHAR(10)  NULL,
        ReturnAvailable     NVARCHAR(10)  NULL,
        ReturnQuantity      NVARCHAR(50)  NULL,
        PrintType           NVARCHAR(20)  NULL,

        -- Record creation timestamp (UTC)
        CreatedAtUtc DATETIME2(0) NOT NULL
            CONSTRAINT DF_Shipments_CreatedAtUtc DEFAULT (SYSUTCDATETIME())
    );

    -- Index to optimize sorting and filtering by creation date
    CREATE INDEX IX_Shipments_CreatedAtUtc 
        ON parcel.Shipments(CreatedAtUtc DESC);

    -- Index to optimize queries filtering by destination code
    CREATE INDEX IX_Shipments_DestinationCode 
        ON parcel.Shipments(DestinationCode);
END
GO
