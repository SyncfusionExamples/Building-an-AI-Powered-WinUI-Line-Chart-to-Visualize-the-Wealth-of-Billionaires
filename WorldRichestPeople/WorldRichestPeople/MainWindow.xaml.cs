using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Syncfusion.UI.Xaml.Charts;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WorldRichestPeople
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }

    public class DataLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ChartDataLabel chartDataLabel)
            {
                var model = chartDataLabel.Item as RichestPeopleModel;
                var para = parameter?.ToString();

                if (model != null)
                {
                    switch (model.Rank)
                    {
                        case 1:
                            {
                                if (para == "Fill")
                                {
                                    return new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Green);
                                }
                                else
                                {
                                    return "M 6 0 L 12 12 L 0 12 Z";
                                }
                            }
                        case 10:
                            {
                                if (para == "Fill")
                                {
                                    return new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Red);
                                }
                                else
                                {
                                    return "M 0 0 L 12 0 L 6 12 Z";
                                }
                            }
                        default:
                            return "";
                    }
                }
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
