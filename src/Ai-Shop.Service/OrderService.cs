using Ai_Shop.Core;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Core.Specifications.Order_Specs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Service
{
    public class OrderService : IOrderService
    {

        #region Properties
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        //private readonly IProductRepository _productRepository;
        //private readonly IGenericRepository<DeliveryMethod> _deliveryMethodRepo;
        //private readonly IGenericRepository<Order> _orderRepo;


        #endregion

        #region Constructor
        public OrderService(IBasketRepository basketRepository,
            IUnitOfWork unitOfWork , IPaymentService paymentService
            ///, IProductRepository productRepository
            ///,IGenericRepository<DeliveryMethod> deliveryMethodRepo
            ///,IGenericRepository<Order> orderRepo
            )
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _paymentService = paymentService;
            ///_productRepository = productRepository;
            ///_deliveryMethodRepo = deliveryMethodRepo;
            ///_orderRepo = orderRepo;
        }
        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress)
        {


            // 1.Get Basket From Basket Repo

            var basket = await _basketRepository.GetBasketAsync(basketId);


            // 2.Get Selected Items at Basket From Product Repo

            var OrderItems = new List<OrderItem>();

            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await _unitOfWork.ProductsRepository.GetbyIdAsync(item.Id);

                    var productItemOrdered = new ProductItemOrdered(item.Id, product.Name, item.size, item.color);

                    var orderItem = new OrderItem(productItemOrdered, product.ProdcutPictures, item.Quantity, product.Price);

                  if(await _unitOfWork.ProductsRepository.IsProductInStock(item.Id))
                    {
                        OrderItems.Add(orderItem);
                    }
                
                }
            }
            //  3.Calculate SubTotal
            var subTotal = OrderItems.Sum(OrderItem => OrderItem.Price * OrderItem.Quantity);


            //   4.Get Delivery Method From DeliveryMethod Repo

            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetbyIdAsync(deliveryMethodId);

            var orederRepo = _unitOfWork.Repository<Order>();

            #region Payment With Order
            var orderSpecs = new OrderWithPaymentIntentSpec(basket.PaymentIntentId);

            var exisitingOreder = await orederRepo.GetWithSpecAsync(orderSpecs);

            // check order is existing before
            if (exisitingOreder != null)
            {
                orederRepo.DeleteAsync(exisitingOreder); // if the order is existing before => Delete

                await _paymentService.CreateOrUpdatePaymentIntent(basketId); //  for no order with the same id
            } 
            #endregion

            //    5.Create Order

            var order = new Order(buyerEmail, shippingAddress, deliveryMethod, OrderItems , subTotal ,basket.PaymentIntentId);
            //     6.Add Order Locally
            await orederRepo.AddAsync(order);

          
            //   7.Save Order ToDataBase
          var Result =  await _unitOfWork.CompleteAsync();

            if (Result <= 0)
                return null;


            if (order.Status == OrderStatus.PaymentSucceeded)
            {
                foreach (var item in OrderItems)
                {
                    var product = await _unitOfWork.ProductsRepository.GetbyIdAsync(item.Product.ProductId);
                    if (product != null)
                    {
                        // Update product quantity
                        product.Quantity -= item.Quantity;
                        _unitOfWork.ProductsRepository.UpdateAsync(product); 
                    }
                }
            }
            return order;
            

        }
        #endregion

        #region EditOrder
        public async Task<Order?> EditOrderAsync(int orderId, string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress)
        {
            var orderRepo = _unitOfWork.Repository<Order>();
            var existingOrder = await orderRepo.GetbyIdAsync(orderId);

            if (existingOrder == null)
                return null;

            var basket = await _basketRepository.GetBasketAsync(basketId);

            var updatedOrderItems = new List<OrderItem>();

            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await _unitOfWork.ProductsRepository.GetbyIdAsync(item.Id);
                    var productItemOrdered = new ProductItemOrdered(item.Id, product.Name, item.size, item.color);
                    var orderItem = new OrderItem(productItemOrdered, product.ProdcutPictures, item.Quantity, product.Price);

                    if (await _unitOfWork.ProductsRepository.IsProductInStock(item.Id))
                    {
                        updatedOrderItems.Add(orderItem);
                    }
                }
            }

            var subTotal = updatedOrderItems.Sum(orderItem => orderItem.Price * orderItem.Quantity);
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetbyIdAsync(deliveryMethodId);

            var orderSpecs = new OrderWithPaymentIntentSpec(basket.PaymentIntentId);
            var existingPaymentOrder = await orderRepo.GetWithSpecAsync(orderSpecs);

            if (existingPaymentOrder != null && existingPaymentOrder.Id != orderId)
            {
                orderRepo.DeleteAsync(existingPaymentOrder);
                await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            }

            existingOrder.BuyerEmail = buyerEmail;
            existingOrder.ShippingAddress = shippingAddress;
            existingOrder.DeliveryMethod = deliveryMethod;
            existingOrder.Items = updatedOrderItems;
            existingOrder.Subtotal = subTotal;
            existingOrder.PaymentIntentId = basket.PaymentIntentId;

            var result = await _unitOfWork.CompleteAsync();

            if (result <= 0)
                return null;

            if (existingOrder.Status == OrderStatus.PaymentSucceeded)
            {
                foreach (var item in updatedOrderItems)
                {
                    var product = await _unitOfWork.ProductsRepository.GetbyIdAsync(item.Product.ProductId);
                    if (product != null)
                    {
                        product.Quantity -= item.Quantity;
                        _unitOfWork.ProductsRepository.UpdateAsync(product);
                    }
                }
            }

            return existingOrder;
        }


        #endregion

        #region DeleteOrder
        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            // 1. Get Order from Order Repo
            var orderRepo = _unitOfWork.Repository<Order>();
            var existingOrder = await orderRepo.GetbyIdAsync(orderId);

            if (existingOrder == null)
                return false; // Order not found

            // 2. Handle stock adjustments if the order was already processed
            if (existingOrder.Status == OrderStatus.PaymentSucceeded)
            {
                foreach (var item in existingOrder.Items)
                {
                    var product = await _unitOfWork.ProductsRepository.GetbyIdAsync(item.Product.ProductId);
                    if (product != null)
                    {
                        // Revert product quantity
                        product.Quantity += item.Quantity;
                         _unitOfWork.ProductsRepository.UpdateAsync(product);
                    }
                }
            }

            // 3. Delete the Order
             orderRepo.DeleteAsync(existingOrder);

            // 4. Save changes to the database
            var result = await _unitOfWork.CompleteAsync();

            return result > 0;
        }

        #endregion

        #region GetDeliveryMethod
        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
           => await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();


        #endregion

        #region GetAllOrders
        public async Task<IReadOnlyList<Order>> GetOrders()
        {
            var spec = new OrderSpecification();
            var orders =await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(spec);
            return orders;
        }
    
        #endregion

        #region GetOrderByIdForUser
        public Task<Order?> GetOrderByIdForUserAsync(string buyerEmail, int orderId)
        {
            var orderRepo = _unitOfWork.Repository<Order>();
            var spec = new OrderSpecification(orderId, buyerEmail);
            var order = orderRepo.GetWithSpecAsync(spec);
            return order;
        }

      

        #endregion

        #region GetAllOrdersForSpecificUser
        public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
        {
            var orderRepo = _unitOfWork.Repository<Order>();

            var spec = new OrderSpecification(buyerEmail);

            var orders = await orderRepo.GetAllWithSpecAsync(spec);

            return orders;
        } 
        #endregion

    }
}
