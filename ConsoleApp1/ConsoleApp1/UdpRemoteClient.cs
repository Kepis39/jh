using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    public class UdpRemoteClient : IDisposable
    {
        private readonly string _serverIp;
        private readonly int _serverPort;
        private UdpClient _client;

        public UdpRemoteClient(string serverIp, int port = 8888)
        {
            _serverIp = serverIp;
            _serverPort = port;
            _client = new UdpClient();
        }

        public void SendCommand(int command, double value = 0)
        {
            var msg = new { Command = command, Value = value };
            string json = JsonConvert.SerializeObject(msg);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            _client.Send(bytes, bytes.Length, _serverIp, _serverPort);
            Console.WriteLine($"Отправлено: {json}");
        }

        public void Start() => SendCommand(0);
        public void Stop() => SendCommand(1);
        public void SetSpeed(double ms) => SendCommand(2, ms);
        public void SetAngle(double deg) => SendCommand(3, deg);
        public void GetStatus() => SendCommand(4);

        public void Dispose() => _client?.Dispose();
    }
}
