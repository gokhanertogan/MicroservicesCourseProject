using System.Collections.Generic;
using System.Linq;

namespace CourseServices.Basket.Dtos
{
    public class BasketDto
    {
        public string UserId { get; set; }
        public string DiscountCode { get; set; }
        public int? DiscountRate { get; set; }
        public List<BasketItemDto> BasketItems { get; set; }
        public decimal TotalPrice
        {
            get
            {
                var total = BasketItems.Sum(x => x.Price * x.Quantity);
                return DiscountRate.HasValue ? total * (100 - DiscountRate.Value) / 100 : total;
            }
        }

    }
}
