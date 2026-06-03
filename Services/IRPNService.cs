using ExpressionCompiler.Models;

namespace ExpressionCompiler.Services;

public interface IRPNService
{
	public RPNResult BuildAndEvaluate(IReadOnlyList<Token>? tokens);
}
