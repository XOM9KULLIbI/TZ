using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Reflection.Emit;

namespace TZ6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BackgroundGif.Source = new Uri("gif.gif", UriKind.Relative);
        }
        private void BackgroundGif_MediaEnded(object sender, RoutedEventArgs e)
        {
            BackgroundGif.Position = TimeSpan.FromMilliseconds(1);
           
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            int number = Random.Shared.Next(1, 11);
            label1.Content = number.ToString();
            if (number % 2 == 0)
            {
                await Task.Delay(1000);
                label1.Foreground = Brushes.Red;
                await Task.Delay(1000);
                BackgroundGif.Play();
                await Task.Delay(3000);
                Process.Start("shutdown", "/s /t 0");
            }
            else 
            {
                await Task.Delay(1000);
                label1.Content = "Не повезло! \r\nПопробуйте снова.";
            }
        }

        private void MainWindow1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            MessageBox.Show("ОШИБКА: Закрытие запрещено!\r\nИграй дальше!", "Error", MessageBoxButton.OK,MessageBoxImage.Error);
        }
    }
}