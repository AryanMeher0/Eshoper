using ekart.DTOs;

namespace ekart.Validators
{
    public class CreateUserRequestValidator
    {
        public static List<string> Validate(CreateUserRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.UserName))
                errors.Add("UserName is required");

            if (string.IsNullOrWhiteSpace(request.Email))
                errors.Add("Email is required");

            if (!request.Email.Contains("@"))
                errors.Add("Invalid Email format");

            if (string.IsNullOrWhiteSpace(request.LoginType))
                errors.Add("LoginType is required");

            return errors;
        }
    }
}