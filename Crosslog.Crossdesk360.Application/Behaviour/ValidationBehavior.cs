using Crosslog.Crossdesk360.Common.Shared;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Behaviour
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken))
                );

                var failures = validationResults
                    .SelectMany(r => r.Errors)
                    .Where(f => f != null)
                    .ToList();

                if (failures.Count != 0)
                {
                    var structuredErrors = failures
                        .Select(f => new ValidationError(f.PropertyName, f.ErrorMessage))
                        .ToList();

                    var error = new Error(
                        Code: "Validation.Failed",
                        Description: "One or more validation errors occurred.",
                        Status: (int)HttpStatusCode.BadRequest
                    );

                    if (typeof(TResponse) == typeof(Result))
                    {
                        object result = Result.Failure(structuredErrors, error);
                        return (TResponse)result;
                    }

                    var resultType = typeof(TResponse);
                    var isGenericResult = resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>);

                    if (isGenericResult)
                    {
                        var genericArgument = resultType.GenericTypeArguments.First();
                        var failureMethod = typeof(Result<>)
                            .MakeGenericType(genericArgument)
                            .GetMethod(nameof(Result<object>.Failure), new[] { typeof(List<ValidationError>), typeof(Error) });

                        object? failureResult = failureMethod?.Invoke(null, new object[] { error, structuredErrors });
                        return (TResponse)failureResult!;
                    }

                    throw new InvalidOperationException("ValidationBehavior could not create a failure Result.");
                }
            }

            return await next();
        }
    }
}
