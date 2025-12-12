namespace Lox;

public enum TokenType
{
    // Single character tokens
    LeftParen, RightParen, LeftBrace, RightBrace, Comma, Dot, Minus, Plus, Asterisk, Slash, Semicolon,
    
    // One or two character tokens
    Not, NotEqual,
    Equal, EqualEqual,
    Greater, GreaterEqual,
    Less, LessEqual,
    
    // Literals
    Identifier, Str, Int, Float,
    
    // Keywords
    And, Class, Else, False, Fun, For, If, Nil, Or, Print, Return, Super, This, True, Var, While,
    
    EndOfFile
}