using BayiPortal.Domain.Common;

namespace BayiPortal.Domain.Identity;

/// <summary>
/// Bayi kullanıcısının iş profili. Kimlik doğrulama (şifre/TOTP) Infrastructure katmanındaki
/// ASP.NET Core Identity kaydında tutulur; bu aggregate <see cref="IdentityUserId"/> ile ona bağlanır.
/// </summary>
public class DealerUser : AggregateRoot
{
    private readonly List<Guid> _authorizedBayiIds = [];

    public Guid IdentityUserId { get; private set; }
    public DealerUserRole Role { get; private set; }
    public Guid? SupervisorUserId { get; private set; }
    public bool IsActive { get; private set; } = true;

    public IReadOnlyCollection<Guid> AuthorizedBayiIds => _authorizedBayiIds.AsReadOnly();

    private DealerUser() { }

    public DealerUser(Guid identityUserId, DealerUserRole role, Guid? supervisorUserId = null)
    {
        IdentityUserId = identityUserId;
        Role = role;
        SupervisorUserId = supervisorUserId;
    }

    public bool CanSuperviseRole(DealerUserRole subordinateRole) => Role switch
    {
        DealerUserRole.Sef => subordinateRole == DealerUserRole.BayiKullanicisi,
        DealerUserRole.Mudur => subordinateRole == DealerUserRole.Sef,
        DealerUserRole.Direktor => subordinateRole == DealerUserRole.Mudur,
        _ => false,
    };

    public void AuthorizeBayi(Guid bayiId)
    {
        if (Role != DealerUserRole.BayiKullanicisi)
            throw new InvalidOperationException("Bayi yetkilendirmesi yalnızca Bayi Kullanıcısı rolüne doğrudan atanabilir; üst roller bu yetkiyi hiyerarşiden devralır.");

        if (!_authorizedBayiIds.Contains(bayiId))
            _authorizedBayiIds.Add(bayiId);
    }

    public void RevokeBayi(Guid bayiId) => _authorizedBayiIds.Remove(bayiId);
}
