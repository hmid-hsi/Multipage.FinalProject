namespace Multipage.MVC.ApplicationServices.Dtos
{
    public class GetAllProductDto
    {
        public List<GetByIdProductDto> GetByIdProductDtos { get; set; } = new List<GetByIdProductDto>();
    }
}
