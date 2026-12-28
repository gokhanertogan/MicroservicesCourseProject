using Course.Shared.Dtos;
using CourseServices.Basket.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CourseServices.Basket.Services
{
    public class BasketService : IBasketService
    {
        private readonly RedisService _redisService;

        public BasketService(RedisService redisService)
        {
            _redisService = redisService;
        }

        public async Task<Response<BasketDto>> GetBasket(string userId)
        {
            var existBasket = await _redisService.GetDb().StringGetAsync(userId);

            if (string.IsNullOrEmpty(existBasket))
            {
                return Response<BasketDto>.Fail("Basket not found",404);
            }

            return Response<BasketDto>.Success(JsonSerializer.Deserialize<BasketDto>(existBasket),200);
        }

        public async Task<Response<bool>> SaveOrUpdate(BasketDto basketDto)
        {
            var status = await _redisService.GetDb().StringSetAsync(basketDto.UserId, JsonSerializer.Serialize(basketDto));
            return status ? Response<bool>.Success(204) : Response<bool>.Fail("Basket could not update or save",500);
        }

        public async Task<Response<bool>> ApplyDiscount(string userId, string code, int rate)
        {
            var existBasket = await _redisService.GetDb().StringGetAsync(userId);
            if (string.IsNullOrEmpty(existBasket))
                return Response<bool>.Fail("Basket not found", 404);

            var basket = JsonSerializer.Deserialize<BasketDto>(existBasket);
            basket.DiscountCode = code;
            basket.DiscountRate = rate;
            // Show the discounted price on each line.
            basket.BasketItems.ForEach(x => x.Price = x.Price * (100 - rate) / 100);

            var status = await _redisService.GetDb().StringSetAsync(userId, JsonSerializer.Serialize(basket));
            return status ? Response<bool>.Success(204) : Response<bool>.Fail("Discount could not be applied", 500);
        }

        public async Task<Response<bool>> Delete(string userId)
        {
            var status = await _redisService.GetDb().KeyDeleteAsync(userId);
            return status ? Response<bool>.Success(204) : Response<bool>.Fail("Basket not found", 404);
        }

    }
}
