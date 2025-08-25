using MediatR;
using NTierArchitecture.Entities.Models;

namespace NTierArchitecture.Business.Features.Meets.GetMeets;

public sealed record GetMeetsQuery() : IRequest<List<Meet>>;
