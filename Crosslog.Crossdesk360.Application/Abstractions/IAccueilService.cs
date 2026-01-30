using Crosslog.Crossdesk360.Application.Features.Accueil.GetDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IAccueilService
    {
        Task<DashBoardResult> GetDashBoardAsync(GetDashboardQuery query, CancellationToken cancellationToken = default);
        Task<List<DashBoardOrderResult>> GetDashBoardOrdersForStateForDayAsync(string state, DateTime activityDate,CancellationToken ctx= default);
        Task<List<DashBoardItemResult>> GetDashBoardProductDetailAsync(int stateCode,int stockEventId, DateTime activityDate,CancellationToken ctx = default);
        Task<int> GetDashBoardFirstStockIndexAsync( DateTime activityDate,CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardClaimForStateAsync(string treatmentCode, DateTime activityDate, CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardCfForStateAsync(string state, DateTime activityDate, CancellationToken cancellationToken = default);
        Task<List<DashBoardOrderResult>> GetDashBoardOrdersForStateAsync(string stateCode,CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardMissingProductsAsync(CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardArrivalAlertAsync(CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardIncidentAlertAsync(CancellationToken cancellationToken = default);
        Task<List<DashBoardItemResult>> GetDashBoardStockEndingAlertAsync(CancellationToken cancellationToken = default);
        Task<int> GetDashBoardProductCountAsync(int stateCode, int stockEventId, DateTime activityDate, CancellationToken cancellationToken = default);
       


    }
}
