using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.OrderDtos;
using System.Security.Claims;
using System.Collections;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;
using CloudinaryDotNet;
using Shared.Dtos.ShipmentDtos;

namespace Services.Implementations
{
    public class OrderService(OrderDAO dao, IGhtkShippingService ghtkService, OrderitemDAO orderitemDAO,
        UseraddressDAO useraddressDAO, ProductDAO productDAO, DiscountDAO discountDAO, SellerOrderDAO SellerOrderDAO,
        SellerDAO sellerDAO, UserDAO userDAO, ShipmentDAO shipmentDAO,ShoppingcartDAO shoppingcartDAO, CartitemDAO cartitemDAO,
        Cloudinary cloudinary) : IOrderService
    {
        private readonly OrderDAO _dao = dao;
        private readonly OrderitemDAO _itemDao = orderitemDAO;
        private readonly UseraddressDAO _addressDao = useraddressDAO;
        private readonly ProductDAO _productDao = productDAO;
        private readonly DiscountDAO _discountDAO = discountDAO;
        private readonly IGhtkShippingService _ghtkService = ghtkService;
        private readonly SellerOrderDAO _SellerOrderDao = SellerOrderDAO;
        private readonly SellerDAO _sellerDao = sellerDAO;
        private readonly UserDAO _userDao = userDAO;
        private readonly ShipmentDAO _shipmentDao = shipmentDAO;
        private readonly ShoppingcartDAO _shoppingCartDao = shoppingcartDAO;
        private readonly CartitemDAO _cartitemDAO = cartitemDAO;
        private readonly Cloudinary _cloudinary = cloudinary;


        public IQueryable<OrderOutDto> GetAll()
        {
            return _dao.GetAll().Select(a => new OrderOutDto
            {
                DiscountAmountApplied = a.DiscountAmountApplied,
                DiscountCodeApplied = a.DiscountCodeApplied,
                FinalAmount = a.FinalAmount,
                Id = a.Id,
                OrderDate = a.OrderDate,
                ReasonForCancelation = a.ReasonForCancelation,
                ShippingAddressId = a.ShippingAddressId,
                SubtotalAmount = a.SubtotalAmount,
                Status = a.Status,
                TotalShippingFee = a.TotalShippingFee,
                UserId = a.UserId,
                SellerOrdersId = a.SellerOrders.Select(so => so.Id).ToList()
            });
        }

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            var a = await _dao.GetById(id);
            response.Data = new OrderOutDto
            {
                DiscountAmountApplied = a.DiscountAmountApplied,
                DiscountCodeApplied = a.DiscountCodeApplied,
                FinalAmount = a.FinalAmount,
                Id = a.Id,
                OrderDate = a.OrderDate,
                ReasonForCancelation = a.ReasonForCancelation,
                ShippingAddressId = a.ShippingAddressId,
                SubtotalAmount = a.SubtotalAmount,
                Status = a.Status,
                TotalShippingFee = a.TotalShippingFee,
                UserId = a.UserId,
                SellerOrdersId = a.SellerOrders.Select(so => so.Id).ToList()
            };
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }



        public async Task<BaseResponseDto> GetUserSellerOrders(Guid userId)
        {
            var response = new BaseResponseDto();
            try
            {
                var orders = _dao.GetByUserId(userId);
                if (orders == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                List<SellerOrderByIdOutDtos> temp = new List<SellerOrderByIdOutDtos>();
                foreach (var order in orders)
                {
                    temp.AddRange(order.SellerOrders.Select(a => new SellerOrderByIdOutDtos
                    {
                        ConfirmedAt = a.ConfirmedAt!=null? a.ConfirmedAt.Value.AddHours(7):null,
                        CreatedAt = a.CreatedAt.AddHours(7),
                        ShippingFee = a.ShippingFee,
                        Id = a.Id,
                        TotalSellerAmount = a.NetPayoutAmount,
                        SellerId = a.SellerId,
                        SellerOrderStatus = a.SellerOrderStatus,
                        TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Không có sẵn",
                        DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Không có sẵn",
                        PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Không có sẵn",
                        OrderItems = [.. a.Orderitems.Select(oi => new OrderItemBySellerOrderOutDtos
                {
                    Id = oi.Product.Id,
                    Price = oi.Product.Price,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    TotalPrice = oi.PriceAtTime * oi.Quantity,
                    ImageUrl = oi.Product.Productimages.Count >0 ? oi.Product.Productimages.First().ImageUrl : null
                })],
                    }));
                }
                foreach (var productDto in temp)
                {

                    foreach (var productDt in productDto.OrderItems)
                    {
                        productDt.ImageUrl = ImageUrlHelper.GetCloudinaryImageUrl(_cloudinary, productDt.ImageUrl);
                    }
                }
                response.Data = temp;
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> ConfirmRequest(string SellerId, uint SellerOrderId)
        {
            var response = new BaseResponseDto();
            try
            {
                uint sellerIdNum = 0;
                if (!string.IsNullOrEmpty(SellerId) && !uint.TryParse(SellerId, out sellerIdNum))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "ID người bán không hợp lệ";
                    return response;
                }
                var SellerOrder = await _SellerOrderDao.GetById(SellerOrderId, true, true);
                if (SellerOrder == null || SellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Không tìm thấy đơn hàng của người bán";
                    return response;
                }
                if (SellerOrder.SellerOrderStatus != StatusConstant.Pending)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Chỉ các đơn hàng đang chờ xử lý mới có thể được xác nhận";
                    return response;
                }
                var seller = await _sellerDao.GetById(sellerIdNum, true, false, true, false);
                if (seller == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                SellerOrder.SellerOrderStatus = StatusConstant.Processing;
                SellerOrder.ConfirmedAt = DateTime.UtcNow;

                var uAddress = SellerOrder.ParentOrder.ShippingAddress;
                if (uAddress == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy địa chỉ giao hàng";
                    return response;
                }

                var temp = new List<OrderItemsDto>();
                foreach (var a in SellerOrder.Orderitems)
                {
                    temp.Add(new OrderItemsDto
                    {
                        ProductId = a.ProductId,
                        Quantity = a.Quantity
                    });
                }
                var res = await _ghtkService.CreateGhtkOrderAsync(SellerOrderId.ToString(), uAddress.RecipientName
                    , uAddress.RecipientPhoneNumber, seller.Sellerdetail.BusinessAddressId ?? 0, temp, SellerOrder.NetPayoutAmount);
                if (!res.Success)
                {
                    response.Message = res.Message;
                    response.Result = ResultValue.Failed;
                    return response;
                }
                Shipment shipment = new Shipment
                {
                    SellerOrderId = SellerOrder.Id,
                    Status = ShippingStatus.Pending,
                    UpdatedAt = DateTime.UtcNow,
                    Carrier = "GHTK",
                    TrackingCode = res.Order.TrackingId.ToString(),
                    PickDate = res.Order != null ? res.Order?.EstimatedPickTime :null,
                    ReceiveDate = res.Order != null ? res.Order?.EstimatedDeliverTime:null,

                };
                SellerOrder.SellerOrderStatus = StatusConstant.Processing;

                await _shipmentDao.Insert(shipment);

                var updateResult = await _SellerOrderDao.Update(SellerOrder);
                if (updateResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = ErrorMessage.ServerError;
                    return response;
                }
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public BaseResponseDto GetSellerSellerOrders(string sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                if (sellerId == null || !uint.TryParse(sellerId, out uint id))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "ID người bán không hợp lệ";
                    return response;
                }
                var orders = _SellerOrderDao.GetSellerOrdersBySellerId(id);
                if (orders == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                response.Data = orders.Select(a => new SellerOrderByUserOutDtos
                {
                    ConfirmedAt = a.ConfirmedAt != null ? a.ConfirmedAt.Value.AddHours(7) : null,
                    CreatedAt = a.CreatedAt.AddHours(7),
                    ShippingFee = a.ShippingFee,
                    Id = a.Id,
                    TotalSellerAmount = a.TotalSellerAmount,
                    SellerId = a.SellerId,
                    SellerOrderStatus = a.SellerOrderStatus,
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Không có sẵn",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Không có sẵn",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Không có sẵn"
                });
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }


        public async Task<BaseResponseDto> GetSellerSellerOrdersById(string sellerId, uint SellerOrdersId, List<string> Roles)
        {
            var response = new BaseResponseDto();
            try
            {
                var a = await _SellerOrderDao.GetSellerOrdersById(SellerOrdersId);
                if (a == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                if (!(Roles.Contains(RoleConstant.Staff) || Roles.Contains(RoleConstant.Admin)))
                {
                    if (sellerId == null || !uint.TryParse(sellerId, out uint id))
                    {
                        response.Result = ResultValue.Unauthorized;
                        response.Message = "ID người bán không hợp lệ";
                        return response;
                    }
                    if (a.SellerId != id)
                    {
                        response.Result = ResultValue.Unauthorized;
                        response.Message = ErrorMessage.Unauthorized;
                        return response;
                    }
                }

                response.Data = new SellerOrderByIdOutDtos
                {
                    ConfirmedAt = a.ConfirmedAt,
                    CreatedAt = a.CreatedAt,
                    ShippingFee = a.ShippingFee,
                    Id = a.Id,
                    TotalSellerAmount = a.TotalSellerAmount,
                    SellerId = a.SellerId,
                    SellerOrderStatus = a.SellerOrderStatus,
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Không có sẵn",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Không có sẵn",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Không có sẵn",
                    OrderItems = a.Orderitems.Select(oi => new OrderItemBySellerOrderOutDtos
                    {
                        Id = oi.Product.Id,
                        Price = oi.Product.Price,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        TotalPrice = oi.PriceAtTime * oi.Quantity
                    }).ToList(),
                };
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }
        public async Task<BaseResponseDto> GetCost(OrderInsertDto entity)
        {
            var response = new BaseResponseDto();
            OrderCostOutDto orderCostOutDto = new OrderCostOutDto();
            response.Data = orderCostOutDto;
            try
            {
                var address = await _addressDao.GetById(entity.ShippingAddressId);
                SellerOrderCostOutDto SellerOrderCostOutDto = new SellerOrderCostOutDto();
                if (address == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy địa chỉ";
                    return response;
                }

                var productCache = new Dictionary<uint, Product>();
                foreach (var item in entity.OrderItems)
                {
                    var product = await _productDao.GetProductById(item.ProductId);
                    if (product == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Không tìm thấy sản phẩm";
                        return response;
                    }
                    if (product.IsAvailable == false)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Sản phẩm {product.Name} không có sẵn";
                        return response;
                    }
                    if (product.IsBanned)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Sản phẩm {product.Name} đã bị cấm";
                        return response;
                    }
                    if (product.Quantity < item.Quantity)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Không đủ số lượng cho sản phẩm {product.Name}";
                        return response;
                    }
                    productCache[item.ProductId] = product;
                }

                // Group items by seller
                var SellerOrderDict = new Dictionary<uint, SellerOrderCostOutDto>();
                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    if (!SellerOrderDict.TryGetValue(product.SellerId, out var SellerOrder))
                    {
                        SellerOrder = new SellerOrderCostOutDto
                        {
                            SellerOrderItems = new List<OrderItemsDto>()
                        };
                        SellerOrderDict[product.SellerId] = SellerOrder;
                    }
                    SellerOrder.SellerOrderItems.Add(item);
                    SellerOrder.Price += product.Price * item.Quantity;
                    orderCostOutDto.Price += product.Price * item.Quantity;
                }

                // Calculate shipping and seller info
                foreach (var kvp in SellerOrderDict)
                {
                    var sellerId = kvp.Key;
                    var seller = await _sellerDao.GetById(sellerId, true);
                    var SellerOrder = kvp.Value;
                    SellerOrder.SellerId = sellerId;
                    SellerOrder.SellerName = (seller)?.ShopName;
                    SellerOrder.ShippingFees = await _ghtkService.CalculateShippingFeeAsync(
                        address,
                        SellerOrder.SellerOrderItems,
                        SellerOrder.Price
                    );
                    var time = AddressService.CalculateDeliveryTime(address, seller.Sellerdetail.BusinessAddress);
                    SellerOrder.EstimatedEndReceiveDate = time.EstimatedEndReceiveDate;
                    SellerOrder.EstimatedStartReceiveDate = time.EstimatedStartReceiveDate;
                    orderCostOutDto.ShippingFees += SellerOrder.ShippingFees;
                    orderCostOutDto.OrderSeller.Add(SellerOrder);
                }

                // Discount logic
                if (!string.IsNullOrEmpty(entity.DiscountCodeApplied))
                {
                    var discount = await _discountDAO.GetDiscountByCode(entity.DiscountCodeApplied);
                    if (discount == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Không tìm thấy mã giảm giá";
                        return response;
                    }
                    if (discount.EndDate < DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Mã giảm giá đã hết hạn";
                        return response;
                    }
                    if (discount.StartDate > DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Mã giảm giá chưa bắt đầu";
                        return response;
                    }
                    if (discount.MinimumOrderAmount > orderCostOutDto.Price)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Giá trị đơn hàng không đủ để áp dụng mã giảm giá này";
                        return response;
                    }
                    orderCostOutDto.DiscountedPrice = discount.DiscountType switch
                    {
                        "Percentage" => Math.Round(orderCostOutDto.Price * (discount.Value / 100), 2),
                        "FixedAmount" => discount.Value,
                        "FreeShipping" => Math.Min(discount.Value, orderCostOutDto.ShippingFees),
                        _ => 0
                    };
                    if (orderCostOutDto.DiscountedPrice == 0 && discount.DiscountType != "FreeShipping")
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Loại mã giảm giá không hợp lệ";
                        return response;
                    }
                }

                orderCostOutDto.FinalPrice = orderCostOutDto.Price + orderCostOutDto.ShippingFees - orderCostOutDto.DiscountedPrice;
                response.Result = ResultValue.Success;

            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> Insert(OrderInsertDto entity, string uId)
        {
            var response = new BaseResponseDto();

            try
            {
                if (string.IsNullOrEmpty(uId) || !Guid.TryParse(uId, out Guid UserId))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "Người dùng chưa được xác thực";
                    return response;
                }
                if (entity.OrderItems == null || entity.OrderItems.Count == 0)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Dữ liệu đầu vào không hợp lệ";
                    return response;
                }
                var user = await _userDao.GetUserById(UserId);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người dùng";
                    return response;
                }
                if (entity.OrderItems.Any(oi => oi.Quantity <= 0))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Số lượng phải lớn hơn 0";
                    return response;
                }
                if (entity.OrderItems.GroupBy(oi => oi.ProductId).Any(g => g.Count() > 1))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Sản phẩm trùng lặp trong đơn hàng";
                    return response;
                }
                if (user.IsBlacklisted)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Người dùng bị đưa vào danh sách đen";
                    return response;
                }
                if (!(user.IsActive ?? false))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Người dùng chưa được kích hoạt";
                    return response;
                }
                // Validate address
                var address = await _addressDao.GetById(entity.ShippingAddressId);
                if (address == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy địa chỉ";
                    return response;
                }

                // Cache products to avoid duplicate DB calls
                var productCache = new Dictionary<uint, Product>();
                foreach (var item in entity.OrderItems)
                {
                    var product = await _productDao.GetProductById(item.ProductId);
                    if (product == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Không tìm thấy sản phẩm";
                        return response;
                    }
                    if (product.IsAvailable == false)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Sản phẩm {product.Name} không có sẵn";
                        return response;
                    }
                    if (product.IsBanned)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Sản phẩm {product.Name} đã bị cấm";
                        return response;
                    }
                    if (product.Quantity < item.Quantity)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Không đủ số lượng cho sản phẩm {product.Name}";
                        return response;
                    }
                    productCache[item.ProductId] = product;
                }

                // Group items by seller
                var SellerOrderItems = new Dictionary<uint, List<OrderItemsDto>>();
                decimal subtotal = 0;
                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    if (!SellerOrderItems.ContainsKey(product.SellerId))
                        SellerOrderItems[product.SellerId] = new List<OrderItemsDto>();
                    SellerOrderItems[product.SellerId].Add(item);
                    subtotal += product.Price * item.Quantity;
                }

                // Create main order
                var newOrder = new Order
                {
                    UserId = UserId,
                    DiscountCodeApplied = entity.DiscountCodeApplied,
                    ShippingAddressId = entity.ShippingAddressId,
                    OrderDate = DateTime.UtcNow,
                    SubtotalAmount = subtotal,
                    SellerOrders = new List<SellerOrder>()
                };

                // Platform fee
                newOrder.PlatformFee = Math.Round(subtotal * FeeConstant.PlatFormFee, 2);


                // Insert SellerOrders and Orderitems
                foreach (var seller in SellerOrderItems)
                {
                    var sellerId = seller.Key;
                    var sellerItems = seller.Value;

                    var SellerOrder = new SellerOrder
                    {
                        SellerId = sellerId,
                        SellerOrderStatus = StatusConstant.Pending,
                        Orderitems = new List<Orderitem>()
                    };


                    foreach (var item in sellerItems)
                    {
                        var product = productCache[item.ProductId];
                        var orderItem = new Orderitem
                        {
                            ProductId = item.ProductId,
                            SellerId = sellerId,
                            Quantity = item.Quantity,
                            PriceAtTime = product.Price
                        };
                        SellerOrder.Orderitems.Add(orderItem);
                        SellerOrder.TotalSellerAmount += product.Price * item.Quantity;
                    }
                    newOrder.SellerOrders.Add(SellerOrder);
                }

                decimal totalShippingFee = 0;
                foreach (var seller in newOrder.SellerOrders)
                {
                    var sellerShipping = await _ghtkService.CalculateShippingFeeAsync(
                        address,
                        seller.Orderitems.Select(a => new OrderItemsDto { ProductId = a.ProductId, Quantity = a.Quantity }),
                        seller.TotalSellerAmount
                    );
                    seller.ShippingFee = sellerShipping;
                    totalShippingFee += sellerShipping;
                }
                newOrder.TotalShippingFee = totalShippingFee;

                // Discount logic
                if (!string.IsNullOrEmpty(entity.DiscountCodeApplied))
                {
                    var discount = await _discountDAO.GetDiscountByCode(entity.DiscountCodeApplied);
                    if (discount == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Không tìm thấy mã giảm giá";
                        return response;
                    }
                    if (discount.EndDate < DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Mã giảm giá đã hết hạn";
                        return response;
                    }
                    if (discount.StartDate > DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Mã giảm giá chưa bắt đầu";
                        return response;
                    }
                    if (discount.MinimumOrderAmount > subtotal)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Giá trị đơn hàng không đủ để áp dụng mã giảm giá này";
                        return response;
                    }
                    newOrder.DiscountAmountApplied = discount.DiscountType switch
                    {
                        "Percentage" => Math.Round(subtotal * (discount.Value / 100), 2),
                        "FixedAmount" => discount.Value,
                        "FreeShipping" => Math.Min(discount.Value, newOrder.TotalShippingFee),
                        _ => 0
                    };
                }


                decimal totalDiscountToAllocate = newOrder.DiscountAmountApplied ?? 0;

                if (totalDiscountToAllocate > 0 && subtotal > 0)
                {
                    decimal remainingDiscount = totalDiscountToAllocate;

                    for (int i = 0; i < newOrder.SellerOrders.Count; i++)
                    {
                        var seller = ((List<SellerOrder>)newOrder.SellerOrders)[i];
                        decimal allocatedDiscount;

                        if (i == newOrder.SellerOrders.Count - 1)
                        {
                            allocatedDiscount = remainingDiscount;
                        }
                        else
                        {
                            decimal allocationRatio = seller.TotalSellerAmount / subtotal;
                            allocatedDiscount = Math.Round(totalDiscountToAllocate * allocationRatio, 2);
                            remainingDiscount -= allocatedDiscount;
                        }

                        seller.TaxAmount = allocatedDiscount;
                    }
                }

                newOrder.FinalAmount = subtotal + newOrder.TotalShippingFee - (newOrder.DiscountAmountApplied ?? 0);

                foreach (var seller in newOrder.SellerOrders)
                {
                    seller.NetPayoutAmount = seller.TotalSellerAmount
                                                 + seller.ShippingFee
                                                 - seller.TaxAmount;
                }


                // Insert main order
                var orderInsertResult = await _dao.Insert(newOrder);
                if (orderInsertResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = ErrorMessage.ServerError;
                    return response;
                }

                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    product.Quantity -= item.Quantity;
                    product.SoldItem += item.Quantity;
                    await _productDao.UpdateProduct(product);
                }
                var cart = await _shoppingCartDao.GetByUserId(UserId);
                var list = _cartitemDAO.GetAllCart().Where(x => x.CartId == cart.Id);
                response.Result = await _shoppingCartDao.Clear(list.ToList()) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged; response.Result = ResultValue.Success;
                response.Data = newOrder.Id;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }


        public async Task<BaseResponseDto> GetOrders(string sellerId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(sellerId) || !uint.TryParse(sellerId, out uint sellerIdNum))
            {
                response.Result = ResultValue.Unauthorized;
                response.Message = "ID người bán không hợp lệ";
                return response;
            }

            try
            {
                if (await _sellerDao.GetById(sellerIdNum) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                var orders = await _SellerOrderDao.GetBySellerId(sellerIdNum);

                response.Data = orders.Select(a => new SellerOrderByIdOutDtos
                {
                    ConfirmedAt = a.ConfirmedAt,
                    CreatedAt = a.CreatedAt,
                    ShippingFee = a.ShippingFee,
                    Id = a.Id,
                    TotalSellerAmount = a.TotalSellerAmount,
                    SellerId = a.SellerId,
                    SellerOrderStatus = a.SellerOrderStatus,
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Không có sẵn",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Không có sẵn",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Không có sẵn",
                    OrderItems = a.Orderitems.Select(oi => new OrderItemBySellerOrderOutDtos
                    {
                        Id = oi.Product.Id,
                        Price = oi.Product.Price,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        TotalPrice = oi.PriceAtTime * oi.Quantity
                    }).ToList(),
                });
                response.Result = orders == null ? ResultValue.NoData : ResultValue.Success;

            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;
        }

        public async Task<BaseResponseDto> Delete(uint id)
        {
            var response = new BaseResponseDto();
            var entity = await _dao.GetById(id);
            if (entity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            response.Result = await _dao.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }

        public async Task<BaseResponseDto> DenyOrder(string SellerId, uint SellerOrderId)
        {
            var response = new BaseResponseDto();
            try
            {
                if (string.IsNullOrEmpty(SellerId) || !uint.TryParse(SellerId, out uint sellerIdNum))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "ID người bán không hợp lệ";
                    return response;
                }
                var seller = await _sellerDao.GetById(sellerIdNum);
                if (seller == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                var SellerOrder = await _SellerOrderDao.GetById(SellerOrderId);
                if (SellerOrder == null || SellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Không tìm thấy đơn hàng của người bán";
                    return response;
                }
                if (SellerOrder.SellerOrderStatus != StatusConstant.Pending)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Chỉ các đơn hàng đang chờ xử lý mới có thể bị từ chối";
                    return response;
                }
                if (SellerId != null && SellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "Bạn không được phép từ chối đơn hàng này";
                    return response;
                }
                SellerOrder.SellerOrderStatus = StatusConstant.Cancelled;
                var updateResult = await _SellerOrderDao.Update(SellerOrder);
                if (updateResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = ErrorMessage.ServerError;
                    return response;
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
                return response;
            }
        }

        public async Task<BaseResponseDto> CustmerChangeOrder(string userId, uint SellerOrderId, string OrderState)
        {
            var response = new BaseResponseDto();
            try
            {
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "ID người dùng không hợp lệ";
                    return response;
                }
                var user = await _userDao.GetUserById(userGuid);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người dùng";
                    return response;
                }
                var SellerOrder = await _SellerOrderDao.GetById(SellerOrderId, true, false, true);
                if (SellerOrder == null || SellerOrder.ParentOrder.UserId != userGuid)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Không tìm thấy đơn hàng của người bán";
                    return response;
                }
                if (OrderState == StatusConstant.Cancelled)
                {
                    if (SellerOrder.SellerOrderStatus != StatusConstant.Pending)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Chỉ các đơn hàng đang chờ xử lý mới có thể bị hủy";
                        return response;
                    }
                    SellerOrder.SellerOrderStatus = OrderState;
                    if (SellerOrder.Shipment != null &&
                    !string.IsNullOrEmpty(SellerOrder.Shipment.TrackingCode) &&
                    SellerOrder.SellerOrderStatus == StatusConstant.Processing)
                    {
                        var res = await _ghtkService.CancelShipmentAsync(SellerOrder.Shipment.TrackingCode);
                        if (!res.Success)
                        {
                            response.Result = ResultValue.Failed;
                            response.Message = res.Message;
                            return response;
                        }
                    }
                }
                if (OrderState == StatusConstant.Unpaid)
                {
                    SellerOrder.SellerOrderStatus = OrderState;
                }
                else
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không có quyền chỉnh sửa!";
                    return response;
                }
                await _SellerOrderDao.Update(SellerOrder);
                response.Result = ResultValue.Success;
                return response;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
                return response;
            }
        }

        // ====== NEW: Admin hoặc Seller đổi trạng thái SellerOrder ======
        private static readonly HashSet<string> AllowedSellerOrderStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            StatusConstant.Pending,
            StatusConstant.Processing,
            StatusConstant.Shipped,
            StatusConstant.Completed,
            StatusConstant.Cancelled,
            StatusConstant.Refunded
        };

        public async Task<BaseResponseDto> ChangeSellerOrderStatus(SellerOrderChangeStatusDto dto, string? actorSellerId, bool actorIsAdmin)
        {
            var res = new BaseResponseDto();
            try
            {
                if (!AllowedSellerOrderStatuses.Contains(dto.NewStatus))
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Trạng thái không hợp lệ.";
                    return res;
                }

                var SellerOrder = await _SellerOrderDao.GetById(dto.SellerOrderId);
                if (SellerOrder == null)
                {
                    res.Result = ResultValue.NoData;
                    res.Message = "Không tìm thấy đơn của người bán.";
                    return res;
                }

                // Nếu không phải Admin thì phải đúng seller sở hữu
                if (!actorIsAdmin)
                {
                    if (string.IsNullOrEmpty(actorSellerId) || !uint.TryParse(actorSellerId, out uint sellerIdNum))
                    {
                        res.Result = ResultValue.Unauthorized;
                        res.Message = "Không xác định được Seller hiện tại.";
                        return res;
                    }
                    if (SellerOrder.SellerId != sellerIdNum)
                    {
                        res.Result = ResultValue.Unauthorized;
                        res.Message = "Bạn không có quyền đổi trạng thái đơn này.";
                        return res;
                    }
                }

                // Trạng thái cuối cùng không cho đổi tiếp
                if (string.Equals(SellerOrder.SellerOrderStatus, StatusConstant.Cancelled, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(SellerOrder.SellerOrderStatus, StatusConstant.Refunded, StringComparison.OrdinalIgnoreCase))
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Đơn đã ở trạng thái cuối, không thể đổi.";
                    return res;
                }

                // Nếu đổi sang Cancelled khi đang Pending/Processing => hủy vận chuyển
                if (dto.NewStatus.Equals(StatusConstant.Cancelled, StringComparison.OrdinalIgnoreCase))
                {
                    if (SellerOrder.Shipment != null &&
                        !string.IsNullOrEmpty(SellerOrder.Shipment.TrackingCode) &&
                        (SellerOrder.SellerOrderStatus == StatusConstant.Pending ||
                         SellerOrder.SellerOrderStatus == StatusConstant.Processing))
                    {
                        var cancelRes = await _ghtkService.CancelShipmentAsync(SellerOrder.Shipment.TrackingCode);
                        if (!cancelRes.Success)
                        {
                            res.Result = ResultValue.Failed;
                            res.Message = $"Huỷ vận chuyển thất bại: {cancelRes.Message}";
                            return res;
                        }
                    }
                }

                SellerOrder.SellerOrderStatus = dto.NewStatus;
                var affected = await _SellerOrderDao.Update(SellerOrder);

                res.Result = affected > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
                res.Data = new { SellerOrder.Id, SellerOrder.SellerId, SellerOrder.SellerOrderStatus };
                return res;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
                return res;
            }
        }
    }
}
