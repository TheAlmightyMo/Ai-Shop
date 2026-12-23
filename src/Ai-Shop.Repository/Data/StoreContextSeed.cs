using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Type = Ai_Shop.Core.Entities.Product_Aggregate.Type;

namespace Ai_Shop.Repository.Data
{
    public static class StoreContextSeed
    {
        public async static Task SeedAsync(StoreContext _dbContext)
        {

            #region Seed-Colors-Table
            if (_dbContext.Colors.Count() == 0)
            {
                var ColorData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Colors.json");
                var Colors = JsonSerializer.Deserialize<List<Color>>(ColorData);

                if (Colors?.Count() > 0)
                {
                    foreach (var color in Colors)
                    {
                        _dbContext.Set<Color>().Add(color);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Logo-Table
            if (_dbContext.Logos.Count() == 0)
            {
                var logosData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Logos.json");
                var logos = JsonSerializer.Deserialize<List<Logo>>(logosData);

                if (logos?.Count() > 0)
                {
                    foreach (var logo in logos)
                    {
                        _dbContext.Set<Logo>().Add(logo);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
            #endregion

            #region Seed-Types-Table
            if (_dbContext.Types.Count() == 0)
            {
                var TypeData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Types.json");
                var Types = JsonSerializer.Deserialize<List<Type>>(TypeData);

                if (Types?.Count() > 0)
                {
                    foreach (var Type in Types)
                    {
                        _dbContext.Set<Type>().Add(Type);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Products-Table
            if (_dbContext.Products.Count() == 0)
            {
                var productData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productData);

                if (products?.Count() > 0)
                {
                    foreach (var product in products)
                    {
                        _dbContext.Set<Product>().Add(product);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Sizes-Table

            if (_dbContext.Sizes.Count() == 0)
            {
                var SizeData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Sizes.json");
                var Sizes = JsonSerializer.Deserialize<List<Size>>(SizeData);

                if (Sizes?.Count() > 0)
                {
                    foreach (var Size in Sizes)
                    {
                        _dbContext.Set<Size>().Add(Size);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Sedd-Users-Table
            if (_dbContext.Users.Count() == 0)
            {
                var UserData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Users.json");
                var Users = JsonSerializer.Deserialize<List<User>>(UserData);

                if (Users?.Count() > 0)
                {
                    foreach (var user in Users)
                    {
                        _dbContext.Set<User>().Add(user);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Pictures-Table
            if (_dbContext.Pictures.Count() == 0)
            {
                var PicturesDate = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Pictures.json");
                var Pictures = JsonSerializer.Deserialize<List<Picture>>(PicturesDate);

                if (Pictures?.Count() > 0)
                {
                    foreach (var Pic in Pictures)
                    {
                        _dbContext.Set<Picture>().Add(Pic);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-ProductColors-Table 
            if (_dbContext.ProductColors.Count() == 0)
            {
                var ProductColorData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/ProductColors.json");
                var productColors = JsonSerializer.Deserialize<List<ProductColor>>(ProductColorData);

                if (productColors?.Count() > 0)
                {
                    foreach (var productColor in productColors)
                    {
                        _dbContext.Set<ProductColor>().Add(productColor);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-ProductLogos-Table

            if (_dbContext.ProductLogos.Count() == 0)
            {
                var producLogotData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/ProductLogos.json");
                var productsLogo = JsonSerializer.Deserialize<List<ProductLogo>>(producLogotData);

                if (productsLogo?.Count() > 0)
                {
                    foreach (var productLogo in productsLogo)
                    {
                        _dbContext.Set<ProductLogo>().Add(productLogo);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
            #endregion

            #region Sedd-ProductSizes-Table
            if (_dbContext.ProductSizes.Count() == 0)
            {
                var ProductSizeData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/ProductSizes.json");
                var productSizes = JsonSerializer.Deserialize<List<ProductSize>>(ProductSizeData);

                if (productSizes?.Count() > 0)
                {
                    foreach (var productSize in productSizes)
                    {
                        _dbContext.Set<ProductSize>().Add(productSize);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Reviews-Table
            if (_dbContext.Reviews.Count() == 0)
            {
                var reviwesData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Reviews.json");
                var reviwes = JsonSerializer.Deserialize<List<Review>>(reviwesData);

                if (reviwes?.Count() > 0)
                {
                    foreach (var reviwe in reviwes)
                    {
                        _dbContext.Set<Review>().Add(reviwe);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
            #endregion

            #region Seed-Comments-Table
            if (_dbContext.Comments.Count() == 0)
            {
                var CommentData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/Comments.json");
                var Comments = JsonSerializer.Deserialize<List<ReviewComment>>(CommentData);

                if (Comments?.Count() > 0)
                {
                    foreach (var Commnet in Comments)
                    {
                        _dbContext.Set<ReviewComment>().Add(Commnet);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion

            #region Seed-Delivery-Method

            if (_dbContext.DeliveryMethods.Count() == 0)
            {
                var DeliveryData = File.ReadAllText("../Ai-Shop.Repository/Data/DataSeed/delivery.json");
                var DeliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryData);

                if (DeliveryMethods?.Count() > 0)
                {
                    foreach (var Method in DeliveryMethods)
                    {
                        _dbContext.Set<DeliveryMethod>().Add(Method);
                    }
                    await _dbContext.SaveChangesAsync();
                }

            }
            #endregion







        }
    }
}
