using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using TZ8.Infrastructure;
using TZ8.Models;
using TZ8.Views;

namespace TZ8.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<City> Cities { get; }
        public ICommand OpenDetailCommand { get; }

        public MainViewModel()
        {
            Cities = new ObservableCollection<City>(GetCities());
            OpenDetailCommand = new RelayCommand(OpenDetail);
        }

        private void OpenDetail(object? param)
        {
            if (param is not City selectedCity) return;

            var detailView = new DetailView
            {
                DataContext = new DetailViewModel(Cities, selectedCity)
            };
            detailView.Show();
        }

        private List<City> GetCities() => new()
        {
            new City(
                "Чебоксары",
                "Столица Чувашской Республики, расположенная на правом берегу Волги. Известна своим заливом, монументом Матери-Покровительницы и уютной набережной.",
                "Images/cheb.jpg"),
            new City(
                "Новочебоксарск",
                "Второй по величине город Чувашии, спутник Чебоксар. Основан в 1960 году, известен Чебоксарской ГЭС и Ельниковской рощей.",
                "Images/novoch.jpg"),
            new City(
                "Канаш",
                "Крупный железнодорожный узел республики, основанный в 1891 году. Исторически связан с именем народного поэта Чувашии Геннадия Айги.",
                "Images/kanash.jpg")
        };
    }
}
