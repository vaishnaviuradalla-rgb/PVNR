namespace PVNR_VETERINARY.Helpers
{
    public static class DateHelper
    {
        public static int CurrentYear => DateTime.Now.Year;

        public static int NextYear => DateTime.Now.Year + 1;
    }

}