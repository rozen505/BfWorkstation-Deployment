namespace Server.DTOs
{
    public class PaginatedResponse<TData>
    {
        public PaginatedResponse(int offset, int count, int totalCount, IEnumerable<TData> data)
        {
            Data = data;
            TotalCount = totalCount;
            Offset = offset;
            Count = count;
        }

        public IEnumerable<TData> Data { get; private set; }

        public int TotalCount { get; private set; }

        public int PagesCount => (int)Math.Ceiling(TotalCount / (double)Count);

        public int CurrentPage => (int)Math.Floor(Offset / (double)Count) + 1;

        public int Offset { get; set; }

        public int Count { get; set; }
    }
}
