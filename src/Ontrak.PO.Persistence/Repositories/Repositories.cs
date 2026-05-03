using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Persistence.Repositories;

public class PurchaseOrderRepository : Repository<PurchaseOrder>, IPurchaseOrderRepository {
    public PurchaseOrderRepository(OntrakPODbContext context) : base(context) { }
}
public class PurchaseOrderDetailRepository : Repository<PurchaseOrderDetail>, IPurchaseOrderDetailRepository {
    public PurchaseOrderDetailRepository(OntrakPODbContext context) : base(context) { }
}
public class ProformaInvoiceRepository : Repository<ProformaInvoice>, IProformaInvoiceRepository {
    public ProformaInvoiceRepository(OntrakPODbContext context) : base(context) { }
}
public class InvoiceRecordRepository : Repository<InvoiceRecord>, IInvoiceRecordRepository {
    public InvoiceRecordRepository(OntrakPODbContext context) : base(context) { }
}
public class InvoiceDetailRepository : Repository<InvoiceDetail>, IInvoiceDetailRepository {
    public InvoiceDetailRepository(OntrakPODbContext context) : base(context) { }
}
public class PackingListRepository : Repository<PackingList>, IPackingListRepository {
    public PackingListRepository(OntrakPODbContext context) : base(context) { }
}
public class DetailPackingListRepository : Repository<DetailPackingList>, IDetailPackingListRepository {
    public DetailPackingListRepository(OntrakPODbContext context) : base(context) { }
}
public class OtherCostRepository : Repository<OtherCost>, IOtherCostRepository {
    public OtherCostRepository(OntrakPODbContext context) : base(context) { }
}
public class FlightBatchRepository : Repository<FlightBatch>, IFlightBatchRepository {
    public FlightBatchRepository(OntrakPODbContext context) : base(context) { }
}
public class CustomsDeclarationRepository : Repository<CustomsDeclaration>, ICustomsDeclarationRepository {
    public CustomsDeclarationRepository(OntrakPODbContext context) : base(context) { }
}
public class SerialProductRepository : Repository<SerialProduct>, ISerialProductRepository {
    public SerialProductRepository(OntrakPODbContext context) : base(context) { }
}
public class AppRoleRepository : Repository<AppRole>, IAppRoleRepository {
    public AppRoleRepository(OntrakPODbContext context) : base(context) { }
}
public class ProductRepository : Repository<Product>, IProductRepository {
    public ProductRepository(OntrakPODbContext context) : base(context) { }
}
public class DepartmentRepository : Repository<Department>, IDepartmentRepository {
    public DepartmentRepository(OntrakPODbContext context) : base(context) { }
}
public class TaxRecordRepository : Repository<TaxRecord>, ITaxRecordRepository {
    public TaxRecordRepository(OntrakPODbContext context) : base(context) { }
}
public class TrackingRecordRepository : Repository<TrackingRecord>, ITrackingRecordRepository {
    public TrackingRecordRepository(OntrakPODbContext context) : base(context) { }
}
public class DepositRepository : Repository<Deposit>, IDepositRepository {
    public DepositRepository(OntrakPODbContext context) : base(context) { }
}
public class UserProfileRepository : Repository<UserProfile>, IUserProfileRepository {
    public UserProfileRepository(OntrakPODbContext context) : base(context) { }
}
