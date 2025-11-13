using Microsoft.AspNetCore.Mvc;

namespace RealTimeCollaborativeApp.Dtos
{
    public class PaginationDto
    {
        [FromQuery] 
        public int Page { get; set; } = 1;
        [FromQuery]
        public int PageSize { get; set; } = 10;
    }
}
