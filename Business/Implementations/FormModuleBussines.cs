namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

/// <summary>
/// Capa de negocio para la entidad FormModule.
/// Hereda la funcionalidad base sin métodos personalizados.
/// </summary>
public class FormModuleBusiness : BaseBusiness<FormModule>, IFormModuleBusiness
{
    private readonly IFormModuleData _formModuleData;

    public FormModuleBusiness(IFormModuleData formModuleData, ILogger<FormModuleBusiness> logger)
        : base(formModuleData, logger)
    {
        _formModuleData = formModuleData;
    }
}
