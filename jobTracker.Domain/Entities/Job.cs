namespace jobTracker.Domain.Entities;

public class Job
{
    public int Id { get; }
    public string Title { get; }

    public Job(int id, string title)
    {
        Id = id;
        Title = title;
    }



}