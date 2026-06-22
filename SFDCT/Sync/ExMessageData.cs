namespace SFDCT.Sync;

internal class ExMessageData
{
    internal ExMessageData() { }
    internal ExMessageData(ExMessageDataType type, params object[] data)
    {
        Type = type;
        Data = data;
    }

    internal ExMessageDataType Type;
    internal object[] Data;
}
