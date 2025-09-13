using ClaseCassandraAPI.DTO;
using FluentValidation.Results;

namespace ClaseCassandraAPI.Validations
{
    public static class Extensions
    {
        public static ErrorValidationDTO[] ErrorMessagesToArray(this ValidationResult result)
        {
            return result.Errors.Select(error => new ErrorValidationDTO{
                PropertyName = error.PropertyName,
                ErrorMessage = error.ErrorMessage,

            }).ToArray();
        }
    }
}
