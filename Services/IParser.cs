using ExpressionCompiler.Models;

namespace ExpressionCompiler.Services;

public interface IParser
{
	public ParseResult Parse(IReadOnlyList<Token>? tokens);
}
