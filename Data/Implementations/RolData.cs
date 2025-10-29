using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class RolData : BaseData<Rol>, IRolData
{
    public RolData(ApplicationDbContext context) : base(context)
    {
        
    }
}