using System;
using System.IO;
using System.Text;

class Test
{
    public static void Main(string[] args)
    {

        if (args.Length == 0)
        {
            Console.WriteLine("Usage: Program <operation> <file-path>");
            Console.WriteLine("   OR: cat <file-path> | Program <operation>");
            return;
        }

        string operation;
        string? filePath;

        if (args[0].StartsWith("-"))
        {
            operation = args[0];
            filePath = args.Length > 1 ? args[1] : null;
        }
        else
        {
            operation = "default";
            filePath = args[0];
        }


        // Get the stream (either from file or stdin)
        Stream stream;
        bool isStdin = filePath == null;

        if (isStdin)
        {
            stream = Console.OpenStandardInput();
        }
        else
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File does not exist: " + filePath);
                return;
            }
            stream = File.OpenRead(filePath);
        }

        switch (operation.ToLower())
        {
            case "-c":
                Console.WriteLine(GetFileSizeInBytes(stream) + " " + filePath);
                break;
            case "-l":
                Console.WriteLine(GetNumberOfLines(stream) + " " + filePath);
                break;
            case "-w":
                Console.WriteLine(CountWords(stream) + " " + filePath);
                break;
            case "-m":
                Console.WriteLine(CountCharacters(stream) + " " + filePath);
                break;
            default:
                Console.WriteLine(GetNumberOfLines(stream) + " " + CountWords(stream) + " " + GetFileSizeInBytes(stream) + " " + filePath);
                break;
        }



    }

    public static long GetFileSizeInBytes(Stream stream)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        long count = 0;
        byte[] buffer = new byte[4096];

        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            count += read;
        }

        return count;
    }



    public static int GetNumberOfLines(Stream stream)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        int lineCount = 0;

        // Ensure the stream is at the beginning
        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        using (StreamReader reader = new StreamReader(stream, leaveOpen: true))
        {
            while (reader.ReadLine() != null)
            {
                lineCount++;
            }
        }

        // Reset stream position if needed
        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        return lineCount;
    }


    public static int CountWords(Stream stream)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        int wordCount = 0;

        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        using (StreamReader reader = new StreamReader(stream, leaveOpen: true))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                wordCount += words.Length;
            }
        }

        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        return wordCount;
    }

    public static int CountCharacters(Stream stream)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        int charCount = 0;

        using (StreamReader reader = new StreamReader(stream, leaveOpen: true))
        {
            while (!reader.EndOfStream)
            {
                char[] buffer = new char[4096];
                int read = reader.Read(buffer, 0, buffer.Length);
                charCount += read;
            }
        }

        if (stream.CanSeek)
            stream.Seek(0, SeekOrigin.Begin);

        return charCount;
    }

}