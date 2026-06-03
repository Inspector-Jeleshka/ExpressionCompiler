namespace ExpressionCompiler.Models;

public record Token(TokenType Type, string Lexeme, int Position)
{
	public override string ToString() => $"{Type}: '{Lexeme}' @ {Position}";
}

public enum TokenType
{
	Identifier,
	Number,
	Plus,
	Minus,
	Multiply,
	Divide,
	Modulo,
	LeftParen,
	RightParen,
	End
}
