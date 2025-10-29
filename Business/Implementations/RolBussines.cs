namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces.Base;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

public class RolBusiness : BaseBusiness<Rol>, IRolBusiness
{
    private readonly IRolData _rolData;

    public RolBusiness(IRolData rolData, ILogger<RolBusiness> logger)
        : base(rolData, logger)
    {
        _rolData = rolData;
    }
}
