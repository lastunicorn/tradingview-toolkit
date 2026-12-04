namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// A closed trade, as written in the trade history.
/// </summary>
/// <remarks>
/// The times are the ones written in the file, in the time zone it was exported in,
/// with <see cref="DateTimeKind.Unspecified"/>.
/// </remarks>
public sealed record TradeDto
{
	public required int Number { get; init; }

	public required string Symbol { get; init; }

	public required TradeDirection Direction { get; init; }

	public required decimal Quantity { get; init; }

	public required DateTime EntryTime { get; init; }

	public required decimal EntryPrice { get; init; }

	public required DateTime ExitTime { get; init; }

	public required decimal ExitPrice { get; init; }

	/// <summary>
	/// The profit after commissions, in the currency of the account. A loss is negative.
	/// </summary>
	public required decimal NetProfit { get; init; }
}