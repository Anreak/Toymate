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

namespace Services.Implementations
{
    public class OrderService(OrderDAO dao, IGhtkShippingService ghtkService, OrderitemDAO orderitemDAO,
        UseraddressDAO useraddressDAO, ProductDAO productDAO, DiscountDAO discountDAO, SellerorderDAO sellerorderDAO,
        SellerDAO sellerDAO, UserDAO userDAO, ShipmentDAO shipmentDAO) : IOrderService
    {
        private readonly OrderDAO _dao = dao;
        private readonly OrderitemDAO _itemDao = orderitemDAO;
        private readonly UseraddressDAO _addressDao = useraddressDAO;
        private readonly ProductDAO _productDao = productDAO;
        private readonly DiscountDAO _discountDAO = discountDAO;
        private readonly IGhtkShippingService _ghtkService = ghtkService;
        private readonly SellerorderDAO _sellerOrderDao = sellerorderDAO;
        private readonly SellerDAO _sellerDao = sellerDAO;
        private readonly UserDAO _userDao = userDAO;
        private readonly ShipmentDAO _shipmentDao = shipmentDAO;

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
                UserId = a.UserId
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
                UserId = a.UserId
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
                    temp.AddRange(order.Sellerorders.Select(a => new SellerOrderByIdOutDtos
                    {
                        ConfirmedAt = a.ConfirmedAt,
                        CreatedAt = a.CreatedAt,
                        ShippingFee = a.ShippingFee,
                        Id = a.Id,
                        TotalSellerAmount = a.TotalSellerAmount,
                        SellerId = a.SellerId,
                        SellerOrderStatus = a.SellerOrderStatus,
                        TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Not available",
                        DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Not available",
                        PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Not available",
                        OrderItems = [.. a.Orderitems.Select(oi => new OrderItemBySellerOrderOutDtos
                    {
                        Id = oi.Product.Id,
                        Price = oi.Product.Price,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        TotalPrice = oi.PriceAtTime * oi.Quantity
                    })],
                    }));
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
                    response.Message = "Invalid seller ID";
                    return response;
                }
                var sellerOrder = await _sellerOrderDao.GetById(SellerOrderId,true,true);
                if (sellerOrder == null || sellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Seller order not found";
                    return response;
                }
                if (sellerOrder.SellerOrderStatus != StatusConstant.Pending)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Only pending orders can be confirmed";
                    return response;
                }
                var seller = await _sellerDao.GetById(sellerIdNum, true, false, true, false);
                if (seller == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                sellerOrder.SellerOrderStatus = StatusConstant.Processing;
                sellerOrder.ConfirmedAt = DateTime.UtcNow;

                var uAddress = sellerOrder.ParentOrder.ShippingAddress;
                if (uAddress == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Shipping address not found";
                    return response;
                }

                var temp = new List<OrderItemsDto>();
                foreach (var a in sellerOrder.Orderitems)
                {
                    temp.Add(new OrderItemsDto
                    {
                        ProductId = a.ProductId,
                        Quantity = a.Quantity
                    });
                }
                var res = await _ghtkService.CreateGhtkOrderAsync(SellerOrderId.ToString(), uAddress.RecipientName
                    , uAddress.RecipientPhoneNumber, seller.Sellerdetail.BusinessAddressId ?? 0, temp, sellerOrder.NetPayoutAmount);
                if (!res.Success)
                {
                    response.Message = res.Message;
                    response.Result = ResultValue.Failed;
                    return response;
                }
                Shipment shipment = new Shipment
                {
                    SellerOrderId = sellerOrder.Id,
                    Status = ShippingStatus.Pending,
                    UpdatedAt = DateTime.UtcNow,
                    Carrier = "GHTK",
                    TrackingCode = res.Order.TrackingId.ToString(),
                    PickDate = res.Order.EstimatedPickTime,
                    ReceiveDate = res.Order.EstimatedDeliverTime,

                };
                sellerOrder.SellerOrderStatus = StatusConstant.Processing;

                await _shipmentDao.Insert(shipment);

                var updateResult = await _sellerOrderDao.Update(sellerOrder);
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
                    response.Message = "Invalid seller ID";
                    return response;
                }
                var orders = _sellerOrderDao.GetSellerOrdersBySellerId(id);
                if (orders == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                response.Data = orders.Select(a => new SellerOrderByUserOutDtos
                {
                    ConfirmedAt = a.ConfirmedAt,
                    CreatedAt = a.CreatedAt,
                    ShippingFee = a.ShippingFee,
                    Id = a.Id,
                    TotalSellerAmount = a.TotalSellerAmount,
                    SellerId = a.SellerId,
                    SellerOrderStatus = a.SellerOrderStatus,
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Not available",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Not available",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Not available"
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


        public async Task<BaseResponseDto> GetSellerSellerOrdersById(string sellerId, uint sellerOrdersId)
        {
            var response = new BaseResponseDto();
            try
            {
                if (sellerId == null || !uint.TryParse(sellerId, out uint id))
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "Invalid seller ID";
                    return response;
                }
                var a = await _sellerOrderDao.GetSellerOrdersById(sellerOrdersId);
                if (a == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                if (a.SellerId != id)
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = ErrorMessage.Unauthorized;
                    return response;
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
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Not available",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Not available",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Not available",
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
                SellerOrderCostOutDto sellerOrderCostOutDto = new SellerOrderCostOutDto();
                if (address == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Address not found";
                    return response;
                }

                var productCache = new Dictionary<uint, Product>();
                foreach (var item in entity.OrderItems)
                {
                    var product = await _productDao.GetProductById(item.ProductId);
                    if (product == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Products not found";
                        return response;
                    }
                    if (product.Quantity < item.Quantity)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Not enough quantity for product {product.Name}";
                        return response;
                    }
                    productCache[item.ProductId] = product;
                }

                // Group items by seller
                var sellerOrderDict = new Dictionary<uint, SellerOrderCostOutDto>();
                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    if (!sellerOrderDict.TryGetValue(product.SellerId, out var sellerOrder))
                    {
                        sellerOrder = new SellerOrderCostOutDto
                        {
                            SellerOrderItems = new List<OrderItemsDto>()
                        };
                        sellerOrderDict[product.SellerId] = sellerOrder;
                    }
                    sellerOrder.SellerOrderItems.Add(item);
                    sellerOrder.Price += product.Price * item.Quantity;
                    orderCostOutDto.Price += product.Price * item.Quantity;
                }

                // Calculate shipping and seller info
                foreach (var kvp in sellerOrderDict)
                {
                    var sellerId = kvp.Key;
                    var seller = await _sellerDao.GetById(sellerId, true);
                    var sellerOrder = kvp.Value;
                    sellerOrder.SellerId = sellerId;
                    sellerOrder.SellerName = (seller)?.ShopName;
                    sellerOrder.ShippingFees = await _ghtkService.CalculateShippingFeeAsync(
                        address,
                        sellerOrder.SellerOrderItems,
                        sellerOrder.Price
                    );
                    var time = AddressService.CalculateDeliveryTime(address, seller.Sellerdetail.BusinessAddress);
                    sellerOrder.EstimatedEndReceiveDate = time.EstimatedEndReceiveDate;
                    sellerOrder.EstimatedStartReceiveDate = time.EstimatedStartReceiveDate;
                    orderCostOutDto.ShippingFees += sellerOrder.ShippingFees;
                    orderCostOutDto.OrderSeller.Add(sellerOrder);
                }

                // Discount logic
                if (!string.IsNullOrEmpty(entity.DiscountCodeApplied))
                {
                    var discount = await _discountDAO.GetDiscountByCode(entity.DiscountCodeApplied);
                    if (discount == null)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Discount not found";
                        return response;
                    }
                    if (discount.EndDate < DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Discount expired";
                        return response;
                    }
                    if (discount.StartDate > DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Discount not started yet";
                        return response;
                    }
                    if (discount.MinimumOrderAmount > orderCostOutDto.Price)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Order value not enough for this discount";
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
                        response.Message = "Invalid discount type";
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
                    response.Message = "User is not authenticated";
                    return response;
                }
                if (entity.OrderItems == null || entity.OrderItems.Count == 0)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Invalid input data";
                    return response;
                }
                var user = await _userDao.GetUserById(UserId);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                if (entity.OrderItems.Any(oi => oi.Quantity <= 0))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Quantity must be greater than 0";
                    return response;
                }
                if (entity.OrderItems.GroupBy(oi => oi.ProductId).Any(g => g.Count() > 1))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Duplicate products in order items";
                    return response;
                }
                if (user.IsBlacklisted || !(user.IsActive ?? false))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User is blacklisted";
                    return response;
                }
                // Validate address
                var address = await _addressDao.GetById(entity.ShippingAddressId);
                if (address == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Address not found";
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
                        response.Message = "Products not found";
                        return response;
                    }
                    if (product.Quantity < item.Quantity)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = $"Not enough quantity for product {product.Name}";
                        return response;
                    }
                    productCache[item.ProductId] = product;
                }

                // Group items by seller
                var sellerOrderItems = new Dictionary<uint, List<OrderItemsDto>>();
                decimal subtotal = 0;
                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    if (!sellerOrderItems.ContainsKey(product.SellerId))
                        sellerOrderItems[product.SellerId] = new List<OrderItemsDto>();
                    sellerOrderItems[product.SellerId].Add(item);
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
                    Sellerorders = new List<Sellerorder>()
                };

                // Platform fee
                newOrder.PlatformFee = Math.Round(subtotal * FeeConstant.PlatFormFee, 2);


                // Insert Sellerorders and Orderitems
                foreach (var seller in sellerOrderItems)
                {
                    var sellerId = seller.Key;
                    var sellerItems = seller.Value;

                    var sellerOrder = new Sellerorder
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
                        sellerOrder.Orderitems.Add(orderItem);
                        sellerOrder.TotalSellerAmount += product.Price * item.Quantity;
                    }
                    newOrder.Sellerorders.Add(sellerOrder);
                }

                decimal totalShippingFee = 0;
                foreach (var seller in newOrder.Sellerorders)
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
                        response.Message = "Discount not found";
                        return response;
                    }
                    if (discount.EndDate < DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Discount expired";
                        return response;
                    }
                    if (discount.StartDate > DateTime.UtcNow)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Discount not started yet";
                        return response;
                    }
                    if (discount.MinimumOrderAmount > subtotal)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Order value not enough for this discount";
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

                    for (int i = 0; i < newOrder.Sellerorders.Count; i++)
                    {
                        var seller = ((List<Sellerorder>)newOrder.Sellerorders)[i];
                        decimal allocatedDiscount;

                        if (i == newOrder.Sellerorders.Count - 1)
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

                foreach (var seller in newOrder.Sellerorders)
                {
                    seller.NetPayoutAmount = seller.TotalSellerAmount
                                             + seller.ShippingFee
                                             - seller.TaxAmount;
                }

                foreach (var item in entity.OrderItems)
                {
                    var product = productCache[item.ProductId];
                    product.Quantity -= item.Quantity;
                    await _productDao.UpdateProduct(product);
                }

                // Insert main order
                var orderInsertResult = await _dao.Insert(newOrder);
                if (orderInsertResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = ErrorMessage.ServerError;
                    return response;
                }

                response.Result = ResultValue.Success;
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
                response.Message = "Invalid seller ID";
                return response;
            }

            try
            {
                if (await _sellerDao.GetById(sellerIdNum) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                var orders = await _sellerOrderDao.GetBySellerId(sellerIdNum);

                response.Data = orders.Select(a => new SellerOrderByIdOutDtos
                {
                    ConfirmedAt = a.ConfirmedAt,
                    CreatedAt = a.CreatedAt,
                    ShippingFee = a.ShippingFee,
                    Id = a.Id,
                    TotalSellerAmount = a.TotalSellerAmount,
                    SellerId = a.SellerId,
                    SellerOrderStatus = a.SellerOrderStatus,
                    TrackingCode = a.Shipment != null ? a.Shipment.TrackingCode : "Not available",
                    DelveringDate = a.Shipment != null ? a.Shipment.ReceiveDate : "Not available",
                    PickingDate = a.Shipment != null ? a.Shipment.PickDate : "Not available",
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
                    response.Message = "Invalid seller ID";
                    return response;
                }
                var seller = await _sellerDao.GetById(sellerIdNum);
                if (seller == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                var sellerOrder = await _sellerOrderDao.GetById(SellerOrderId);
                if (sellerOrder == null || sellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Seller order not found";
                    return response;
                }
                if (sellerOrder.SellerOrderStatus != StatusConstant.Pending)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Only pending orders can be denied";
                    return response;
                }
                if (SellerId != null && sellerOrder.SellerId != sellerIdNum)
                {
                    response.Result = ResultValue.Unauthorized;
                    response.Message = "You are not authorized to deny this order";
                    return response;
                }
                sellerOrder.SellerOrderStatus = StatusConstant.Cancelled;
                var updateResult = await _sellerOrderDao.Update(sellerOrder);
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
                    response.Message = "Invalid user ID";
                    return response;
                }
                var user = await _userDao.GetUserById(userGuid);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                var sellerOrder = await _sellerOrderDao.GetById(SellerOrderId, true, false, true);
                if (sellerOrder == null || sellerOrder.ParentOrder.UserId != userGuid)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Seller order not found";
                    return response;
                }
                if (OrderState == StatusConstant.Cancelled)
                {
                    if (sellerOrder.SellerOrderStatus != StatusConstant.Pending)
                    {
                        response.Result = ResultValue.Failed;
                        response.Message = "Only pending orders can be cancelled";
                        return response;
                    }
                    sellerOrder.SellerOrderStatus = OrderState;
                    if (sellerOrder.Shipment != null &&
                    !string.IsNullOrEmpty(sellerOrder.Shipment.TrackingCode) &&
                    sellerOrder.SellerOrderStatus == StatusConstant.Processing)
                    {
                        var res = await _ghtkService.CancelShipmentAsync(sellerOrder.Shipment.TrackingCode);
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
                    sellerOrder.SellerOrderStatus = OrderState;
                }
                else
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không có quyền chỉnh sửa!";
                    return response;
                }
                await _sellerOrderDao.Update(sellerOrder);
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

                var sellerOrder = await _sellerOrderDao.GetById(dto.SellerOrderId);
                if (sellerOrder == null)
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
                    if (sellerOrder.SellerId != sellerIdNum)
                    {
                        res.Result = ResultValue.Unauthorized;
                        res.Message = "Bạn không có quyền đổi trạng thái đơn này.";
                        return res;
                    }
                }

                // Trạng thái cuối cùng không cho đổi tiếp
                if (string.Equals(sellerOrder.SellerOrderStatus, StatusConstant.Cancelled, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(sellerOrder.SellerOrderStatus, StatusConstant.Refunded, StringComparison.OrdinalIgnoreCase))
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Đơn đã ở trạng thái cuối, không thể đổi.";
                    return res;
                }

                // Nếu đổi sang Cancelled khi đang Pending/Processing => hủy vận chuyển
                if (dto.NewStatus.Equals(StatusConstant.Cancelled, StringComparison.OrdinalIgnoreCase))
                {
                    if (sellerOrder.Shipment != null &&
                        !string.IsNullOrEmpty(sellerOrder.Shipment.TrackingCode) &&
                        (sellerOrder.SellerOrderStatus == StatusConstant.Pending ||
                         sellerOrder.SellerOrderStatus == StatusConstant.Processing))
                    {
                        var cancelRes = await _ghtkService.CancelShipmentAsync(sellerOrder.Shipment.TrackingCode);
                        if (!cancelRes.Success)
                        {
                            res.Result = ResultValue.Failed;
                            res.Message = $"Huỷ vận chuyển thất bại: {cancelRes.Message}";
                            return res;
                        }
                    }
                }

                sellerOrder.SellerOrderStatus = dto.NewStatus;
                var affected = await _sellerOrderDao.Update(sellerOrder);

                res.Result = affected > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
                res.Data = new { sellerOrder.Id, sellerOrder.SellerId, sellerOrder.SellerOrderStatus };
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
