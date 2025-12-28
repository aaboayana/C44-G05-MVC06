using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDL.Entities;
using GymManagementDL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;

    public TrainerService(IUnitOfWork _unitOfWork)
    {
        this._unitOfWork = _unitOfWork;
    }
    
    
    public IEnumerable<TrainerViewModel> GetAllTrainer()
    {
        var trainer = _unitOfWork.GetRepository<Trainer>().GetAll() ;
        if (trainer is null || !trainer.Any()) return [];
        
        
        var TrainerViewModels = trainer.Select(m => new TrainerViewModel()
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Phone = m.Phone,
            Specialization = m.Specialties.ToString(),
        });
        return TrainerViewModels;
    }

    public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
    {
        try
        {
          
            if (IsEmailExist(createdTrainer.Email) || IsPhoneExist(createdTrainer.Phone)) return false;

            var trainer = new Trainer()
            {
                Name = createdTrainer.Name,
                Email = createdTrainer.Email,
                Phone = createdTrainer.Phone,
                Gender = createdTrainer.Gender,
                DateOfBirth = createdTrainer.DateOfBirth,
                Specialties = createdTrainer.Specialties,
                
                Address = new Address()
                {
                    BuildingNumber = createdTrainer.BuildingNumber,
                    City = createdTrainer.City,
                    Street = createdTrainer.Street,
                },
              
            };

            _unitOfWork.GetRepository<Trainer>().Add(trainer);
            return _unitOfWork.SaveChange()>0;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    public TrainerViewModel? GetTrainerDetails(int TrainerId)
    {
        var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
        if (trainer is null) return null;

        var viewTrainer = new TrainerViewModel()
        {
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
            Address = $"{trainer.Address.BuildingNumber} -{trainer.Address.Street} -{trainer.Address.City}",

        };
        
        return viewTrainer;
    }

    public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
    {
        var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
        if (trainer is null) return null;

        return new TrainerToUpdateViewModel()
        {
            Email = trainer.Email,
            Phone = trainer.Phone,
            BuildingNumber = trainer.Address.BuildingNumber,
            City = trainer.Address.City,
            Street = trainer.Address.City,
            Specialties = trainer.Specialties
            
        };
    }

    public bool UpdateTrainerDetails(int Id, TrainerToUpdateViewModel updatedTrainer)
    {
        try
        {
          
            if (IsEmailExist(updatedTrainer.Email) || IsPhoneExist(updatedTrainer.Phone)) return false;

            var TrainerToUpdate = _unitOfWork.GetRepository<Trainer>().GetById(Id);
            if (TrainerToUpdate is null) return false;

            TrainerToUpdate.Email = updatedTrainer.Email;
            TrainerToUpdate.Phone = updatedTrainer.Phone;
            TrainerToUpdate.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            TrainerToUpdate.Address.City = updatedTrainer.City;
            TrainerToUpdate.Address.Street = updatedTrainer.Street;
            TrainerToUpdate.Specialties = updatedTrainer.Specialties;
            TrainerToUpdate.UpdatedAt=DateTime.Now;
            _unitOfWork.GetRepository<Trainer>().Update(TrainerToUpdate);
            return _unitOfWork.SaveChange() > 0;


        }
        catch (Exception e)
        {
            return false;
        }

    }

    public bool RemoveTrainer(int TrainerId)
    {
        var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
        if (trainer is not null) return false;
        var HasActiveSession = _unitOfWork.GetRepository<Session>().GetAll(x => x.TrainerId == TrainerId && x.StartDate>DateTime.Now).Any();

        if (HasActiveSession) return false;
        
            _unitOfWork.GetRepository<Trainer>().Delete(trainer);
            return _unitOfWork.SaveChange() > 0;
    }
        
    


    #region Helper Methood

    private bool IsEmailExist(string email)
    {
        return  _unitOfWork.GetRepository<Trainer>().GetAll(x => x.Email == email).Any();
    }

    private bool IsPhoneExist(string phone)
    {
        return _unitOfWork.GetRepository<Trainer>().GetAll(x => x.Phone == phone).Any();
    }

    #endregion
}