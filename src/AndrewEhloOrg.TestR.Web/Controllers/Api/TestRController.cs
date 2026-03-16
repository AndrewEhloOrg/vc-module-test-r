using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestR.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestR.Web.Controllers.Api;

[Authorize]
[Route("api/test-r")]
public class TestRController : Controller
{
    // GET: api/test-r
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
