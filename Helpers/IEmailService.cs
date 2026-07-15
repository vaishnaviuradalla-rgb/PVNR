namespace PVNR_VETERINARY.Helpers
{
    public interface IEmailService
    {
        Task<bool> SendMail(string email, string name, string referenceId, string amount, string fromCETName, string subjectCET, string teamName);
        
    }
}
