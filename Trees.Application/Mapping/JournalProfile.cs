using AutoMapper;
using Trees.Domain.Dto;

namespace Trees.Application.Mapping
{
    public class JournalProfile : Profile
    {
        public JournalProfile()
        {
            CreateMap<JournalItemShort, Models.JournalItemShort>();

            CreateMap<Domain.Entities.JournalItem, Models.JournalItem>();
        }
    }
}
