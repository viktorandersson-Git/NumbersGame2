namespace NumbersGame2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Viktor Andersson
            // A game where the player will try to guess the right number
            
            Menu();
            Console.Clear();
            Console.WriteLine("Tack för att du spelade!");

        }
        public static void Menu()
        {
            // meant for turning off the menu.
            string menuChoice = "4";

            do
            {
                Console.WriteLine("Välkommen till NumbersGame! ");
                Console.WriteLine("*****************************");
                Console.WriteLine("1: Svårighetsgrad: Lätt");
                Console.WriteLine("2: Svårighetsgrad: Mellan ");
                Console.WriteLine("3: Svårighetsgrad: Svårt ");
                Console.WriteLine("4: Stäng av");
                string? choice = Console.ReadLine();

                // Each case starts different gamemode or turns off
                switch (choice)
                {
                    case "1":
                        Game(20 + 1, 5);
                        break;
                    case "2":
                        Game(50 + 1, 7);
                        break;
                    case "3":
                        Game(100 + 1, 10);
                        break;
                    case "4":
                        break;
                }

                // Turns off the game
            } while (menuChoice != "4");

            
        }

        static void Game(int highestNumber, int numberOfGuesses)
        {

            Console.Clear();
            string rerun;

            do // Starts the game 
            {
                Console.WriteLine($"Välkommen! Jag tänker på ett nummer mellan 1-{highestNumber - 1}. Kan du gissa vilket? Du får {numberOfGuesses} försök. ");


                Random numbersGenerator = new Random();
                // Creating random winning number
                int winningNumber = numbersGenerator.Next(1, highestNumber);

                bool guessedCorrect = false;
                // Indicate that the user have 5 tries
                for (int attempt = 1; attempt <= numberOfGuesses; attempt++)
                {
                    Console.Write($"Försök {attempt}: "); 
                    int guess;
                    // Failsafe if user writes string or higher number
                    while (!int.TryParse(Console.ReadLine(), out guess) || (guess >= highestNumber || guess == 0))
                    {
                        Console.WriteLine($"måste använda siffror inom spannet 1 - {highestNumber - 1}");

                    }

                    bool isCorrect = CheckGuess(winningNumber, guess);

                    if (isCorrect)
                    {
                        Console.WriteLine("Woho! Du gjorde det!");
                        guessedCorrect = true;
                        break;
                    }
                }
                // If the user fails
                if (!guessedCorrect)
                {
                    Console.WriteLine($"Tyvärr! Du lyckades inte gissa rätt nummer. Det rätta numret var {winningNumber}.");
                }

                Console.WriteLine("Vill du spela igen? (j/n): ");
                rerun = Console.ReadLine().ToLower();
                Console.Clear();
            } while (rerun == "j"); // The game starts over if you press "j"

            Menu();
        }


        static bool CheckGuess(int winningNumber, int guess)
        {
            Random random = new Random();

            string[] toLowAnswers =
            {
                "Nehedu! Det var för lågt!",
                "Nope, för lågt!",
                "FEEEEEEEL! du gissade för lågt",
                "Du gissade för lågt."
            };

            string[] toHighAnswers =
            {
               "Sorry! Du gissade för högt.",
                "Fel! Fel! Fel! Fel! Du gissade för högt!",
                "Rackarns! Numret är för högt!",
                "Fortsätt gissa! ditt nummer var för högt"

            };

            if (guess == winningNumber)
            {
                return true;
            }
            else if (winningNumber > guess)
            {           // Getting a random answer from toLowAnswer array
                int i = random.Next(toLowAnswers.Length);
                Console.WriteLine(toLowAnswers[i]);
            }
            else // winningNumber < guess 
            {           // Getting a random answer from toHighAnswer array
                int i = random.Next(toHighAnswers.Length);
                Console.WriteLine(toHighAnswers[i]);
            }
            return false;
        }


    }
}