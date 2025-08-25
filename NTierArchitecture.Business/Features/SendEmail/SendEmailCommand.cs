

using MediatR;

namespace NTierArchitecture.Business.Features.SendEmail;

public record SendEmailCommand(string To, string Subject, string Body) : IRequest;
