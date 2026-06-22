using HarmonyLib;
using Networking.LidgrenAdapter;
using SDR.Networking;
using SFD;

namespace SFDCT.Sync;

[HarmonyPatch]
internal static partial class MessageHandler
{
    internal static readonly NET_DELIVERY ExMessageDelivery = new(NetDeliveryMethod.ReliableOrdered, 31);
    internal const MessageType ExMessageType = (MessageType)33; // MessageTypes 33, 34 and 36 are unused and not read by vanilla clients

    internal static void Send(ClientServerBase owner, ExMessageData data, NetConnection except = null, NetConnection single = null)
    {
        NetOutgoingMessage outgoingMessage;

        if (owner is Client ownerClient)
        {
            outgoingMessage = Write(ownerClient.m_client.CreateMessage(), data);

            ownerClient.m_client.SendMessage(outgoingMessage, ExMessageDelivery.Method, ExMessageDelivery.Channel);
        }
        else if (owner is Server ownerServer)
        {
            outgoingMessage = Write(ownerServer.m_server.CreateMessage(), data);

            if (single == null)
            {
                ownerServer.m_server.SendToAll(outgoingMessage, except, ExMessageDelivery.Method, ExMessageDelivery.Channel);
            }
            else
            {
                ownerServer.m_server.SendMessage(outgoingMessage, single, ExMessageDelivery.Method, ExMessageDelivery.Channel);
            }
        }
    }

    internal static ExMessageData Read(NetIncomingMessage incomingMessage, NetMessage.MessageData messageData)
    {
        var data = new ExMessageData
        {
            Type = (ExMessageDataType)incomingMessage.ReadByte()
        };

        switch (data.Type)
        {
            case ExMessageDataType.ProfileChangeRequest:
                Helper.Logger.LogDebug($"Reading ProfileChange");

                data.Data =
                [
                    incomingMessage.ReadInt32(),
                    NetMessage.PlayerProfileMessage.Read(incomingMessage, Profile.ValidateProfileType.CanEquip),
                ];
                break;
        }

        return data;
    }

    internal static NetOutgoingMessage Write(NetOutgoingMessage outgoingMessage, ExMessageData data)
    {
        NetMessage.WriteDataType(ExMessageType, outgoingMessage);

        outgoingMessage.Write((byte)data.Type);
        switch (data.Type)
        {
            case ExMessageDataType.ProfileChangeRequest:
                Helper.Logger.LogDebug($"Writting ProfileChange");

                outgoingMessage.Write((int)data.Data[0]);
                NetMessage.PlayerProfileMessage.Write((Profile)data.Data[1], outgoingMessage);
                break;
        }

        return outgoingMessage;
    }
}
