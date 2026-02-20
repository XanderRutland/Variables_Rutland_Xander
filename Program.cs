namespace Variables_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // These are declaring variables and giving them values.
            int favoriteNumber = 7;
            bool isJumping  =  false;
            bool isRunning = false;
            var number = 3.14;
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
