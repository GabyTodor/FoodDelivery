using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.ValueTypes;
using System.Collections.Generic;
using System.Threading.Tasks;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;
namespace FoodDelivery.Ordering.Domain.Repositories;

public interface IProductsRepository
{
    /// <summary>
    /// întoarce produsele existente (cod + preț) pentru lista de coduri primită.
    /// </summary>
    Task<List<(FoodProductCode Code, Money UnitPrice)>> GetExistingProductsAsync(IEnumerable<string> productCodes);
}

public interface ICustomersRepository
{
    /// <summary>
    /// întoarce clienții existenți pentru lista de coduri primită.
    /// </summary>
    Task<List<CustomerId>> GetExistingCustomersAsync(IEnumerable<string> customerCodes);
}

public interface IOrdersRepository
{
    /// <summary>
    /// salvează o comandă plasată.
    /// </summary>
    Task SavePlacedOrderAsync(PlacedOrder order);
}