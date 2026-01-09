using AutoMapper;
using NGNWalks.API.Models.Domain;
using NGNWalks.API.Models.DTO.Request;
using NGNWalks.API.Models.DTO;

namespace NGNWalks.API.Mapping
{
    public class AutoMapperProfiles:Profile 
    {
        public AutoMapperProfiles()
        {
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<AddRegionRequestDto, Region>().ReverseMap();
            CreateMap<UpdateRegionRequestDto, Region>().ReverseMap();
            CreateMap<AddWalksRequestDto, Walk>().ReverseMap();
            CreateMap<Walk, WalkDto>().ReverseMap();
            CreateMap<Difficulty, DifficultyDto>().ReverseMap();
        }
    }
    
}
