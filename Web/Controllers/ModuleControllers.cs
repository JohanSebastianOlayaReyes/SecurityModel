using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class ModuleController : BaseController<Module>
    {
        public ModuleController(IModuleBusiness moduleBusiness) : base(moduleBusiness) { }
    }
}
