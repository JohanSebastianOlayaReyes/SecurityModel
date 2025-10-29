using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class PersonController : BaseController<Person>
    {
        public PersonController(IPersonBusiness personBusiness) : base(personBusiness) { }
    }
}
