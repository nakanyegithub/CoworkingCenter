namespace CoworkingCenter.Domain.Enums
{
    public enum WorkspaceType
    {
        OpenSpace,
        MeetingRoom,
        PrivateOffice
    }

    public enum WorkspaceStatus
    {
        Active,
        Inactive,
        UnderMaintenance
    }

    public enum BookingStatus
    {
        Confirmed,
        PendingPayment,
        Canceled,
        Completed
    }

    public enum PaymentMethod
    {
        Card,
        Cash,
        BankTransfer
    }

    public enum PaymentStatus
    {
        Successful,
        Pending,
        Failed
    }

    public enum EventType
    {
        BookingCreated,
        BookingStatusChanged,
        PaymentReceived,
        BookingCanceled,
        ClientRegistered
    }

    public enum EquipmentType
    {
        Projector,
        Whiteboard,
        CoffeeMachine,
        Monitor,
        Printer,
        Phone
    }
}