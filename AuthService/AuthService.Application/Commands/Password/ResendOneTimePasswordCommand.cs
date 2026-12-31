using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public record ResendOneTimePasswordCommand(int UserId) : IRequest<PasswordResponse>;



