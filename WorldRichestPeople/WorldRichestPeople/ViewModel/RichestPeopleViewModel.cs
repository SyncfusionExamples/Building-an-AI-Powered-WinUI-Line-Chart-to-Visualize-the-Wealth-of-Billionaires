using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace WorldRichestPeople
{
    public class RichestPeopleViewModel : INotifyPropertyChanged
    {
        private readonly RichestPeopleAIService service = new RichestPeopleAIService();

        private ObservableCollection<RichestPeopleModel> data = new ObservableCollection<RichestPeopleModel>();
        private ObservableCollection<RichestPeopleModel> sortedData = new ObservableCollection<RichestPeopleModel>();
        private bool isBusy = true;

        public ObservableCollection<string> Years { get; } = new ObservableCollection<string>
        {
           "2018", "2019", "2020", "2021", "2022", "2023"
        };

        public async Task<bool> CheckApiAsync()
        {
            await service.ValidateCredential();
            return service.IsValid;
        }

        private int selectedYear = 2023;

        public int SelectedYear
        {
            get => selectedYear;
            set
            {
                if (selectedYear != value)
                {
                    selectedYear = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SelectedYearString));
                    _ = RefreshForSelectedYearAsync();
                }
            }
        }

        public string SelectedYearString
        {
            get => selectedYear.ToString();
            set
            {
                if (int.TryParse(value, out int year) && selectedYear != year)
                {
                    SelectedYear = year;
                }
            }
        }

        public ObservableCollection<RichestPeopleModel> Data
        {
            get => data;
            set
            {
                if (data != value)
                {
                    data = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<RichestPeopleModel> SortedData
        {
            get => sortedData;
            set
            {
                if (sortedData != value)
                {
                    sortedData = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBusy
        {
            get
            {
                return isBusy;
            }

            set
            {
                isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
            }
        }

        public RichestPeopleViewModel()
        {
            _ = RefreshForSelectedYearAsync();
        }

        public async Task RefreshForSelectedYearAsync()
        {
            IsBusy = true;
            var list = await service.GetTopRichestByYear(SelectedYear);
            Data = new ObservableCollection<RichestPeopleModel>(list);
            SortedData = new ObservableCollection<RichestPeopleModel>(Data
                .OrderByDescending(x => x.NetWorth)
                .Select((person, index) =>
                {
                    person.Rank = index + 1;
                    return person;
                }));

            IsBusy = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
