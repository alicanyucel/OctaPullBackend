using ErrorOr;
using MediatR;

namespace NTierArchitecture.Business.Features.ProfileImage.CreteProfilImage;

public sealed record CreateImageCommand(
   string Name,
   string FileUrl
  ) : IRequest<ErrorOr<Unit>>;

