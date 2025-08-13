using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Metin ve index girin (örn: Algoritma,3):");
        string? input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Girdi boş olamaz!");
    return;
}

        //virgüle ayır 
        string[] parts = input.Split(',');

        if (parts.Length == 2)
        {
            string text = parts[0];
            if (int.TryParse(parts[1], out int index))
            {
                if (index >= 0 && index < text.Length)
                {
                    string result = text.Remove(index, 1);
                    Console.WriteLine(result);
                }
                else
                {
                    Console.WriteLine("Geçersiz index!");
                }
            }
            else
            {
                Console.WriteLine("Index sayı olmalı!");
            }
        }
        else
        {
            Console.WriteLine("Lütfen formatı doğru girin:Metin,Index");
        }
    }
}