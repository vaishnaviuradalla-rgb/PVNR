namespace PVNR_VETERINARY.Helpers
{
    public class LocalAreaHelper
    {
        public static int GetLocalAreaId(string localAreaName)
        {
            if (string.IsNullOrWhiteSpace(localAreaName))
                return 2;

            return localAreaName.Trim() == "Local ( OU Area i.e, Telangana State)"
                ? 1
                : 2;
        }
    }
}
