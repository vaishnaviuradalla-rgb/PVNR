namespace PVNR_VETERINARY.Helpers
{
    public class Validatepdf
    {
        public static string ValidateFile(IFormFile file)
        {
            //if (file == null)
            //    return "Please select a file.";

            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
                return "Only PDF files are allowed.";

            if (file.Length > 1048576)
                return "File size must not exceed 1 MB.";

            return "";
        }
    }
}
