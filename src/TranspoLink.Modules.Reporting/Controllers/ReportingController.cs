//using FluentMigrator;
//using Microsoft.AspNetCore.Mvc;
//using TranspoLink.Modules.Reporting.Application.DTOs;
//using TranspoLink.Modules.Reporting.Application.Interfaces;

//namespace TranspoLink.Modules.Reporting.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    [Tags("Reporting")] // Unifies everything under "Reporting" in Swagger
//    public class ReportingController : ControllerBase
//    {
//        private readonly IReportingService _reportingService;

//        public ReportingController(IReportingService reportingService)
//        {
//            _reportingService = reportingService;
//        }

//        // --- Section 1: Report Management ---
//        [HttpPost("generate")]
//        public async Task<ActionResult<GenerateReportResponseDto>> Generate([FromBody] GenerateReportRequestDto request)
//            => Ok(await _reportingService.GenerateReportAsync(request));

//        [HttpGet("history")]
//        public async Task<ActionResult<IEnumerable<GenerateReportResponseDto>>> GetHistory()
//            => Ok(await _reportingService.GetReportHistoryAsync());

//        [HttpGet("{id}/status")]
//        public async Task<ActionResult<GenerateReportResponseDto>> GetStatus(Guid id)
//        {
//            var result = await _reportingService.GetReportStatusAsync(id);
//            return result == null ? NotFound() : Ok(result);
//        }

//        [HttpPost("schedule")]
//        public async Task<ActionResult<ScheduleReportResponseDto>> Schedule([FromBody] ScheduleReportRequestDto request)
//            => Ok(await _reportingService.ScheduleReportAsync(request));

//        // --- Section 2: Analytics ---
//        [HttpGet("analytics/traffic-trends/{city}")]
//        public async Task<IActionResult> GetTrends(string city, [FromQuery] int days = 7)
//            => Ok(await _reportingService.GetTrafficTrendsAsync(city, days));

//        [HttpGet("analytics/hotspots/{city}")]
//        public async Task<IActionResult> GetHotspots(string city)
//            => Ok(await _reportingService.GetHotspotAnalysisAsync(city));

//        // --- Section 3: Dashboard ---
//        [HttpGet("dashboard/{city}")]
//        public async Task<IActionResult> GetDashboard(string city)
//            => Ok(await _reportingService.GetCityDashboardAsync(city));

//        [HttpGet("dashboard/summary")]
//        public async Task<ActionResult<DashboardSummaryDto>> GetSummary([FromQuery] ReportQueryParams query)
//            => Ok(await _reportingService.GetDashboardSummaryAsync(query));

//        [HttpGet("dashboard/traffic/heatmap")]
//        public async Task<ActionResult<IEnumerable<CongestionHeatmapDto>>> GetHeatmap([FromQuery] ReportQueryParams query)
//            => Ok(await _reportingService.GetCongestionHeatmapAsync(query));


//    }
//}