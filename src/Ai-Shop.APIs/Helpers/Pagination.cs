using Ai_Shop.APIs.Dtos;

namespace Ai_Shop.APIs.Helpers
{
    public class Pagination<T>
    {
        // this class contain standarded response for Pagination (have 4 porp)
        public int PageIndex { get; set; } // num of Page
        public int PageSize { get; set; } // contain How many item
        public int Count { get; set; }  //
        public IReadOnlyList<T> Data { get; set; }

        public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> mappedProducts)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            Data = mappedProducts;
        }


       
    }
}
