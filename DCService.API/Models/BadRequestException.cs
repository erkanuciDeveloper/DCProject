namespace DCService.API.Models
{
    public class BadRequestException : Exception
    {
        // Add this property to store validation errors
        public IDictionary<string, string[]> ValidationErrors { get; }

        // Existing constructors
        public BadRequestException(string message) : base(message)
        {
            ValidationErrors = new Dictionary<string, string[]>();
        }

        public BadRequestException(string message, Exception innerException)
            : base(message, innerException)
        {
            ValidationErrors = new Dictionary<string, string[]>();
        }

        // NEW: Add this constructor to accept validation errors
        public BadRequestException(string message, IDictionary<string, string[]> validationErrors)
            : base(message)
        {
            ValidationErrors = validationErrors ?? new Dictionary<string, string[]>();
        }

        // Optional: Constructor with just validation errors
        public BadRequestException(IDictionary<string, string[]> validationErrors)
            : this("Bad request", validationErrors)
        {
        }
    }
}
