using BayiPortal.Domain.Identity;
using FluentAssertions;
using Xunit;

namespace BayiPortal.Domain.Tests;

public class DealerUserTests
{
    [Fact]
    public void AuthorizeBayi_BayiKullanicisiRolunde_YetkiEkler()
    {
        var user = new DealerUser(Guid.NewGuid(), DealerUserRole.BayiKullanicisi);
        var bayiId = Guid.NewGuid();

        user.AuthorizeBayi(bayiId);

        user.AuthorizedBayiIds.Should().ContainSingle().Which.Should().Be(bayiId);
    }

    [Fact]
    public void AuthorizeBayi_UstRolde_HataFirlatir()
    {
        var sef = new DealerUser(Guid.NewGuid(), DealerUserRole.Sef);

        var act = () => sef.AuthorizeBayi(Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(DealerUserRole.Sef, DealerUserRole.BayiKullanicisi, true)]
    [InlineData(DealerUserRole.Mudur, DealerUserRole.Sef, true)]
    [InlineData(DealerUserRole.Direktor, DealerUserRole.Mudur, true)]
    [InlineData(DealerUserRole.Sef, DealerUserRole.Mudur, false)]
    [InlineData(DealerUserRole.BayiKullanicisi, DealerUserRole.BayiKullanicisi, false)]
    public void CanSuperviseRole_HiyerarsiKuralinaGoreDogrulanir(DealerUserRole role, DealerUserRole subordinateRole, bool expected)
    {
        var user = new DealerUser(Guid.NewGuid(), role);

        user.CanSuperviseRole(subordinateRole).Should().Be(expected);
    }
}
