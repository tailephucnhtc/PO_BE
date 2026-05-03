using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Application.Interfaces;

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder> { }
public interface IPurchaseOrderDetailRepository : IRepository<PurchaseOrderDetail> { }
public interface IProformaInvoiceRepository : IRepository<ProformaInvoice> { }
public interface IInvoiceRecordRepository : IRepository<InvoiceRecord> { }
public interface IInvoiceDetailRepository : IRepository<InvoiceDetail> { }
public interface IPackingListRepository : IRepository<PackingList> { }
public interface IDetailPackingListRepository : IRepository<DetailPackingList> { }
public interface IOtherCostRepository : IRepository<OtherCost> { }
public interface IFlightBatchRepository : IRepository<FlightBatch> { }
public interface ICustomsDeclarationRepository : IRepository<CustomsDeclaration> { }
public interface ISerialProductRepository : IRepository<SerialProduct> { }
public interface IAppRoleRepository : IRepository<AppRole> { }
public interface IProductRepository : IRepository<Product> { }
public interface IDepartmentRepository : IRepository<Department> { }
public interface ITaxRecordRepository : IRepository<TaxRecord> { }
public interface ITrackingRecordRepository : IRepository<TrackingRecord> { }
public interface IDepositRepository : IRepository<Deposit> { }
public interface IUserProfileRepository : IRepository<UserProfile> { }
