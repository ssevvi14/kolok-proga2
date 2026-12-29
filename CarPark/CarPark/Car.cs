using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarPark
{
    public enum BodyType
    {
        Sedan,       
        StationWagon, 
        Hatchback,    
        Limousine,   
        SUV          
    }
    public class Car
    {
            public string Brand { get; set; }
            public double MaxSpeed { get; set; }
            public double EnginePower { get; set; }
            public BodyType BodyType { get; set; }

            public Car(string brand, double maxSpeed, double enginePower, BodyType bodyType)
            {
                Brand = brand;
                MaxSpeed = maxSpeed;
                EnginePower = enginePower;
                BodyType = bodyType;
            }

            public void Upgrade()
            {
                MaxSpeed *= 1.10;
                EnginePower *= 1.15;
            }

            public override string ToString()
            {
                return $"{Brand} | {BodyType} | {MaxSpeed:F1} км/ч | {EnginePower:F1} л.с.";
            }
        }
    }
