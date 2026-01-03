namespace SampleSingleAPIForMultipleFunctions.Common.Extensions
{
    public static class StringExtensions
    {
        public static List<string> ToFilterList(this string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? new List<string>()
                : value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(x => x.Trim())
                       .Where(x => !string.IsNullOrEmpty(x))
                       .ToList();
        }
    }
}
