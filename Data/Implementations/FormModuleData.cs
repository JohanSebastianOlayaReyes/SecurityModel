using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class FormModuleData : BaseData<FormModule>, IFormModuleData
{
    public FormModuleData(ApplicationDbContext context) : base(context)
    {
        
    }
}