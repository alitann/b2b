using BayiPortal.Domain.Common;

namespace BayiPortal.Domain.Dealers;

public class Bayi : AggregateRoot
{
    public string SapCustomerCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public OrderChannel Channel { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Bayi() { }

    public Bayi(string sapCustomerCode, string name, OrderChannel channel)
    {
        if (string.IsNullOrWhiteSpace(sapCustomerCode))
            throw new ArgumentException("SAP müşteri kodu boş olamaz.", nameof(sapCustomerCode));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Bayi adı boş olamaz.", nameof(name));

        SapCustomerCode = sapCustomerCode;
        Name = name;
        Channel = channel;
    }

    public void Deactivate() => IsActive = false;
}
