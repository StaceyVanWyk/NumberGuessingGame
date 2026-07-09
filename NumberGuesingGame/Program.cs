

namespace NumberGuesingGame
{
    internal class Program
    {
        static void Main(string[] args){

          bool gameOver = true;

            while (gameOver)
            {
                int maximun = 0;

                Console.WriteLine("What Difficulty would you like?(E), (M),(H)");
                string difficulty = Console.ReadLine();

                if (difficulty == "E")
                {
                    maximun = 10;

                }
                else if (difficulty == "E")
                {
                    maximun = 50;
                }

                else
                {
                    maximun = 1000;
                }


                NumberGuessing numberGuessing = new NumberGuessing(1, maximun);

                bool guessed = false;

                while (!guessed)
                {
                    Console.WriteLine();

                    string guess = Console.ReadLine();
                    
                    GuessResult result = numberGuessing.MakeGuess(int.Parse(guess));

                    if (result == GuessResult.TooLow)

                    {
                        Console.WriteLine("Your guess is too LOW! Please try again");
                    }

                    else if (result == GuestResult.TooHigh)
                    {
                        Console.WriteLine("Your guess is too LOW! Please try again");
                    }

                    else if (result == GuestResult.Correct)

                    {

                        Console.WriteLine();
                        guessed = true;

                    }

                    else if (result == GuestResult.OutOfLimits)
                    {
                        Console.WriteLine();
                    }
                }
                Console.WriteLine();
                string playAgain = Console.ReadLine();
                playAgain = playAgain.ToUpper();

                //if ((playAgain != "Y") || (playAgain != "N"))

                if (playAgain == "N")
                {
                    gameOver = true;
                }
                else if (playAgain != "Y")
                {
                    gameOver = false;
                }
                else 
                {
                    Console.WriteLine();
                    playAgain = Console.ReadLine();
                }
            }
        }
    }
}
