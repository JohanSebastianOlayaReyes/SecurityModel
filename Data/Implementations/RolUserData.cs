using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class RolUserData : BaseData<UserRol>, IRolUserData
{
    public RolUserData(ApplicationDbContext context) : base(context)
    {
        
    }
}