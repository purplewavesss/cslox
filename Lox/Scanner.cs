using static Lox.TokenType;

namespace Lox;

using System.Collections.Generic;

public class Scanner
{
    private readonly string source;
    private readonly List<Token> tokens = [];
    private int start = 0;
    private int current = 0;
    private int line = 1;
    private bool IsAtEnd => current >= source.Length;

    public Scanner(string source) {
        this.source = source;
    }

    public List<Token> ScanTokens()
    {
        // Read all tokens
        while (!IsAtEnd)
        {
            start = current;
            ScanToken();
        }
        
        tokens.Add(new Token(EndOfFile, "", null, line));
        return tokens;
    }

    /// <summary>
    /// Scans a single token.
    /// </summary>
    private void ScanToken()
    {
        char c = Advance();
        
        switch (c) {
            // Single character tokens
            case '(': AddToken(LeftParen); break;
            case ')': AddToken(RightParen); break;
            case '{': AddToken(LeftBrace); break;
            case '}': AddToken(RightBrace); break;
            case ',': AddToken(Comma); break;
            case '.': AddToken(Dot); break;
            case '-': AddToken(Minus); break;
            case '+': AddToken(Plus); break;
            case ';': AddToken(Semicolon); break;
            case '*': AddToken(Asterisk); break;
            
            // One or two-character tokens
            case '!':
                AddToken(Match('=') ? NotEqual : Not);
                break;
            case '=':
                AddToken(Match('=') ? EqualEqual : Equal);
                break;
            case '<':
                AddToken(Match('=') ? LessEqual : Less);
                break;
            case '>':
                AddToken(Match('=') ? GreaterEqual : Greater);
                break;
            
            // Division and comments
            case '/':
                if (Match('/')) 
                {
                    // A comment goes until the end of the line.
                    while (Peek() != '\n' && !IsAtEnd)
                    {
                        Advance();
                    }
                } 
                
                else {
                    AddToken(Slash);
                }
                break;
            
            // Whitespace
            case ' ':
            case '\r':
            case '\t':
                // Ignore whitespace.
                break;
            case '\n':
                line++;
                break;
            
            // Literals
            case '"': ConsumeString(); break;
            
            default:
                if (char.IsDigit(c)) ConsumeNumber();
                else if (char.IsLetter(c)) ConsumeIdentifier();
                else Lox.Error(line, $"Unexpected character: {c}."); 
                break;
        }
    }
    
    private char Advance() {
        return source[current++];
    }

    private void AddToken(TokenType type, object? literal = null) {
        string text = source.Substring(start, current);
        tokens.Add(new Token(type, text, literal, line));
    }
    
    /// <summary>
    /// Checks if the next character is the expected character, and advances if it is.
    /// </summary>
    private bool Match(char expected) {
        if (IsAtEnd || source[current] != expected) return false;

        current++;
        return true;
    }
    
    
    /// <summary>
    /// Peek at next character.
    /// </summary>
    private char Peek()
    {
        return IsAtEnd ? '\0' : source[current];
    }
    
    /// <summary>
    /// Parses and consumes strings.
    /// </summary>
    private void ConsumeString() {
        // Advance to end of string
        while (Peek() != '"' && !IsAtEnd) {
            if (Peek() == '\n') line++;
            
            Advance();
        }

        if (IsAtEnd) {
            Lox.Error(line, "Unterminated string.");
            return;
        }

        // The closing double quote.
        Advance();

        // Trim the surrounding quotes.
        string value = source.Substring(start + 1, current - 1);
        AddToken(Str, value);
    }
    
    /// <summary>
    /// Parses and consumes numbers.
    /// </summary>
    private void ConsumeNumber() {
        bool hasFraction = false;
        
        while (char.IsDigit(Peek())) Advance();

        // Look for a fractional part.
        if (Peek() == '.') { 
            /*
             *  I personally do not see the point in giving methods to literals. It's a very rarely used feature, and I
             *  don't want to aspire to a fully OOP language.
             */
            
            // Consume the "."
            hasFraction = true;
            Advance();

            while (char.IsDigit(Peek())) Advance();
        }

        // I hate that JavaScript only has floats, I'm not adding that here
        if (hasFraction)
        {
            AddToken(Int, Double.Parse(source.Substring(start, current)));
        }

        else
        {
            AddToken(Float, int.Parse(source.Substring(start, current)));
        }
    }
    
    /// <summary>
    /// Parses and consumes identifiers.
    /// </summary>
    private void ConsumeIdentifier() {
        while (char.IsLetterOrDigit(Peek())) Advance();

        AddToken(MatchKeyword(source.Substring(start, current)));
    }

    private TokenType MatchKeyword(string word) => word switch
    {
        "and" => And,
        "class" => Class,
        "else" => Else,
        "false" => False,
        "for" => For,
        "fun" => Fun,
        "if" => If,
        "nil" => Nil,
        "or" => Or,
        "print" => Print,
        "return" => Return,
        "super" => Super,
        "this" => This,
        "true" => True,
        "var" => Var,
        "while" => While,
        _ => Identifier
    };
}