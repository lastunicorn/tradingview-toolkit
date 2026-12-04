using System.Globalization;

namespace DustInTheWind.TradingView.Toolkit;

/// <summary>
/// One row of a TradingView export: the entry or the exit of a trade.
/// </summary>
internal sealed record TradingViewCsvRow
{
	private static readonly string[] DateAndTimeFormats = ["MMM d, yyyy, HH:mm", "MMM d, yyyy, HH:mm:ss"];

	public required int TradeNumber { get; init; }

	public required string Symbol { get; init; }

	public required bool IsEntry { get; init; }

	public required TradeDirection Direction { get; init; }

	public required DateTime Time { get; init; }

	public required decimal Price { get; init; }

	public required decimal Quantity { get; init; }

	public required decimal NetProfit { get; init; }

	public static TradingViewCsvRow Parse(string[] record, int lineNumber, TradingViewCsvColumns columns)
	{
		CellReader cells = new(record, lineNumber);

		string symbol = cells.ReadText(columns.Symbol, TradingViewCsvColumns.SymbolName);
		int tradeNumber = cells.ReadInteger(columns.TradeNumber, TradingViewCsvColumns.TradeNumberName);
		(bool isEntry, TradeDirection direction) = cells.ReadType(columns.Type, TradingViewCsvColumns.TypeName);
		DateTime time = cells.ReadDateAndTime(columns.DateAndTime, TradingViewCsvColumns.DateAndTimeName);
		decimal price = cells.ReadDecimal(columns.Price, TradingViewCsvColumns.PriceName);
		decimal quantity = cells.ReadDecimal(columns.Quantity, TradingViewCsvColumns.QuantityName);
		decimal netProfit = cells.ReadDecimal(columns.NetProfit, columns.NetProfitName);

		return new TradingViewCsvRow
		{
			TradeNumber = tradeNumber,
			Symbol = symbol,
			IsEntry = isEntry,
			Direction = direction,
			Time = time,
			Price = price,
			Quantity = quantity,
			NetProfit = netProfit
		};
	}

	private sealed class CellReader(string[] record, int lineNumber)
	{
		public string ReadText(int index, string columnName)
		{
			string value = Read(index);
			return value.Length > 0 ? value : throw InvalidValue(columnName, value);
		}

		public int ReadInteger(int index, string columnName)
		{
			string value = Read(index);

			return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)
				? number
				: throw InvalidValue(columnName, value);
		}

		public decimal ReadDecimal(int index, string columnName)
		{
			string value = Read(index);

			return decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal number)
				? number
				: throw InvalidValue(columnName, value);
		}

		public DateTime ReadDateAndTime(int index, string columnName)
		{
			string value = Read(index);

			return DateTime.TryParseExact(value, DateAndTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime)
				? dateTime
				: throw InvalidValue(columnName, value);
		}

		public (bool IsEntry, TradeDirection Direction) ReadType(int index, string columnName)
		{
			string value = Read(index);

			return value.ToLowerInvariant() switch
			{
				"entry long" => (true, TradeDirection.Long),
				"entry short" => (true, TradeDirection.Short),
				"exit long" => (false, TradeDirection.Long),
				"exit short" => (false, TradeDirection.Short),
				_ => throw InvalidValue(columnName, value)
			};
		}

		private string Read(int index)
		{
			return index < record.Length
				? record[index].Trim()
				: string.Empty;
		}

		private FormatProblemException InvalidValue(string columnName, string value)
		{
			return new FormatProblemException(new TradeHistoryFormatProblem.InvalidValue(lineNumber, columnName, value));
		}
	}
}