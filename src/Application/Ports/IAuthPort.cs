using AttributeInjection.Attributes.ForAbstracts;
using Domain.Auth.Entities;

namespace Application.Ports;
[Scoped]
public interface IAuthPort
{
    public Task<User> Add(User user);
}