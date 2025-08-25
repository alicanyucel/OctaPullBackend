namespace NTierArchitecture.Entities.Services;

using NTierArchitecture.Entities.Models;

public interface IMeetStartEmailScheduler
{
    // Schedules an email to be sent when the meeting start time is reached
    void Schedule(Meet meet);
}
