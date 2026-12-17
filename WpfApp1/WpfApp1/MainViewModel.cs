using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ChatNetworkNode _network = new ChatNetworkNode();

        private int _myPort = 5000;
        public int MyPort { get { return _myPort; } set { _myPort = value; OnPropertyChanged(); } }

        private string _mySecretPassword = "0421";
        public string MySecretPassword { get { return _mySecretPassword; } set { _mySecretPassword = value; OnPropertyChanged(); } }

        private string _partnerIp = "127.0.0.1";
        public string PartnerIp { get { return _partnerIp; } set { _partnerIp = value; OnPropertyChanged(); } }

        private int _partnerPort = 5001;
        public int PartnerPort { get { return _partnerPort; } set { _partnerPort = value; OnPropertyChanged(); } }

        private string _currentGuess = "—";
        public string CurrentGuess { get { return _currentGuess; } set { _currentGuess = value; OnPropertyChanged(); } }

        private bool _isChatUnlocked;
        public bool IsChatUnlocked { get { return _isChatUnlocked; } set { _isChatUnlocked = value; OnPropertyChanged(); } }

        private string _messageText = "";
        public string MessageText { get { return _messageText; } set { _messageText = value; OnPropertyChanged(); } }

        public ObservableCollection<string> ChatMessages { get; } = new ObservableCollection<string>();

        public ICommand StartServerCommand { get; }
        public ICommand HackCommand { get; }
        public ICommand SendMessageCommand { get; }

        public MainViewModel()
        {
            _network.OnLog += msg => AddToChat(msg);
            _network.OnMessageReceived += msg => AddToChat(msg);
            _network.OnBruteforceProgress += pass =>
                Application.Current.Dispatcher.Invoke(() => CurrentGuess = pass);
            _network.OnCracked += pass =>
                Application.Current.Dispatcher.Invoke(() => IsChatUnlocked = true);

            StartServerCommand = new RelayCommand(_ => { var t = _network.StartServerAsync(MyPort, MySecretPassword); });
            HackCommand = new RelayCommand(_ => { var t = StartBruteforce(); });
            SendMessageCommand = new RelayCommand(_ => { var t = SendMessage(); }, _ => IsChatUnlocked && !string.IsNullOrWhiteSpace(MessageText));
        }

        private async Task StartBruteforce()
        {
            var dictionary = Enumerable.Range(0, 10000).Select(n => n.ToString("D4"));
            await _network.ConnectAndBruteforceAsync(PartnerIp, PartnerPort, dictionary);
        }

        private async Task SendMessage()
        {
            string text = MessageText;
            MessageText = "";
            AddToChat("Вы: " + _network.CensorText(text));
            await _network.SendMessageAsync(text);
        }

        private void AddToChat(string line)
        {
            Application.Current.Dispatcher.Invoke(() => ChatMessages.Add(line));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
