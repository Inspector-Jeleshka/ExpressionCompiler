namespace ExpressionCompiler.Models;

public record Quadruple(int Index, string Op, string Arg1, string Arg2, string Result)
{
	public override string ToString() => $"({Op}, {Arg1}, {Arg2}, {Result})";
}
