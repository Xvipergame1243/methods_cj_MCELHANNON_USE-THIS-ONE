namespace methods_cj_MCELHANNON_USE_THIS_ONE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a whole number!"); //Prompt the user to enter a whole number
            int x = Convert.ToInt32(Console.ReadLine()); // Convert the user input to an integer and store it in variable x
            Console.WriteLine("Please enter another whole number!"); // Prompt the user to enter another whole number
            int y = Convert.ToInt32(Console.ReadLine()); // Convert the user input to an integer and store it in variable y

            Console.WriteLine(Multiply(x,y)); // Call the Multiply method with x and y as arguments and print the result to the console

            Console.WriteLine("What is your name?"); // Prompt the user to enter their name
            string name = Console.ReadLine(); // Read the user input and store it in a string variable called name

            WelcomeUser(name); // Call the WelcomeUser method with name as an argument to greet the user

            Goodbye(); // Call the Goodbye method to print a farewell message to the console
        }

        static int Multiply(int num1, int num2) // Define a method called Multiply that takes two integer parameters and returns their product
        {
            return num1 * num2; //  Return the product of num1 and num2
        }

        static void WelcomeUser(string username) // Define a method called WelcomeUser that takes a string parameter called username and returns void
        {
            Console.WriteLine($"Hello, {username}! It is nice to meet you!"); // Print a welcome message to the console that includes the username provided as an argument
        }

        static void Goodbye() // Define a method called Goodbye that takes no parameters and returns void
        {
            Console.WriteLine("Have a fantastic day!"); // Print a farewell message to the console
        }

    }
}
