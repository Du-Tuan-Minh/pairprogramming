using AutoMapper;
using RealTimeCollaborativeApp.Mapping;
using RealTimeCollaborativeApp.Dtos;
using RealTimeCollaborativeApp.Dtos.Common;
using RealTimeCollaborativeApp.Dtos.PracticeSubmissions;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Utils;
using System.Management;

namespace RealTimeCollaborativeApp.Mapping
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {

            CreateMap(typeof(PagedResult<>), typeof(PagedResult<>))
                .ConvertUsing(typeof(PagedResultConverter<,>));

            CreateMap<Submission, PracticeSubmissionListDto>()
                .ForMember(d => d.Practice, opt => opt.MapFrom(s => new NameSubmissionDto
                {
                    Id = s.PracticeSubmission.PracticeId,
                    Name = s.PracticeSubmission.Practice.Title
                }))
                .ForMember(d => d.CodeLanguage, opt => opt.MapFrom(s => s.CodeLanguageId.HasValue
                    ? new NameIntSubmissionDto { Id = s.CodeLanguageId.Value, Name = s.CodeLanguage.Name }
                    : null));
            CreateMap<Submission, PracticeSubmissionDetailDto>()
                .ForMember(d => d.Practice, opt => opt.MapFrom(s => new NameSubmissionDto
                {
                    Id = s.PracticeSubmission.PracticeId,
                    Name = s.PracticeSubmission.Practice.Title
                }))
                .ForMember(d => d.CodeLanguage, opt => opt.MapFrom(s => s.CodeLanguageId.HasValue
                    ? new NameIntSubmissionDto { Id = s.CodeLanguageId.Value, Name = s.CodeLanguage.Name }
                    : null))
                .ForMember(d => d.Tags, opt => opt.MapFrom(s => s.SubmissionTags != null
                    ? s.SubmissionTags.Select(t => new NameSubmissionDto { Id = t.TagId, Name = t.Tag.TagName })
                    : Enumerable.Empty<NameSubmissionDto>()));

            // Create DTOs -> Submission (for service CreateAsync)
            CreateMap<PracticeSubmissionCreateDto, Submission>()
                .ForMember(d => d.SubmissionId, opt => opt.Ignore())
                .ForMember(d => d.IsSolution, opt => opt.MapFrom(_ => false))
                .ForMember(d => d.SubmitTime, opt => opt.MapFrom(_ => DateTime.Now));
        }

    }
}
