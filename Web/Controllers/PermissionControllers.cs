using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class PermissionController : BaseController<Permission>
    {
        public PermissionController(IPermissionBusiness permissionBusiness) : base(permissionBusiness) { }
    }
}
