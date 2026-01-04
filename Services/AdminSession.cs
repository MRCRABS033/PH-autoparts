using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace BlazorSample.Services;

public class AdminSession
{
    private const string AdminKey = "IsAdmin";
    private readonly ProtectedSessionStorage _storage;

    public AdminSession(ProtectedSessionStorage storage)
    {
        _storage = storage;
    }

    public async Task<bool> GetIsAdminAsync()
    {
        var result = await _storage.GetAsync<bool>(AdminKey);
        return result.Success && result.Value;
    }

    public async Task SetIsAdminAsync(bool isAdmin)
    {
        await _storage.SetAsync(AdminKey, isAdmin);
    }

    public async Task ClearAsync()
    {
        await _storage.DeleteAsync(AdminKey);
    }
}
