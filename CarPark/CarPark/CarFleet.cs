using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CarPark
{
    public class CarFleet
    {
        public string Name { get; set; }
        public List<Car> Cars { get; set; }

        public CarFleet(string name)
        {
            Name = name;
            Cars = new List<Car>();
        }

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public void Save(string path)
        {
            
            var lines = new List<string>();
            lines.Add(Name);
            foreach (var c in Cars)
            {
                lines.Add(string.Format(CultureInfo.InvariantCulture,
                    "{0};{1};{2};{3}",
                    c.Brand, c.MaxSpeed, c.EnginePower, c.BodyType));
            }
            File.WriteAllLines(path, lines);
        }

        public static CarFleet Load(string path)
        {
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0) return null;

            var fleet = new CarFleet(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(';');
                if (parts.Length < 4) continue;

                string brand = parts[0];
                double speed = double.Parse(parts[1], CultureInfo.InvariantCulture);
                double power = double.Parse(parts[2], CultureInfo.InvariantCulture);
                BodyType bt = (BodyType)Enum.Parse(typeof(BodyType), parts[3]);

                fleet.AddCar(new Car(brand, speed, power, bt));
            }
            return fleet;
        }
    }
}
