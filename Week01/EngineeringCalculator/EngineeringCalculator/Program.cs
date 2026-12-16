using System;
using System.Globalization;

namespace EngineeringCalculator
{
    /// <summary>
    /// Week 1 -- Engineering Calculator (console).
    /// Variables, data types, input/output, operators and safe input with TryParse.
    /// </summary>
    class Program
    {
        // When the input comes from a file (test run), echo it so the transcript is readable
        static readonly bool Echo = Console.IsInputRedirected;

        static void Main(string[] args)
        {
            // Print 2.50, not 2,50, on every Windows language (the input accepts both)
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.WriteLine("===== ENGINEERING CALCULATOR =====");

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = ReadLine("Choice: ");
                Console.WriteLine();

                switch (choice)
                {
                    case "1": Circle(); break;
                    case "2": Rectangle(); break;
                    case "3": Triangle(); break;
                    case "4": OhmsLaw(); break;
                    case "5": ElectricalPower(); break;
                    case "6": Temperature(); break;
                    case "7": KineticEnergy(); break;
                    case "0":
                    case null:                       // end of input
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Unknown choice. Please enter a number from the menu.");
                        break;
                }
            }

            Console.WriteLine("Goodbye!");
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1) Circle      -- area and circumference");
            Console.WriteLine("2) Rectangle   -- area and perimeter");
            Console.WriteLine("3) Triangle    -- area");
            Console.WriteLine("4) Ohm's law   -- V = I x R");
            Console.WriteLine("5) Power       -- P = V x I");
            Console.WriteLine("6) Temperature -- Celsius to Fahrenheit");
            Console.WriteLine("7) Kinetic energy -- E = 1/2 x m x v^2");
            Console.WriteLine("0) Exit");
        }

        // ---------------- geometry ----------------
        static void Circle()
        {
            double r = ReadNumber("Radius (m): ", positive: true);
            double area = Math.PI * r * r;
            double circumference = 2 * Math.PI * r;
            Console.WriteLine($"Area          = {area:F2} m^2");
            Console.WriteLine($"Circumference = {circumference:F2} m");
        }

        static void Rectangle()
        {
            double width = ReadNumber("Width (m): ", positive: true);
            double height = ReadNumber("Height (m): ", positive: true);
            Console.WriteLine($"Area      = {width * height:F2} m^2");
            Console.WriteLine($"Perimeter = {2 * (width + height):F2} m");
        }

        static void Triangle()
        {
            double b = ReadNumber("Base (m): ", positive: true);
            double h = ReadNumber("Height (m): ", positive: true);
            // 1 / 2 * b * h would be 0: 1 / 2 is INTEGER division. 0.5 (or b * h / 2) is correct.
            double area = 0.5 * b * h;
            Console.WriteLine($"Area = {area:F2} m^2");
        }

        // ---------------- electrical ----------------
        static void OhmsLaw()
        {
            double current = ReadNumber("Current I (A): ", positive: false);
            double resistance = ReadNumber("Resistance R (ohm): ", positive: true);
            Console.WriteLine($"Voltage V = {current * resistance:F2} V");
        }

        static void ElectricalPower()
        {
            double voltage = ReadNumber("Voltage V (V): ", positive: false);
            double current = ReadNumber("Current I (A): ", positive: false);
            Console.WriteLine($"Power P = {voltage * current:F2} W");
        }

        // ---------------- physics ----------------
        static void Temperature()
        {
            double c = ReadNumber("Temperature (C): ", positive: false);
            if (c < -273.15)
            {
                Console.WriteLine("Below absolute zero (-273.15 C) -- not a real temperature.");
                return;
            }
            double f = c * 9 / 5 + 32;
            Console.WriteLine($"{c:F2} C = {f:F2} F");
        }

        static void KineticEnergy()
        {
            double m = ReadNumber("Mass m (kg): ", positive: true);
            double v = ReadNumber("Velocity v (m/s): ", positive: false);
            double energy = 0.5 * m * v * v;
            Console.WriteLine($"Kinetic energy E = {energy:F2} J");
        }

        // ---------------- input ----------------

        /// <summary>
        /// Asks again until the user types a valid number.
        /// Accepts both 2.5 and 2,5 (Turkish Windows uses a comma as the decimal separator).
        /// </summary>
        static double ReadNumber(string prompt, bool positive)
        {
            while (true)
            {
                string text = ReadLine(prompt);
                if (text == null) throw new InvalidOperationException("Input ended.");

                text = text.Trim().Replace(',', '.');
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("  Not a number, try again.");
                    continue;
                }
                if (positive && value <= 0)
                {
                    Console.WriteLine("  The value must be greater than 0, try again.");
                    continue;
                }
                return value;
            }
        }

        static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (Echo) Console.WriteLine(line);
            return line;
        }
    }
}
