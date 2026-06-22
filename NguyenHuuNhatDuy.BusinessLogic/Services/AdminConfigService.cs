using Microsoft.Extensions.Configuration;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

// Singleton: Admin credentials are read once from appsettings.json at startup and never change
// during the application lifetime, so there is no need to re-read the config on every request.
public class AdminConfigService
{
    private readonly string _adminEmail;
    private readonly string _adminPassword;

    public AdminConfigService(IConfiguration config)
    {
        _adminEmail = config["AdminAccount:Email"] ?? "admin@FUNewsManagementSystem.org";
        _adminPassword = config["AdminAccount:Password"] ?? "@@abc123@@";
    }

    public bool ValidateAdmin(string email, string password)
        => email == _adminEmail && password == _adminPassword;

    public string AdminEmail => _adminEmail;
}
