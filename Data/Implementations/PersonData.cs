using Data.Implementations.Base;
using Data.Interfaces;
using Entity.Context;
using Entity.Model;

namespace Data.Implementations;

public class PersonData : BaseData<Person>, IPersonData
{
    public PersonData(ApplicationDbContext context) : base(context)
    {

    }
    
    // metodos especificos 
}