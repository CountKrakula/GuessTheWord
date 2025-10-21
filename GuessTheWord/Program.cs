namespace GuessTheWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WordGuesser word = new WordGuesser();
        

            word.WordToGuess = "example";

            Console.WriteLine("Welcome to Guess the Word!");

            Console.WriteLine($"{word.SpaceOutWord()} ({word.WordToGuess.Length} letters)");
            Console.WriteLine();

            while (word.Attempts > 0)
            {
                word.CheckGuess();

            }

            Console.ReadKey();
        }
    }
}
