namespace ConsoleApp14_class_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1
            Console.Write("Enter file path: ");
            string path = Console.ReadLine();

            if (File.Exists(path))
            {
                string text = File.ReadAllText(path);

                Console.WriteLine("\nFile content:");
                Console.WriteLine(text);
            }
            else
            {
                Console.WriteLine("File does not exist!");
            }

            // task 2
            Console.Write("Array size: ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[size];

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"numbers[{i}] = ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            string paths = "array.txt";

            using (StreamWriter writer = new StreamWriter(paths))
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    writer.WriteLine(numbers[i]);
                }
            }

            Console.WriteLine("Array saved.");
            Console.WriteLine("Array from file:");

            string[] lines = File.ReadAllLines(paths);

            foreach (string linee in lines)
            {
                Console.WriteLine(linee);
            }

            // task 3
            Random random = new Random();

            string evenFile = "even.txt";
            string oddFile = "odd.txt";

            StreamWriter evenWriter = new StreamWriter(evenFile);
            StreamWriter oddWriter = new StreamWriter(oddFile);

            int evenCount = 0;
            int oddCount = 0;

            for (int i = 0; i < 10000; i++)
            {
                int number = random.Next(1, 10001);

                if (number % 2 == 0)
                {
                    evenWriter.WriteLine(number);
                    evenCount++;
                }
                else
                {
                    oddWriter.WriteLine(number);
                    oddCount++;
                }
            }

            evenWriter.Close();
            oddWriter.Close();

            Console.WriteLine("Statistics:");
            Console.WriteLine($"Even file: {evenCount} numbers");
            Console.WriteLine($"Odd file: {oddCount} numbers");

            Console.WriteLine();
            Console.WriteLine($"Even file size: {new FileInfo(evenFile).Length} bytes");
            Console.WriteLine($"Odd file size: {new FileInfo(oddFile).Length} bytes");


            // task 4
            Console.Write("Enter file path: ");
            string pat = Console.ReadLine();

            if (!File.Exists(pat))
            {
                Console.WriteLine("File not found!");
                return;
            }

            string[] line = File.ReadAllLines(pat);

            Console.Write("Enter word to search: ");
            string word = Console.ReadLine();

            bool found = false;
            int count = 0;

            Console.WriteLine();

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i].Contains(word))
                {
                    found = true;

                    Console.WriteLine($"Found in line {i + 1}");

                    int index = 0;

                    while ((index = line[i].IndexOf(word, index)) != -1)
                    {
                        count++;
                        index += word.Length;
                    }
                }
            }

            if (found)
                Console.WriteLine("Word found.");
            else
                Console.WriteLine("Word not found.");

            Console.WriteLine($"Occurrences: {count}");

            char[] letters = word.ToCharArray();
            Array.Reverse(letters);
            string reverseWord = new string(letters);

            int reverseCount = 0;

            foreach (string lin in line)
            {
                int index = 0;

                while ((index = lin.IndexOf(reverseWord, index)) != -1)
                {
                    reverseCount++;
                    index += reverseWord.Length;
                }
            }

            Console.WriteLine($"Occurrences of reversed word ({reverseWord}): {reverseCount}");


            // task 5
            Console.Write("Enter file path: ");
            string pathh = Console.ReadLine();

            if (!File.Exists(pathh))
            {
                Console.WriteLine("File not found!");
                return;
            }

            string textss = File.ReadAllText(pathh);

            int sentences = 0;
            int upper = 0;
            int lower = 0;
            int vowels = 0;
            int consonants = 0;
            int digits = 0;

            string vowelLetters = "aeiouyAEIOUYаеєиіїоуюяАЕЄИІЇОУЮЯ";

            foreach (char c in textss)
            {
                if (c == '.' || c == '!' || c == '?')
                    sentences++;

                if (char.IsUpper(c))
                    upper++;

                if (char.IsLower(c))
                    lower++;

                if (char.IsDigit(c))
                    digits++;

                if (char.IsLetter(c))
                {
                    if (vowelLetters.Contains(c))
                        vowels++;
                    else
                        consonants++;
                }
            }

            Console.WriteLine();
            Console.WriteLine("File statistics");
            Console.WriteLine($"Sentences: {sentences}");
            Console.WriteLine($"Uppercase letters: {upper}");
            Console.WriteLine($"Lowercase letters: {lower}");
            Console.WriteLine($"Vowels: {vowels}");
            Console.WriteLine($"Consonants: {consonants}");
            Console.WriteLine($"Digits: {digits}");
        }
    }
}
