using FoodDelivery.Ordering.Data.Models;
using FoodDelivery.Ordering.Domain.Repositories;
using FoodDelivery.Ordering.Domain.ValueTypes;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodDelivery.Ordering.Data.Repositories
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly OrderingContext _context;

        public ProductsRepository(OrderingContext context)
        {
            _context = context;
        }

        public async Task<List<(FoodProductCode Code, Money UnitPrice)>> GetExistingProductsAsync(IEnumerable<string> productCodes)
        {
            List<string> codesList = productCodes.ToList();

            List<ProductEntity> found = await _context.Products
                .Where(p => codesList.Contains(p.Code))
                .AsNoTracking()
                .ToListAsync();

            return found
                .Select(p => (
                    Code: FoodProductCode.FromString(p.Code),
                    UnitPrice: new Money(p.Price)))
                .ToList();
        }
    }
}