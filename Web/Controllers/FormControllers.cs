using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class FormController : BaseController<Form>
    {
        public FormController(IFormBusiness formBusiness) : base(formBusiness) { }
    }
}
