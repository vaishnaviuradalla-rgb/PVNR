namespace PVNR_VETERINARY.Models
{
    public class FalgModel
    {
        public class FlagModel
        {
            public string FLAG { get; set; } = string.Empty;

            public bool IsInserted =>
          string.Equals(FLAG, "INSERTED", StringComparison.OrdinalIgnoreCase);

            public bool IsFailed =>
                string.Equals(FLAG, "FAILED", StringComparison.OrdinalIgnoreCase);
        }

    }
}
