using System;
using System.Globalization;
using System.Windows.Data;

namespace ConstructionCRM.Desktop.Converters
{
    public class GeoToCanvasConverter : IValueConverter
    {
        // Base Map Configuration (Approximation for Poland/Warsaw region or arbitrary grid)
        // Center: 52.2297, 21.0122
        // Scale: Arbitrary to fit 800x600 canvas
        
        private const double BaseLat = 52.23;
        private const double BaseLon = 21.01;
        private const double ScaleX = 4000.0; // Pixels per degree
        private const double ScaleY = 4000.0; // Pixels per degree (Y is inverted in Canvas)

        private const double CanvasCX = 400.0; // Center X
        private const double CanvasCY = 300.0; // Center Y

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double coordinate)
            {
                if ((string)parameter == "X")
                {
                    // Longitude to X
                    return CanvasCX + (coordinate - BaseLon) * ScaleX;
                }
                else if ((string)parameter == "Y")
                {
                    // Latitude to Y (Inverted: Top is 0)
                    return CanvasCY - (coordinate - BaseLat) * ScaleY;
                }
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
