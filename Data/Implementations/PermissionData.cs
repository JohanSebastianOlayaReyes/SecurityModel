using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class PemissionData : BaseData<Permission>, IPermissionData
{
    public PemissionData(ApplicationDbContext context) : base(context)
    {

    }
    
    
}