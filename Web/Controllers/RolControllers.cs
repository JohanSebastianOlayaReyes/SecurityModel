using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class RolController : BaseController<Rol>
    {
        public RolController(IRolBusiness rolBusiness) : base(rolBusiness) { }
    }
}
