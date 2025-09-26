using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resefordon
{
    internal class Vehicle
    {
        public int Speed { get; set; }
        public string Name {  get; set; }   
      

        public Vehicle(string name)
        {
            Name = name;
        }

        public void Start()
        {
            Console.WriteLine($"{Name} is starting!");
        }
    }
}
