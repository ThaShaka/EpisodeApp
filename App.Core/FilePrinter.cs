namespace App.Core;

public class FilePrinter : IPrinter
{
    private string fileName;

    public FilePrinter(string fileName)
    {
        this.fileName = fileName;
    }
    public void Print(string text)
    {
        bool append = true;
        using (StreamWriter sw = new StreamWriter(fileName, append))
        {
            sw.WriteLine(text);
        }
    }
}