using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3__polymorfism
{
    internal class Circle : Geometry
    {
        public double Radius { get; set; }
        public override string Whose
        {
            get
            {
                return "förinställd cirkel";
            }
        }

        public Circle() : base()
        {
            Radius = 4;
        }


        public override double Area()
        {
            return Math.PI * (Radius * Radius);
        }
    }
}
