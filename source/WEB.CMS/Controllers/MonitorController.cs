using Microsoft.AspNetCore.Mvc;
using Utilities;
using Utilities.Contants;
using WEB.CMS.Customize;
using WEB.CMS.Services.VehicleActivityLog;

namespace WEB.CMS.Controllers
{
    [CustomAuthorize]
    public class MonitorController : Controller
    {
        private readonly VehicleActivityLogService _activityLog;

        public MonitorController(VehicleActivityLogService activityLog)
        {
            _activityLog = activityLog;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Theo dõi lịch sử xe";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(
            string plate,
            DateTime? from,
            DateTime? to,
            string category,
            bool detail = false,
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                // detail=false: listing (biển = tìm xấp xỉ). detail=true: nhật ký 1 biển (lightbox).
                if (!to.HasValue) to = DateTime.Today;
                if (!from.HasValue) from = DateTime.Today;

                var raw = await _activityLog.SearchAsync(new VehicleActivitySearchRequest
                {
                    Plate = plate,
                    From = from,
                    To = to,
                    Category = category,
                    Detail = detail,
                    Page = page,
                    PageSize = pageSize
                });

                if (!string.IsNullOrWhiteSpace(raw.ErrorVi))
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = raw.ErrorVi
                    });
                }

                var data = new
                {
                    mode = raw.Mode ?? "timeline",
                    plate = raw.Plate,
                    plateNormalized = raw.PlateNormalized,
                    registeredAt = raw.RegisteredAt,
                    queueNumber = raw.QueueNumber,
                    vehicleInspectionId = raw.VehicleInspectionId,
                    lastWhoVi = raw.LastWhoVi,
                    lastTitleVi = raw.LastTitleVi,
                    lastOccurredAt = raw.LastOccurredAt,
                    scaleAudioSummaryVi = raw.ScaleAudioSummaryVi,
                    troughAudioSummaryVi = raw.TroughAudioSummaryVi,
                    scaleOk = raw.ScaleOk,
                    troughOk = raw.TroughOk,
                    total = raw.Total,
                    page = raw.Page,
                    pageSize = raw.PageSize,
                    totalPages = raw.TotalPages,
                    vehicles = (raw.Vehicles ?? new List<VehicleActivityPlateSummary>()).Select(v => new
                    {
                        plate = v.Plate,
                        plateNormalized = v.PlateNormalized,
                        lastOccurredAt = v.LastOccurredAt,
                        registeredAt = v.RegisteredAt,
                        queueNumber = v.QueueNumber,
                        vehicleInspectionId = v.VehicleInspectionId,
                        eventCount = v.EventCount,
                        lastTitleVi = v.LastTitleVi,
                        lastWhoVi = v.LastWhoVi
                    }),
                    items = (raw.Items ?? new List<VehicleActivityLogDoc>()).Select(e => new
                    {
                        eventId = e.EventId,
                        occurredAt = e.OccurredAt,
                        plate = e.Plate,
                        action = e.Action,
                        source = e.Source,
                        button = e.Button,
                        module = e.Module,
                        tone = e.Tone,
                        titleVi = e.TitleVi,
                        bodyVi = e.BodyVi,
                        whatVi = e.WhatVi,
                        whoVi = e.WhoVi,
                        whereVi = e.WhereVi,
                        buttonVi = e.ButtonVi,
                        changeLabelVi = e.ChangeLabelVi,
                        changeFrom = e.ChangeFrom,
                        changeTo = e.ChangeTo,
                        queueNumber = e.QueueNumber,
                        vehicleInspectionId = e.VehicleInspectionId,
                        registeredAt = e.RegisteredAt,
                        audioFactsVi = (e.AudioFactsVi ?? new List<VehicleActivityAudioFact>()).Select(a => new
                        {
                            ok = a.Ok,
                            text = a.Text
                        })
                    })
                };

                return Ok(new
                {
                    status = (int)ResponseType.SUCCESS,
                    msg = "OK",
                    data
                });
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("Monitor.Search: " + ex.Message);
                return Ok(new
                {
                    status = (int)ResponseType.ERROR,
                    msg = "Không tải được lịch sử. Thử lại sau."
                });
            }
        }
    }
}
