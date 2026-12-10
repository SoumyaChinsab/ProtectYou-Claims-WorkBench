using Claims.Application.DTOs.Dashboard;

namespace Claims.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDTO> GetSummaryAsync();
}