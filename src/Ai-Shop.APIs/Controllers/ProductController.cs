using Ai_Shop.APIs.Dtos;
using Ai_Shop.APIs.Errors;
using Ai_Shop.APIs.Helpers;
using Ai_Shop.Core;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Core.Specifications;
using Ai_Shop.Core.Specifications.Product_Specifications;
using Ai_Shop.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using Type = Ai_Shop.Core.Entities.Product_Aggregate.Type;
namespace Ai_Shop.APIs.Controllers
{
    [Authorize(Roles = "User")]
    public class ProductController : APIBaseController
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ILogoService _logoService;
        private readonly IConfiguration _configuration;
        private static readonly HttpClient client = new HttpClient();
        private readonly string flaskApiUrl = "https://2ac6-102-41-45-152.ngrok-free.app/recommendLogos";

        public ProductController(
            IUnitOfWork unitOfWork

            , IMapper mapper,

            UserManager<AppUser> userManager,
            ITokenService tokenService,
            IOrderService orderService,
            IProductService productService,
            ILogoService logoService,
            IConfiguration configuration
           )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _tokenService = tokenService;
            _orderService = orderService;
            _productService = productService;
            _logoService = logoService;
           _configuration = configuration;
        }

        #region GetAllProducts
     
        [Cashed(600)] //Action Filter 
        [HttpGet]
        public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts([FromQuery] ProductSpecParams specParams)
        {
            

            var products = await _productService.GetProductsAsync(specParams);

            var count = await _productService.GetCountAsync(specParams);
            // data
            var mappedProducts = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);

            return Ok(new Pagination<ProductToReturnDto>(specParams.PageIndex, specParams.PageSize, count, mappedProducts));
        }

        #endregion

        #region GetProductByid
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
        {
            

            var Product = await _productService.GetProductAsync(id);

            if (Product is null)
                return NotFound(new ApiResponse(404));


            return Ok(_mapper.Map<Product, ProductToReturnDto>(Product));

        }
        #endregion

        #region GetTypes
        //Types => TShirt ,Blouse etc ...

        [HttpGet("Type")]
        public async Task<ActionResult<IReadOnlyList<TypeToReturnDto>>> GetTypes()
        {
            var Types = await _unitOfWork.Repository<Type>().GetAllAsync();

            var mappedTypes = _mapper.Map<IReadOnlyList<Type>, IReadOnlyList<TypeToReturnDto>>(Types);

            return Ok((mappedTypes));
        }
        #endregion

        #region GetAllLogos

        [HttpGet("Logo")]
        public async Task<ActionResult<IReadOnlyList<LogoToReturnDto>>> GetAllLogos()
        {
            var Logos = await _unitOfWork.Repository<Logo>().GetAllAsync();

            var mappedLogos = _mapper.Map<IReadOnlyList<Logo>, IReadOnlyList<LogoToReturnDto>>(Logos);

            return Ok((mappedLogos));
        }
        #endregion

        #region GetLogobyid

        [HttpGet("Logo/{Id}")]
        public async Task<ActionResult<IReadOnlyList<LogoToReturnDto>>> GetLogo(int Id)
        {

            var Logo = await _unitOfWork.Repository<Logo>().GetbyIdAsync(Id);
            if (Logo is null)
                return NotFound(new ApiResponse(404));


            return Ok((_mapper.Map<Logo, LogoToReturnDto>(Logo)));
        }
        #endregion

        #region GetBestSellingProduct
        [HttpGet("BestSelling")]
        public async Task<ActionResult<IReadOnlyList<ProductToReturnDto>>> GetBestsellers()
        {
            var products = await _unitOfWork.ProductsRepository.GetAllAsync(); // Get all products

            // Calculate average rate for each product
            var productsWithAverageRate = products.Select(p => new
            {
                Product = p,
                AverageRate = p.Reviews.Any() ? p.Reviews.Average(r => r.Rate) : 0 // Calculate average rate
            });

            // Order products by average rate and then by review count
            var bestsellers = productsWithAverageRate
                .OrderByDescending(p => p.AverageRate)
                .ThenByDescending(p => p.Product.Reviews.Count)
                .Select(p => p.Product)
                .ToList();

            // Map bestsellers to DTOs
            var bestsellersDto = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(bestsellers);

            return Ok(bestsellersDto);
        }



        #endregion

        #region CreateReview
        [Authorize]
        [HttpPost("CreateReview")]
        public async Task<ActionResult<ReviewToReturnDto>> CreateReview(ReviewDto reviewDto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var Review = await _productService.CreateReviewAsync(Email, reviewDto.Rate, reviewDto.ProductId, reviewDto.Comments);
            if (Review != null)
            {
                return Ok(_mapper.Map<Review,ReviewToReturnDto>(Review));
            }
            else
                return BadRequest(new ApiResponse(400));

        }
        #endregion

        #region Create-Product
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ProductToReturnDto?>> CreateProduct([FromForm] ProductDto productDto)
        {
            var Product = await _productService.CreateProductAsync(productDto.Name, productDto.Description, productDto.Price, productDto.IsDesignable, productDto.Quantity, productDto.TypeId, productDto.ProdcutPictures, productDto.ProductSizes, productDto.ProductSizes, productDto.GenderType, productDto.ProductStatus);
            if (Product != null)
            {
                return Ok(_mapper.Map<Product, ProductToReturnDto>(Product));

            }
            return BadRequest(new ApiResponse(400));
        }

        #endregion

        #region Update-Product
        [Authorize(Roles = "Admin")]

        [HttpPut("{ProductId}")]
        public async Task<ActionResult<ProductToReturnDto?>> UpdateProduct(int ProductId,[FromForm] ProductDto productDto)
        {
            var UpdatedProduct = await _productService.UpdateProductAsync(ProductId, productDto.Name, productDto.Description, productDto.Price, productDto.IsDesignable, productDto.Quantity, productDto.TypeId, productDto.ProdcutPictures, productDto.ProductSizes, productDto.ProductSizes, productDto.GenderType, productDto.ProductStatus);
            if (UpdatedProduct != null)
            {
                return Ok(_mapper.Map<Product, ProductToReturnDto>(UpdatedProduct));
            }
            return BadRequest(new ApiResponse(400));
        }
        #endregion

        #region Delete-Product
        [Authorize(Roles = "Admin")]

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (result)
                return NoContent();

            else
                return NotFound(new ApiResponse(404));

        }
        #endregion

        #region Create-logo
        [Authorize(Roles = "Admin")]

        [HttpPost("CreateLogo")]
        public async  Task<ActionResult<LogoDto>> CreateLogo([FromForm]LogoDto logoDto)
        {
            var Logo = await _logoService.CreateLogo(logoDto.Name, logoDto.PictureUrl, logoDto.Cost, logoDto.Quantity);
            if(Logo is not null)
            {
                return Ok(_mapper.Map<Logo, LogoToReturnDto>(Logo));
            }
            return BadRequest(new ApiResponse(400));
        }

        #endregion

        #region Update-Logo
        [Authorize(Roles = "Admin")]

        [HttpPut("UpdateLogo/{Id}")]

        public async Task<ActionResult<LogoToReturnDto>> UpdateLogo(int Id,[FromForm]LogoDto logoDto)
        {
            var UpdatedLogo = await _logoService.UpdateLogo(Id, logoDto.Name, logoDto.PictureUrl, logoDto.Cost, logoDto.Quantity);
            if (UpdatedLogo != null)
            {
                return Ok(_mapper.Map<Logo, LogoToReturnDto>(UpdatedLogo));
            }
            return BadRequest(new ApiResponse(400));
        }
        #endregion

        #region Delete-Logo
        [Authorize(Roles = "Admin")]

        [HttpDelete("DeleteLogo/{id}")]
        public async Task<IActionResult> DeleteLogo(int id)
        {
            var result = await _logoService.DeleteLogo(id);
            if (result)
                return NoContent();

            else
                return NotFound(new ApiResponse(404));

        }
        #endregion

        #region Recommend-logo
        [HttpPost("RecommendLogo")]
        public async Task<IActionResult> RecommendLogo([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse(400, "No file uploaded."));
            }

            try
            {
                var recommendedImages = await GetRecommendedImages(file);
                return Ok(new { recommended_images = recommendedImages });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse(500, $"Internal server error: {ex.Message}"));
            }
        }

        private async Task<string[]> GetRecommendedImages(IFormFile file)
        {
            string baseUrl = _configuration["ApiBaseUrl"];
            using var content = new MultipartFormDataContent();

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var imageContent = new ByteArrayContent(memoryStream.ToArray());
            imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");

            content.Add(imageContent, "file", file.FileName);

            HttpResponseMessage response = null;
            try
            {
                response = await client.PostAsync(flaskApiUrl, content);

                // Check if the response is a redirect
                if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400)
                {
                    // Get the redirect location
                    var redirectLocation = response.Headers.Location;

                    if (redirectLocation != null)
                    {
                        // Check if the redirect location is an absolute URI
                        if (!redirectLocation.IsAbsoluteUri)
                        {
                            // If the redirect location is relative, combine it with the base URL
                            Uri baseUri;
                            if (!Uri.TryCreate(flaskApiUrl, UriKind.Absolute, out baseUri))
                            {
                                throw new ArgumentException("Invalid base URL", nameof(flaskApiUrl));
                            }
                            redirectLocation = new Uri(baseUri, redirectLocation);
                        }

                        // Dispose the original response
                        response.Dispose();

                        // Make a new request to the redirect location
                        response = await client.PostAsync(redirectLocation, content);
                    }
                    else
                    {
                        throw new Exception("Redirect location not found in response headers.");
                    }
                }

                if (response.IsSuccessStatusCode)
                {
                    string responseString = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(responseString);
                    JArray recommendedImages = (JArray)jsonResponse["recommended_images"];
                    //return recommendedImages.ToObject<string[]>();
                    //var absoluteImageUrls = recommendedImages.Select(image => $"https://localhost:7084//images/{image}");
                    var absoluteImageUrls = recommendedImages.Select(image => $"{baseUrl}/images/{image}");
                    return absoluteImageUrls.ToArray();
                }
                else
                {
                    throw new Exception($"API call failed with status code: {response.StatusCode}");
                }
            }
            finally
            {
                response?.Dispose();
            }
        }


        #endregion

    }

}

