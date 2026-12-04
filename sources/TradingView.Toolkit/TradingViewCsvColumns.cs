namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// Where each needed column is in the header of a TradingView export, and the currency of the account.
/// </summary>
internal sealed class TradingViewCsvColumns
{
	public const string SymbolName = "Symbol";
	public const string TradeNumberName = "Trade number";
	public const string TypeName = "Type";
	public const string DateAndTimeName = "Date and time";
	public const string PriceName = "Price";
	public const string QuantityName = "Size (qty)";

	/// <summary>
	/// The start of the name of the net profit column, which ends with the currency of the account,
	/// as in "Net PnL EUR".
	/// </summary>
	public const string NetProfitNamePrefix = "Net PnL";

	public required int Symbol { get; init; }

	public required int TradeNumber { get; init; }

	public required int Type { get; init; }

	public required int DateAndTime { get; init; }

	public required int Price { get; init; }

	public required int Quantity { get; init; }

	public required int NetProfit { get; init; }

	public required string NetProfitName { get; init; }

	public required string Currency { get; init; }

	public static TradingViewCsvColumns Locate(string[] header)
	{
		string[] names = header
			.Select(x => x.Trim())
			.ToArray();

		int netProfit = Array.FindIndex(names, x => x.StartsWith(NetProfitNamePrefix + " ", StringComparison.Ordinal));
		string netProfitName = netProfit >= 0 ? names[netProfit] : string.Empty;
		string currency = netProfitName.Length > 0 ? netProfitName[NetProfitNamePrefix.Length..].Trim() : string.Empty;

		return new TradingViewCsvColumns
		{
			Symbol = IndexOf(names, SymbolName),
			TradeNumber = IndexOf(names, TradeNumberName),
			Type = IndexOf(names, TypeName),
			DateAndTime = IndexOf(names, DateAndTimeName),
			Price = IndexOf(names, PriceName),
			Quantity = IndexOf(names, QuantityName),
			NetProfit = currency.Length > 0 ? netProfit : throw MissingColumn(NetProfitNamePrefix),
			NetProfitName = netProfitName,
			Currency = currency
		};
	}

	private static int IndexOf(string[] names, string name)
	{
		int index = Array.IndexOf(names, name);
		return index >= 0 ? index : throw MissingColumn(name);
	}

	private static FormatProblemException MissingColumn(string name)
	{
		return new FormatProblemException(new TradeHistoryFormatProblem.MissingColumn(name));
	}
}