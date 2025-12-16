using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace Blueberry.Prism.Api.Application.Utils;

public static class CsvHelpers
{
    public static List<T>? ReadCsv<T>(string filePath)
    {
        if (File.Exists(filePath))
        {
            using var reader = new StreamReader(filePath);
            IReaderConfiguration parserConfiguration = new CsvConfiguration(
                CultureInfo.InvariantCulture
            )
            {
                HeaderValidated = null,
                MissingFieldFound = null,
                PrepareHeaderForMatch = (PrepareHeaderForMatchArgs args) =>
                    args.Header.Replace("&", "And").Replace(" ", ""),
            };
            using var parser = new CsvParser(reader, parserConfiguration);
            using var csv = new CsvReader(parser);

            var records = csv.GetRecords<T>().ToList();
            reader.Close();

            File.Delete(filePath);
            return records;
        }

        return null;
    }
}
