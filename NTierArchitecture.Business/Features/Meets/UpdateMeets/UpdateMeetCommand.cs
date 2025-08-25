using MediatR;

namespace NTierArchitecture.Business.Features.Meets.UpdateMeets;

public sealed record UpdateMeetCommand(
Guid Id,
string Name,
DateTime StartTime,
string Description,
string FileUrl,
DateTime EndTime) : IRequest;
