using Application.DTOs;

namespace Application.Interfaces;

public interface IHomeService
{
    Task<HomeIndexResultDto> GetHomePageDataAsync(HomeFilterDto filter);
}
