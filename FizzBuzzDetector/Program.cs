using FizzBuzzDetector.FizzBuzzTask;
using System.Text;

namespace FizzBuzzDetector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var detector = new FizzBuzzTask.FizzBuzzDetector();

            Console.WriteLine("=== FizzBuzz Detector ===");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"Enter text ({InputValidator.MinLength}-{InputValidator.MaxLength} characters).");
                Console.WriteLine("You can type several lines. Press Enter on an empty line to finish, or type 'exit' to quit.");

                string input = ReadMultiLine(out bool quit);
                if (quit)
                    break;

                if (!InputValidator.TryValidate(input, out string error))
                {
                    Console.WriteLine("Invalid input: " + error);
                    continue; // ask again
                }

                FizzBuzzResult result = detector.getOverlappings(input);

                Console.WriteLine();
                Console.WriteLine("output string:");
                Console.WriteLine(result.Output);
                Console.WriteLine();
                Console.WriteLine("count: " + result.Count);

                Console.WriteLine();
                Console.Write("Try again? (y/n): ");
                string answer = Console.ReadLine() ?? "";
                if (answer == null || !(answer.Trim() == "y" || answer.Trim() == "Y"))
                    break;
            }

            Console.WriteLine("Goodbye!");
        }

        /// <summary>
        /// Reads lines until an empty line. Lines are joined with '\n'.
        /// Sets quit = true if the user typed "exit" first or the input stream ended.
        /// </summary>
        private static string ReadMultiLine(out bool quit)
        {
            quit = false;
            var sb = new StringBuilder();
            bool firstLine = true;

            while (true)
            {
                string line = Console.ReadLine() ?? "";

                if (line == null) // end of input stream (Ctrl+Z / Ctrl+D)
                {
                    if (firstLine) quit = true;
                    break;
                }

                if (firstLine && line.Trim().ToLowerInvariant() == "exit")
                {
                    quit = true;
                    break;
                }

                if (line.Length == 0)
                {
                    if (firstLine) continue; // ignore leading empty lines
                    break;
                }

                if (!firstLine) sb.Append('\n');
                sb.Append(line);
                firstLine = false;
            }

            return quit ? "" : sb.ToString();
        }
    }
}
