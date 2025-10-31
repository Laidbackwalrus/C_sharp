// statically typed 
// oop like c++ 

// what - framework
// desktop apps - dot net core
// web apps - xamarin  
// mobile apps - blazer
// video games - unity

// memory safe

using System;


namespace Name
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to C# programming!");

            // variables
            int number = 10;

            // null variable
            string? text = null;
        }
    }

    class Object
    {
        // Atributes
        private int id
        {get; set;} // can get and set value

        public int id2;

        // contructor
        public Object()
        {
            Console.WriteLine("Object created");
        }

        // deconstructor
        ~Object()
        {
            Console.WriteLine("Object destroyed");
        }
    }
        
}