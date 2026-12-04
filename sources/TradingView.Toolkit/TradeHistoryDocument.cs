using System.Globalization;

namespace DustInTheWind.TradingView.Toolkit;

/// <param name="Currency">The currency of the account, in which the profits are expressed (for example "EUR").</param>
/// <param name="Trades">The closed trades, ordered by their number.</param>
public sealed record TradeHistoryDocument(string Currency, IReadOnlyList<TradeDto> Trades)
{
	public static async Task<ReadTradeHistoryResult> LoadFromFileAsync(string filePath, CultureInfo cultureInfo = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

		using StreamReader streamReader = File.OpenText(filePath);
		return await LoadInternalAsync(streamReader, cultureInfo);
	}

	public static async Task<ReadTradeHistoryResult> LoadAsync(string csv, CultureInfo cultureInfo = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(csv);

		using StringReader stringReader = new(csv);
		return await LoadInternalAsync(stringReader, cultureInfo);
	}

	public static async Task<ReadTradeHistoryResult> LoadAsync(Stream stream, CultureInfo cultureInfo = null)
	{
		ArgumentNullException.ThrowIfNull(stream);

		using StreamReader streamReader = new(stream);
		return await LoadInternalAsync(streamReader, cultureInfo);
	}

	public static async Task<ReadTradeHistoryResult> LoadAsync(FileInfo fileInfo, CultureInfo cultureInfo = null)
	{
		ArgumentNullException.ThrowIfNull(fileInfo);

		using StreamReader streamReader = fileInfo.OpenText();
		return await LoadInternalAsync(streamReader, cultureInfo);
	}

	public static Task<ReadTradeHistoryResult> LoadAsync(StreamReader streamReader, CultureInfo cultureInfo = null)
	{
		ArgumentNullException.ThrowIfNull(streamReader);

		return LoadInternalAsync(streamReader, cultureInfo);
	}

	public static Task<ReadTradeHistoryResult> LoadAsync(TextReader textReader, CultureInfo cultureInfo = null)
	{
		ArgumentNullException.ThrowIfNull(textReader);

		return LoadInternalAsync(textReader, cultureInfo);
	}

	private static async Task<ReadTradeHistoryResult> LoadInternalAsync(TextReader textReader, CultureInfo cultureInfo = null)
	{
		try
		{
			return await TradingViewCsvParser.Parse(textReader);
		}
		catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
		{
			return new ReadTradeHistoryResult.NotFound();
		}
	}
}