using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace POSHCOLLECTIONBYSYFUL.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public abstract class AdminBaseController : Controller { }
}