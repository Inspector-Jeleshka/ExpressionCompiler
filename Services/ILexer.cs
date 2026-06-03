using ExpressionCompiler.Models;

namespace ExpressionCompiler.Services;

public interface ILexer
{
	public LexerResult Analyze(string? source);
}
