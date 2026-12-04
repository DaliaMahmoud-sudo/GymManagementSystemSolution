using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModel.Member;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, membersDetailsViewModel>()
                .ForMember(dest => dest.gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.address.BuildingNo}- {src.address.Street}- {src.address.City}"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src => src.MembershipSubscriptions.FirstOrDefault().StartDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => src.MembershipSubscriptions.FirstOrDefault().EndDate.ToString("yyyy-MM-dd")))

                .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore())
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MembershipSubscriptions.FirstOrDefault().Plan.Name));

            CreateMap<MemberCreateViewModel, Member>()
                .ForMember(dist => dist.address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNo = src.BuildingNo,
                    Street = src.Street,
                    City = src.City
                }));


        }
    }
}
