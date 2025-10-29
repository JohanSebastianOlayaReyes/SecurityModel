namespace Business.Implementations;

using Business.Implementations.Base;
using Business.Interfaces.Base;
using Data.Interfaces;
using Entity.Model;
using Microsoft.Extensions.Logging;

public class UserRolBusiness : BaseBusiness<UserRol>, IUserRolBusiness
{
    private readonly IRolUserData _userRolData;

    public UserRolBusiness(IRolUserData userRolData, ILogger<UserRolBusiness> logger)
        : base(userRolData, logger)
    {
        _userRolData = userRolData;
    }
}
