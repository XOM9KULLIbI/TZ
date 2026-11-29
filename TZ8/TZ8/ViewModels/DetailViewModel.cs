using System.Collections.ObjectModel;
using System.Windows.Input;
using TZ8.Infrastructure;
using TZ8.Models;

namespace TZ8.ViewModels
{
    public class DetailViewModel : ViewModelBase
    {
        private readonly ObservableCollection<City> _cities;
        private int _currentIndex;

        public City CurrentCity => _cities[_currentIndex];

        public ICommand PreviousCommand { get; }
        public ICommand NextCommand { get; }

        public DetailViewModel(ObservableCollection<City> cities, City selectedCity)
        {
            _cities = cities;
            _currentIndex = _cities.IndexOf(selectedCity);
            if (_currentIndex < 0) _currentIndex = 0;

            PreviousCommand = new RelayCommand(_ => MovePrevious(), _ => _cities.Count > 1);
            NextCommand = new RelayCommand(_ => MoveNext(), _ => _cities.Count > 1);
        }

        private void MovePrevious()
        {
            _currentIndex = (_currentIndex - 1 + _cities.Count) % _cities.Count;
            OnPropertyChanged(nameof(CurrentCity));
        }

        private void MoveNext()
        {
            _currentIndex = (_currentIndex + 1) % _cities.Count;
            OnPropertyChanged(nameof(CurrentCity));
        }
    }
}
