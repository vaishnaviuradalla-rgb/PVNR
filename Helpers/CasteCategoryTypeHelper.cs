namespace PVNR_VETERINARY.Helpers
{
    public class CasteCategoryTypeHelper
    {
        private static readonly Dictionary<string, int> CasteCategoryTypeMap =
        new Dictionary<string, int>()
    {
        { "TG SEVA", 1 },
        { "MEESEVA", 2 },
        { "OTHERS", 3 }
    };

        public static int GetCasteCategoryTypeId(string casteCategoryType)
        {
            if (string.IsNullOrWhiteSpace(casteCategoryType))
                return 0;

            casteCategoryType = casteCategoryType.Trim().ToUpper();

            return CasteCategoryTypeMap.TryGetValue(casteCategoryType, out int id)
                ? id
                : 0;
        }
    }
}
