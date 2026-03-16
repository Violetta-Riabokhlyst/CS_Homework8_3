using System;

namespace MyApp
{
    internal class Program
    {
        delegate bool MyDelegate(string text, string word);

        static MyDelegate func = (text, word) =>
        {
            return text.Contains(word);
        };
        static void Main(string[] args)
        {
            string text = "I like programming in C sharp";
            Console.WriteLine(func(text, "programming"));
        }
    }
}