using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessTheWord
{
    internal class WordGuesser
    {
        public string WordToGuess { get; set; }
        public int Attempts { get; set; } = 3;

        public string SpacedOutWord { get; set; }

        public string SpaceOutWord()
        {
            SpacedOutWord = "";

            foreach (char c in WordToGuess)
            {
                SpacedOutWord += "_";
            }

            return SpacedOutWord;
        }

        public void CheckGuess()
        {
            Console.Write("Guess a letter: ");
            char letter = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (WordToGuess.Contains(letter))
            {
                Console.WriteLine("Correct!");
                Console.WriteLine();

                // Convert SpacedOutWord to a char array to allow modification
                char[] spacedOutChars = SpacedOutWord.ToCharArray();

                // Reveal all occurrences of the guessed letter
                for (int i = 0; i < WordToGuess.Length; i++)
                {
                    if (WordToGuess[i] == letter)
                    {
                        spacedOutChars[i] = letter;
                    }
                }

                // Update SpacedOutWord with the new string
                SpacedOutWord = new string(spacedOutChars);

                Console.WriteLine(SpacedOutWord);

                /* Check if the player has guessed the entire word */
                if (SpacedOutWord == WordToGuess)
                {
                    Console.WriteLine("Congratulations! You've guessed the word!");
                    Attempts = 0; // End the game
                }
            }
            else
            {
                Attempts--;
                Console.WriteLine($"\nIncorrect! {Attempts} attempts left.");
                Console.WriteLine();

                if (Attempts == 0)
                {
                    Console.WriteLine($"Game Over! The word was: {WordToGuess}");
                }
            }
        }
    }
}
