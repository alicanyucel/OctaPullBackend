using AutoMapper;
using ErrorOr;
using MediatR;
using NTierArchitecture.Entities.Models;
using NTierArchitecture.Entities.Repositories;
using NTierArchitecture.Entities.Services;

namespace NTierArchitecture.Business.Features.Meets.CreateMeets;

internal sealed class CreateMeetCommandHandler : IRequestHandler<CreateMeetCommand, ErrorOr<Unit>>
{
    private readonly IMeetRepository _meetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    private readonly IMeetStartEmailScheduler _meetStartEmailScheduler;

    public CreateMeetCommandHandler(
        IMeetRepository meetRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEmailService emailService,
        IMeetStartEmailScheduler meetStartEmailScheduler)
    {
        _meetRepository = meetRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _emailService = emailService;
        _meetStartEmailScheduler = meetStartEmailScheduler;
    }

    public async Task<ErrorOr<Unit>> Handle(CreateMeetCommand request, CancellationToken cancellationToken)
    {
        var isMeetNameExists = await _meetRepository.AnyAsync(p => p.Name == request.Name, cancellationToken);
            
        if (isMeetNameExists)
        {
            return Error.Conflict("NameIsExists", "Bu toplantı daha önce oluşturulmuş!");
        }

        Meet meet = _mapper.Map<Meet>(request);

        await _meetRepository.AddAsync(meet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        
        _meetStartEmailScheduler.Schedule(meet);
        try
        {
            await _emailService.SendEmailAsync(
                to: "yucelalican30@gmail.com", 
                subject: $"Toplantı Oluşturuldu: {meet.Name}",
                body: $"<p>{meet.Name} toplantısı oluşturuldu.<br/>Başlangıç: {meet.StartTime:dd.MM.yyyy HH:mm}<br/>Bitiş: {meet.EndTime:dd.MM.yyyy HH:mm}</p>");
        }
        catch
        {
            
        }

        return Unit.Value;
    }
}
