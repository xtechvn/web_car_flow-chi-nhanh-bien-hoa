using Aspose.Cells;
using DAL;
using Entities.ConfigModels;
using Entities.Models;
using Entities.ViewModels;
using Entities.ViewModels.Car;
using Microsoft.Extensions.Options;
using Nest;
using Repositories.IRepositories;
using Superpower.Parsers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using Utilities.Contants;

namespace Repositories.Repositories
{
    public class VehicleInspectionRepository : IVehicleInspectionRepository
    {
        private readonly VehicleInspectionDAL _VehicleInspectionDAL;
        private readonly AllCodeDAL _AllCodeDAL;
        private readonly ObdConfigDAL _ObdConfigDAL;
        private readonly InspectionDAL _InspectionDAL;
        public VehicleInspectionRepository(IOptions<DataBaseConfig> dataBaseConfig)
        {
            _VehicleInspectionDAL = new VehicleInspectionDAL(dataBaseConfig.Value.SqlServer.ConnectionString);
            _AllCodeDAL = new AllCodeDAL(dataBaseConfig.Value.SqlServer.ConnectionString);
            _ObdConfigDAL = new ObdConfigDAL(dataBaseConfig.Value.SqlServer.ConnectionString);
            _InspectionDAL = new InspectionDAL(dataBaseConfig.Value.SqlServer.ConnectionString);
        }
        //danh sách xe đăng ký
        public async Task<List<CartoFactoryModel>> GetListRegisteredVehicle(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);

                searchModel.RegistrationTime = expireAt;

                var data = await _VehicleInspectionDAL.GetListRegisteredVehicle(searchModel);
                await AttachInspectionStatus(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListRegisteredVehicle - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListCartoFactory(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);

                searchModel.RegistrationTime = expireAt;

                var data = await _VehicleInspectionDAL.GetListCartoFactory(searchModel);
                await AttachObdList(data);
                await AttachInspectionStatus(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionRepository: " + ex);
            }
            return null;
        }

        private async Task AttachObdList(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var links = await _ObdConfigDAL.GetByVehicleIds(data.Select(x => x.Id));
            var map = links.GroupBy(x => x.VehicleInspectionId).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in data)
            {
                if (map.TryGetValue(item.Id, out var list))
                {
                    item.ObdList = list;
                    item.ObdDeliveriesText = string.Join(", ", list.Select(x => x.Delivery.ToString()));
                }
                else
                {
                    item.ObdList = new List<VehicleInspectionObdModel>();
                    item.ObdDeliveriesText = "";
                }
            }
        }

        /// <summary>
        /// Gắn lại TT đăng kiểm theo ExpirationDate mới nhất của biển số
        /// (SP JOIN Inspection có thể dính bản ghi cũ → báo Hết hạn sai).
        /// </summary>
        private async Task AttachInspectionStatus(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var map = await _InspectionDAL.GetLatestExpirationByPlatesAsync(data.Select(x => x.VehicleNumber));
            foreach (var item in data)
            {
                DateTime? exp = null;
                var key = NormalizePlateKey(item.VehicleNumber);
                if (!string.IsNullOrEmpty(key) && map.TryGetValue(key, out var found))
                    exp = found;
                item.TrangThai = InspectionRepository.ResolveInspectionStatusCode(exp);
            }
        }

        private static string NormalizePlateKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var chars = value.ToUpperInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == '/').ToArray();
            return new string(chars);
        }
        public async Task<int> UpdateCar(VehicleInspectionUpdateModel model)
        {
            try
            {
                return await _VehicleInspectionDAL.UpdateVehicleInspection(model);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateVehicleInspection - VehicleInspectionRepository: " + ex);
                return -1;
            }
        }

        public async Task<int?> AssignLoadingOrder(int id)
        {
            try
            {
                return await Task.FromResult(_VehicleInspectionDAL.AssignLoadingOrder(id));
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("AssignLoadingOrder - VehicleInspectionRepository: " + ex);
                return null;
            }
        }

        public async Task<int> UpdateCheckerForklift(int id, string checkerName, string forkliftName)
        {
            try
            {
                return await Task.FromResult(_VehicleInspectionDAL.UpdateCheckerForklift(id, checkerName, forkliftName));
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateCheckerForklift - VehicleInspectionRepository: " + ex);
                return -1;
            }
        }

        public async Task<CartoFactoryModel> GetDetailtVehicleInspection(int id)
        {
            try
            {
                var detail = await _VehicleInspectionDAL.GetDetailtVehicleInspection(id);
                if (detail != null)
                {
                    await AttachObdList(new List<CartoFactoryModel> { detail });
                    await AttachInspectionStatus(new List<CartoFactoryModel> { detail });
                    await AttachMultiWeightList(new List<CartoFactoryModel> { detail });
                }
                return detail;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public int SaveVehicleInspection(RegistrationRecord model)
        {
            try
            {
                return _VehicleInspectionDAL.SaveVehicleInspection(model);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("SaveVehicleInspection - VehicleInspectionRepository: " + ex);
            }
            return 0;
        }
        public Task<string> GetAudioPathByVehicleNumber(string VehicleNumber)
        {
            try
            {
                return _VehicleInspectionDAL.GetAudioPathByVehicleNumber(VehicleNumber);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetAudioPathByVehicleNumber - VehicleInspectionRepository: " + ex);
            }
            return Task.FromResult<string>(null);
        }

        public async Task<(string AudioPath, string AudioPathMang)> GetReuseAudioByVehicleNumber(string VehicleNumber)
        {
            try
            {
                return await _VehicleInspectionDAL.GetReuseAudioByVehicleNumber(VehicleNumber);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetReuseAudioByVehicleNumber - VehicleInspectionRepository: " + ex);
            }
            return (null, null);
        }

        public async Task<List<OpenVehiclePlateModel>> GetOpenVehiclesByPlateAsync(string vehicleNumber)
        {
            try
            {
                return await _VehicleInspectionDAL.GetOpenVehiclesByPlateAsync(vehicleNumber) ?? new List<OpenVehiclePlateModel>();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetOpenVehiclesByPlateAsync - VehicleInspectionRepository: " + ex);
                throw;
            }
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleInspectionSynthetic(DateTime? FromDate, DateTime? ToDate, int LoadType, string vehicleNumber = null)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                if (ToDate != null)
                {
                    ToDate = ((DateTime)ToDate).Date.AddHours(hours).AddMinutes(minutes).AddSeconds(0);
                }
                else
                {
                    ToDate = expireAt;
                }


                var data = await _VehicleInspectionDAL.GetListVehicleInspectionSynthetic(FromDate, ToDate, LoadType);
                if (data == null || string.IsNullOrWhiteSpace(vehicleNumber)) return data;

                var kw = NormalizePlate(vehicleNumber);
                if (kw.Length == 0) return data;
                return data.Where(x => NormalizePlate(x.VehicleNumber).Contains(kw)).ToList();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleInspectionSynthetic - VehicleInspectionRepository: " + ex);
            }
            return null;
        }

        private static string NormalizePlate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return value.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        }
        public async Task<TotalVehicleInspection> CountTotalVehicleInspectionSynthetic(DateTime? FromDate, DateTime? ToDate)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                if (ToDate != null)
                {
                    ToDate = ((DateTime)ToDate).Date.AddHours(hours).AddMinutes(minutes).AddSeconds(0);
                }
                else
                {
                    ToDate = expireAt;
                }
                return await _VehicleInspectionDAL.CountTotalVehicleInspectionSynthetic(FromDate, ToDate);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleInspectionSynthetic - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByHour(DateTime? RegistrationTime)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                if (RegistrationTime != null)
                    RegistrationTime = ((DateTime)RegistrationTime).Date.AddHours(hours).AddMinutes(minutes);
                else
                    RegistrationTime = expireAt;
                return await _VehicleInspectionDAL.GetTotalWeightByHour(RegistrationTime);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByHour - VehicleInspectionRepository: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByWeightGroup(DateTime? RegistrationTime)
        {
            try
            {

                return await _VehicleInspectionDAL.GetTotalWeightByWeightGroup(RegistrationTime);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByWeightGroup - VehicleInspectionRepository: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByTroughType(DateTime? RegistrationTime)
        {
            try
            {

                return await _VehicleInspectionDAL.GetTotalWeightByTroughType(RegistrationTime);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByTroughType - VehicleInspectionRepository: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }

        public async Task<List<CartoFactoryModel>> GetListVehicleProcessingIsLoading(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                searchModel.RegistrationTime = expireAt;
                var data = await _VehicleInspectionDAL.GetListVehicleProcessingIsLoading(searchModel);
                // #19: rank lại TT Đăng tài theo giờ đến NM trong đợt (1..n), rồi load lại số
                if (data != null)
                {
                    var seed = data.FirstOrDefault(x => x.VehicleArrivalDate.HasValue);
                    if (seed != null)
                    {
                        _VehicleInspectionDAL.AssignLoadingOrder(seed.Id);
                        data = await _VehicleInspectionDAL.GetListVehicleProcessingIsLoading(searchModel)
                               ?? data;
                    }
                }
                await AttachObdList(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleProcessingIsLoading - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleWeighedInput(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                searchModel.RegistrationTime = expireAt;
                var data = await _VehicleInspectionDAL.GetListVehicleWeighedInput(searchModel);
                await AttachObdList(data);
                await AttachWeighInSkuList(data);
                await AttachInspectionStatus(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleWeighedInput - VehicleInspectionRepository: " + ex);
            }
            return null;
        }

        private async Task AttachWeighInSkuList(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var links = await _VehicleInspectionDAL.GetWeighInSkuByVehicleIds(data.Select(x => x.Id));
            var map = links.GroupBy(x => x.VehicleInspectionId).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in data)
            {
                item.WeighInSkuList = map.TryGetValue(item.Id, out var list)
                    ? list
                    : new List<VehicleWeighInSkuModel>();
            }
        }

        public Task<List<VehicleWeighInSkuModel>> GetWeighInSkuByVehicleIds(IEnumerable<int> vehicleIds)
        {
            return _VehicleInspectionDAL.GetWeighInSkuByVehicleIds(vehicleIds);
        }

        public async Task<VehicleWeighInSkuModel> InsertWeighInSku(int vehicleInspectionId, decimal weight, int? userId)
        {
            return await _VehicleInspectionDAL.InsertWeighInSku(vehicleInspectionId, weight, userId);
        }

        public async Task<int> UpdateWeighInSku(long id, decimal weight, int? userId)
        {
            return await _VehicleInspectionDAL.UpdateWeighInSku(id, weight, userId);
        }

        public async Task<int> DeleteWeighInSku(long id)
        {
            return await _VehicleInspectionDAL.DeleteWeighInSku(id);
        }

        public async Task<int> ClearWeighInSkuByVehicleId(int vehicleInspectionId)
        {
            return await _VehicleInspectionDAL.ClearWeighInSkuByVehicleId(vehicleInspectionId);
        }

        private async Task AttachMultiWeightList(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var links = await _VehicleInspectionDAL.GetMultiWeightByVehicleIds(data.Select(x => x.Id));
            var map = (links ?? new List<VehicleMultiWeightModel>())
                .GroupBy(x => x.VehicleInspectionId)
                .ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in data)
            {
                item.MultiWeightList = map.TryGetValue(item.Id, out var list)
                    ? list
                    : new List<VehicleMultiWeightModel>();
            }
        }

        public Task<List<VehicleMultiWeightModel>> GetMultiWeightByVehicleIds(IEnumerable<int> vehicleIds)
        {
            return _VehicleInspectionDAL.GetMultiWeightByVehicleIds(vehicleIds);
        }

        public async Task<VehicleMultiWeightModel> InsertMultiWeight(int vehicleInspectionId, byte weightKind, decimal weight, int? userId)
        {
            return await _VehicleInspectionDAL.InsertMultiWeight(vehicleInspectionId, weightKind, weight, userId);
        }

        public async Task<(int result, int vehicleId, byte kind, decimal parentSum)> UpdateMultiWeight(long id, decimal weight, int? userId)
        {
            return await _VehicleInspectionDAL.UpdateMultiWeight(id, weight, userId);
        }

        public async Task<(int result, int vehicleId, byte kind, decimal parentSum)> DeleteMultiWeight(long id)
        {
            return await _VehicleInspectionDAL.DeleteMultiWeight(id);
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleCarCallList(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                searchModel.RegistrationTime = expireAt;
                var data = await _VehicleInspectionDAL.GetListVehicleCarCallList(searchModel);
                await AttachObdList(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleCarCallList - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleCallTheScale(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                searchModel.RegistrationTime = expireAt;
                return await _VehicleInspectionDAL.GetListVehicleCallTheScale(searchModel);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleCallTheScale - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleListVehicles(CartoFactorySearchModel searchModel)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                searchModel.RegistrationTime = expireAt;
                var data = await _VehicleInspectionDAL.GetListVehicleListVehicles(searchModel);
                await AttachObdList(data);
                await AttachMultiWeightList(data);
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleListVehicles - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<List<TroughWeight>> GetListTroughWeightByVehicleInspectionId(int id)
        {
            try
            {

                return await _VehicleInspectionDAL.GetListTroughWeightByVehicleInspectionId(id);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListTroughWeightByVehicleInspectionId - VehicleInspectionRepository: " + ex);
            }
            return new List<TroughWeight>();
        }
        public async Task<int> InsertTroughWeight(TroughWeight model)
        {
            try
            {

                return await _VehicleInspectionDAL.InsertTroughWeight(model);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListTroughWeightByVehicleInspectionId - VehicleInspectionRepository: " + ex);
            }
            return -1;
        }
        public async Task<int> UpdateTroughWeight(TroughWeight model)
        {
            try
            {

                return await _VehicleInspectionDAL.UpdateTroughWeight(model);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateTroughWeight - VehicleInspectionRepository: " + ex);
            }
            return -1;
        }
        public async Task<int> DeleteTroughWeightByVehicleAndType(int vehicleInspectionId, int troughType)
        {
            try
            {
                return await _VehicleInspectionDAL.DeleteTroughWeightByVehicleAndType(vehicleInspectionId, troughType);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("DeleteTroughWeightByVehicleAndType - VehicleInspectionRepository: " + ex);
            }
            return -1;
        }
        public async Task<TroughWeight> GetDetailTroughWeightById(int id)
        {
            try
            {

                return await _VehicleInspectionDAL.GetDetailTroughWeightById(id);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetDetailTroughWeightById - VehicleInspectionRepository: " + ex);
            }
            return null;
        }
        public async Task<int> UpdateVehicleInspectionByVehicleNumber(string VehicleNumber)
        {
            try
            {
                return await _VehicleInspectionDAL.UpdateVehicleInspectionByVehicleNumber(VehicleNumber);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("SaveVehicleInspection - VehicleInspectionRepository: " + ex);
            }
            return 0;
        }
        public async Task<int> UpdateVehicleLoadTaken(int Id, int VehicleLoadTaken)
        {
            try
            {
                return await _VehicleInspectionDAL.UpdateVehicleLoadTaken(Id, VehicleLoadTaken);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateVehicleLoadTaken - VehicleInspectionRepository: " + ex);
            }
            return 0;
        }
        public async Task<int> UpdateDiffClassify(int id, int diffClassify)
        {
            try
            {
                return await _VehicleInspectionDAL.UpdateDiffClassify(id, diffClassify);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateDiffClassify - VehicleInspectionRepository: " + ex);
            }
            return 0;
        }
        public async Task<int> UpdateNetWeightRepeatTruck(int id, decimal? netWeightRepeat, decimal? netWeightTruck, int? updatedBy)
        {
            try
            {
                return await _VehicleInspectionDAL.UpdateNetWeightRepeatTruck(id, netWeightRepeat, netWeightTruck, updatedBy);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateNetWeightRepeatTruck - VehicleInspectionRepository: " + ex);
            }
            return 0;
        }
        public async Task<string> ExportSummaryReport(List<CartoFactoryModel> data, string FilePath, string logoPath = null, string reportTitle = null)
        {
            var pathResult = string.Empty;
            try
            {
                if (data != null && data.Count > 0)
                {
                    Workbook wb = new Workbook();
                    Worksheet ws = wb.Worksheets[0];
                    ws.Name = "Danh sách xe";
                    Cells cell = ws.Cells;

                    var range = ws.Cells.CreateRange(0, 0, 1, 1);
                    StyleFlag st = new StyleFlag();
                    st.All = true;
                    Style style = ws.Cells["A1"].GetStyle();

                    int headerRow0 = CmsExcelReportBanner.Write(
                        ws,
                        logoPath,
                        string.IsNullOrWhiteSpace(reportTitle) ? "Báo cáo thống kê ngày" : reportTitle,
                        DateTime.Now,
                        24);
                    int headerRow = headerRow0 + 1;

                    #region Header
                    range = cell.CreateRange(headerRow0, 0, 1, 24);
                    style = ws.Cells["A" + headerRow].GetStyle();
                    style.Font.IsBold = true;
                    style.IsTextWrapped = true;
                    style.ForegroundColor = Color.FromArgb(27, 94, 32);
                    style.BackgroundColor = Color.FromArgb(27, 94, 32);
                    style.Pattern = BackgroundType.Solid;
                    style.Font.Color = Color.White;
                    style.HorizontalAlignment = TextAlignmentType.Center;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    cell.SetRowHeight(headerRow0, 28);
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    range.ApplyStyle(style, st);

                    // Set column width
                    cell.SetColumnWidth(0, 8);
                    cell.SetColumnWidth(1, 20);
                    cell.SetColumnWidth(2, 40);
                    cell.SetColumnWidth(3, 20);
                    cell.SetColumnWidth(4, 20);
                    cell.SetColumnWidth(5, 30);
                    cell.SetColumnWidth(6, 30);
                    cell.SetColumnWidth(7, 25);
                    cell.SetColumnWidth(8, 25);
                    cell.SetColumnWidth(9, 25);
                    cell.SetColumnWidth(10, 25);
                    cell.SetColumnWidth(11, 25);
                    cell.SetColumnWidth(12, 25);
                    cell.SetColumnWidth(13, 25);
                    cell.SetColumnWidth(14, 25);
                    cell.SetColumnWidth(15, 25);
                    cell.SetColumnWidth(16, 25);
                    cell.SetColumnWidth(17, 25);
                    cell.SetColumnWidth(18, 25);
                    cell.SetColumnWidth(19, 25);
                    cell.SetColumnWidth(20, 18);
                    cell.SetColumnWidth(21, 18);
                    cell.SetColumnWidth(22, 18);
                    cell.SetColumnWidth(23, 18);
                    range = cell.CreateRange(headerRow0, 0, 1, 24);
                    range.ApplyStyle(style, st);

                    // Set header value
                    ws.Cells["A" + headerRow].PutValue("STT");
                    ws.Cells["B" + headerRow].PutValue("Giờ đăng ký online");
                    ws.Cells["C" + headerRow].PutValue("Tên khách hàng (Trại, đại lý)");
                    ws.Cells["D" + headerRow].PutValue("Mã khách hàng (Trại, đại lý)");
                    ws.Cells["E" + headerRow].PutValue("Tên lái xe");
                    ws.Cells["F" + headerRow].PutValue("Số điện thoại");
                    ws.Cells["G" + headerRow].PutValue("Biển số xe");
                    ws.Cells["H" + headerRow].PutValue("Nhóm tài");
                    ws.Cells["I" + headerRow].PutValue("Giờ xe có mặt");
                    ws.Cells["J" + headerRow].PutValue("Giờ vào cân");
                    ws.Cells["K" + headerRow].PutValue("Giờ cân xong đầu vào");
                    ws.Cells["L" + headerRow].PutValue("Máng");
                    ws.Cells["M" + headerRow].PutValue("Giờ vào máng");
                    ws.Cells["N" + headerRow].PutValue("Giờ ra máng");
                    ws.Cells["O" + headerRow].PutValue("Kiểm đếm");
                    ws.Cells["P" + headerRow].PutValue("Xe nâng");
                    ws.Cells["Q" + headerRow].PutValue("Giờ cân xong đầu ra");
                    ws.Cells["R" + headerRow].PutValue("Thời gian xuất hàng(Phút)");
                    ws.Cells["S" + headerRow].PutValue("Tình trạng");
                    ws.Cells["T" + headerRow].PutValue("Tổng trọng lượng đã lấy(KG)");
                    ws.Cells["U" + headerRow].PutValue("CSOS");
                    ws.Cells["V" + headerRow].PutValue("Cân vào");
                    ws.Cells["W" + headerRow].PutValue("Cân ra");
                    ws.Cells["X" + headerRow].PutValue("NET WEIGHT");


                    #endregion

                    #region Body

                    const int exportColCount = 24;
                    range = cell.CreateRange(headerRow, 0, Math.Max(data.Count, 1), exportColCount);
                    style = ws.Cells["A" + (headerRow + 1)].GetStyle();
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    range.ApplyStyle(style, st);

                    Style alignCenterStyle = ws.Cells["A" + (headerRow + 1)].GetStyle();
                    alignCenterStyle.HorizontalAlignment = TextAlignmentType.Center;

                    Style numberStyle = ws.Cells["A" + (headerRow + 1)].GetStyle();
                    numberStyle.Number = 3;
                    numberStyle.HorizontalAlignment = TextAlignmentType.Right;
                    numberStyle.VerticalAlignment = TextAlignmentType.Center;

                    int RowIndex = headerRow;
                    ws.FreezePanes(headerRow, 0, headerRow, 0);

                    foreach (var item in data)
                    {
                        var customers = SplitCustomer(item.CustomerName);
                        if (customers.Count == 0)
                            customers.Add(("", ""));

                        int startRow = RowIndex + 1; // dòng bắt đầu
                        int totalRow = customers.Count;

                        bool isFirstRow = true;
                        var TrangThai_name = "";
                        // Ưu tiên kiểm tra từ Bước 6 xuống Bước 1 
                        if((item.VehicleTroughStatus == (int)VehicleTroughStatus.Hoan_thanh) && (item.VehicleWeighingStatus != null))
                        {
                            TrangThai_name = "Bước 6";
                        }
                        else if ((item.VehicleWeighedstatus == (int)VehicleWeighedstatus.Da_Can_Xong_Dau_Cao) && item.TroughTypes != null &&
                        (item.VehicleTroughStatus != null || item.VehicleTroughStatus == (int)VehicleTroughStatus.Blank))
                        {
                            TrangThai_name = "Bước 5";
                        }
                        else if ((item.VehicleWeighingType == (int)VehicleWeighingType.DA_Vao_Can) &&
                        (item.VehicleWeighedstatus != null || item.VehicleWeighedstatus == (int)VehicleWeighedstatus.Blank))
                        {
                            TrangThai_name = "Bước 4";
                        }
                        else if ((item.LoadingStatus == (int)LoadingStatus.Da_HTTC) &&
                        (item.VehicleWeighingType != null || item.VehicleWeighingType == (int)VehicleWeighingType.Blank))
                        {
                            TrangThai_name = "Bước 3";
                        }
                        else if ((item.VehicleStatus == (int)VehicleStatus.Da_Den_NM) &&
                        (item.LoadingStatus != null || item.LoadingStatus == (int)LoadingStatus.Blank))
                        {
                            TrangThai_name = "Bước 2";
                        }
                        else if (item.VehicleStatus != null && (item.LoadingStatus == null || item.LoadingStatus == (int)VehicleWeighingType.Blank))
                        {
                            TrangThai_name = "Bước 1";
                        }

                      
                        string ttchitiet = string.Empty;

                        foreach (var cus in customers)
                        {
                            RowIndex++;

                            if (isFirstRow)
                            {
                                ws.Cells["A" + RowIndex].PutValue(item.RecordNumber);
                                ws.Cells["B" + RowIndex].PutValue(((DateTime)item.RegisterDateOnline).ToString("dd/MM/yyyy HH:mm"));
                                ws.Cells["E" + RowIndex].PutValue(item.DriverName);
                                ws.Cells["F" + RowIndex].PutValue(item.PhoneNumber);
                                ws.Cells["G" + RowIndex].PutValue(item.VehicleNumber);
                                ws.Cells["H" + RowIndex].PutValue(item.LoadTypeName);
                                ws.Cells["I" + RowIndex].PutValue(item.VehicleArrivalDate != null ? item.VehicleArrivalDate.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["J" + RowIndex].PutValue(item.VehicleWeighingTimeComeIn != null ? item.VehicleWeighingTimeComeIn.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["K" + RowIndex].PutValue(item.VehicleWeighingTimeComeOut != null ? item.VehicleWeighingTimeComeOut.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["L" + RowIndex].PutValue(item.TroughTypes);
                                ws.Cells["M" + RowIndex].PutValue(item.VehicleTroughTimeComeIn != null ? item.VehicleTroughTimeComeIn.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["N" + RowIndex].PutValue(item.VehicleTroughTimeComeOut != null ? item.VehicleTroughTimeComeOut.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["O" + RowIndex].PutValue(item.CheckerName);
                                ws.Cells["P" + RowIndex].PutValue(item.ForkliftName);
                                ws.Cells["Q" + RowIndex].PutValue(item.VehicleWeighingTimeComplete != null ? item.VehicleWeighingTimeComplete.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["R" + RowIndex].PutValue(item.totalMinutes);
                                ws.Cells["S" + RowIndex].PutValue(TrangThai_name);
                                ws.Cells["T" + RowIndex].PutValue(item.TotalVehicleTroughWeight);
                                ws.Cells["U" + RowIndex].PutValue(item.FullName);
                                ws.Cells["V" + RowIndex].PutValue(item.VehicleWeightIn);
                                ws.Cells["W" + RowIndex].PutValue(item.VehicleWeightOut);
                                ws.Cells["X" + RowIndex].PutValue(item.NetWeight);
                         

                                isFirstRow = false;
                            }

                            ws.Cells["C" + RowIndex].PutValue(cus.Name);
                            ws.Cells["D" + RowIndex].PutValue(cus.Code);
                        }
                        // 👉 MERGE CELL
                        if (totalRow > 1)
                        {
                            ws.Cells.Merge(startRow - 1, 0, totalRow, 1); // A
                            ws.Cells.Merge(startRow - 1, 1, totalRow, 1); // B
                            ws.Cells.Merge(startRow - 1, 4, totalRow, 1); // E
                            ws.Cells.Merge(startRow - 1, 5, totalRow, 1); // F
                            ws.Cells.Merge(startRow - 1, 6, totalRow, 1); // G
                            ws.Cells.Merge(startRow - 1, 7, totalRow, 1); // H
                            ws.Cells.Merge(startRow - 1, 8, totalRow, 1); // I
                            ws.Cells.Merge(startRow - 1, 9, totalRow, 1); // J
                            ws.Cells.Merge(startRow - 1, 10, totalRow, 1); // K
                            ws.Cells.Merge(startRow - 1, 11, totalRow, 1); // L
                            ws.Cells.Merge(startRow - 1, 12, totalRow, 1); // M
                            ws.Cells.Merge(startRow - 1, 13, totalRow, 1); // N
                            ws.Cells.Merge(startRow - 1, 14, totalRow, 1); // O
                            ws.Cells.Merge(startRow - 1, 15, totalRow, 1); // P
                            ws.Cells.Merge(startRow - 1, 16, totalRow, 1); // Q
                            ws.Cells.Merge(startRow - 1, 17, totalRow, 1); // R
                            ws.Cells.Merge(startRow - 1, 18, totalRow, 1); // S
                            ws.Cells.Merge(startRow - 1, 19, totalRow, 1); // T
                            ws.Cells.Merge(startRow - 1, 20, totalRow, 1); // U
                            ws.Cells.Merge(startRow - 1, 21, totalRow, 1); // V
                            ws.Cells.Merge(startRow - 1, 22, totalRow, 1); // W
                            ws.Cells.Merge(startRow - 1, 23, totalRow, 1); // X
                        }
                    }

                    #endregion
                    wb.Save(FilePath);
                    pathResult = FilePath;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("ExportDeposit - OrderRepository: " + ex);
            }
            return pathResult;
        } 
        public async Task<string> ExportDeposit(CartoFactorySearchModel searchModel, string FilePath)
        {
            var pathResult = string.Empty;
            try
            {

                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);

                searchModel.RegistrationTime = expireAt;

                var data = await _VehicleInspectionDAL.GetListCartoFactory_EX(searchModel);
                await AttachObdList(data);
                if (data != null && data.Count > 0)
                {
                    Workbook wb = new Workbook();
                    Worksheet ws = wb.Worksheets[0];
                    ws.Name = "Danh sách xe đăng ký";
                    Cells cell = ws.Cells;

                    var range = ws.Cells.CreateRange(0, 0, 1, 1);
                    StyleFlag st = new StyleFlag();
                    st.All = true;
                    Style style = ws.Cells["A1"].GetStyle();

                    #region Header
                    range = cell.CreateRange(0, 0, 1, 15);
                    style = ws.Cells["A1"].GetStyle();
                    style.Font.IsBold = true;
                    style.IsTextWrapped = true;
                    style.ForegroundColor = Color.FromArgb(33, 88, 103);
                    style.BackgroundColor = Color.FromArgb(33, 88, 103);
                    style.Pattern = BackgroundType.Solid;
                    style.Font.Color = Color.White;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    range.ApplyStyle(style, st);

                    // Set column width
                    cell.SetColumnWidth(0, 8);
                    cell.SetColumnWidth(1, 20);
                    cell.SetColumnWidth(2, 40);
                    cell.SetColumnWidth(3, 20);
                    cell.SetColumnWidth(4, 20);
                    cell.SetColumnWidth(5, 30);
                    cell.SetColumnWidth(6, 30);
                    cell.SetColumnWidth(7, 25);
                    cell.SetColumnWidth(8, 35);
                    cell.SetColumnWidth(9, 25);
                    cell.SetColumnWidth(10, 25);
                    cell.SetColumnWidth(11, 25);
                    cell.SetColumnWidth(12, 25);
                    cell.SetColumnWidth(13, 25);
                    cell.SetColumnWidth(14, 25);



                    // Set header value
                    ws.Cells["A1"].PutValue("STT");
                    ws.Cells["B1"].PutValue("Giờ đăng ký online");
                    ws.Cells["C1"].PutValue("Tên khách hàng (Trại, đại lý)");
                    ws.Cells["D1"].PutValue("Mã khách hàng (Trại, đại lý)");
                    ws.Cells["E1"].PutValue("Tên lái xe");
                    ws.Cells["F1"].PutValue("Số điện thoại");
                    ws.Cells["G1"].PutValue("Biển số xe");
                    ws.Cells["H1"].PutValue("Tải trọng xe (kg)");
                    ws.Cells["I1"].PutValue("OBD nhận hàng");
                    ws.Cells["J1"].PutValue("KH Ghi chú");
                    ws.Cells["K1"].PutValue("BV ghi chú");
                    ws.Cells["L1"].PutValue("TT đăng kiểm");
                    ws.Cells["M1"].PutValue("Tình trạng xe");


                    #endregion

                    #region Body

                    range = cell.CreateRange(1, 0, data.Count * 2, 15);
                    style = ws.Cells["A2"].GetStyle();
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    range.ApplyStyle(style, st);

                    Style alignCenterStyle = ws.Cells["A2"].GetStyle();
                    alignCenterStyle.HorizontalAlignment = TextAlignmentType.Center;

                    Style numberStyle = ws.Cells["A2"].GetStyle();
                    numberStyle.Number = 3;
                    numberStyle.HorizontalAlignment = TextAlignmentType.Right;
                    numberStyle.VerticalAlignment = TextAlignmentType.Center;

                    int RowIndex = 1;

                    foreach (var item in data)
                    {
                        var customers = SplitCustomer(item.CustomerName);

                        int startRow = RowIndex + 1; // dòng bắt đầu
                        int totalRow = customers.Count;

                        bool isFirstRow = true;
                        var TrangThai_name = "";
                        switch (item.TrangThai)
                        {
                            case 1:
                                TrangThai_name = "Chưa có";
                                break;
                            case 2:
                                TrangThai_name = "Còn hạn";
                                break;
                            case 3:
                                TrangThai_name = "Sắp hết hạn";
                                break;
                            case 4:
                                TrangThai_name = "Hết hạn";
                                break;

                        }
                        string ttchitiet = string.Empty;

                        foreach (var cus in customers)
                        {
                            RowIndex++;

                            if (isFirstRow)
                            {
                                ws.Cells["A" + RowIndex].PutValue(item.RecordNumber);
                                ws.Cells["B" + RowIndex].PutValue(((DateTime)item.RegisterDateOnline).ToString("dd/MM/yyyy HH:mm"));
                                ws.Cells["E" + RowIndex].PutValue(item.DriverName);
                                ws.Cells["F" + RowIndex].PutValue(item.PhoneNumber);
                                ws.Cells["G" + RowIndex].PutValue(item.VehicleNumber);
                                ws.Cells["H" + RowIndex].PutValue(item.VehicleLoad);
                                ws.Cells["I" + RowIndex].PutValue(item.ObdDeliveriesText ?? "");
                                ws.Cells["J" + RowIndex].PutValue(item.LicenseNumber);
                                ws.Cells["K" + RowIndex].PutValue(item.ProtectNotes);
                                ws.Cells["L" + RowIndex].PutValue(TrangThai_name);
                                ws.Cells["M" + RowIndex].PutValue(item.VehicleStatusName);

                                isFirstRow = false;
                            }

                            ws.Cells["C" + RowIndex].PutValue(cus.Name);
                            ws.Cells["D" + RowIndex].PutValue(cus.Code);
                        }
                        // 👉 MERGE CELL
                        if (totalRow > 1)
                        {
                            ws.Cells.Merge(startRow - 1, 0, totalRow, 1); // A
                            ws.Cells.Merge(startRow - 1, 1, totalRow, 1); // B
                            ws.Cells.Merge(startRow - 1, 4, totalRow, 1); // E
                            ws.Cells.Merge(startRow - 1, 5, totalRow, 1); // F
                            ws.Cells.Merge(startRow - 1, 6, totalRow, 1); // G
                            ws.Cells.Merge(startRow - 1, 7, totalRow, 1); // H
                            ws.Cells.Merge(startRow - 1, 8, totalRow, 1); // I OBD
                            ws.Cells.Merge(startRow - 1, 9, totalRow, 1); // J
                            ws.Cells.Merge(startRow - 1, 10, totalRow, 1); // K
                            ws.Cells.Merge(startRow - 1, 11, totalRow, 1); // L
                            ws.Cells.Merge(startRow - 1, 12, totalRow, 1); // M
                        }
                        RowIndex++;

                    }

                    #endregion
                    wb.Save(FilePath);
                    pathResult = FilePath;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("ExportDeposit - OrderRepository: " + ex);
            }
            return pathResult;
        }
        public List<(string Name, string Code)> SplitCustomer(string input)
        {
            var result = new List<(string, string)>();

            if (string.IsNullOrWhiteSpace(input))
                return result;

            var lines = input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var text = line.Trim();

                // tìm dấu - cuối cùng
                int lastDashIndex = text.LastIndexOf('-');

                if (lastDashIndex > 0)
                {
                    var name = text.Substring(0, lastDashIndex).Trim();
                    var code = text.Substring(lastDashIndex + 1).Trim();

                    result.Add((name, code));
                }
                else
                {
                    result.Add((text, ""));
                }
            }

            return result;
        }
        public async Task<string> ExportTimeProductDelivery(List<VehicleInspectionTimeProductDeliveryModel> data, string FilePath, string logoPath = null, string reportTitle = null)
        {
            var pathResult = string.Empty;
            try
            {
                if (data != null && data.Count > 0)
                {
                    Workbook wb = new Workbook();
                    Worksheet ws = wb.Worksheets[0];
                    ws.Name = "Danh sách xe";
                    Cells cell = ws.Cells;

                    StyleFlag st = new StyleFlag();
                    st.All = true;

                    const int columnCount = 22;
                    int headerRow0 = CmsExcelReportBanner.Write(
                        ws,
                        logoPath,
                        string.IsNullOrWhiteSpace(reportTitle) ? "Báo cáo đo lường thời gian sản xuất" : reportTitle,
                        DateTime.Now,
                        columnCount);
                    int headerRow = headerRow0 + 1;

                    #region Header
                    var range = cell.CreateRange(headerRow0, 0, 1, columnCount);
                    Style style = ws.Cells["A" + headerRow].GetStyle();
                    style.Font.IsBold = true;
                    style.IsTextWrapped = true;
                    style.ForegroundColor = Color.FromArgb(27, 94, 32);
                    style.BackgroundColor = Color.FromArgb(27, 94, 32);
                    style.Pattern = BackgroundType.Solid;
                    style.Font.Color = Color.White;
                    style.HorizontalAlignment = TextAlignmentType.Center;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    cell.SetRowHeight(headerRow0, 28);
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    range.ApplyStyle(style, st);

                    cell.SetColumnWidth(0, 8);
                    cell.SetColumnWidth(1, 20);
                    cell.SetColumnWidth(2, 20);
                    cell.SetColumnWidth(3, 16);
                    cell.SetColumnWidth(4, 32);
                    cell.SetColumnWidth(5, 22);
                    cell.SetColumnWidth(6, 16);
                    cell.SetColumnWidth(7, 12);
                    cell.SetColumnWidth(8, 12);
                    cell.SetColumnWidth(9, 20);
                    cell.SetColumnWidth(10, 20);
                    cell.SetColumnWidth(11, 12);
                    cell.SetColumnWidth(12, 12);
                    cell.SetColumnWidth(13, 14);
                    cell.SetColumnWidth(14, 16);
                    cell.SetColumnWidth(15, 12);
                    cell.SetColumnWidth(16, 12);
                    cell.SetColumnWidth(17, 12);
                    cell.SetColumnWidth(18, 10);
                    cell.SetColumnWidth(19, 12);
                    cell.SetColumnWidth(20, 20);
                    cell.SetColumnWidth(21, 20);

                    ws.Cells["A" + headerRow].PutValue("STT");
                    ws.Cells["B" + headerRow].PutValue("Giờ đăng ký online");
                    ws.Cells["C" + headerRow].PutValue("Giờ đăng tài");
                    ws.Cells["D" + headerRow].PutValue("Biển số xe");
                    ws.Cells["E" + headerRow].PutValue("Tên Khách hàng");
                    ws.Cells["F" + headerRow].PutValue("Mã Khách hàng");
                    ws.Cells["G" + headerRow].PutValue("Tl hàng cho phép");
                    ws.Cells["H" + headerRow].PutValue("Máng xuất");
                    ws.Cells["I" + headerRow].PutValue("Xe nâng");
                    ws.Cells["J" + headerRow].PutValue("Thời gian xe vào máng");
                    ws.Cells["K" + headerRow].PutValue("Thời gian xe ra khỏi máng");
                    ws.Cells["L" + headerRow].PutValue("Cân vào");
                    ws.Cells["M" + headerRow].PutValue("Cân ra");
                    ws.Cells["N" + headerRow].PutValue("NET WEIGHT");
                    ws.Cells["O" + headerRow].PutValue("T.Lượng đơn hàng");
                    ws.Cells["P" + headerRow].PutValue("Số bao");
                    ws.Cells["Q" + headerRow].PutValue("Trừ bì");
                    ws.Cells["R" + headerRow].PutValue("Lệch");
                    ws.Cells["S" + headerRow].PutValue("LIMIT");
                    ws.Cells["T" + headerRow].PutValue("Duyệt");
                    ws.Cells["U" + headerRow].PutValue("Giờ cân vào");
                    ws.Cells["V" + headerRow].PutValue("Giờ cân ra");
                    range.ApplyStyle(style, st);
                    #endregion

                    #region Body
                    int bodyRows = 0;
                    foreach (var item in data)
                    {
                        var preview = SplitCustomer(item.CustomerName);
                        bodyRows += preview.Count == 0 ? 1 : preview.Count;
                    }

                    range = cell.CreateRange(headerRow, 0, bodyRows, columnCount);
                    style = ws.Cells["A" + (headerRow + 1)].GetStyle();
                    style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.TopBorder].Color = Color.Black;
                    style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.BottomBorder].Color = Color.Black;
                    style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.LeftBorder].Color = Color.Black;
                    style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
                    style.Borders[BorderType.RightBorder].Color = Color.Black;
                    style.VerticalAlignment = TextAlignmentType.Center;
                    range.ApplyStyle(style, st);

                    Style numberStyle = ws.Cells["A" + (headerRow + 1)].GetStyle();
                    numberStyle.Number = 3;
                    numberStyle.HorizontalAlignment = TextAlignmentType.Right;
                    numberStyle.VerticalAlignment = TextAlignmentType.Center;

                    int RowIndex = headerRow;
                    ws.FreezePanes(headerRow, 0, headerRow, 0);

                    foreach (var item in data)
                    {
                        var customers = SplitCustomer(item.CustomerName);
                        if (customers.Count == 0)
                            customers.Add(("", ""));

                        int startRow = RowIndex + 1;
                        int totalRow = customers.Count;
                        bool isFirstRow = true;

                        foreach (var cus in customers)
                        {
                            RowIndex++;

                            if (isFirstRow)
                            {
                                ws.Cells["A" + RowIndex].PutValue(item.RecordNumber);
                                ws.Cells["B" + RowIndex].PutValue(item.RegisterDateOnline != null ? ((DateTime)item.RegisterDateOnline).ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["C" + RowIndex].PutValue(item.VehicleArrivalDate != null ? ((DateTime)item.VehicleArrivalDate).ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["D" + RowIndex].PutValue(item.VehicleNumber);

                                ws.Cells["G" + RowIndex].PutValue(item.VehicleWeightMax);
                                ws.Cells["G" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["H" + RowIndex].PutValue(item.TroughTypes);
                                ws.Cells["I" + RowIndex].PutValue(item.Forklift ?? "");
                                ws.Cells["J" + RowIndex].PutValue(item.VehicleWeighingTimeComeIn != null ? item.VehicleWeighingTimeComeIn.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["K" + RowIndex].PutValue(item.VehicleWeighingTimeComeOut != null ? item.VehicleWeighingTimeComeOut.Value.ToString("HH:mm dd/MM/yyyy") : "");

                                ws.Cells["L" + RowIndex].PutValue(item.VehicleWeightIn != null ? item.VehicleWeightIn : 0);
                                ws.Cells["L" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["M" + RowIndex].PutValue(item.VehicleWeightOut != null ? item.VehicleWeightOut : 0);
                                ws.Cells["M" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["N" + RowIndex].PutValue(item.NetWeight != null ? item.NetWeight.Value : 0);
                                ws.Cells["N" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["O" + RowIndex].PutValue(item.OrderWeight != null ? item.OrderWeight.Value : 0);
                                ws.Cells["O" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["P" + RowIndex].PutValue(item.TotalBag != null ? item.TotalBag.Value : 0);
                                ws.Cells["P" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["Q" + RowIndex].PutValue(item.DeductionWeight != null ? item.DeductionWeight.Value : 0);
                                ws.Cells["Q" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["R" + RowIndex].PutValue(item.DifferenceWeight != null ? item.DifferenceWeight.Value : 0);
                                ws.Cells["R" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["S" + RowIndex].PutValue(item.LimitValue);
                                ws.Cells["S" + RowIndex].SetStyle(numberStyle);
                                ws.Cells["T" + RowIndex].PutValue(item.ApproveStatus);
                                ws.Cells["U" + RowIndex].PutValue(item.VehicleTroughTimeComeOut != null ? item.VehicleTroughTimeComeOut.Value.ToString("HH:mm dd/MM/yyyy") : "");
                                ws.Cells["V" + RowIndex].PutValue(item.VehicleWeighingTimeComplete != null ? item.VehicleWeighingTimeComplete.Value.ToString("HH:mm dd/MM/yyyy") : "");

                                isFirstRow = false;
                            }

                            ws.Cells["E" + RowIndex].PutValue(cus.Name);
                            ws.Cells["F" + RowIndex].PutValue(cus.Code);
                        }

                        if (totalRow > 1)
                        {
                            ws.Cells.Merge(startRow - 1, 0, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 1, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 2, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 3, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 6, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 7, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 8, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 9, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 10, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 11, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 12, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 13, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 14, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 15, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 16, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 17, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 18, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 19, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 20, totalRow, 1);
                            ws.Cells.Merge(startRow - 1, 21, totalRow, 1);
                        }
                    }

                    #endregion
                    wb.Save(FilePath, SaveFormat.Xlsx);
                    pathResult = FilePath;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("ExportTimeProductDelivery - VehicleInspectionRepository: " + ex);
            }
            return pathResult;
        }
        public async Task<List<VehicleInspectionTimeProductDeliveryModel>> GetListVehicleInspectionTimeProductDelivery(DateTime? FromDate, DateTime? ToDate, int LoadType)
        {
            try
            {
                var TIME_RESET = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                var hours = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                            ? TIME_RESET[0].UpdateTime.Value.Hour
                            : 17;
                var minutes = TIME_RESET != null && TIME_RESET.Count > 0 && TIME_RESET[0].UpdateTime.HasValue
                              ? TIME_RESET[0].UpdateTime.Value.Minute
                              : 55;
                var now = DateTime.Now;
                var expireAt = new DateTime(now.Year, now.Month, now.Day, hours, minutes, 0);
                if (ToDate != null)
                {
                    ToDate = ((DateTime)ToDate).Date.AddHours(hours).AddMinutes(minutes).AddSeconds(0);
                }
                else
                {
                    ToDate = expireAt;
                }


                return await _VehicleInspectionDAL.GetListVehicleInspectionTimeProductDelivery(FromDate, ToDate, LoadType);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListVehicleInspectionSynthetic - VehicleInspectionRepository: " + ex);
            }
            return null;
        }

        public async Task<WeighOutDailyReportResult> GetWeighOutDailyReport(WeighOutDailyReportSearchModel search)
        {
            var result = new WeighOutDailyReportResult();
            try
            {
                search ??= new WeighOutDailyReportSearchModel();
                var pageIndex = WeighOutDailyReportRules.NormalizePageIndex(search.PageIndex);
                var pageSize = WeighOutDailyReportRules.NormalizePageSize(search.PageSize);

                var timeReset = await ResolveTimeResetAsync();
                var fromDate = ParseReportDate(search.FromDate) ?? DateTime.Today;
                var toDate = ParseReportDate(search.ToDate) ?? fromDate;
                var (start, end) = WeighOutDailyReportRules.ResolveWindow(fromDate, toDate, timeReset);

                var vehicles = await _VehicleInspectionDAL.GetVehiclesForWeighOutDailyReport(start, end, search.VehicleNumber)
                    ?? new List<CartoFactoryModel>();

                await AttachHistoricalObd(vehicles);
                await AttachTroughTimesFromHistory(vehicles);
                await AttachMultiWeightList(vehicles);
                await AttachWeightMax(vehicles);

                result.Kpi = BuildKpi(vehicles);
                result.TotalRows = vehicles.Count;
                result.PageIndex = pageIndex;
                result.PageSize = pageSize;
                result.TotalPages = WeighOutDailyReportRules.PageCount(result.TotalRows, pageSize);
                if (pageIndex > result.TotalPages) pageIndex = result.TotalPages;
                result.PageIndex = pageIndex;
                result.TimeReset = $"{(int)timeReset.TotalHours:D2}:{timeReset.Minutes:D2}";
                result.WindowStart = start;
                result.WindowEnd = end;

                var page = vehicles
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var sttStart = (pageIndex - 1) * pageSize;
                result.Rows = page.Select((item, i) => MapReportRow(item, sttStart + i + 1)).ToList();
                result.MaxObdCount = result.Rows.Count == 0 ? 1 : Math.Max(1, result.Rows.Max(r => r.ObdDeliveries.Count));
                return result;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetWeighOutDailyReport - VehicleInspectionRepository: " + ex);
            }
            return result;
        }

        public async Task<string> ExportWeighOutDailyReport(WeighOutDailyReportSearchModel search, string filePath, string logoPath = null, string reportTitle = null)
        {
            try
            {
                search ??= new WeighOutDailyReportSearchModel();
                search.PageIndex = 1;
                search.PageSize = 50;
                // Xuất toàn bộ dòng, không phân trang
                var timeReset = await ResolveTimeResetAsync();
                var fromDate = ParseReportDate(search.FromDate) ?? DateTime.Today;
                var toDate = ParseReportDate(search.ToDate) ?? fromDate;
                var (start, end) = WeighOutDailyReportRules.ResolveWindow(fromDate, toDate, timeReset);
                var vehicles = await _VehicleInspectionDAL.GetVehiclesForWeighOutDailyReport(start, end, search.VehicleNumber)
                    ?? new List<CartoFactoryModel>();
                await AttachHistoricalObd(vehicles);
                await AttachTroughTimesFromHistory(vehicles);
                await AttachMultiWeightList(vehicles);
                await AttachWeightMax(vehicles);
                var rows = vehicles.Select((item, i) => MapReportRow(item, i + 1)).ToList();
                var maxObd = rows.Count == 0 ? 1 : Math.Max(1, rows.Max(r => r.ObdDeliveries.Count));

                var wb = new Workbook();
                var ws = wb.Worksheets[0];
                ws.Name = "CAN XE XUAT";
                var cells = ws.Cells;

                var headers = new List<string>
                {
                    "STT", "Ngày đăng tải", "Biển số xe", "Tên đại lý"
                };
                for (var i = 1; i <= maxObd; i++) headers.Add("OBD" + i);
                headers.AddRange(new[]
                {
                    "Giờ đăng tải", "Giờ cân vào", "Giờ cân ra", "Vào máng", "Ra máng",
                    "CL cho phép (kg)", "Duyệt cân xe",
                    "TL trên PXH (kg)", "Net cân vào (kg)", "Net cân ra (kg)", "Chênh lệch bì (kg)"
                });

                int headerRow0 = CmsExcelReportBanner.Write(
                    ws,
                    logoPath,
                    string.IsNullOrWhiteSpace(reportTitle) ? "Báo cáo kết quả cân xe xuất hàng theo ngày" : reportTitle,
                    DateTime.Now,
                    headers.Count);
                int headerRow = headerRow0 + 1;

                var headerStyle = cells["A" + headerRow].GetStyle();
                headerStyle.Font.IsBold = true;
                headerStyle.Font.Color = Color.White;
                headerStyle.ForegroundColor = Color.FromArgb(27, 94, 32);
                headerStyle.BackgroundColor = Color.FromArgb(27, 94, 32);
                headerStyle.Pattern = BackgroundType.Solid;
                headerStyle.HorizontalAlignment = TextAlignmentType.Center;
                headerStyle.VerticalAlignment = TextAlignmentType.Center;
                headerStyle.IsTextWrapped = true;
                cells.SetRowHeight(headerRow0, 28);

                for (var c = 0; c < headers.Count; c++)
                {
                    cells[headerRow0, c].PutValue(headers[c]);
                    cells[headerRow0, c].SetStyle(headerStyle);
                    cells.SetColumnWidth(c, c == 3 ? 32 : 14);
                }

                ws.FreezePanes(headerRow, 4, headerRow, 4);

                for (var r = 0; r < rows.Count; r++)
                {
                    var row = rows[r];
                    var excelRow = headerRow + r;
                    var c = 0;
                    cells[excelRow, c++].PutValue(row.Stt);
                    cells[excelRow, c++].PutValue(row.RegisterDayMonth);
                    cells[excelRow, c++].PutValue(row.VehicleNumber ?? "");
                    cells[excelRow, c++].PutValue(row.DealerName ?? "");
                    for (var o = 0; o < maxObd; o++)
                    {
                        cells[excelRow, c++].PutValue(o < row.ObdDeliveries.Count ? row.ObdDeliveries[o] : "");
                    }
                    cells[excelRow, c++].PutValue(row.RegisterTime);
                    cells[excelRow, c++].PutValue(row.WeighInTime);
                    cells[excelRow, c++].PutValue(row.WeighOutTime);
                    cells[excelRow, c++].PutValue(row.IntoTroughTime);
                    cells[excelRow, c++].PutValue(row.OutTroughTime);
                    PutNullableNumber(cells[excelRow, c++], row.AllowedDiffKg);
                    cells[excelRow, c++].PutValue(row.WeightApproveStatus ?? "");
                    PutNullableNumber(cells[excelRow, c++], row.PxhNetWeightKg);
                    PutNullableNumber(cells[excelRow, c++], row.NetWeightInKg);
                    PutNullableNumber(cells[excelRow, c++], row.NetWeightOutKg);
                    PutNullableNumber(cells[excelRow, c++], row.TareDiffKg);
                }

                wb.Save(filePath, SaveFormat.Xlsx);
                return filePath;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("ExportWeighOutDailyReport - VehicleInspectionRepository: " + ex);
            }
            return string.Empty;
        }

        private static void PutNullableNumber(Cell cell, decimal? value)
        {
            if (value.HasValue) cell.PutValue(value.Value);
            else cell.PutValue("");
        }

        private async Task<TimeSpan> ResolveTimeResetAsync()
        {
            try
            {
                var list = await _AllCodeDAL.GetListSortByName(AllCodeType.TIME_RESET);
                if (list != null && list.Count > 0)
                    return WeighOutDailyReportRules.ParseTimeReset(list[0].UpdateTime);
            }
            catch { }
            return WeighOutDailyReportRules.DefaultTimeReset;
        }

        private static DateTime? ParseReportDate(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var iso))
                return iso.Date;
            if (DateTime.TryParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var vn))
                return vn.Date;
            if (DateTime.TryParse(text, out var any))
                return any.Date;
            return null;
        }

        private async Task AttachHistoricalObd(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            // Delivery + version mới nhất (ưu tiên ngày nghiệp vụ hiện tại) — khớp B6 khi import/sửa OBD.
            var links = await _VehicleInspectionDAL.GetObdByVehicleIdsHistorical(data.Select(x => x.Id));
            var map = (links ?? new List<VehicleInspectionObdModel>())
                .GroupBy(x => x.VehicleInspectionId)
                .ToDictionary(g => g.Key, g => g.ToList());
            foreach (var item in data)
            {
                item.ObdList = map.TryGetValue(item.Id, out var list) ? list : new List<VehicleInspectionObdModel>();
                item.ObdDeliveriesText = string.Join(", ", item.ObdList.Select(x => x.Delivery.ToString()));
            }
        }

        private async Task AttachTroughTimesFromHistory(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var map = await _VehicleInspectionDAL.GetTroughTimeAggByVehicleIds(data.Select(x => x.Id));
            foreach (var item in data)
            {
                if (!map.TryGetValue(item.Id, out var agg)) continue;
                if (!item.VehicleTroughTimeComeIn.HasValue && agg.MinStart.HasValue)
                    item.VehicleTroughTimeComeIn = agg.MinStart;
                if (!item.VehicleTroughTimeComeOut.HasValue && agg.MaxEnd.HasValue)
                    item.VehicleTroughTimeComeOut = agg.MaxEnd;
            }
        }

        private async Task AttachWeightMax(List<CartoFactoryModel> data)
        {
            if (data == null || data.Count == 0) return;
            var map = await _VehicleInspectionDAL.GetLatestWeightMaxByPlates(data.Select(x => x.VehicleNumber));
            foreach (var item in data)
            {
                var key = WeighOutDailyReportRules.NormalizePlate(item.VehicleNumber);
                item.VehicleWeightMax = !string.IsNullOrEmpty(key) && map.TryGetValue(key, out var max) ? max : 0m;
            }
        }

        public static WeighOutDailyReportKpi BuildKpi(IEnumerable<CartoFactoryModel> vehicles)
        {
            var list = vehicles?.ToList() ?? new List<CartoFactoryModel>();
            var completed = list.Where(x => WeighOutDailyReportRules.IsCompletedB6(x.VehicleWeighingStatus)).ToList();
            return new WeighOutDailyReportKpi
            {
                TotalRegistered = list.Count,
                TotalCompleted = completed.Count,
                TotalObd = list.Sum(CountAttachedObd),
                TotalNetWeightKg = completed.Sum(x => x.ObdNetWeightTotal)
            };
        }

        private static int CountAttachedObd(CartoFactoryModel vehicle)
        {
            if (vehicle?.ObdList == null || vehicle.ObdList.Count == 0) return 0;
            return vehicle.ObdList.Count(x => x != null && x.Delivery > 0);
        }

        public static WeighOutDailyReportRow MapReportRow(CartoFactoryModel item, int stt)
        {
            item ??= new CartoFactoryModel();
            var obds = item.ObdList ?? new List<VehicleInspectionObdModel>();
            decimal? netIn = item.VehicleWeightIn.HasValue && item.VehicleWeightIn.Value > 0 ? item.VehicleWeightIn : null;
            decimal? netOut = item.WeighOutNetKg;
            if (netOut.HasValue && netOut.Value <= 0) netOut = null;

            return new WeighOutDailyReportRow
            {
                Stt = stt,
                VehicleInspectionId = item.Id,
                RegisterDayMonth = WeighOutDailyReportRules.FormatDayMonth(item.RegisterDateOnline),
                VehicleNumber = item.VehicleNumber ?? "",
                DealerName = item.FirstObdShipToName ?? "",
                ObdDeliveries = obds.Select(x => x.Delivery.ToString()).ToList(),
                RegisterTime = WeighOutDailyReportRules.FormatHourMinute(item.RegisterDateOnline),
                WeighInTime = WeighOutDailyReportRules.FormatHourMinute(item.VehicleWeighingTimeComeIn),
                WeighOutTime = WeighOutDailyReportRules.FormatHourMinute(item.VehicleWeighingTimeComplete),
                IntoTroughTime = WeighOutDailyReportRules.FormatHourMinute(item.VehicleWeighingTimeComeOut),
                OutTroughTime = WeighOutDailyReportRules.FormatHourMinute(item.VehicleTroughTimeComeOut),
                AllowedDiffKg = item.AllowedDiffKg,
                WeightApproveStatus = item.WeightApproveStatus,
                PxhNetWeightKg = obds.Count > 0 ? item.ObdNetWeightTotal : (decimal?)null,
                NetWeightInKg = netIn,
                NetWeightOutKg = netOut,
                TareDiffKg = item.TareDiffKg,
                CompletedB6 = WeighOutDailyReportRules.IsCompletedB6(item.VehicleWeighingStatus)
            };
        }
    }
}
