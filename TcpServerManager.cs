using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace FireSecurity
{
    public class TcpServerManager
    {
        private TcpListener _server;
        private CancellationTokenSource _cts;
        public event Action<TcpClient, string> ClientConnected;
        public event Action<TcpClient, string> DataReceived;

        public void Start(string ipAddress, int port)
        {
            _cts = new CancellationTokenSource();
            _server = new TcpListener(IPAddress.Parse(ipAddress), port);
            _server.Start();

            Task.Run(async () =>
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    var client = await _server.AcceptTcpClientAsync();
                    string clientName = client.Client.RemoteEndPoint.ToString();
                    ClientConnected?.Invoke(client, clientName);

                    // слушаем клиента
                    _ = Task.Run(() => HandleClient(client));
                }
            });
        }
        private async Task HandleClient(TcpClient client)
        {
            using (var stream = client.GetStream())
            {
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    DataReceived?.Invoke(client, message);
                }
            }
        }
        public async Task SendMessage(TcpClient client, string message)
        {
            if (client.Connected)
            {
                var stream = client.GetStream();
                byte[] buffer = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(buffer, 0, buffer.Length);
            }
        }
        public void Stop()
        {
            _cts?.Cancel();
            _server?.Stop();
        }
    }
}
