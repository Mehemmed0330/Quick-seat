using FluentValidation;
using MediatR;

namespace Application.Features.Auth.Users.Commands.UserLoginCommand;

public class LoginCommand : IRequest<LoginCommandResponse>
{
    
}

public class LoginCommandResponse
{
    
    
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginCommandResponse>
{
    public async Task<LoginCommandResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    
}