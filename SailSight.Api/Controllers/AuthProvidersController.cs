using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SailSight.Api.Auth;
using SailSight.Shared.Dtos.Auth;

namespace SailSight.Api.Controllers;

[ApiController, AllowAnonymous]
[Route("api/v1/auth/providers")]
public class AuthProvidersController(AuthOptions options) : ControllerBase
{
    [HttpGet]
    public ActionResult<AuthProvidersDto> Get() =>
        Ok(new AuthProvidersDto(!options.IsSingleUser && options.Local.Enabled, options.Mode));
}
