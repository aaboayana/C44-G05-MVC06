using GymManagementBLL.ViewModels.MemberViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMember();
    bool CreateMember(CreateMemberViewModel createdMember);
    MemberViewModel? GetMemberDetails(int MemberId);
    HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId);
    MemberToUpdateViewModel? GetMemberToUpdate(int MemberId);
    bool UpdateMemberDetails(int Id, MemberToUpdateViewModel updatedMember);

    bool RemoveMember(int MemberId);
}