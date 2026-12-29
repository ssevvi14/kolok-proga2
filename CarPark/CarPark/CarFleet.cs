using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            if (car != null)
                Cars.Add(car);
        }

        public override string ToString()
        {
            return $"{Name} ({Cars.Count} авто)";
        }
    }
}
