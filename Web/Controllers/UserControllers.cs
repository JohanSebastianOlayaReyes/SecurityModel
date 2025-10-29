using Business.Interfaces.Base;
using Entity.Model;

namespace Presentation.Controllers
{
    public class UserController : BaseController<User>
    {
        public UserController(IUserBusiness userBusiness) : base(userBusiness) { }
    }
}
