using AutoMapper;
using NTierArchitecture.Business.Features.Meets.CreateMeets;
using NTierArchitecture.Business.Features.Meets.UpdateMeets;
using NTierArchitecture.Entities.Models;

namespace NTierArchitecture.Business.Mapper;

internal sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateMeetCommand, Meet>().ReverseMap();
        CreateMap<UpdateMeetCommand,Meet>().ReverseMap();
    //    CreateMap<CreateImageCommand,Image>().ReverseMap();
    //    CreateMap<CreatDocumentsCommand,Document>().ReverseMap();

    }
}