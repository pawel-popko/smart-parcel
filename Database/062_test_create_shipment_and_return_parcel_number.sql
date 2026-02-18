USE ParcelIntegrationDb;
GO

DECLARE @ShipmentId   BIGINT
DECLARE @ParcelNumber BIGINT

EXEC parcel.CreateShipmentFromGenerateLabelRequest
    @PartnerId  = N'TEST004150A',
    @PartnerKey = N'452046B379B',

    @DestinationCode = N'WS-860134-J2-20',
    @AlternativeDestinationCode = NULL,

    @BoxSize = N'A',
    @PackValue = N'0',
    @CashOnDelivery = N'0',
    @AmountCashOnDelivery = N'0',
    @Insurance = N'0',

    -- Receiver
    @ReceiverEmail = N'anna.nowak@example.com',
    @ReceiverFirstName = N'Anna',
    @ReceiverLastName  = N'Nowak',
    @ReceiverCompanyName = NULL,
    @ReceiverStreetName = N'Przykładowa',
    @ReceiverBuildingNumber = N'12',
    @ReceiverFlatNumber = N'3',
    @ReceiverCity = N'Warszawa',
    @ReceiverPostCode = N'02-495',
    @ReceiverPhoneNumber = N'500600700',

    -- Sender
    @SenderEmail = N'jan.kowalski@example.com',
    @SenderFirstName = N'Jan',
    @SenderLastName  = N'Kowalski',
    @SenderCompanyName = N'SmartParcel',
    @SenderStreetName = N'Testowa',
    @SenderBuildingNumber = N'1',
    @SenderFlatNumber = NULL,
    @SenderCity = N'Warszawa',
    @SenderPostCode = N'00-001',
    @SenderPhoneNumber = N'600700800',
    @SenderOrders = N'ORDER-0001',

    -- Return (puste)
    @ReturnDestinationCode = NULL,
    @ReturnEmail = NULL,
    @ReturnFirstName = NULL,
    @ReturnLastName  = NULL,
    @ReturnCompanyName = NULL,
    @ReturnStreetName = NULL,
    @ReturnBuildingNumber = NULL,
    @ReturnFlatNumber = NULL,
    @ReturnCity = NULL,
    @ReturnPostCode = NULL,
    @ReturnPhoneNumber = NULL,
    @ReturnPack = NULL,

    -- Other
    @TransferDescription = N'Test shipment',
    @PrintAdress = N'1',
    @ReturnAvailable = N'0',
    @ReturnQuantity = N'0',
    @PrintType = N'PDF',

    -- OUTPUT
    @ShipmentId = @ShipmentId OUTPUT,
    @ParcelNumber = @ParcelNumber OUTPUT

SELECT 
    @ShipmentId   AS ShipmentId,
    @ParcelNumber AS ParcelNumber
GO
