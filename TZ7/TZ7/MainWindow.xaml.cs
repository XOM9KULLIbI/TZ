using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Threading;

namespace TZ7
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = null!;
        private readonly string filePath = "save.json";
        private readonly JsonSerializerOptions options = new() { WriteIndented = true };
        private JsonObject jsonObj = null!;

        public MainWindow()
        {
            InitializeComponent();

           
            LoadOrCreateData();

           
            UpdateUI();

           
            SetupTimer();
        }

        private void SetupTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            int autoIncome = (int)jsonObj["auto"]!;

            if (autoIncome > 0)
            {
                jsonObj["score"] = (int)jsonObj["score"]! + autoIncome;
                UpdateUI();
            }
        }

        
        private void UpdateUI()
        {
            button1.Content = "-" + 10 * Math.Pow(2, (int)jsonObj["bought"]!);
            labelscore.Content = "Счет: " + jsonObj["score"]!.ToString();
            buttonclick.Content = "Клик+" + jsonObj["strength"];
            labelauto.Content = "Автокликер\n(" + jsonObj["auto"] + ")";
        }

        private void LoadOrCreateData()
        {
            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);
                jsonObj = JsonNode.Parse(existingJson)?.AsObject() ?? CreateDefaultData();
            }
            else
            {
                jsonObj = CreateDefaultData();
                SaveData();
            }
        }

        private JsonObject CreateDefaultData()
        {
            return new JsonObject
            {
                ["score"] = 0,
                ["auto"] = 0,
                ["strength"] = 1,
                ["bought"] = 0
            };
        }

        private void SaveData()
        {
            string jsonString = jsonObj.ToJsonString(options);
            File.WriteAllText(filePath, jsonString);
        }

        // Клик для заработка
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            jsonObj["score"] = (int)jsonObj["score"]! + (int)jsonObj["strength"]!;
            UpdateUI();
            SaveData();
        }

        // Покупка силы клика
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int cost = (int)(10 * Math.Pow(2, (int)jsonObj["bought"]!));

            if ((int)jsonObj["score"]! >= cost)
            {
                jsonObj["score"] = (int)jsonObj["score"]! - cost;
                jsonObj["bought"] = (int)jsonObj["bought"]! + 1;
                jsonObj["strength"] = (int)jsonObj["strength"]! + 1;
                
                UpdateUI();
                SaveData();
            }
            else
            {
                MessageBox.Show("Не хватает средств.");
            }
        }

        // Покупка автоклика
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if ((int)jsonObj["score"]! >= 100)
            {
                jsonObj["score"] = (int)jsonObj["score"]! - 100;
                jsonObj["auto"] = (int)jsonObj["auto"]! + 1;
                UpdateUI();
                SaveData();
            }
            else
            {
                MessageBox.Show("Не хватает средств.");
            }
        }

        // Сохраняем прогресс при закрытии окна (чтобы не потерять очки от таймера)
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveData();
            base.OnClosing(e);
        }
    }
}