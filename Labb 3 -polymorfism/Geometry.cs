using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3__polymorfism
{
    internal abstract class Geometry
    {
        //propertie to use different name i wanna have for each shape to seperate users input from the other.
        //read-only = can read, but not changes it outside this class
        public abstract string Whose { get; }

        //abstract method that the sub-classes must use
        public abstract double Area();


    }
}
