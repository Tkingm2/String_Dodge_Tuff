namespace String_Dodge_Tuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Asks user to in put a character and assigns input to a variable 
            Console.WriteLine("input a single character just one");
            char myChar = Console.ReadKey().KeyChar;

            // Check is the character user entered is a letter
            bool isLetter = Char.IsLetter(myChar);

            //Prints the results to console
            Console.WriteLine($"\n {myChar} is a letter: {isLetter}.");

            //Asks user a question and saves there response to a varialbe, sentence
            Console.WriteLine("Why do you like video games?");
            string sentence = Console.ReadLine();

            // Asks user to enter a word, saves response to a variable called word
            Console.WriteLine(" Enter a word");
            string word = Console.ReadLine();

            // Checks if the word is in the sentence
            bool isIn = sentence.Contains(word);

            // Prints if the word is in the sentence
            Console.WriteLine($" {word} exists in {sentence},{isIn}!");
        }
    }
}
