namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces.Base;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

public class FormBusiness : BaseBusiness<Form>, IFormBusiness
{
    private readonly IFormData _formData;

    public FormBusiness(IFormData formData, ILogger<FormBusiness> logger)
        : base(formData, logger)
    {
        _formData = formData;
    }
}
