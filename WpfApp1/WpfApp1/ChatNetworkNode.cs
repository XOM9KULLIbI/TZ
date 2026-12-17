using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class ChatNetworkNode
    {
        private TcpListener _server;
        private TcpClient _clientToPartner;
        private StreamWriter _clientWriter;
        private CancellationTokenSource _cts;

        // Список запрещённых слов
        private readonly List<string> _badWords = new List<string> { "дурак", "редиска", "блин", "черт" };

        public event Action<string> OnLog;
        public event Action<string> OnMessageReceived;
        public event Action<string> OnBruteforceProgress;
        public event Action<string> OnCracked;

        // --- ЧАСТЬ 1: СЕРВЕР (принимает 1 подключение) ---
        public async Task StartServerAsync(int port, string secretPassword)
        {
            _cts = new CancellationTokenSource();
            _server = new TcpListener(IPAddress.Any, port);
            _server.Start(1);

            if (OnLog != null)
                OnLog.Invoke(string.Format("[Сервер] Запущен на порту {0}. Ожидание взлома...", port));

            try
            {
                using (TcpClient incomingClient = await _server.AcceptTcpClientAsync())
                {
                    if (OnLog != null)
                        OnLog.Invoke("[Сервер] Партнёр подключился. Идёт подбор вашего пароля...");

                    using (NetworkStream stream = incomingClient.GetStream())
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                    {
                        bool isAuthenticated = false;

                        while (!_cts.Token.IsCancellationRequested)
                        {
                            string line = await reader.ReadLineAsync();
                            if (line == null) break;

                            if (!isAuthenticated && line.StartsWith("AUTH:"))
                            {
                                string guess = line.Substring(5);
                                if (guess == secretPassword)
                                {
                                    isAuthenticated = true;
                                    await writer.WriteLineAsync("AUTH_SUCCESS");
                                    if (OnLog != null)
                                        OnLog.Invoke("[Сервер] ВНИМАНИЕ! Ваш пароль взломан!");
                                }
                                else
                                {
                                    await writer.WriteLineAsync("AUTH_FAILED");
                                }
                            }
                            else if (isAuthenticated && line.StartsWith("MSG:"))
                            {
                                string rawMsg = line.Substring(4);
                                string cleanMsg = CensorText(rawMsg);
                                if (OnMessageReceived != null)
                                    OnMessageReceived.Invoke("Партнёр: " + cleanMsg);
                            }
                        }
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                if (OnLog != null)
                    OnLog.Invoke("[Сервер] Ошибка: " + ex.Message);
            }
        }

        // --- ЧАСТЬ 2: КЛИЕНТ (брутфорс и отправка) ---
        public async Task ConnectAndBruteforceAsync(string ip, int port, IEnumerable<string> dictionary)
        {
            try
            {
                _clientToPartner = new TcpClient();
                await _clientToPartner.ConnectAsync(ip, port);

                if (OnLog != null)
                    OnLog.Invoke(string.Format("[Клиент] Подключено к {0}:{1}. Начинаю перебор...", ip, port));

                NetworkStream stream = _clientToPartner.GetStream();
                StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                _clientWriter = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                foreach (string password in dictionary)
                {
                    if (OnBruteforceProgress != null)
                        OnBruteforceProgress.Invoke(password);

                    await _clientWriter.WriteLineAsync("AUTH:" + password);

                    string response = await reader.ReadLineAsync();
                    if (response == "AUTH_SUCCESS")
                    {
                        if (OnLog != null)
                            OnLog.Invoke("[Клиент] УСПЕХ! Пароль партнёра: " + password);
                        if (OnCracked != null)
                            OnCracked.Invoke(password);
                        return;
                    }

                    await Task.Delay(5);
                }

                if (OnLog != null)
                    OnLog.Invoke("[Клиент] Словарь исчерпан, пароль не найден.");
            }
            catch (Exception ex)
            {
                if (OnLog != null)
                    OnLog.Invoke("[Клиент] Ошибка подключения: " + ex.Message);
            }
        }

        public async Task SendMessageAsync(string text)
        {
            if (_clientWriter == null) return;
            await _clientWriter.WriteLineAsync("MSG:" + text);
        }

        public string CensorText(string input)
        {
            string result = input;
            foreach (string word in _badWords)
            {
                string pattern = string.Format(@"\b{0}\b", Regex.Escape(word));
                result = Regex.Replace(result, pattern, "****", RegexOptions.IgnoreCase);
            }
            return result;
        }

        public void Stop()
        {
            if (_cts != null) _cts.Cancel();
            if (_server != null) _server.Stop();
            if (_clientToPartner != null) _clientToPartner.Close();
        }
    }
}
