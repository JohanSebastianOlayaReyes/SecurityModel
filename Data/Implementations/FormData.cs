using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class FormData : BaseData<Form>, IFormData
{
    public FormData(ApplicationDbContext context) : base(context)
    {
          
    }

}