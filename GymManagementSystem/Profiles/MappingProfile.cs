using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Membership;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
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
         .ForMember(dest => dest.Phone,
             opt => opt.MapFrom(src => src.PhoneNumber))
         .ForMember(dest => dest.DateOfBirth,
             opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
         .ForMember(dest => dest.address, opt => opt.MapFrom(src => new Address
         {
             BuildingNo = src.BuildingNo,
             Street = src.Street,
             City = src.City
         }));
            CreateMap<Member,MemberUpdateViewModel>()
                .ForMember(dist => dist.BuildingNo, opt => opt.MapFrom(src => src.address.BuildingNo))
                .ForMember(dist => dist.Street, opt => opt.MapFrom(src => src.address.Street))
                .ForMember(dist => dist.City, opt => opt.MapFrom(src => src.address.City))
                .ForMember(dist => dist.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                   .ForMember(dest => dest.DateOfBirth,
        opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)));


            CreateMap<MemberUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Phone,
                    opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
                .ForMember(dest => dest.address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.address ??= new Address();
                    dest.address.BuildingNo = src.BuildingNo;
                    dest.address.Street = src.Street;
                    dest.address.City = src.City;
                });

         



        }


        private void MapMembership()
        {
            CreateMap<Memberships, MembershipViewModel>()
                .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.MemberId))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.status.ToString()));
        }
    }
}
