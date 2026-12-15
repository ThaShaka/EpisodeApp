namespace App.Core;

public class ConsolePrinter : IPrinter
{
    public void Print(string text)
    {
       Console.WriteLine(text); 
    }
}