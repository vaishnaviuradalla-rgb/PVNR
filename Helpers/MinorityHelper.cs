namespace PVNR_VETERINARY.Helpers
{
    public class MinorityHelper
    {
        private static readonly Dictionary<string, int> MinorityMap =
        new Dictionary<string, int>()
    {
        { "MUSLIM", 1 },
        { "CHRISTIAN", 2 },
        { "BUDDHIST", 3 },
        { "SIKH", 4 },
        { "JAIN", 5 },
        { "ZOROASTRIAN", 6 },
        { "OTHER MINORITY", 7 }
    };

        public static int GetMinorityTypeId(string minorityType)
        {
            if (string.IsNullOrWhiteSpace(minorityType))
                return 0;

            minorityType = minorityType.Trim().ToUpper();

            return MinorityMap.TryGetValue(minorityType, out int id)
                ? id
                : 0;
        }
    }
}
