using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimRaceTelemetry.Services
{
    namespace SimRaceTelemetry.Services
    {
        internal class ForzaUdpListener : IDisposable
        {
            private const int Port = 9999;
            private System.Net.Sockets.UdpClient udpClient;
            private CancellationTokenSource cts;

            public event Action<byte[]> DataReceived;

            public ForzaUdpListener()
            {
                udpClient = new System.Net.Sockets.UdpClient(Port);
                cts = new CancellationTokenSource();
            }

            public async Task StartListeningAsync()
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        var result = await udpClient.ReceiveAsync();
                        DataReceived?.Invoke(result.Buffer);
                    }
                    catch (ObjectDisposedException)
                    {
                        // tritt auf, wenn StopListening aufgerufen wurde → ignorieren
                        break;
                    }
                }
            }

            public void StopListening()
            {
                cts.Cancel();
                udpClient.Close();
            }

            public void Dispose()
            {
                StopListening();
                udpClient?.Dispose();
            }
        }
    }

}
