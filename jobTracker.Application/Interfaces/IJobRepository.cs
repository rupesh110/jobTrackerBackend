using jobTracker.Domain.Entities; 

namespace jobTracker.Application.Interfaces;

public interface IJobRepository
{
    List<Job> GetAll();

}