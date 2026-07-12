using System;

namespace ClashTico.Application.Services
{
    public enum NetworkRole
    {
        None = 0,
        Host = 1,
        Client = 2
    }

    public interface INetworkSession
    {
        bool IsActive { get; }
        NetworkRole Role { get; }
        bool IsHost { get; }
        Guid LocalPlayerId { get; }
        void StartHost();
        void StartClient(string serverAddress);
        void Disconnect();
        void SendRequest(string rpcName, object payload);
    }
}
