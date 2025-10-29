using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class RolFormPermissionData : BaseData<RolFormPermission>, IRolFormPermissionData
{
    public RolFormPermissionData(ApplicationDbContext context) : base(context)
    {
        
    }
}