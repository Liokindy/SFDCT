using HarmonyLib;
using Networking.LidgrenAdapter;
using SFD;

namespace SFDCT.Sync;

[HarmonyPatch]
internal static class ClientHandler
{
    internal static bool NextConnectionAsSpectator;

    internal static void HandleExMessage(Client client, ExMessageData messageData, NetIncomingMessage incomingMessage)
    {
        switch (messageData.Type)
        {

        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(NetMessage.Connection.DiscoveryConnectRequest), nameof(NetMessage.Connection.DiscoveryConnectRequest.Write))]
    private static void ChangeDiscoveryConnectRequest(NetMessage.Connection.DiscoveryConnectRequest.Data dataToWrite)
    {
        if (NextConnectionAsSpectator)
        {
            NextConnectionAsSpectator = false;

            dataToWrite.AsSpectators = true;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Client), nameof(Client.HandleDataMessage))]
    private static bool CheckExMessage(Client __instance, NetMessage.MessageData messageData, NetIncomingMessage msg, bool processGameWorldDependentData = true)
    {
        if (messageData.MessageType == MessageHandler.ExMessageType)
        {
            HandleExMessage(__instance, MessageHandler.Read(msg, messageData), msg);
            return false;
        }

        return true;
    }

    //[HarmonyPrefix]
    //[HarmonyPatch(typeof(Client), nameof(Client.Shutdown))]
    //private static void ClientShutdown(Client __instance)
    //{

    //}
}
