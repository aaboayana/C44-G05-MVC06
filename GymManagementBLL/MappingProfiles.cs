using AutoMapper;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDL.Entities;

namespace GymManagementBLL;

public class MappingProfiles:Profile
{
    public MappingProfiles()
    {
        MapSession();

    }

    private void MapSession()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(dest => dest.CategoryName, option =>
            {
                option.MapFrom(src => src.Category.Name);
            }).ForMember(dest => dest.TrainerName, option =>
            {
                option.MapFrom(src => src.Trainer.Name);
            }).ForMember(dest => dest.AvailableSlots, option =>
            {
                option.Ignore();
            });

        CreateMap<SessionViewModel, Session>();
        CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
    }

    // private void MapMember()
    // {
    //     CreateMap<CreateMemberViewModel, Member>()
    //         .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
    //         {
    //             BuildingNumber = src.BuildingNumber,
    //             City = src.City,
    //             Street = src.Street
    //         }));
    }
