using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class ModuleData : BaseData<Module>, IModuleData
{
    public ModuleData(ApplicationDbContext context) : base(context)
    {
        
    }
}