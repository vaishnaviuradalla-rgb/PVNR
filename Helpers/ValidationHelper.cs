using System.Reflection;
using System.Text.RegularExpressions;

namespace PVNR_VETERINARY.Helpers
{
    public static class ValidationHelper
    {
        //public static bool IsValidMobile(string mobile)
        //{
        //    return !string.IsNullOrEmpty(mobile)
        //           && mobile.Length == 10
        //           && mobile.All(char.IsDigit);
        //}

        public static bool IsValidMobile(string mobile)
        {
            return !string.IsNullOrEmpty(mobile)
                   && Regex.IsMatch(mobile, @"^[6-9]\d{9}$");
        }


        public static bool IsValidPercentage(double? percentage)
        {
            return percentage >= 1 && percentage <= 100;
        }

        public static string GetGenderCode(string gender)
        {
            if (string.IsNullOrEmpty(gender))
                return "";

            return gender.ToUpper() switch
            {
                "MALE" => "M",
                "FEMALE" => "F",
                _ => "O"
            };
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, pattern);
        }

        public static bool IsDropdownSelected(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsAlphaNumeric(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value, @"^[a-zA-Z0-9\s]+$");
        }

        public static bool IsPdfFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            string extension = Path.GetExtension(file.FileName).ToLower();

            return extension.Equals(".pdf",
                StringComparison.OrdinalIgnoreCase);
        }

        public static string ValidatePdfFile(IFormFile file, string fileName)
        {
            if (file == null || file.Length == 0)
            {
                return $"Please Upload {fileName}";
            }

            string extension = Path.GetExtension(file.FileName).ToLower();

            if (extension != ".pdf")
            {
                return $"{fileName} must be PDF only";
            }

            return "";
        }


        public static bool IsValidPercentage(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value, @"^(100(\.0{1,2})?|[0-9]{1,2}(\.[0-9]{1,2})?)$");
        }

        public static bool IsCheckboxChecked(bool isChecked)
        {
            return isChecked;
        }

        public static bool IsValidCourse(int courseId)
        {
            return courseId > 0;
        }

        public static bool IsValidAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            if (address.Length < 10 || address.Length > 1000)
                return false;

            return Regex.IsMatch(address, @"^[a-zA-Z0-9\s,./#\-()]+$");
        }

    }
}
