using CustomerDisplayWinForms.Models;
using CustomerDisplayWinForms.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CustomerDisplayWinForms.Utils
{
    public class LocalHttpServer
    {
        private readonly HttpListener _listener;
        private readonly CustomerDisplayForm _display;

        public LocalHttpServer(CustomerDisplayForm display)
        {
            _display = display;
            _listener = new HttpListener();
            _listener.Prefixes.Add("http://localhost:5000/");
        }

        public void Start()
        {
            _listener.Start();
            Task.Run(() =>
            {
                while (_listener.IsListening)
                {
                    var context = _listener.GetContext();
                    HandleRequest(context);
                }
            });
        }

        private void HandleRequest(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;
            string path = request.Url.AbsolutePath.ToLower();
            string result = "OK";

            try
            {
                if (path == "/sale" && request.HttpMethod == "POST")
                {
                    string body = new StreamReader(request.InputStream).ReadToEnd();
                    var sale = JsonSerializer.Deserialize<SaleData>(body);
                    _display.ShowSale(sale);
                   
                }
                else if (path == "/idle" && request.HttpMethod == "POST")
                {
                    _display.ShowIdleScreen();
                }
                else if (path == "/print" && request.HttpMethod == "POST")
                {
                    string body = new StreamReader(request.InputStream).ReadToEnd();
                    var sale = JsonSerializer.Deserialize<SaleData>(body);
                    PrinterService.PrintPdfReceipt(sale);
                }
                else if (path == "/drawer" && request.HttpMethod == "POST")
                {
                    CashDrawerService.Open();
                }
                else
                {
                    result = "Invalid endpoint";
                    response.StatusCode = 404;
                }
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message;
                response.StatusCode = 500;
            }

            byte[] buffer = Encoding.UTF8.GetBytes(result);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
    }
}
