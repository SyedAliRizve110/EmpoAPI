namespace Empo.BuildingBlocks.Infrastructure.Data;

public abstract class TenantEntityBase : EntityBase
{
    public Guid TenantId { get; set; }

    protected TenantEntityBase()
    {
    }

    public void SetTenantId(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
