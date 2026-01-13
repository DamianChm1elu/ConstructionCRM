using System.Collections.Generic;

namespace ConstructionCRM.Services
{
    public class WindowCalculator
    {
        private Dictionary<string, decimal> _windowTypePrices = new Dictionary<string, decimal>
        {
            ["Uchylne"] = 350m,
            ["Rozwierane"] = 400m,
            ["Przesuwne"] = 600m,
            ["Drzwi balkonowe"] = 800m,
            ["Portfenetr"] = 1200m
        };

        private Dictionary<string, decimal> _glassTypeMultipliers = new Dictionary<string, decimal>
        {
            ["Jednokomorowa"] = 1.0m,
            ["Dwukomorowa"] = 1.4m,
            ["Energetyczna"] = 1.6m,
            ["Bezpieczna"] = 1.8m
        };

        public decimal CalculatePrice(string windowType, decimal width, decimal height,
            string glassType, List<string> additionalFeatures)
        {
            decimal basePrice = _windowTypePrices.ContainsKey(windowType) ? _windowTypePrices[windowType] : 400m;
            decimal area = CalculateArea(width, height);
            decimal glassMultiplier = _glassTypeMultipliers.ContainsKey(glassType) ? _glassTypeMultipliers[glassType] : 1.0m;
            decimal featuresCost = CalculateFeaturesCost(additionalFeatures);

            return (basePrice * area * glassMultiplier) + featuresCost;
        }

        public decimal CalculateArea(decimal width, decimal height) => width * height / 10000; // w m²

        private decimal CalculateFeaturesCost(List<string> features)
        {
            decimal cost = 0;
            foreach (var feature in features)
            {
                cost += feature switch
                {
                    "Klamka złota" => 50m,
                    "Nawiewniki" => 80m,
                    "Rolety" => 150m,
                    "Moskitiera" => 100m,
                    "Szyba antywłamaniowa" => 200m,
                    _ => 0m
                };
            }
            return cost;
        }
    }
}