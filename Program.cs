namespace Variables_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // These are declaring variables.
            int favoriteNumber;
            double number;

            //These are assigning variables values.
            favoriteNumber = 7;
            number = 3.14;

            // These are intializing which is declaring and assigning it a value.
            bool isJumping = false, isRunning = false;
            double finalGrade = 98.6;
            
            // This is the code that writes things.
            Console.WriteLine("My favorite number is:" + favoriteNumber);
            Console.WriteLine("Is the character jumping?" + isJumping);
            Console.WriteLine("Is the character running?" + isRunning);
            Console.WriteLine("Current speed:" + number);
            Console.WriteLine("Final grade:" + finalGrade);
        }
    }
}
