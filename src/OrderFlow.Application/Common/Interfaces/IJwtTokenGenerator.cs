using OrderFlow.Application.Common.Models;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    TokenResult GenerateToken(User user);
}
