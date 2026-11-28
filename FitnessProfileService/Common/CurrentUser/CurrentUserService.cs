using System.Security.Claims;

namespace FitnessProfileService.Common.CurrentUser
{
    public sealed class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string UserId
        {
            get
            {
                var userId = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue("sub");

                return !string.IsNullOrWhiteSpace(userId) ? userId : throw new UnauthorizedAccessException("The authenticated user ID could not be determined.");
            }
        }

    }
}
