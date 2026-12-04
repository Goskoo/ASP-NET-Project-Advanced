using ASP_NET_Project.Data.Models;
using ASP_NET_Project.ViewModels;

namespace ASP_NET_Project.Services
{
    public interface IMineralService
    {
        Task<Mineral?> GetByIdAsync(int id);
        Task<int> CreateAsync(MineralFormViewModel model);
        Task<MineralFormViewModel> GetEmptyFormAsync();
        Task<bool> DeleteAsync(int Id);
        Task<bool> EditAsync(int id, MineralFormViewModel model);
        Task<MineralFormViewModel?> GetFormByIdAsync(int id);
        Task LoadOptionsAsync(MineralFormViewModel model);
        Task<MineralListViewModel> GetListAsync(MineralQueryModel query, int pageSize);
    }
}
