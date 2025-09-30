using CleanArchitecture.WebApi.Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.WebApi.Infrastructure.Identity;

public static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result)
    {
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
    }
}
