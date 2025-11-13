using AutoMapper;
using RealTimeCollaborativeApp.Dtos.Practice;
using RealTimeCollaborativeApp.Models;


namespace RealTimeCollaborativeApp.Mapping
{
    public class PracticeProfile : AutoMapper.Profile
    {
        public PracticeProfile()
        {
            CreateMap<Practice, PracticeResponseDto>()
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => 
                    src.PracticeTags != null 
                        ? src.PracticeTags.Select(pt => pt.Tag).ToList() 
                        : new List<Tag>()))
                .ForMember(dest => dest.Testcases, opt => opt.MapFrom(src => 
                    src.PracticeTestcases != null 
                        ? src.PracticeTestcases.Select(pt => pt.Testcase).ToList() 
                        : new List<Testcase>()))
                .ForMember(dest => dest.Hints, opt => opt.MapFrom(src => 
                    src.PracticeHints != null 
                        ? src.PracticeHints.Select(ph => ph.Hint).ToList() 
                        : new List<Hint>()));
         
            // Related entity mappings - exclude unwanted fields
            CreateMap<Tag, TagDto>()
                .ForMember(dest => dest.TagId, opt => opt.MapFrom(src => src.TagId))
                .ForMember(dest => dest.TagName, opt => opt.MapFrom(src => src.TagName));

        }
    }
}