using DCService.Application.Abstractions;
using FluentValidation;
using MediatR;

namespace DCService.Application.Common.Behaviors;

/// <summary>
/// Runs FluentValidation for MediatR requests; logs validation failures at Warning (expected client errors).
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    private readonly ILoggingService _logging;

    public ValidationBehavior(
        IEnumerable<IValidator<TRequest>> validators,
        ILoggingService logging)
    {
        _validators = validators;
        _logging = logging;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = _validators.ToList();
        if (validatorList.Count == 0)
        {
            _logging.LogTrace(
                "ValidationBehavior: no validators for {RequestType}, delegating.",
                typeof(TRequest).Name);
            return await next();
        }

        _logging.LogTrace(
            "ValidationBehavior: running {ValidatorCount} validator(s) for {RequestType}",
            validatorList.Count,
            typeof(TRequest).Name);

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validatorList.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
        if (failures.Count != 0)
        {
            var ex = new ValidationException(failures);
            _logging.LogWarning(
                ex,
                "Validation failed for {RequestType} ({FailureCount} issue(s))",
                typeof(TRequest).Name,
                failures.Count);
            throw ex;
        }

        _logging.LogTrace("ValidationBehavior: {RequestType} passed validation, invoking handler.", typeof(TRequest).Name);
        return await next();
    }
}
