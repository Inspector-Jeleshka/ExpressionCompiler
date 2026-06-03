namespace ExpressionCompiler.Models;

public record RPNResult(bool IsSuccess, IReadOnlyList<string> Items, long? Value, IReadOnlyList<Diagnostic> Diagnostics)
{
	public string AsText => string.Join(" ", Items);
}
