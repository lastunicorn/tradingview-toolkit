using System.Globalization;
using CsvHelper;

namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// Translates the text of a TradingView trade history export into a <see cref="TradeHistoryDocument"/>.
/// </summary>
/// <remarks>
/// The export has a header line, then two rows per trade, one for its entry and one for its exit,
/// both carrying the trade's number. The columns are found by their names, in any order;
/// the ones this parser does not need are ignored.
/// </remarks>
internal static class TradingViewCsvParser
{
	public static async Task<ReadTradeHistoryResult> Parse(TextReader reader)
	{
		try
		{
			CsvReaderOptions options = new()
			{
				Separator = ',',
				HasHeader = false,
				TrackLineNumbers = true,
				FormatProvider = CultureInfo.InvariantCulture
			};

			await using CsvReader csvReader = CsvReader.Create(reader, options, leaveOpen: true);

			if (!await csvReader.ReadAsync())
				throw new FormatProblemException(new TradeHistoryFormatProblem.MissingColumn(TradingViewCsvColumns.SymbolName));

			TradingViewCsvColumns columns = TradingViewCsvColumns.Locate(csvReader.Current.ToArray());
			List<TradingViewCsvRow> rows = [];

			while (await csvReader.ReadAsync())
			{
				int lineNumber = (int)csvReader.LineNumber;
				TradingViewCsvRow row = TradingViewCsvRow.Parse(csvReader.Current.ToArray(), lineNumber, columns);
				rows.Add(row);
			}

			List<TradeDto> trades = rows
				.GroupBy(x => x.TradeNumber)
				.OrderBy(x => x.Key)
				.Select(PairRows)
				.ToList();

			TradeHistoryDocument tradeHistory = new(columns.Currency, trades);
			return new ReadTradeHistoryResult.Success(tradeHistory);
		}
		catch (FormatProblemException ex)
		{
			return new ReadTradeHistoryResult.NotValid(ex.Problem);
		}
	}

	private static TradeDto PairRows(IGrouping<int, TradingViewCsvRow> tradeRows)
	{
		TradingViewCsvRow[] entryRows = tradeRows.Where(x => x.IsEntry).ToArray();
		TradingViewCsvRow[] exitRows = tradeRows.Where(x => !x.IsEntry).ToArray();

		if (entryRows.Length != 1 || exitRows.Length != 1)
			throw new FormatProblemException(new TradeHistoryFormatProblem.InvalidTrade(tradeRows.Key));

		TradingViewCsvRow entryRow = entryRows[0];
		TradingViewCsvRow exitRow = exitRows[0];

		if (entryRow.Symbol != exitRow.Symbol || entryRow.Direction != exitRow.Direction)
			throw new FormatProblemException(new TradeHistoryFormatProblem.InvalidTrade(tradeRows.Key));

		return new TradeDto
		{
			Number = tradeRows.Key,
			Symbol = entryRow.Symbol,
			Direction = entryRow.Direction,
			Quantity = entryRow.Quantity,
			EntryTime = entryRow.Time,
			EntryPrice = entryRow.Price,
			ExitTime = exitRow.Time,
			ExitPrice = exitRow.Price,
			NetProfit = exitRow.NetProfit
		};
	}
}