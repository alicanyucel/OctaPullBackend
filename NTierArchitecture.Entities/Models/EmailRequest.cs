namespace NTierArchitecture.Entities.Models;

public sealed class EmailSettings
{
    public string? FromName { get; set; }
    public string? FromAddress { get; set; }
    public string? ServerAddress { get; set; }
    public int ServerPort { get; set; }
    public bool ServerUseSsl { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}
