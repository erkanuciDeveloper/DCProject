namespace DCService.API.Models
{
    public class NotFoundException : Exception
    {
        public string? ResourceName { get; }
        public object? ResourceId { get; }

        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string resourceName, object resourceId)
            : base($"Resource '{resourceName}' with ID '{resourceId}' was not found.")
        {
            ResourceName = resourceName;
            ResourceId = resourceId;
        }

        public NotFoundException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
