using ErrorOr;
using MediatR;

namespace NTierArchitecture.Business.Features.Meets.CreateMeets;

public sealed record CreateMeetCommand(
    string Name,
    string FileUrl,
    string Description,
    DateTime StartTime,
    DateTime EndTime) : IRequest<ErrorOr<Unit>>;
