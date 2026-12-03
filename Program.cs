using System;
using System.IO;

namespace C_Sharp_ExamPrep_Two
{
    public class Program
    {
        private static int[] ReadArrayFromFile(string fileName)
        {
            string content = File.ReadAllText(fileName);
            string[] stringArray = content
                .Split(',', StringSplitOptions.RemoveEmptyEntries);

            int[] numbers = new int[stringArray.Length];

            for (int i = 0; i < stringArray.Length; i++)
            {
                numbers[i] = int.Parse(stringArray[i]);
            }

            return numbers;
        }

        private static void ReverseInPlace(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                int temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }
        }

        private static int MostCommonCount(int[] arr)
        {
            int maxCount = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                int count = 0;

                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                    }
                }

                if (count > maxCount)
                {
                    maxCount = count;
                }
            }

            return maxCount;
        }

        private static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }

        // ------------------------------------------------------

        private static int CountWords(string text)
        {
            int count = 0;
            bool inWord = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (IsLetter(text[i]))
                {
                    if (!inWord)
                    {
                        count++;
                        inWord = true;
                    }
                }
                else
                {
                    inWord = false;
                }
            }

            return count;
        }

        private static int CountDigits(string text)
        {
            int count = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (IsDigit(text[i]))
                {
                    count++;
                }
            }

            return count;
        }

        private static void LettersHistogram(string text)
        {
            int[] histogram = new int[26];

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];

                if (ch >= 'A' && ch <= 'Z')
                {
                    histogram[ch - 'A']++;
                }
                else if (ch >= 'a' && ch <= 'z')
                {
                    histogram[ch - 'a']++;
                }
            }

            for (int i = 0; i < histogram.Length; i++)
            {
                Console.WriteLine((char)('A' + i) + ": " + histogram[i]);
            }
        }

        private static bool IsLetter(char ch)
        {
            return (ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z');
        }

        private static bool IsDigit(char ch)
        {
            return ch >= '0' && ch <= '9';
        }

        internal static void Main(string[] args)
        {
            string filePath = Console.ReadLine()!;
            int[] arr = ReadArrayFromFile(filePath);

            Console.WriteLine("Original array:");
            PrintArray(arr);

            Console.WriteLine("\nReversed array:");
            ReverseInPlace(arr);
            PrintArray(arr);

            Console.WriteLine($"\nMost common element in the array is found: {MostCommonCount(arr)} times.");

            string text = "The quick brown fox jumps over the lazy dog 12345.";

            Console.WriteLine($"Word count: {CountWords(text)}");
            Console.WriteLine($"Digit count: {CountDigits(text)}");

            LettersHistogram(text);
        }
    }
}