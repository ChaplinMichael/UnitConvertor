using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConvertor
{
    public class UnitConverter
    {
        // Length code
        private static readonly Dictionary<string, double> LengthFactors =
            new Dictionary<string, double>
            {
                {"Meter" , 1 },
                {"Kilometer" , 1000 },
                {"Centimeter" , 0.01 },
                {"Mile" , 1609.344 },
                {"Foot" , 0.3048 }
            };

        public static double ConvertLength (double value , string fromUnit, string toUnit)
        {
            double fromFactor = LengthFactors[fromUnit];
            double toFactor = LengthFactors[toUnit];

            return value * fromFactor / toFactor;
        }

        // Weight code
        private static readonly Dictionary<string, double> WeightFactors =
            new Dictionary<string, double>
            {
                {"Kilogram" , 1000 },
                {"Gram" , 1 },
                {"Pound" , 453.59237 }
            };
        public static double ConvertWeight(double value, string fromUnit, string toUnit)
        {
            double fromFactor = WeightFactors[fromUnit];
            double toFactor = WeightFactors[toUnit];

            return value * fromFactor / toFactor;
        }

        // Temperature
        public static double ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            double celsius;

            // Convert the input value to Celsius
            switch (fromUnit)
            {
                case "Celsius":
                    celsius = value;
                
                    break;
                case "Fahrenheit":
                    celsius = (value - 32) * 5 / 9;
                    break;
                case "Kelvin":
                    celsius = value - 273.15;
                    break;

                default:
                    throw new ArgumentException("Invalid source temperature unit");

            }

            if (celsius < -273.15)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Temperature cannot be below absolute zero"
                    );
            }


            // Convert Celsius to target unit
            switch (toUnit)
            {
                case "Celsius":
                    return celsius;

                case "Fahrenheit":
                    return celsius * 9 / 5 + 32;

                case "Kelvin":
                    return celsius + 273.15;

                default:
                    throw new ArgumentException("Invalid target temperature unit");
            }
        }

        // Time
        private static readonly Dictionary<string, double> TimeFactors =
            new Dictionary<string, double>
            {
                {"Second" , 1 },
                {"Minute" , 60},
                {"Hour", 3600 },
                {"Day", 86400 },
                {"Week" , 604800},
                {"Month" , 2629746},
                {"Year", 31556952 }

            };
        public static double ConverTime(double value, string fromUnit, string toUnit)
        {
            double fromFactor = TimeFactors[fromUnit];
            double toFactor = TimeFactors[toUnit];

            return value * fromFactor / toFactor;
        }

        // Speed
        private static readonly Dictionary<string, double> SpeeFactors =
            new Dictionary<string, double>
            {
                {"Kilometer per hour" , 0.2777777778 },
                {"Mile per hour" , 0.44704 },
                {"Meter per second" , 1 },
                {"Knot" , 0.5144444444 }
            };

        public static double ConvertSpeed(double value, string fromUnit, string toUnit) 
        {
            double fromFactor = SpeeFactors[fromUnit];
            double toFactor = SpeeFactors[toUnit];

            return value * fromFactor / toFactor;
        }

        // Area
        public static readonly Dictionary<string, double> AreaFactors =
            new Dictionary<string, double>
            {
                {"Square millimeter", 0.000001},
                {"Square centimeter", 0.0001},
                {"Square meter", 1},
                {"Square kilometer", 1000000},
                {"Hectare", 10000},
                {"Acre", 4046.8564224},
                {"Square foot", 0.09290304},
                {"Square mile", 2589988.110336}
            };

        public static double ConverArea(double value, string fromUnit, string toUnit) 
        {
            double fromFactor = AreaFactors[fromUnit];
            double toFactor = AreaFactors[toUnit];

            return value * fromFactor / toFactor;
        }

        // Volume
        private static readonly Dictionary<string, double> VolumeFactors =
            new Dictionary<string, double>
            {
                {"Milliliter", 0.001},
                {"Liter", 1},
                {"Cubic centimeter", 0.001},
                {"Cubic meter", 1000},
                {"US gallon", 3.785411784},
                {"US quart", 0.946352946},
                {"US pint", 0.473176473},
                {"US fluid ounce", 0.0295735295625}
            };
        public static double ConvertVolume(double value , string fromUnit, string toUnit) 
        {
            double fromFactor = VolumeFactors[fromUnit];
            double toFactor = VolumeFactors[toUnit];

            return value * fromFactor / toFactor;
        }
    }
}
