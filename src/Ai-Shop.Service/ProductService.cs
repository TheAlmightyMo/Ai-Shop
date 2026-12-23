using Ai_Shop.Core;
using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Services.contract;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Ai_Shop.Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Ai_Shop.Core.Entities;
using Stripe;
using Product = Ai_Shop.Core.Entities.Product;
using Review = Ai_Shop.Core.Entities.Product_Aggregate.Review;
using Stripe.Climate;
using Ai_Shop.Core.Specifications.Product_Specifications;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace Ai_Shop.Service
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly IOrderService _orderService;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProductService(IUnitOfWork unitOfWork
            , UserManager<AppUser> userManager
            , IOrderService orderService,
            IWebHostEnvironment hostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _orderService = orderService;
            _hostEnvironment = hostEnvironment;
        }

        #region GetAllProduct
        public Task<IReadOnlyList<Product>> GetProductsAsync(ProductSpecParams productSpecParams)
        {
            var spec = new ProductSpecifications(productSpecParams);

            var products =  _unitOfWork.ProductsRepository.GetAllWithSpecAsync(spec);

            return products;
        }

        #endregion

        #region GetCount
        public Task<int> GetCountAsync(ProductSpecParams specParams)
        {
            var countSpec = new ProductWithFilterForCountSpecfication(specParams);

            var count =  _unitOfWork.ProductsRepository.GetCountWithSpecAsync(countSpec);

            return count;
        }
        #endregion

        #region GetProductById
        public Task<Product?> GetProductAsync(int productId)
        {
            var spec = new ProductSpecifications(productId);

            var Product =  _unitOfWork.ProductsRepository.GetWithSpecAsync(spec);

            return Product;
        }


        #endregion

        #region Create-Review
        public async Task<Review?> CreateReviewAsync(string Email, int Rate, int ProductId, string? Comment)
        {
            var orders = await _orderService.GetOrdersForUserAsync(Email);
            if (orders.Any(order => order.Items.Any(item => item.Product.ProductId == ProductId)))
            {
                var reviewRepo = _unitOfWork.Repository<Review>();

                var Appuser = await _userManager.FindByEmailAsync(Email);

                var userrepo = _unitOfWork.Repository<User>();

                var spec = new UserSpecification(Email);

                var cuurentuser = await userrepo.GetWithSpecAsync(spec);

                if (cuurentuser != null)
                {
                    var review = new Review(Rate, ProductId, cuurentuser.Id, new List<ReviewComment>(), cuurentuser);

                    if (!string.IsNullOrEmpty(Comment))
                    {
                        review.Comments.Add(new ReviewComment { CommentText = Comment });
                    }

                    // Add Review Locally 
                    await reviewRepo.AddAsync(review);
                    // Save Review in database 
                    var result = await _unitOfWork.CompleteAsync();
                    if (result <= 0)
                        return null;

                    return review; // Return the review object here
                }
                else
                {
                    var newUser = new User(Appuser.UserName, Appuser.Email);

                    var review = new Review(Rate, ProductId, newUser.Id, new List<ReviewComment>(), newUser);

                    if (!string.IsNullOrEmpty(Comment))
                    {
                        review.Comments.Add(new ReviewComment { CommentText = Comment });
                    }

                    // Add Review Locally 
                    await reviewRepo.AddAsync(review);
                    // Save Review in database 
                    var result = await _unitOfWork.CompleteAsync();
                    if (result <= 0)
                        return null;

                    return review; // Return the review object here
                }
            }
            else
            {
                return null;
            }
        }


        #endregion

        #region Create-Product
        public async Task<Product?> CreateProductAsync(string Name, string Description, decimal Price, bool isDesignable, int Quantity, int TypeId, ICollection<IFormFile> pictures, ICollection<int> productColorsIds, ICollection<int> productSizesIds, ProductGenderType genderType, ProductStatus productStatus)
        {
            var ProductRepo = _unitOfWork.ProductsRepository;
            var Product = new Product()
            {
                Name = Name,
                Description = Description,
                Price = Price,
                IsDesignable = isDesignable,
                Quantity = Quantity,
                TypeId = TypeId,
                GenderType = genderType,
                ProductStatus = productStatus
            };

            // Save pictures to wwwroot/images and add paths to the product
            foreach (var picture in pictures)
            {
                if (picture != null && picture.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images","products" );
                    string uniqueFileName = $"{Guid.NewGuid()}{picture.FileName}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await picture.CopyToAsync(fileStream);
                    }

                    Product.ProdcutPictures.Add(new Picture { PictureURL = "images/products/" + uniqueFileName });
                }
            }

            // Add colors
            foreach (var colorId in productColorsIds)
            {
                var color = await _unitOfWork.Repository<Color>().GetbyIdAsync(colorId);
                if (color != null)
                {
                    Product.ProductColors.Add(new ProductColor { Color = color });
                }
            }

            // Associate existing sizes
            foreach (var sizeId in productSizesIds)
            {
                var size = await _unitOfWork.Repository<Size>().GetbyIdAsync(sizeId);
                if (size != null)
                {
                    Product.ProductSizes.Add(new ProductSize { Size = size });
                }
            }

            // Add Locally
            await ProductRepo.AddAsync(Product);

            // Save changes
            var Result = await _unitOfWork.CompleteAsync();
            if (Result <= 0)
            {
                return null;
            }

            return Product;
        }
        #endregion

        #region Update-Product
        public async Task<Product?> UpdateProductAsync(int productId, string Name, string Description, decimal Price, bool isDesignable, int Quantity, int TypeId, ICollection<IFormFile> pictures, ICollection<int> productColorsIds, ICollection<int> productSizesIds, ProductGenderType genderType, ProductStatus productStatus)
        {
            // Retrieve the existing product from the repository
            var existingProduct = await _unitOfWork.ProductsRepository.GetbyIdAsync(productId);

            // If the product doesn't exist, return null or throw an exception as per your requirements
            if (existingProduct == null)
            {
                return null;
            }

            // Update the properties of the existing product
            existingProduct.Name = Name;
            existingProduct.Description = Description;
            existingProduct.Price = Price;
            existingProduct.IsDesignable = isDesignable;
            existingProduct.Quantity = Quantity;
            existingProduct.TypeId = TypeId;
            existingProduct.GenderType = genderType;
            existingProduct.ProductStatus = productStatus;

            // Update pictures
            // Update pictures only if pictures collection is not null
            if (pictures.Count >0)
            {
                existingProduct.ProdcutPictures.Clear(); // Remove existing pictures

                foreach (var picture in pictures)
                {
                    if (picture != null && picture.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", "products");
                        string uniqueFileName = $"{Guid.NewGuid()}{picture.FileName}";
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await picture.CopyToAsync(fileStream);
                        }

                        existingProduct.ProdcutPictures.Add(new Picture { PictureURL = "images/products/" + uniqueFileName });
                    }
                }
            }
            else
            {
                // Load existing pictures to ensure they are not null
                existingProduct.ProdcutPictures = await _unitOfWork.ProductsRepository.GetProductPicturesAsync(productId);
            }

            // Update colors
            existingProduct.ProductColors.Clear(); // Remove existing colors
            foreach (var colorId in productColorsIds)
            {
                var color = await _unitOfWork.Repository<Color>().GetbyIdAsync(colorId);
                if (color != null)
                {
                    existingProduct.ProductColors.Add(new ProductColor { Color = color });
                }
            }

            // Update sizes
            existingProduct.ProductSizes.Clear(); // Remove existing sizes
            foreach (var sizeId in productSizesIds)
            {
                var size = await _unitOfWork.Repository<Size>().GetbyIdAsync(sizeId);
                if (size != null)
                {
                    existingProduct.ProductSizes.Add(new ProductSize { Size = size });
                }
            }

            // Update the product in the repository
             _unitOfWork.ProductsRepository.UpdateAsync(existingProduct);

            // Save changes
            var result = await _unitOfWork.CompleteAsync();
            if (result <= 0)
            {
                return null;
            }

            return existingProduct;
        }

        #endregion

        #region Delete-Product
        public async Task<bool> DeleteProductAsync(int productId)
        {
            // Retrieve the existing product from the repository
            var existingProduct = await _unitOfWork.ProductsRepository.GetbyIdAsync(productId);

            // If the product doesn't exist, return false or throw an exception as per your requirements
            if (existingProduct == null)
            {
                return false;
            }

            // Remove the product from the repository
           _unitOfWork.ProductsRepository.DeleteAsync(existingProduct);

            // Save changes
            var result = await _unitOfWork.CompleteAsync();

            // Return true if deletion was successful (result > 0), otherwise false
            return result > 0;
        }

       



        #endregion

    }
}


