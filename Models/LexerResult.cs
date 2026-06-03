namespace ExpressionCompiler.Models;

public record LexerResult(IReadOnlyList<Token> Tokens, IReadOnlyList<Diagnostic> Diagnostics)
{
	public bool HasErrors => Diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error);
}