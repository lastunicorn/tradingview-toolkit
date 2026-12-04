namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// Why a file is not a trade history the adapter can read.
/// </summary>
public abstract record TradeHistoryFormatProblem
{
	private TradeHistoryFormatProblem()
	{
	}

	/// <summary>
	/// The file has no column named <paramref name="ColumnName"/>.
	/// </summary>
	public sealed record MissingColumn(string ColumnName) : TradeHistoryFormatProblem;

	/// <summary>
	/// The cell of column <paramref name="ColumnName"/> on line <paramref name="LineNumber"/> (1 being the header)
	/// holds <paramref name="Value"/>, which is not a value that column may have.
	/// </summary>
	public sealed record InvalidValue(int LineNumber, string ColumnName, string Value) : TradeHistoryFormatProblem;

	/// <summary>
	/// The rows of trade <paramref name="TradeNumber"/> are not one entry and one exit
	/// of the same symbol and direction.
	/// </summary>
	public sealed record InvalidTrade(int TradeNumber) : TradeHistoryFormatProblem;
}