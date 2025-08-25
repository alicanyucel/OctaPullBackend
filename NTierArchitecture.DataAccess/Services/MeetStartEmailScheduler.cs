using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NTierArchitecture.Entities.Models;
using NTierArchitecture.Entities.Services;
using System.Collections.Concurrent;

namespace NTierArchitecture.DataAccess.Services;

public sealed class MeetStartEmailScheduler : BackgroundService, IMeetStartEmailScheduler
{
    private readonly ILogger<MeetStartEmailScheduler> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly ConcurrentDictionary<Guid, Meet> _scheduled = new();

    public MeetStartEmailScheduler(ILogger<MeetStartEmailScheduler> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public void Schedule(Meet meet)
    {
        if(meet.StartTime <= DateTime.UtcNow) return;
        _scheduled[meet.Id] = meet;
        _logger.LogInformation("Toplantý e-posta bildirimi planlandý. Id: {Id} Start: {Start}", meet.Id, meet.StartTime);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while(!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.UtcNow;
                foreach(var kvp in _scheduled.ToArray())
                {
                    var meet = kvp.Value;
                    if(meet.StartTime <= now)
                    {
                        if(_scheduled.TryRemove(meet.Id, out _))
                        {
                            await SendEmailAsync(meet, stoppingToken);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Toplantý baþlangýç e-postasý gönderilirken hata");
            }
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task SendEmailAsync(Meet meet, CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var toList = new List<string>();
        var settings = scope.ServiceProvider.GetService<EmailSettings>();
        if(settings is not null)
        {
            toList.Add(settings.FromAddress);
        }
        foreach(var to in toList.Distinct())
        {
            await emailService.SendEmailAsync(to, $"Toplantý Baþlýyor: {meet.Name}", $"<p>{meet.Name} toplantýsý þimdi baþlýyor.<br/>Açýklama: {meet.Description}</p>");
        }
        _logger.LogInformation("Toplantý baþlangýç maili gönderildi. MeetId: {Id}", meet.Id);
    }
}
