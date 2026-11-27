interface ICipher
{
    string Encode(string text);
    string Decode(string text);
}
class ACipher : ICipher
{
    string upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    string lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    public string Encode(string text)
    {
        return Change(text, 1);
    }
    public string Decode(string text)
    {
        return Change(text, -1);
    }
    string Change(string text, int shift)
    {
        string result = "";
        foreach (char c in text)
        {
            int index = upper.IndexOf(c);
            if (index != -1)
                result += upper[(index + shift + upper.Length) % upper.Length];
            else
            {
                index = lower.IndexOf(c);
                if (index != -1)
                    result += lower[(index + shift + lower.Length) % lower.Length];
                else
                    result += c;
            }
        }
        return result;
    }
}
class BCipher : ICipher
{
    string upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    string lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    public string Encode(string text)
    {
        return Change(text);
    }
    public string Decode(string text)
    {
        return Change(text);
    }
    string Change(string text)
    {
        string result = "";
        foreach (char c in text)
        {
            int index = upper.IndexOf(c);
            if (index != -1)
                result += upper[upper.Length - 1 - index];
            else
            {
                index = lower.IndexOf(c);
                if (index != -1)
                    result += lower[lower.Length - 1 - index];
                else
                    result += c;
            }
        }
        return result;
    }
}
class Program
{
    static void Main()
    {
        ICipher a = new ACipher();
        ICipher b = new BCipher();
        Console.Write("Введите строку: ");
        string text = Console.ReadLine() ?? "";
        string encodedA = a.Encode(text);
        string decodedA = a.Decode(encodedA);
        string encodedB = b.Encode(text);
        string decodedB = b.Decode(encodedB);
        Console.WriteLine("\nШифр A:");
        Console.WriteLine("Зашифрованная строка: " + encodedA);
        Console.WriteLine("Расшифрованная строка: " + decodedA);
        Console.WriteLine("\nШифр B:");
        Console.WriteLine("Зашифрованная строка: " + encodedB);
        Console.WriteLine("Расшифрованная строка: " + decodedB);
    }
}