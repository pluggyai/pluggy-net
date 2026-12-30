using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Pluggy.SDK;
using Pluggy.SDK.HTTP;

namespace Pluggy.Tests.Http
{
    [TestFixture]
    public class ClientCertificateTest
    {
        [Test]
        public async Task PresentsTheCertificateOnAuthAndOnTheRequestsThatFollow()
        {
            using var certificate = CreateCertificate("client");

            var seen = await FetchConnectorAndRecord(APIService.CreateHandler(certificate));

            Assert.AreEqual(
                new[] { "POST /auth CN=client", "GET /connectors/1 CN=client" },
                seen);
        }

        [Test]
        public async Task PresentsNoCertificateWhenNoneIsConfigured()
        {
            var seen = await FetchConnectorAndRecord(new HttpClientHandler());

            Assert.AreEqual(new[] { "POST /auth none", "GET /connectors/1 none" }, seen);
        }

        [Test]
        public void RejectsACertificateWithoutItsPrivateKey()
        {
            using var certificate = CreateCertificate("client");
            using var publicPart = new X509Certificate2(certificate.RawData);

            Assert.Throws<ArgumentException>(() => PluggyAPI.WithClientCertificate("client-id", "client-secret", publicPart));
            Assert.Throws<ArgumentNullException>(() => PluggyAPI.WithClientCertificate("client-id", "client-secret", null));
        }

        /// <summary>
        /// Calls a local server that asks for a certificate without validating it, like Pluggy's, and
        /// returns "route certificate" for each request it received.
        /// </summary>
        private static async Task<List<string>> FetchConnectorAndRecord(HttpClientHandler handler)
        {
            using var serverCertificate = CreateCertificate("localhost");
            handler.ServerCertificateCustomValidationCallback =
                (_, presented, __, ___) => presented?.Thumbprint == serverCertificate.Thumbprint;
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            try
            {
                var server = ServeTwoRequests(listener, serverCertificate);
                var url = $"https://localhost:{((IPEndPoint)listener.LocalEndpoint).Port}/";

                var request = new PluggyAPI("client-id", "client-secret", new HttpClient(handler), url).FetchConnector(1);
                // A server that failed would leave the request waiting: its error is the useful one.
                if (await Task.WhenAny(request, server) == server)
                    await server;
                await request;

                return await server;
            }
            finally
            {
                listener.Stop();
            }
        }

        private static async Task<List<string>> ServeTwoRequests(TcpListener listener, X509Certificate2 certificate)
        {
            var seen = new List<string>();
            for (var i = 0; i < 2; i++)
            {
                using var connection = await listener.AcceptTcpClientAsync();
                using var tls = new SslStream(connection.GetStream(), false, (_, __, ___, ____) => true);
                await tls.AuthenticateAsServerAsync(certificate, clientCertificateRequired: true, checkCertificateRevocation: false);
                var route = await ReadRequest(tls);
                seen.Add($"{route} {tls.RemoteCertificate?.Subject ?? "none"}");

                var body = route == "POST /auth" ? "{\"apiKey\":\"test-api-key\"}" : "{}";
                var response = Encoding.ASCII.GetBytes(
                    $"HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}");
                await tls.WriteAsync(response, 0, response.Length);
                await tls.FlushAsync();
            }
            return seen;
        }

        /// <summary>Reads a whole request, body included, and returns its method and path.</summary>
        private static async Task<string> ReadRequest(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
            var requestLine = (await reader.ReadLineAsync()).Split(' ');
            var length = 0;
            for (var line = await reader.ReadLineAsync(); !string.IsNullOrEmpty(line); line = await reader.ReadLineAsync())
            {
                if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                    length = int.Parse(line.Substring("Content-Length:".Length));
            }
            // Even for zero characters, ReadBlockAsync waits for the client to send something.
            if (length > 0)
                await reader.ReadBlockAsync(new char[length], 0, length);
            return $"{requestLine[0]} {requestLine[1]}";
        }

        /// <summary>Self-signed certificate made on the spot, so no private key lives in the repository.</summary>
        private static X509Certificate2 CreateCertificate(string name)
        {
            using var rsa = RSA.Create(2048);
            var request = new CertificateRequest($"CN={name}", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
            // Windows cannot use the in-memory key of this certificate in a handshake; the PFX copy works.
            return new X509Certificate2(certificate.Export(X509ContentType.Pkcs12));
        }
    }
}
