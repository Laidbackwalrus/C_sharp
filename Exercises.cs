namespace Exercises
{
    class Storing_user_data
    {
        /*
        * variable to hold nae
        * variable to hold age
        * variable to hold phone number
        * print the variables in the console 
        */

        static public void Main(string[] args)
        {
            string? name;
            int? age;
            string? phoneNumber;

            Console.WriteLine("What is your name?");
            name = Console.ReadLine();
            Console.WriteLine("What is your age?");
            age = Convert.ToInt32( Console.ReadLine());
            Console.WriteLine("What is your phone number?");
            phoneNumber = Console.ReadLine();

            Console.WriteLine("User Data:");
            Console.WriteLine(name);
            Console.WriteLine(age);
            Console.WriteLine(phoneNumber);
            

            Console.ReadLine();

        }
    }

    
}