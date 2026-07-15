namespace PVNR_VETERINARY.Middleware
{
    public class CustomExceptions
    {
        public class NotFoundException : AppException
        {
            public NotFoundException(string message) : base(message,"NOT_FOUND",404) { }
        }

        public class ValidationException : AppException
        {
            public ValidationException(string message) : base(message, "VALIDATION_ERROR",400) { }
        }

        public class UnauthorizedException : AppException
        {
            public UnauthorizedException(string message) : base(message, "UNAUTHORIZED", 401) { }
        }

        public class ForbiddenException : AppException
        {
            public ForbiddenException(string message) : base(message, "FORBIDDEN", 403)
            {

            }
        }

        public class ConflictException : AppException
        {
            public ConflictException(string message) : base(message, "CONFLICT", 409) { }
        }


    }
}
