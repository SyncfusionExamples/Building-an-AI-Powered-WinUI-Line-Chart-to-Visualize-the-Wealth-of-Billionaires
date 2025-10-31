using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace WorldRichestPeople
{
    public class RichestPeopleViewModel : INotifyPropertyChanged
    {
        private readonly RichestPeopleAIService service = new RichestPeopleAIService();

        private ObservableCollection<RichestPeopleModel> data = new ObservableCollection<RichestPeopleModel>();

        public ObservableCollection<string> Years { get; } = new ObservableCollection<string>
        {
            "2020", "2021", "2022", "2023", "2024", "2025"
        };

        private int selectedYear = DateTime.UtcNow.Year;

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

        public RichestPeopleViewModel()
        {
            _ = RefreshForSelectedYearAsync();
        }

        public async Task RefreshForSelectedYearAsync()
        {
            var list = await service.GetTopRichestByYear(SelectedYear);
            Data = new ObservableCollection<RichestPeopleModel>(list);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
