namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// Stops the parsing at the first problem found; never leaves the adapter.
/// </summary>
internal sealed class FormatProblemException(TradeHistoryFormatProblem problem) : Exception
{
	public TradeHistoryFormatProblem Problem { get; } = problem;
}