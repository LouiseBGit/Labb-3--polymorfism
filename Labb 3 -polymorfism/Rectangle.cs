using System;
using System.Collections;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_3__polymorfism
{
    internal class Rectangle : Geometry
    {
        //field to rename this shepe if we get a userinput
        private string _whose;
        public double Width { get; set; }
        public double Height { get; set; }
        public override string Whose
        {
            get
            {
                return _whose;
            }
        }

        //constructor
        public Rectangle()
        {
            Width = 5.9;
            Height = 4.7;
            _whose = "förinställd rektangel";
        }
        //constrctor for user-input
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
            _whose = "din reaktangel";
        }

        //method that override method in base-class (same method-name as base-class but different calculation) 
        public override double Area()
        {
            return Width * Height;
        }

        //method for user-input that olso changes the name of de rectangle
        public void UserChoiceRectangle()
        {
            Console.WriteLine("Ange bredd på din rektangel:");
            bool answerOk1 = double.TryParse(Console.ReadLine(), out double width);
            Console.WriteLine("Ange höjd på din rektangel:");
            bool answerOk2 = double.TryParse(Console.ReadLine(), out double height);


            if (answerOk1 && answerOk2)
            {
                Width = width;
                Height = height;
                _whose = "din rektangel";

                Console.WriteLine($"{_whose}: {width} och {height} ger arean: {Area()}");

            }

        }
    }
}
