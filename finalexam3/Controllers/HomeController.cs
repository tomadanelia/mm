using finalexam3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.WebSockets;

namespace finalexam3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task Talk()
        {
            if (HttpContext.WebSockets.IsWebSocketRequest)
            {
                WebSocket sock = await HttpContext.WebSockets.AcceptWebSocketAsync();
                await DoTalking(sock);
            }
        }

        async Task DoTalking(WebSocket sock)
        {
            byte[] buffer = new byte[1024];

            WebSocketReceiveResult n =
                await sock.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

            string info = System.Text.Encoding.UTF8.GetString(buffer, 0, n.Count);

            string result = new string(info.Reverse().ToArray());

            await sock.SendAsync(
                new ArraySegment<byte>(System.Text.Encoding.UTF8.GetBytes(result)),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
