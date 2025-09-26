using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resefordon
{
    internal class Plane : Vehicle
    {
        
        public Plane(string name) : base(name)
        {

        }

        public void TakeOff()
        {
            Console.WriteLine($"{Name} takes off!");
        }
    }
}
