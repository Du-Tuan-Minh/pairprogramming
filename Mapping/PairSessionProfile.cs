using AutoMapper;
using RealTimeCollaborativeApp.Dtos.Pairprogramming;
using RealTimeCollaborativeApp.Models;


namespace RealTimeCollaborativeApp.Mapping
{

    public class PairSessionProfile : AutoMapper.Profile
    {
        public PairSessionProfile()
        {
            // Session to DTO mappings
            CreateMap<Session, PairSessionDto>()
                .ForMember(dest => dest.ParticipantIds, opt => opt.MapFrom(src => src.Participants.Select(p => p.UserId)));

            CreateMap<Session, PairSessionHistoryItemDto>();

            // DTO to Entity mappings
            CreateMap<PairSessionCreateDto, Session>()
                .ForMember(dest => dest.SessionId, opt => opt.Ignore())
                .ForMember(dest => dest.CreateAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.ExpireAt, opt => opt.MapFrom(src => DateTime.Now.AddMinutes(Math.Min(60, Math.Max(1, src.ExpireMinutes)))))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));

            // For submission mappings
            CreateMap<Submission, PracticeInSessionItemDto>()
                .ForMember(dest => dest.PracticeId, opt => opt.MapFrom(src => src.PracticeSubmission.PracticeId))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.PracticeSubmission.Practice.Title))
                .ForMember(dest => dest.LastSubmittedAt, opt => opt.MapFrom(src => src.SubmitTime))
                .ForMember(dest => dest.SubmissionCount, opt => opt.Ignore());

            CreateMap<Submission, PracticeSubmissionItemDto>();

            CreateMap<User, PairProgrammingUserDto>()
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.Profile.FirstName))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.Profile.LastName))
                .ForMember(d => d.CodeLanguageId, o => o.Ignore())
                .ForMember(d => d.CodeLanguageName, o => o.Ignore());
        }
    }
}