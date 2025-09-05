using AutoMapper;
using Trees.API.Models.Journal;
using Trees.Application.Models;

namespace Trees.API.Mapping
{
    public class JournalProfile: Profile
    {
        public JournalProfile()
        {
            CreateMap<JournalItem, MJournal>()
                .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.StackTrace));

            CreateMap<JournalItemShort, MJournalInfo>()
                .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Id)); ;
        }
    }
}
