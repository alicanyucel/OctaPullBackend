using MediatR;

namespace NTierArchitecture.Business.Features.Meets.RemoveMeetsById;

public sealed record RemoveMeetsByIdCommand(
Guid Id) : IRequest;
