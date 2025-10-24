using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Shared.Dtos;
using Shared.Dtos.Common;
using Shared.Dtos.FilterDtos;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;
using Shared.Dtos.SearchDtos;
using Shared.Dtos.SellerDtos.OutDto;
using Shared.Dtos.CategoryDtos.OutDto;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Services.Implementations
{
    public class ProductDiscoveryService : IProductDiscoveryService
    {
        private readonly MarketplaceDbContext _db;

        private const string ORDER_STATUS_COMPLETED = "Completed";
        private const string ORDER_STATUS_SHIPPED = "Shipped";

        public ProductDiscoveryService(MarketplaceDbContext db)
        {
            _db = db;
        }


        private IQueryable<Product> BaseProducts()
        {
            return _db.Products
                      .AsNoTracking()
                      .Include(p => p.Productimages)
                      .Include(p => p.Reviews);
        }

        private static ProductCardOutDto ToCard(Product p, int sold)
        {
            var thumbId = p.Productimages
                           .OrderByDescending(pi => pi.Id)
                           .Select(pi => pi.Id.ToString())
                           .FirstOrDefault();

            var avg = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0d;

            return new ProductCardOutDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ThumbnailUrl = thumbId,
                AvgRating = Math.Round(avg, 2),
                ReviewCount = p.Reviews.Count,
                SoldCount = sold,
                CreatedAt = p.CreatedAt,
                CategoryId = p.CategoryId
            };
        }


        private IQueryable<SoldProductOutDto> SoldQuerySince(DateTime sinceUtc)
        {
            return from oi in _db.Orderitems.AsNoTracking()
                   join so in _db.SellerOrders.AsNoTracking()
                        on oi.SellerOrderId equals so.Id
                   where so.CreatedAt >= sinceUtc
                      && (so.SellerOrderStatus == ORDER_STATUS_COMPLETED
                          || so.SellerOrderStatus == ORDER_STATUS_SHIPPED)
                   group oi by oi.ProductId into g
                   select new SoldProductOutDto
                   {
                       ProductId = g.Key,
                       Quantity = (int)g.Sum(x => x.Quantity)
                   };
        }


        public async Task<IEnumerable<BestProductOutDto>> GetTopSellingProductsAsync(int take = 10, int days = 30, string metric = "quantity")
        {
            var since = DateTime.UtcNow.AddDays(-days);

            var sales = from oi in _db.Orderitems.AsNoTracking()
                        join so in _db.SellerOrders.AsNoTracking() on oi.SellerOrderId equals so.Id
                        where so.CreatedAt >= since
                           && (so.SellerOrderStatus == ORDER_STATUS_COMPLETED || so.SellerOrderStatus == ORDER_STATUS_SHIPPED)
                        group oi by oi.ProductId into g
                        select new
                        {
                            ProductId = g.Key,
                            Qty = (int)g.Sum(x => x.Quantity),
                            Revenue = g.Sum(x => x.PriceAtTime * x.Quantity)
                        };

            var ordered = (metric?.ToLowerInvariant()) switch
            {
                "revenue" => sales.OrderByDescending(x => x.Revenue).ThenByDescending(x => x.Qty),
                _ => sales.OrderByDescending(x => x.Qty).ThenByDescending(x => x.Revenue)
            };

            var top = await ordered.Take(take).ToListAsync();
            var ids = top.Select(x => x.ProductId).ToArray();

            var prods = await BaseProducts().Where(p => ids.Contains(p.Id)).ToListAsync();
            var map = prods.ToDictionary(p => p.Id);

            return top.Select(s =>
            {
                var p = map[s.ProductId];
                var card = ToCard(p, s.Qty);
                return new BestProductOutDto
                {
                    Id = card.Id,
                    Name = card.Name,
                    Price = card.Price,
                    ThumbnailUrl = card.ThumbnailUrl,
                    AvgRating = card.AvgRating,
                    ReviewCount = card.ReviewCount,
                    SoldCount = card.SoldCount,
                    CreatedAt = card.CreatedAt,
                    CategoryId = card.CategoryId,
                    SoldQuantity = s.Qty,
                    Revenue = s.Revenue
                };
            });
        }


        public async Task<IEnumerable<ProductCardOutDto>> GetNewArrivalsAsync(int take = 10)
        {
            var items = await BaseProducts()
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(take)
                .ToListAsync();

            return items.Select(p => ToCard(p, 0));
        }


        public async Task<IEnumerable<BestCategoryOutDto>> GetBestSellingCategoriesAsync(int take = 10, int days = 30, string metric = "quantity")
        {
            var since = DateTime.UtcNow.AddDays(-days);

            var sales = from oi in _db.Orderitems.AsNoTracking()
                        join so in _db.SellerOrders.AsNoTracking() on oi.SellerOrderId equals so.Id
                        join p in _db.Products.AsNoTracking() on oi.ProductId equals p.Id
                        where so.CreatedAt >= since
                           && (so.SellerOrderStatus == ORDER_STATUS_COMPLETED || so.SellerOrderStatus == ORDER_STATUS_SHIPPED)
                        group new { oi, p } by p.CategoryId into g
                        select new
                        {
                            CategoryId = g.Key,
                            Qty = (int)g.Sum(x => x.oi.Quantity),
                            Revenue = g.Sum(x => x.oi.PriceAtTime * x.oi.Quantity)
                        };

            var ordered = (metric?.ToLowerInvariant()) switch
            {
                "revenue" => sales.OrderByDescending(x => x.Revenue).ThenByDescending(x => x.Qty),
                _ => sales.OrderByDescending(x => x.Qty).ThenByDescending(x => x.Revenue)
            };

            var top = await ordered.Take(take).ToListAsync();
            var catIds = top.Select(x => x.CategoryId).ToArray();

            var cats = await _db.Categories.AsNoTracking()
                            .Where(c => catIds.Contains(c.Id))
                            .Select(c => new { c.Id, c.Name })
                            .ToListAsync();

            var prodCount = await _db.Products.AsNoTracking()
                                .Where(p => catIds.Contains(p.CategoryId))
                                .GroupBy(p => p.CategoryId)
                                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                                .ToListAsync();

            var nameMap = cats.ToDictionary(c => c.Id, c => c.Name);
            var cntMap = prodCount.ToDictionary(c => c.CategoryId, c => c.Count);

            return top.Select(c => new BestCategoryOutDto
            {
                CategoryId = c.CategoryId,
                CategoryName = nameMap.TryGetValue(c.CategoryId, out var n) ? n! : $"Category #{c.CategoryId}",
                SoldQuantity = c.Qty,
                Revenue = c.Revenue,
                ProductCount = cntMap.TryGetValue(c.CategoryId, out var k) ? k : 0
            });
        }


        public async Task<UnifiedSearchOutDto> SearchAsync(UnifiedSearchQueryInDto query)
        {
            var prodQuery = new SearchProductQueryInDto
            {
                Q = query.Q,
                CategoryIds = query.CategoryIds,
                ProvinceIds = query.ProvinceIds,
                Sort = query.Sort,
                Page = query.Page,
                PageSize = query.PageSize
            };
            var products = await SearchProductsInternal(prodQuery);

            var sellersPaged = await SearchSellersInternal(query);

            var availableCats = await _db.Categories.AsNoTracking()
                                      .Select(c => new CategoryOptionOutDto
                                      {
                                          Id = c.Id,
                                          Name = c.Name,
                                          Count = _db.Products.Count(p => p.CategoryId == c.Id),
                                      })
                                      .ToListAsync();

            var availableLocs = await (from sd in _db.Sellerdetails.AsNoTracking()
                                       join addr in _db.Useraddresses.AsNoTracking() on sd.BusinessAddressId equals addr.Id
                                       join p in _db.Provinces.AsNoTracking() on addr.ProvinceId equals p.Id
                                       group new { sd, addr, p } by new { p.Id, p.Name } into g
                                       select new LocationOptionOutDto
                                       {
                                           Id = g.Key.Id,
                                           Name = g.Key.Name,
                                           SellerCount = g.Select(x => x.sd.Id).Distinct().Count(),
                                           ProductCount = (from pr in _db.Products.AsNoTracking()
                                                           where g.Select(x => x.sd.Id).Distinct().Contains(pr.SellerId)
                                                           select pr.Id).Distinct().Count()
                                       })
                                       .OrderByDescending(x => x.SellerCount)
                                       .ThenBy(x => x.Name)
                                       .ToListAsync();

            return new UnifiedSearchOutDto
            {
                Products = products,
                Sellers = sellersPaged,
                AvailableCategories = availableCats,
                AvailableLocations = availableLocs
            };
        }


        private async Task<PagedResultDto<ProductCardOutDto>> SearchProductsInternal(SearchProductQueryInDto query)
        {
            var products = BaseProducts();

            if (!string.IsNullOrWhiteSpace(query.Q))
            {
                var key = query.Q.Trim();
                products = products.Where(p =>
                    EF.Functions.Like(p.Name, $"%{key}%") ||
                    EF.Functions.Like(p.Description!, $"%{key}%"));
            }

            if (query.CategoryIds != null && query.CategoryIds.Length > 0)
            {
                products = products.Where(p => query.CategoryIds.Contains(p.CategoryId));
            }

            if (query.ProvinceIds != null && query.ProvinceIds.Length > 0)
            {
                products =
                    from p in products
                    join sd in _db.Sellerdetails.AsNoTracking() on p.SellerId equals sd.Id
                    join addr in _db.Useraddresses.AsNoTracking() on sd.BusinessAddressId equals addr.Id
                    where query.ProvinceIds.Contains(addr.ProvinceId)
                    select p;
            }

            products = (query.Sort ?? "").ToLowerInvariant() switch
            {
                "price_asc" => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
                "price_desc" => products.OrderByDescending(p => p.Price).ThenByDescending(p => p.Id),
                "newest" => products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
                "popularity" => (from p in products
                                 join s in SoldQuerySince(DateTime.UtcNow.AddDays(-90))
                                   on p.Id equals s.ProductId into gs
                                 from s in gs.DefaultIfEmpty()
                                 orderby s.Quantity descending, p.Id descending
                                 select p),
                _ => products.OrderByDescending(p => p.Id)
            };

            var page = Math.Max(1, query.Page);
            var size = Math.Clamp(query.PageSize, 1, 100);
            var skip = (page - 1) * size;

            var total = await products.CountAsync();
            var list = await products.Skip(skip).Take(size).ToListAsync();

            var soldMap = await SoldQuerySince(DateTime.UtcNow.AddDays(-90))
                           .ToDictionaryAsync(x => x.ProductId, x => x.Quantity);

            var items = list.Select(p =>
            {
                soldMap.TryGetValue(p.Id, out var sold);
                return ToCard(p, sold);
            });

            return new PagedResultDto<ProductCardOutDto>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = size
            };
        }

        private async Task<PagedResultDto<SellerCardOutDto>> SearchSellersInternal(UnifiedSearchQueryInDto query)
        {
            var baseSeller = from s in _db.Sellers.AsNoTracking()
                             join sd in _db.Sellerdetails.AsNoTracking() on s.Id equals sd.Id
                             join addr in _db.Useraddresses.AsNoTracking() on sd.BusinessAddressId equals addr.Id into ga
                             from addr in ga.DefaultIfEmpty()
                             join prv in _db.Provinces.AsNoTracking() on (addr != null ? addr.ProvinceId : 0) equals prv.Id into gp
                             from prv in gp.DefaultIfEmpty()
                             select new { s, sd, addr, prv };

            if (!query.IncludeSellers)
            {
                return new PagedResultDto<SellerCardOutDto>
                {
                    Items = Enumerable.Empty<SellerCardOutDto>(),
                    Total = 0,
                    Page = query.SellerPage,
                    PageSize = query.SellerPageSize
                };
            }

            if (!string.IsNullOrWhiteSpace(query.Q))
            {
                var key = query.Q.Trim();
                baseSeller = baseSeller.Where(x => EF.Functions.Like(x.s.ShopName, $"%{key}%"));
            }
            if (query.ProvinceIds != null && query.ProvinceIds.Length > 0)
            {
                baseSeller = baseSeller.Where(x => x.addr != null && query.ProvinceIds.Contains(x.addr.ProvinceId));
            }

            var since = DateTime.UtcNow.AddDays(-90);
            var sales = await (from oi in _db.Orderitems.AsNoTracking()
                               join so in _db.SellerOrders.AsNoTracking() on oi.SellerOrderId equals so.Id
                               where so.CreatedAt >= since
                                  && (so.SellerOrderStatus == ORDER_STATUS_COMPLETED || so.SellerOrderStatus == ORDER_STATUS_SHIPPED)
                               group oi by oi.SellerId into g
                               select new
                               {
                                   SellerId = g.Key,
                                   Qty = (int)g.Sum(x => x.Quantity),
                                   Revenue = g.Sum(x => x.PriceAtTime * x.Quantity)
                               }).ToListAsync();
            var salesMap = sales.ToDictionary(x => x.SellerId, x => x);

            var sellerIdsQuery = baseSeller.Select(x => x.s.Id);
            var sellerIdsList = await sellerIdsQuery.ToListAsync();
            var rating = await (from p in _db.Products.AsNoTracking()
                                where sellerIdsList.Contains(p.SellerId)
                                from r in p.Reviews.DefaultIfEmpty()
                                group r by p.SellerId into g
                                select new
                                {
                                    SellerId = g.Key,
                                    Avg = g.Where(x => x != null).Any() ? g.Where(x => x != null)!.Average(x => x!.Rating) : 0d,
                                    Cnt = g.Where(x => x != null).Count()
                                }).ToListAsync();
            var rateMap = rating.ToDictionary(x => x.SellerId, x => new { x.Avg, x.Cnt });

            var sorted = baseSeller
                .ToList()
                .OrderByDescending(x => salesMap.TryGetValue(x.s.Id, out var ss) ? ss.Revenue : 0m)
                .ThenByDescending(x => rateMap.TryGetValue(x.s.Id, out var rr) ? rr.Avg : 0d);

            var sPage = Math.Max(1, query.SellerPage);
            var sSize = Math.Clamp(query.SellerPageSize, 1, 100);
            var sSkip = (sPage - 1) * sSize;
            var totalSellers = sorted.Count();
            var pageSellers = sorted.Skip(sSkip).Take(sSize).ToList();

            var sellers = pageSellers.Select(x =>
            {
                salesMap.TryGetValue(x.s.Id, out var s);
                rateMap.TryGetValue(x.s.Id, out var r);

                return new SellerCardOutDto
                {
                    SellerId = x.s.Id,
                    ShopName = x.s.ShopName,
                    LogoUrl = null, 
                    ProvinceId = (uint?)x.addr?.ProvinceId,
                    ProvinceName = x.prv?.Name,
                    AvgRating = Math.Round(r?.Avg ?? 0d, 2),
                    ReviewCount = r?.Cnt ?? 0,
                    SoldQuantity = s?.Qty ?? 0,
                    Revenue = s?.Revenue ?? 0
                };
            });

            return new PagedResultDto<SellerCardOutDto>
            {
                Items = sellers,
                Total = totalSellers,
                Page = sPage,
                PageSize = sSize
            };
        }
    }
}
