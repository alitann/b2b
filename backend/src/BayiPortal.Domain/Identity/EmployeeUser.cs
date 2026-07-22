using BayiPortal.Domain.Common;

namespace BayiPortal.Domain.Identity;

/// <summary>
/// Şölen çalışanının iş profili (satış yöneticisi/uzmanı vb.). Onay hiyerarşisi
/// yurtiçi/yurtdışına göre <see cref="ApprovalChannel"/> ile ayrışır.
/// </summary>
public class EmployeeUser : AggregateRoot
{
    public Guid IdentityUserId { get; private set; }
    public OrderChannel ApprovalChannel { get; private set; }
    public bool IsActive { get; private set; } = true;

    private EmployeeUser() { }

    public EmployeeUser(Guid identityUserId, OrderChannel approvalChannel)
    {
        IdentityUserId = identityUserId;
        ApprovalChannel = approvalChannel;
    }
}
