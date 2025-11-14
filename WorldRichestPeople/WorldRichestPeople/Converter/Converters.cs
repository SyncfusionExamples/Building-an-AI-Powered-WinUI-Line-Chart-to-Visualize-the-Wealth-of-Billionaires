using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Syncfusion.UI.Xaml.Charts;
using System;

namespace WorldRichestPeople
{
    public class NameTrimConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            var name = value as string;
            if (string.IsNullOrWhiteSpace(name)) return string.Empty;

            var parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length <= 2) return name;

            return $"{parts[0]} {parts[1]}…";
        }
        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }

    public class DataLabelConverter : IValueConverter
    {
        public double HighlightFontSize { get; set; } = 14;
        public double OtherFontSize { get; set; } = 12;

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ChartDataLabel chartDataLabel)
            {
                var model = chartDataLabel.Item as RichestPeopleModel;
                var para = parameter?.ToString();

                if (model != null)
                {
                    bool isHighlight = (model.Rank == 1 || model.Rank == 10);

                    if (para == "FontWeight")
                    {
                        return isHighlight ? FontWeights.Bold : FontWeights.Normal;
                    }

                    if (para == "FontSize")
                    {
                        return isHighlight ? HighlightFontSize : OtherFontSize;
                    }

                    switch (model.Rank)
                    {
                        case 1:
                            if (para == "Fill")
                            {
                                return new SolidColorBrush(Colors.Green);
                            }
                            else
                            {
                                return "M 6 0 L 12 12 L 0 12 Z";
                            }

                        case 10:
                            if (para == "Fill")
                            {
                                return new SolidColorBrush(Colors.Red);
                            }
                            else
                            {
                                return "M 0 0 L 12 0 L 6 12 Z";
                            }

                        default:
                            if (para == "Fill")
                            {
                                return new SolidColorBrush(Colors.Transparent);
                            }
                            else
                            {
                                return "";
                            }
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