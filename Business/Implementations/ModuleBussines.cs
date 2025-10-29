namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces.Base;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

public class ModuleBusiness : BaseBusiness<Module>, IModuleBusiness
{
    private readonly IModuleData _moduleData;

    public ModuleBusiness(IModuleData moduleData, ILogger<ModuleBusiness> logger)
        : base(moduleData, logger)
    {
        _moduleData = moduleData;
    }
}
