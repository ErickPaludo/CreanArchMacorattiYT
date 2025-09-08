using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.Application.Behavior
{
    public class ValidationBehavior<TResquest, TResponse> : IPipelineBehavior<TResquest, TResponse> where TResquest : IRequest<TResponse>
    {
        private readonly IValidator<TResquest> _validator;
        public ValidationBehavior(IValidator<TResquest> validator)
        {
            _validator = validator;
        }
        public async Task<TResponse> Handle(TResquest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if(_validator is null)
                return await next();

            var validation = _validator.ValidateAsync(request, cancellationToken);

            if(!validation.Result.IsValid)
                throw new ValidationException(validation.Result.Errors);
            return await next();
        }
    }
}
