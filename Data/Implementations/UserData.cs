using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class UserData : BaseData<User>, IUserData
{
    public UserData(ApplicationDbContext context) : base(context) { }
}