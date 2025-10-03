using Application.Features.Auth.Users.Commands.UserLoginCommand;
using Application.Ports;
using AtomCore.Hashing;
using Domain.Auth.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Application.Features.Auth.Users.Commands.RegisterCommand;

public class RegisterCommand : IRequest<LoginCommandResponse>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string PhoneNumber { get; set; }
    public IFormFile? Photo { get; set; }
}

public class RegisterCommandHandler(IAuthPort authPort, 
    IConfiguration config,
    IFilePersisterPort filePort) : IRequestHandler<RegisterCommand, LoginCommandResponse>
{
    public async Task<LoginCommandResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var hashedPassword = Hasher.GeneratePasswordHash(request.Password);
        User user = User.ForCreate(request.FirstName, request.LastName, request.Email, request.PhoneNumber,hashedPassword.Hash, hashedPassword.Salt);

        if (request.Photo != null)
        {
            string token = Guid.NewGuid().ToString();
            await filePort.Save(
                config["MinIO:Buckets:ProfileImages"]!,
                token,
                request.Photo
            );
            user.ProfileImageToken = token;
        }

        await authPort.Add(user);

        return new();
    }
}
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    
}