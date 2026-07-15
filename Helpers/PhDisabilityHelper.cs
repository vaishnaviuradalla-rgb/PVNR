namespace PVNR_VETERINARY.Helpers
{
    public class PhDisabilityHelper
    {
        private static readonly Dictionary<string, int> DisabilityMap =
    new Dictionary<string, int>()
    {
        { "A", 1 },
        { "B", 2 },
        { "C", 3 },
        { "D", 4 },
        { "E", 5 },
        { "F", 6 }
    };

        public static int GetDisabilityId(string disabilityType)
        {
            if (string.IsNullOrWhiteSpace(disabilityType))
                return 0;

            disabilityType = disabilityType.Trim().ToUpper();

            return DisabilityMap.ContainsKey(disabilityType)
                ? DisabilityMap[disabilityType]
                : 0;
        }
    }
}
