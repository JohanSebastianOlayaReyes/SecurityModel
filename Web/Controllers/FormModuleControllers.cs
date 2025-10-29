using Business.Interfaces;
using Entity.Model;

namespace Presentation.Controllers
{
    public class FormModuleController : BaseController<FormModule>
    {
        public FormModuleController(IFormModuleBusiness formModuleBusiness) : base(formModuleBusiness) { }
    }
}
