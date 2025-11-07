namespace Labb_3__polymorfism
{
    //Louise Bladh, SUT25
    internal class Program
    {
        //global List for all geometriska figurer (polymorfism)
        static List<Geometry> areaList = new List<Geometry>();
        static void Main(string[] args)
        {
            //make object, and all geometric shapes treated like geometric-object (polymorfism)
            Geometry circle1 = new Circle();
            Geometry rectangle1 = new Rectangle();
            Geometry square1 = new Square();

            //added objects to the List
            areaList.Add(circle1);
            areaList.Add(rectangle1);
            areaList.Add(square1);

            //changes my console-title 
            Console.Title = "Geometriska figurer";

            //method to show menu
            menu();

        }

        //method to show the menu, with input so I can use "bussens" own method
        static void menu()
        {
            //show menu as long as user don´t choose choice 4 to exit
            bool go = true;
            
            while (go)
            {
                Console.WriteLine("Menyval:");
                Console.WriteLine("Tryck 1 för att visa area på figurerna");
                Console.WriteLine("Tryck 2 för att sortera i storleksordning");
                Console.WriteLine("Tryck 3 för att beräkna arean på en egen rektangel");
                
                Console.WriteLine("Tryck 4 för att avsluta programmet");
                bool answerOk = int.TryParse(Console.ReadLine(), out int answer);

                //if user-input is wrong
                if (!answerOk || answer < 1 || answer > 4)
                {
                    Console.WriteLine("Vänligen ange ett giltigt nummer");
                    Console.WriteLine("Tryck enter för nytt försök:");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                switch (answer)
                {
                    case 1:
                        Console.Clear();
                        ShowArea();
                        break;
                    case 2:
                        Console.Clear();
                        SortList();
                        break;
                    case 3:
                        Console.Clear();
                        //create a new object
                        Geometry userRectangle = new Rectangle();
                        //added the object to the List
                        areaList.Add(userRectangle);
                        //method just for the rectangle. I change the object to a rectangle insted of treat the object as a Geometriy, so i can user the specific Rectangle-method.
                        ((Rectangle)userRectangle).UserChoiceRectangle();                        
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("Programmet avslutas...");
                        go = false;
                        break;
                }

                if (answer != 4)
                {

                    Console.WriteLine("Tryck enter för att komma till menyn");
                    Console.ReadKey();
                    Console.Clear();
                }
            }            
        }

        //method to loop through the list of geometric shape to call their area- method.
        //The right area depends on the geometric shape- type, (virtual and ovverride).

        static void ShowArea()
        {
            foreach (var a in areaList)
            {
                //writes name and specifik area (a.GetType().Name if I want to use class-name insted)
                //The program itself knows which version should be run (cricle, rectangle or square)
                Console.WriteLine($"Arean av {a.Whose} är: {a.Area():F4}");
            }
        }

        //bubblesort, to sort the list on area-size
        static void SortList()
        {
           //loop that run once for each element in the list
            for (int i = 0; i < areaList.Count; i++)
            {
                //compare element that are next to each other
                for (int j = 0; j < areaList.Count - i - 1; j++)
                {
                    //if element to the left are higher than element to the right
                    if (areaList[j].Area() > areaList[j + 1].Area())
                    {
                        //switch places with them (use lokal variabel to save the switch somewhere)
                        Geometry x = areaList[j];
                        areaList[j] = areaList[j + 1];
                        areaList[j + 1] = x;
                    }
                }
            }

            Console.WriteLine($"Den sorterade ordningen, stigande, blir: ");
            foreach (var a in areaList)
            {
                Console.WriteLine($"Arean av {a.Whose} är: {a.Area():F4}");
            }

        }


    }
}
