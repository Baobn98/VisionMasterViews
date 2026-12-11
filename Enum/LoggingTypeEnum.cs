namespace VisionViewers.Enum
{
    public enum LoggingTypeEnum
    {
        System = 1,
        PLC = 2,
        VisionView = 3,
        LightController = 4
    }

    public enum PlcAccessTypeEnum
    {
        Read = 1,
        Write = 2,
        ReadWrite = Read | Write
    }
}
