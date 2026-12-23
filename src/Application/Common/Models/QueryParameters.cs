namespace Application.Common.Models
{
    public class QueryParameters
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 10;
        private int _pageNumber = 1;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = Math.Max(value, 1);
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
        }

        public string? SearchTerm { get; set; }
        public string? SortColumn { get; set; }
        public bool IsDescending { get; set; }
    }
}
