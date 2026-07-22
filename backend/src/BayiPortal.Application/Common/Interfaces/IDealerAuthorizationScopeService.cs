namespace BayiPortal.Application.Common.Interfaces;

/// <summary>
/// Bir bayi kullanıcısının (veya Şef/Müdür/Direktör'ün) hiyerarşiden devraldığı
/// efektif yetkili Bayi kapsamını hesaplar. Infrastructure katmanında MSSQL
/// recursive CTE ile implemente edilir.
/// </summary>
public interface IDealerAuthorizationScopeService
{
    Task<IReadOnlySet<Guid>> GetEffectiveBayiScopeAsync(Guid dealerUserId, CancellationToken cancellationToken);

    Task<bool> HasAccessToBayiAsync(Guid dealerUserId, Guid bayiId, CancellationToken cancellationToken);
}
