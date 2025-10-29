namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces.Base;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

public class PermissionBusiness : BaseBusiness<Permission>, IPermissionBusiness
{
    private readonly IPermissionData _permissionData;

    public PermissionBusiness(IPermissionData permissionData, ILogger<PermissionBusiness> logger)
        : base(permissionData, logger)
    {
        _permissionData = permissionData;
    }
}
