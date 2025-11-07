using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3__polymorfism
{
    internal class Square : Geometry
    {
        public double Side { get; set; }
        public override string Whose
        {
            get
            {
                return "förinställd kvadrat";
            }
        }

        public Square()
        {
            Side = 5.6;
        }

        public override double Area()
        {
            return Side * Side;
        }
    }
}
