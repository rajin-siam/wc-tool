using System;
using System.IO;
using System.Text;

class Test
{
    public static void Main(string[] args)
    {

        if (args.Length == 0)
        {
            Console.WriteLine("Usage: Program  <operation> <file-path>");
            return;
        }
        string operation = args[0];
        string filePath = args[1];

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File does not exist: " + filePath);
            return;
        }

        switch (operation.ToLower())
        {
            case "-c":
                Console.WriteLine(GetFileSizeInBytes(filePath) + " " + filePath);
                break;
            case "-l":
                Console.WriteLine(GetNumberOfLines(filePath) + " " + filePath);
                break;
            case "-w":
                Console.WriteLine(CountWords(filePath) + " " + filePath);
                break;
            case "-m":
                Console.WriteLine(CountCharacters(filePath) + " " + filePath);
                break;
            default:
                Console.WriteLine(GetFileSizeInBytes(filePath) + " " + GetNumberOfLines(filePath) + " " + CountWords(filePath) + " " + filePath);
                break;
        }



    }

    public static int GetFileSizeInBytes(string filePath)
    {
        FileInfo fileInfo = new FileInfo(filePath);
        return (int)fileInfo.Length;
    }

    public static int GetNumberOfLines(string filePath)
    {
        FileInfo fileInfo = new FileInfo(filePath);
        int lineCount = 0;
        using (StreamReader? reader = fileInfo.OpenText())
        {
            string s = "";

            while ((s = reader.ReadLine()) != null)
            {
                lineCount++;
            }
        }
        return lineCount;
    }

    public static int CountWords(string filePath)
    {
        FileInfo fileInfo = new FileInfo(filePath);
        int wordCount = 0;
        using (StreamReader? reader = fileInfo.OpenText())
        {
            string line = "";
            while ((line = reader.ReadLine()) != null)
            {
                string[] words = line.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                wordCount += words.Length;
            }
        }
        return wordCount;
    }

    public static int CountCharacters(string filePath)
    {
        string content = File.ReadAllText(filePath, Encoding.ASCII);
        return content.Length;
    }
}