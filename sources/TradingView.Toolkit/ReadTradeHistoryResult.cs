namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// The outcome of <see cref="ITradeHistoryAccess.Read"/>.
/// </summary>
public abstract record ReadTradeHistoryResult
{
	private ReadTradeHistoryResult()
	{
	}

	public sealed record Success(TradeHistoryDocument TradeHistory) : ReadTradeHistoryResult;

	public sealed record NotFound : ReadTradeHistoryResult;

	public sealed record NotValid(TradeHistoryFormatProblem Problem) : ReadTradeHistoryResult;
}