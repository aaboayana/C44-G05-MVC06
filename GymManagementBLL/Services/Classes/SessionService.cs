using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class SessionService:ISessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SessionService(IUnitOfWork unitOfWork,IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public IEnumerable<SessionViewModel> GetAllSessions()
    {
        var Sessions = _unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();
        if (Sessions is null || !Sessions.Any()) return [];

        // return Sessions.Select(s => new SessionViewModel()
        // {
        //     Id = s.Id,
        //     Description = s.Description,
        //     StartDate = s.StartDate,
        //     EndDate = s.EndDate,
        //     Capacity = s.Capacity,
        //     TrainerName = s.Trainer.Name,
        //     CategoryName = s.Category.Name,
        //     AvailableSlots = s.Capacity-_unitOfWork.SessionRepository.GetCountOfBookedSlots(s.Id)
        //     //   AvailableSlots = computed=[capacity-count of booking]
        // });

        var mappedSessions= _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions);
        foreach (var sessi in mappedSessions)
        {
            sessi.AvailableSlots = sessi.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(sessi.Id);
        }

        return mappedSessions;
    }

    public SessionViewModel? GetSessionById(int sessionId)
    {
        var session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
        if (session is null ) return null;

        var mappedSession= _mapper.Map<Session,SessionViewModel>(session);
        mappedSession.AvailableSlots = mappedSession.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(mappedSession.Id);

        return mappedSession;
    }

    public bool CreateSession(CreateSessionViewModel createSession)
    {
        try
        {
            if (!IsTrainerExist(createSession.TrainerId)) return false;
            if (!IsCategoryExist(createSession.TrainerId)) return false;
            if (!IsDateTimeValid(createSession.StartDate, createSession.EndDate)) return false;

            if (createSession.Capacity > 25 || createSession.Capacity < 0) return false;

            var session = _mapper.Map<Session>(createSession);
            _unitOfWork.SessionRepository.Add(session);

            return _unitOfWork.SaveChange() > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Create session Failed{e}");
            return false;
        }
    }

    public UpdateSessionViewModel GetSessionToUpdate(int sessionId)
    {
        var session = _unitOfWork.SessionRepository.GetById(sessionId);
        if (!IsSessionAvailableForUpdating(session!)) return null;

        return _mapper.Map<UpdateSessionViewModel>(session);
    }

    public bool UpdateSession(UpdateSessionViewModel updateSession, int sessionId)
    {
        try
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (!IsSessionAvailableForUpdating(session!)) return false;
            if (!IsTrainerExist(updateSession.TrainerId)) return false;
            if (!IsCategoryExist(updateSession.TrainerId)) return false;
            if (!IsDateTimeValid(updateSession.StartDate, updateSession.EndDate)) return false;

            _mapper.Map<UpdateSessionViewModel>(session);
            session.UpdatedAt=DateTime.Now;
            
            _unitOfWork.SessionRepository.Update(session);
            
            return _unitOfWork.SaveChange() > 0;

        }
        catch (Exception e)
        {
            Console.WriteLine($"update session failed {e}");
            return false;
        }
    }

    public bool RemoveSession(int sessionId)
    {
        try
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (!IsSessionAvailableForRemoving(session!)) return false;
            
            _unitOfWork.SessionRepository.Delete(session);

            return _unitOfWork.SaveChange() > 0;



        }
        catch (Exception e)
        {
            Console.WriteLine($"remove session failed {e}");
            return false;
        }

    }


    #region Helper Methood

    private bool IsTrainerExist(int trainerId)
    {
        return _unitOfWork.GetRepository<Trainer>().GetById(trainerId) is not null;
    }
    
    private bool IsCategoryExist(int categoryId)
    {
        return _unitOfWork.GetRepository<Category>().GetById(categoryId) is not null;
    }
    
    private bool IsDateTimeValid(DateTime startDate,DateTime endDate)
    {
        return startDate < endDate;
    }

    private bool IsSessionAvailableForUpdating(Session session)
    {
        if (session is null ) return false;
        
        // if session completed -no update
        // if session started -no update
        // if session has active booking -no update

        if (session.EndDate < DateTime.Now) return false;
        if (session.StartDate <= DateTime.Now) return false;

        var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
        if (HasActiveBooking) return false;

        return true;
    }
    
    private bool IsSessionAvailableForRemoving(Session session)
    {
        if (session is null ) return false;
        
        // if session started -no delete
        if (session.StartDate <= DateTime.Now && session.EndDate>DateTime.Now) return false;
        // if session up caming -no delete

        if (session.StartDate > DateTime.Now) return false;
        // if session has active booking -no delete
        
        var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
        if (HasActiveBooking) return false;

        return true;
    }

    #endregion
}