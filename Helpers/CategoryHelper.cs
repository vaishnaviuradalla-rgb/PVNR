namespace PVNR_VETERINARY.Helpers
{
    public class CategoryHelper
    {
        private static readonly Dictionary<string, int> CategoryMap =
        new Dictionary<string, int>()
    {
        { "OC", 1 },
        { "BC_A", 2 },
        { "BC_B", 3 },
        { "BC_C", 4 },
        { "BC_D", 5 },
        { "BC_E", 6 },
        { "SC (GROUP-I)", 7 },
        { "SC (GROUP-II)", 8 },
        { "SC (GROUP-III)", 9 },
        { "ST", 10 }
    };

        public static int GetCategoryId(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return 0;

            categoryName = categoryName.Trim().ToUpper();

            return CategoryMap.ContainsKey(categoryName)
                ? CategoryMap[categoryName]
                : 0;
        }
    }
}
