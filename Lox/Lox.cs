using System.Text;

namespace Lox;

using System.IO;
using System.Collections.Generic;

internal static class Lox
{
    private static bool hadError = false;
    
    public static void Main(string[] args) 
    {
        switch (args.Length)
        {
            case > 1:
                Console.WriteLine("Usage: cslox [script]");
                Environment.Exit(64);
                break;
            case 1:
                RunFile(args[0]);
                break;
            default:
                RunPrompt();
                break;
        }
    }
    
    /// <summary>
    /// Runs a program from file.
    /// </summary>
    private static void RunFile(string path) 
    {
        byte[] bytes = File.ReadAllBytes(path);
        Run(Encoding.UTF8.GetString(bytes));
        
        // Check for errors
        if (hadError) Environment.Exit(65);
    }

    /// <summary>
    /// REPL for Lox
    /// </summary>
    private static void RunPrompt()
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            
            if (input == null) break;
            
            Run(input);
            hadError = false;
        }
    }

    /// <summary>
    /// Runs a Lox program.
    /// </summary>
    private static void Run(string source)
    {
        var scanner = new Scanner(source);
        List<Token> tokens = scanner.ScanTokens();

        foreach (var token in tokens)
        {
            Console.WriteLine(token);
        }
    }

    /// <summary>
    /// Throws a Lox error.
    /// </summary>
    public static void Error(int line, string message)
    {
        Report(line, "", message);
    }

    /// <summary>
    /// Reports a Lox error.
    /// </summary>
    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[Line {line}] Error{where}: {message}");
    }
}
