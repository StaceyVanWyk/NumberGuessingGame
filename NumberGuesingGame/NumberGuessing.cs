using System;
using System.Collections.Generic;
using System.Text;


namespace NumberGuesingGame
{
    internal class NumberGuessing

    {
        private int numberToGuess = 0;
        private int minimun = 0;
        private int maximum;

        public NumberGuessing(int mininum, int maxinum)
        {
            GenerateRandomNumber(mininum, maxinum);
        }



        // Generate a random number between 1 and 100
        public void GenerateRandomNumber(int minimun, int maximum)

        {
            Random rand = new Random();
            numberToGuess = rand.Next(minimun, maximum);
            this.minimun = minimun;
            this.maximum = maximum;



        }
       public GuessResult MakeGuess(int guess)

        {
            if (guess > maximum)
            {
                return GuessResult.OutOfLimits;
            }

            else if (guess < minimun) 
            {
                return GuessResult.OutOfLimits;
            }

            if (guess == numberToGuess)
            {
                GuessResult result = GuessResult.Correct;

                return GuessResult.Correct;
            }

            else if(guess < numberToGuess)
            {

                return GuessResult.ToLow;
            }

            else
            {
                return GuessResult.ToHigh;
            }
        }
        
    }
}
