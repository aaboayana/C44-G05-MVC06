using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDL.Entities;
using GymManagementDL.Entities.Enums;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class MemberService:IMemberService
{
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(IUnitOfWork _unitOfWork)
    {
        this._unitOfWork = _unitOfWork;
    }
    public IEnumerable<MemberViewModel> GetAllMember()
    {
        var members = _unitOfWork.GetRepository<Member>().GetAll() ;
        if (members is null || !members.Any()) return [];

        #region Manual Mapping

        // var memberViewModels = new List<MemberViewModel>();
        //
        // foreach (var member in members)
        // {
        //     var memberViewModel = new MemberViewModel()
        //     {
        //         Id = member.Id,
        //         Name = member.Name,
        //         Phone = member.Phone,
        //         Photo = member.Photo,
        //         Email = member.Email,
        //         Gender = member.Gender.ToString(),
        //     };
        //     memberViewModels.Add(memberViewModel);
        // }
        

        #endregion

        #region way02

        var MemberViewModels = members.Select(m => new MemberViewModel()
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Phone = m.Phone,
            Photo = m.Photo,
            Gender = m.Gender.ToString(),
        });
        return MemberViewModels;
        #endregion
    }

    public bool CreateMember(CreateMemberViewModel createdMember)
    {
        try
        {
            if (IsEmailExist(createdMember.Email) || IsPhoneExist(createdMember.Phone)) return false;

            var member = new Member()
            {
                Name = createdMember.Name,
                Email = createdMember.Email,
                Phone = createdMember.Phone,
                Gender = createdMember.Gender,
                DateOfBirth = createdMember.DateOfBirth,
                Address = new Address()
                {
                    BuildingNumber = createdMember.BuildingNumber,
                    City = createdMember.City,
                    Street = createdMember.Street,
                },
                HealthRecord = new HealthRecord()
                {
                    BloodType = createdMember.HealthRecordView.BloodType,
                    Height = createdMember.HealthRecordView.Height,
                    Weight = createdMember.HealthRecordView.Weight,
                    Note = createdMember.HealthRecordView.Note
                }
            };

            _unitOfWork.GetRepository<Member>().Add(member);
            return _unitOfWork.SaveChange()>0;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    public MemberViewModel? GetMemberDetails(int MemberId)
    {
        var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (member is null) return null;

        var ViewModel = new MemberViewModel()
        {
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Address = $"{member.Address.BuildingNumber} -{member.Address.Street} -{member.Address.City}",
            Photo = member.Photo,
        };

        var ActiveMembership = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == MemberId && x.Status == "Active")
            .FirstOrDefault();

        if (ActiveMembership is not null)
        {
            ViewModel.MemberShipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
            ViewModel.MemberShipEndDate = ActiveMembership.EndDate.ToShortDateString();
            var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMembership.PlanId);
            ViewModel.PlanName = plan?.Name;
        }

        return ViewModel;
    }

    public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
    {
        var memberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);

        if (memberHealthRecord is null) return null;
        else
            return new HealthRecordViewModel()
            {
                BloodType = memberHealthRecord.BloodType,
                Height = memberHealthRecord.Height,
                Weight = memberHealthRecord.Weight,
                Note = memberHealthRecord.Note
            };
    }

    public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
    {
        var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (member is null) return null;

        return new MemberToUpdateViewModel()
        {
            Email = member.Email,
            Name = member.Name,
            Phone = member.Phone,
            Photo = member.Photo,
            BuildingNumber = member.Address.BuildingNumber,
            City = member.Address.City,
            Street = member.Address.City
        };
    }

    public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel updatedMember)
    {
        try
        {
          
            if (IsEmailExist(updatedMember.Email) || IsPhoneExist(updatedMember.Phone)) return false;

            var MemberToUpdate = _unitOfWork.GetRepository<Member>().GetById(Id);
            if (MemberToUpdate is null) return false;

            MemberToUpdate.Email = updatedMember.Email;
            MemberToUpdate.Phone = updatedMember.Phone;
            MemberToUpdate.Address.BuildingNumber = updatedMember.BuildingNumber;
            MemberToUpdate.Address.City = updatedMember.City;
            MemberToUpdate.Address.Street = updatedMember.Street;
            MemberToUpdate.UpdatedAt=DateTime.Now;
             _unitOfWork.GetRepository<Member>().Update(MemberToUpdate);
             return _unitOfWork.SaveChange() > 0;


        }
        catch (Exception e)
        {
            return false;
        }
        
        
    }

    public bool RemoveMember(int MemberId)
    {
        var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (member is not null) return false;
        var HasActiveMemberSession = _unitOfWork.GetRepository<MemberSession>().GetAll(x => x.MemberId == MemberId && x.Session.StartDate>DateTime.Now).Any();

        if (HasActiveMemberSession) return false;

        var memberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == MemberId);
        try
        {
            if (memberShip.Any())
            {
                foreach (var m in memberShip)
                {
                    _unitOfWork.GetRepository<MemberShip>().Delete(m);
                }
            }

            _unitOfWork.GetRepository<Member>().Delete(member);
            return _unitOfWork.SaveChange() > 0;
        }
        catch (Exception e)
        {
            return false;
        }

    }

    #region Helper Methood

    private bool IsEmailExist(string email)
    {
       return  _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == email).Any();
    }

    private bool IsPhoneExist(string phone)
    {
        return _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == phone).Any();
    }

    #endregion
}