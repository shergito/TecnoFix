using TecnoFix.Models;
using TecnoFix.ViewModels;

namespace TecnoFix.Interfaces;

public interface IServicioRepository
    : IRepository<Servicio>
{
    Task<ServicioFiltroViewModel> FiltrarAsync(
        ServicioFiltroViewModel filtro);

    Task<int> ContarActivosAsync();
}