USE ParcelIntegrationDb;
GO

CREATE OR ALTER PROCEDURE parcel.CreateShipmentFromGenerateLabelRequest
(
    @PartnerId  NVARCHAR(50),
    @PartnerKey NVARCHAR(100),

    @DestinationCode            NVARCHAR(50),
    @AlternativeDestinationCode NVARCHAR(50) = NULL,

    @BoxSize NVARCHAR(20) = NULL,
    @PackValue NVARCHAR(50) = NULL,
    @CashOnDelivery NVARCHAR(10) = NULL,
    @AmountCashOnDelivery NVARCHAR(50) = NULL,
    @Insurance NVARCHAR(10) = NULL,

    -- Receiver
    @ReceiverEmail NVARCHAR(256) = NULL,
    @ReceiverFirstName NVARCHAR(100) = NULL,
    @ReceiverLastName  NVARCHAR(100) = NULL,
    @ReceiverCompanyName NVARCHAR(200) = NULL,
    @ReceiverStreetName NVARCHAR(200) = NULL,
    @ReceiverBuildingNumber NVARCHAR(50) = NULL,
    @ReceiverFlatNumber NVARCHAR(50) = NULL,
    @ReceiverCity NVARCHAR(100) = NULL,
    @ReceiverPostCode NVARCHAR(20) = NULL,
    @ReceiverPhoneNumber NVARCHAR(30) = NULL,

    -- Sender
    @SenderEmail NVARCHAR(256) = NULL,
    @SenderFirstName NVARCHAR(100) = NULL,
    @SenderLastName  NVARCHAR(100) = NULL,
    @SenderCompanyName NVARCHAR(200) = NULL,
    @SenderStreetName NVARCHAR(200) = NULL,
    @SenderBuildingNumber NVARCHAR(50) = NULL,
    @SenderFlatNumber NVARCHAR(50) = NULL,
    @SenderCity NVARCHAR(100) = NULL,
    @SenderPostCode NVARCHAR(20) = NULL,
    @SenderPhoneNumber NVARCHAR(30) = NULL,
    @SenderOrders NVARCHAR(200) = NULL,

    -- Return
    @ReturnDestinationCode NVARCHAR(50) = NULL,
    @ReturnEmail NVARCHAR(256) = NULL,
    @ReturnFirstName NVARCHAR(100) = NULL,
    @ReturnLastName  NVARCHAR(100) = NULL,
    @ReturnCompanyName NVARCHAR(200) = NULL,
    @ReturnStreetName NVARCHAR(200) = NULL,
    @ReturnBuildingNumber NVARCHAR(50) = NULL,
    @ReturnFlatNumber NVARCHAR(50) = NULL,
    @ReturnCity NVARCHAR(100) = NULL,
    @ReturnPostCode NVARCHAR(20) = NULL,
    @ReturnPhoneNumber NVARCHAR(30) = NULL,
    @ReturnPack NVARCHAR(50) = NULL,

    -- Other
    @TransferDescription NVARCHAR(500) = NULL,
    @PrintAdress NVARCHAR(10) = NULL,
    @ReturnAvailable NVARCHAR(10) = NULL,
    @ReturnQuantity NVARCHAR(50) = NULL,
    @PrintType NVARCHAR(20) = NULL,

    -- Outputs
    @ShipmentId BIGINT OUTPUT,
    @ParcelNumber BIGINT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@PartnerId)), N'') IS NULL
            THROW 50001, 'PartnerId is required.', 1;

        IF NULLIF(LTRIM(RTRIM(@PartnerKey)), N'') IS NULL
            THROW 50002, 'PartnerKey is required.', 1;

        IF NULLIF(LTRIM(RTRIM(@DestinationCode)), N'') IS NULL
            THROW 50003, 'DestinationCode is required.', 1;

        IF (NULLIF(LTRIM(RTRIM(@ReceiverCompanyName)), N'') IS NULL)
           AND (
                NULLIF(LTRIM(RTRIM(@ReceiverFirstName)), N'') IS NULL
                OR NULLIF(LTRIM(RTRIM(@ReceiverLastName)), N'') IS NULL
               )
            THROW 50004, 'Receiver: provide CompanyName OR (FirstName AND LastName).', 1;

        BEGIN TRAN;

        INSERT INTO parcel.Shipments
        (
            ParcelNumber,
            PartnerId, PartnerKey,
            DestinationCode, AlternativeDestinationCode,
            BoxSize, PackValue, CashOnDelivery, AmountCashOnDelivery, Insurance,

            ReceiverEmail, ReceiverFirstName, ReceiverLastName, ReceiverCompanyName,
            ReceiverStreetName, ReceiverBuildingNumber, ReceiverFlatNumber,
            ReceiverCity, ReceiverPostCode, ReceiverPhoneNumber,

            SenderEmail, SenderFirstName, SenderLastName, SenderCompanyName,
            SenderStreetName, SenderBuildingNumber, SenderFlatNumber,
            SenderCity, SenderPostCode, SenderPhoneNumber, SenderOrders,

            ReturnDestinationCode, ReturnEmail, ReturnFirstName, ReturnLastName, ReturnCompanyName,
            ReturnStreetName, ReturnBuildingNumber, ReturnFlatNumber,
            ReturnCity, ReturnPostCode, ReturnPhoneNumber, ReturnPack,

            TransferDescription, PrintAdress, ReturnAvailable, ReturnQuantity, PrintType
        )
        VALUES
        (
            NULL,
            @PartnerId, @PartnerKey,
            @DestinationCode, @AlternativeDestinationCode,
            @BoxSize, @PackValue, @CashOnDelivery, @AmountCashOnDelivery, @Insurance,

            @ReceiverEmail, @ReceiverFirstName, @ReceiverLastName, @ReceiverCompanyName,
            @ReceiverStreetName, @ReceiverBuildingNumber, @ReceiverFlatNumber,
            @ReceiverCity, @ReceiverPostCode, @ReceiverPhoneNumber,

            @SenderEmail, @SenderFirstName, @SenderLastName, @SenderCompanyName,
            @SenderStreetName, @SenderBuildingNumber, @SenderFlatNumber,
            @SenderCity, @SenderPostCode, @SenderPhoneNumber, @SenderOrders,

            @ReturnDestinationCode, @ReturnEmail, @ReturnFirstName, @ReturnLastName, @ReturnCompanyName,
            @ReturnStreetName, @ReturnBuildingNumber, @ReturnFlatNumber,
            @ReturnCity, @ReturnPostCode, @ReturnPhoneNumber, @ReturnPack,

            @TransferDescription, @PrintAdress, @ReturnAvailable, @ReturnQuantity, @PrintType
        );

        SET @ShipmentId = CONVERT(BIGINT, SCOPE_IDENTITY());

        SET @ParcelNumber = 3400000000000 + (@ShipmentId * 1000) + (@ShipmentId % 3);

        UPDATE parcel.Shipments
        SET ParcelNumber = @ParcelNumber
        WHERE Id = @ShipmentId;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;

        DECLARE @msg NVARCHAR(2048) =
            CONCAT('CreateShipmentFromGenerateLabelRequest failed. ',
                   'Error ', ERROR_NUMBER(), ': ', ERROR_MESSAGE());

        THROW 51000, @msg, 1;
    END CATCH
END
GO
