using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resefordon
{
    internal class Car : Vehicle
    {
      

        public Car(string name) : base(name)
        {   
        }

        public void Honk()
        {
            Console.WriteLine($"The {Name} honks!");
        }
    }
}
