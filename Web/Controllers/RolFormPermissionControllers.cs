using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class RolFormPermissionController : BaseController<RolFormPermission>
    {
        public RolFormPermissionController(IRolFormPermissionBusiness business) : base(business) { }
    }
}
