using System;
using System.Collections.Generic;
using System.Text;

internal class StringClass
{
    public static string s;
    public static int CountLetters(string name)
    {
        int count = 0;
        foreach (char c in name)
        {
            if (char.IsLetter(c))
            {
                count++;
            }
        }
        return count;
    }

    public static string OnlyLetters(string name)
    {
        StringBuilder res = new StringBuilder();
        foreach (char c in name)
        {
            if (char.IsLetter(c))
                res.Append(c);
        }
        return res.ToString();
    }

    public static double AverageWordLength(string name)
    {
        string[] words = name.Split(new[] { ' ', '.', ',', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return 0;
        }
        int totalLength = OnlyLetters(name).Length;
        return (double)totalLength / words.Length;
    }

    public static string ReplaceWord(string name, string oldWord, string newWord)
    {
        string[] words = name.Split();
        StringBuilder result = new StringBuilder();
        foreach (string word in words)
        {
            if (OnlyLetters(word).ToLower() == OnlyLetters(oldWord).ToLower())
            {
                result.Append(newWord + " ");
            }
            else
            {
                result.Append(word + " ");
            }
        }
        return result.ToString().Trim();
    }

    public static int CountSubString(string name, string value)
    {
        int count = 0;
        for (int i = 0; i <= name.Length - value.Length; i++)
        {
            if (name.Substring(i, value.Length) == value)
                count++;
        }
        return count;
    }

    public static bool Palindrome(string name)
    {
        name = OnlyLetters(name).ToLower();
        for (int i = 0; i < name.Length / 2; i++)
        {
            if (name[i] != name[name.Length - i - 1])
                return false;
        }
        return true;
    }

    public static bool IsDate(string name)
    {
        if (!DateTime.TryParse(name, out DateTime d))
            return false;
        return true;
    }
}
