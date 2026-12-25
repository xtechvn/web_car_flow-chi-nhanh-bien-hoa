using DAL.Generic;
using DAL.StoreProcedure;
using Entities.Models;
using Entities.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Contants;
using Utilities;
using Entities.ViewModels.Car;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;


namespace DAL
{
    public class VehicleInspectionDAL : GenericService<VehicleInspection>
    {
        private static DbWorker _DbWorker;
        public VehicleInspectionDAL(string connection) : base(connection)
        {
            _DbWorker = new DbWorker(connection);
        }
        public async Task<List<CartoFactoryModel>> GetListRegisteredVehicle(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListRegisteredVehicle, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListCartoFactory(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleInspection, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<int> UpdateVehicleInspection(VehicleInspectionUpdateModel model)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", model.Id),
                    new SqlParameter("@RecordNumber", (object?)model.RecordNumber ?? DBNull.Value),
                    new SqlParameter("@LoadingOrder", (object?)model.LoadingOrder ?? DBNull.Value),
                    new SqlParameter("@CustomerName", (object?)model.CustomerName ?? DBNull.Value),
                    new SqlParameter("@VehicleNumber", (object?)model.VehicleNumber ?? DBNull.Value),
                    new SqlParameter("@RegisterDateOnline", (object?)model.RegisterDateOnline ?? DBNull.Value),
                    new SqlParameter("@DriverName", (object?)model.DriverName ?? DBNull.Value),
                    new SqlParameter("@LicenseNumber", model.LicenseNumber != null && model.LicenseNumber != "" ?model.LicenseNumber.ToString(): DBNull.Value),
                    new SqlParameter("@PhoneNumber", (object?)model.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@VehicleLoad", (object?)model.VehicleLoad ?? DBNull.Value),
                    new SqlParameter("@VehicleStatus", (object?)model.VehicleStatus ?? DBNull.Value),
                    new SqlParameter("@LoadType", (object?)model.LoadType ?? DBNull.Value),
                    new SqlParameter("@IssueCreateDate", (object?)model.IssueCreateDate ?? DBNull.Value),
                    new SqlParameter("@IssueUpdatedDate", (object?)model.IssueUpdatedDate ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighingType", (object?)model.VehicleWeighingType ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighingTimeComeIn", (object?)model.VehicleWeighingTimeComeIn ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighingTimeComeOut", (object?)model.VehicleWeighingTimeComeOut ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighingTimeComplete", (object?)model.VehicleWeighingTimeComplete ?? DBNull.Value),
                    new SqlParameter("@TroughType", (object?)model.TroughType ?? DBNull.Value),
                    new SqlParameter("@VehicleTroughTimeComeIn", (object?)model.VehicleTroughTimeComeIn ?? DBNull.Value),
                    new SqlParameter("@VehicleTroughTimeComeOut", (object?)model.VehicleTroughTimeComeOut ?? DBNull.Value),
                    new SqlParameter("@VehicleTroughWeight", (object?)model.VehicleTroughWeight ?? DBNull.Value),
                    new SqlParameter("@VehicleTroughStatus", (object?)model.VehicleTroughStatus ?? DBNull.Value),
                    new SqlParameter("@UpdatedBy", (object?)model.UpdatedBy ?? DBNull.Value),
                    new SqlParameter("@LoadingStatus", (object?)model.LoadingStatus ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighedstatus", (object?)model.VehicleWeighedstatus ?? DBNull.Value),
                    new SqlParameter("@VehicleWeighingStatus", (object?)model.VehicleWeighingStatus ?? DBNull.Value),
                    new SqlParameter("@TimeCallVehicleTroughTimeComeIn", (object?)model.TimeCallVehicleTroughTimeComeIn ?? DBNull.Value),
                    new SqlParameter("@Note", (object?)model.Note ?? DBNull.Value),
                    new SqlParameter("@VehicleArrivalDate", (object?)model.VehicleArrivalDate ?? DBNull.Value),
                    new SqlParameter("@LoadingType", (object?)model.LoadingType ?? DBNull.Value),
                    new SqlParameter("@ProcessingIsLoadingDate", (object?)model.ProcessingIsLoadingDate ?? DBNull.Value),
                    new SqlParameter("@ProtectNotes", (object?)model.ProtectNotes ?? DBNull.Value),
                    new SqlParameter("@AudioPath", (object?)model.AudioPath ?? DBNull.Value),
                    new SqlParameter("@Rank", (object?)model.Rank ?? DBNull.Value),
                    new SqlParameter("@CSNotes", (object?)model.CSNotes ?? DBNull.Value),
                    new SqlParameter("@CSInternalNotes", (object?)model.CSInternalNotes ?? DBNull.Value),
                    new SqlParameter("@VehicleWeightIn", (object?)model.VehicleWeightIn ?? DBNull.Value),
                    new SqlParameter("@VehicleWeightOut", (object?)model.VehicleWeightOut ?? DBNull.Value),
                    new SqlParameter("@GoodsType", (object?)model.GoodsType ?? DBNull.Value),

                };

                // Gọi SP
                var dt = _DbWorker.ExecuteNonQuery(StoreProcedureConstant.sp_UpdateVehicleInspection, objParam);
                return dt;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateVehicleInspection - VehicleInspectionDAL: " + ex);
                return -1;
            }
        }

        public int UpdateCheckerForklift(int id, string checkerName, string forkliftName)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                    new SqlParameter("@CheckerName", (object?)checkerName ?? DBNull.Value),
                    new SqlParameter("@ForkliftName", (object?)forkliftName ?? DBNull.Value),
                };
                return _DbWorker.ExecuteNonQuery("sp_UpdateVehicleCheckerForklift", objParam);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateCheckerForklift - VehicleInspectionDAL: " + ex);
                return -1;
            }
        }

        /// <summary>#19: Gán LoadingOrder (TT Đăng tài) lần đầu khi xe đã có VehicleArrivalDate.</summary>
        public int? AssignLoadingOrder(int id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_AssignVehicleLoadingOrder, objParam);
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["LoadingOrder"] != DBNull.Value)
                    return Convert.ToInt32(dt.Rows[0]["LoadingOrder"]);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("AssignLoadingOrder - VehicleInspectionDAL: " + ex);
            }
            return null;
        }

        public async Task<CartoFactoryModel> GetDetailtVehicleInspection(int id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),

                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetDetailtVehicleInspection, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<CartoFactoryModel>();
                    return data.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetDetailtVehicleInspection - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public int SaveVehicleInspection(RegistrationRecord model)
        {
            try
            {
                SqlParameter[] objParam_order = new SqlParameter[25];
                objParam_order[0] = new SqlParameter("@RecordNumber", model.QueueNumber);
                objParam_order[1] = new SqlParameter("@CustomerName", model.Name);
                objParam_order[2] = new SqlParameter("@VehicleNumber", model.PlateNumber);
                objParam_order[3] = new SqlParameter("@RegisterDateOnline", model.RegistrationTime);
                objParam_order[4] = new SqlParameter("@DriverName", model.GPLX);
                objParam_order[5] = new SqlParameter("@LicenseNumber", model.Camp);
                objParam_order[6] = new SqlParameter("@PhoneNumber", model.PhoneNumber);
                objParam_order[7] = new SqlParameter("@VehicleLoad", model.Referee);
                objParam_order[8] = new SqlParameter("@VehicleStatus", (int)VehicleStatus.Blank);
                objParam_order[9] = new SqlParameter("@LoadType", DBNull.Value);
                objParam_order[10] = new SqlParameter("@IssueCreateDate", DateTime.Now);
                objParam_order[11] = new SqlParameter("@IssueUpdatedDate", DBNull.Value);
                objParam_order[12] = new SqlParameter("@VehicleWeighingType", DBNull.Value);
                objParam_order[13] = new SqlParameter("@VehicleWeighingTimeComeIn", DBNull.Value);
                objParam_order[14] = new SqlParameter("@VehicleWeighingTimeComeOut", DBNull.Value);
                objParam_order[15] = new SqlParameter("@VehicleWeighingTimeComplete", DBNull.Value);
                objParam_order[16] = new SqlParameter("@TroughType", DBNull.Value);
                objParam_order[17] = new SqlParameter("@VehicleTroughTimeComeIn", DBNull.Value);
                objParam_order[18] = new SqlParameter("@VehicleTroughTimeComeOut", DBNull.Value);
                objParam_order[19] = new SqlParameter("@VehicleTroughWeight", DBNull.Value);
                objParam_order[20] = new SqlParameter("@VehicleTroughStatus", DBNull.Value);
                objParam_order[21] = new SqlParameter("@CreatedBy", 0);
                objParam_order[22] = new SqlParameter("@CreatedDate", DBNull.Value);
                objParam_order[23] = new SqlParameter("@AudioPath", (object?)model.AudioPath ?? DBNull.Value);
                objParam_order[24] = new SqlParameter("@AudioPathMang", (object?)model.AudioPathMang ?? DBNull.Value);

                var id = _DbWorker.ExecuteNonQuery("sp_InsertVehicleInspection", objParam_order);
                return id;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("SaveVehicleInspection - VehicleInspectionDAL: " + ex);
                return -1;
            }
        }
        public async Task<string> GetAudioPathByVehicleNumber(string VehicleNumber)
        {
            try
            {
                var reuse = await GetReuseAudioByVehicleNumber(VehicleNumber);
                return reuse.AudioPath;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetAudioPathByVehicleNumber - VehicleInspectionDAL: " + ex);
            }
            return null;
        }

        /// <summary>
        /// Lấy link TTS đã gen theo biển (bản ghi mới nhất có link) — AudioPath + AudioPathMang tách riêng.
        /// </summary>
        /// <summary>
        /// Xe chưa cân ra, chưa đánh rác, biển khớp sau khi bỏ ký tự phân cách.
        /// </summary>
        public async Task<List<OpenVehiclePlateModel>> GetOpenVehiclesByPlateAsync(string vehicleNumber)
        {
            var result = new List<OpenVehiclePlateModel>();
            try
            {
                var plate = NormalizeVehiclePlate(vehicleNumber);
                if (string.IsNullOrEmpty(plate)) return result;

                await using var conn = new SqlConnection(_connection);
                await conn.OpenAsync();
                await using var cmd = new SqlCommand(@"
SELECT Id, VehicleNumber, AudioPath, AudioPathMang
FROM dbo.VehicleInspection
WHERE ISNULL(VehicleStatus, 1) <> @Rac
  AND ISNULL(VehicleWeighingStatus, 2) <> @WeighedOut;", conn);
                cmd.Parameters.AddWithValue("@Rac", (int)VehicleStatus.Rac);
                cmd.Parameters.AddWithValue("@WeighedOut", (int)VehicleWeighingStatus.DA_Can_Ra);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var current = reader["VehicleNumber"] == DBNull.Value ? "" : Convert.ToString(reader["VehicleNumber"]);
                    if (!string.Equals(NormalizeVehiclePlate(current), plate, StringComparison.OrdinalIgnoreCase))
                        continue;
                    result.Add(new OpenVehiclePlateModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        VehicleNumber = current,
                        AudioPath = reader["AudioPath"] == DBNull.Value ? null : Convert.ToString(reader["AudioPath"]),
                        AudioPathMang = reader["AudioPathMang"] == DBNull.Value ? null : Convert.ToString(reader["AudioPathMang"])
                    });
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetOpenVehiclesByPlateAsync - VehicleInspectionDAL: " + ex);
                throw;
            }
            return result;
        }

        private static string NormalizeVehiclePlate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var chars = value.ToUpperInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == '/').ToArray();
            return new string(chars);
        }

        public async Task<(string AudioPath, string AudioPathMang)> GetReuseAudioByVehicleNumber(string VehicleNumber)
        {
            string audioPath = null;
            string audioPathMang = null;
            try
            {
                if (string.IsNullOrWhiteSpace(VehicleNumber))
                    return (null, null);

                await using var conn = new SqlConnection(_connection);
                await conn.OpenAsync();

                await using (var cmd = new SqlCommand(@"
SELECT TOP 1 AudioPath
FROM dbo.VehicleInspection
WHERE VehicleNumber = @VehicleNumber
  AND AudioPath IS NOT NULL AND LTRIM(RTRIM(AudioPath)) <> ''
ORDER BY RegisterDateOnline DESC, Id DESC;", conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleNumber", VehicleNumber.Trim());
                    var o = await cmd.ExecuteScalarAsync();
                    if (o != null && o != DBNull.Value)
                        audioPath = o.ToString();
                }

                await using (var cmd = new SqlCommand(@"
SELECT TOP 1 AudioPathMang
FROM dbo.VehicleInspection
WHERE VehicleNumber = @VehicleNumber
  AND AudioPathMang IS NOT NULL AND LTRIM(RTRIM(AudioPathMang)) <> ''
ORDER BY RegisterDateOnline DESC, Id DESC;", conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleNumber", VehicleNumber.Trim());
                    var o = await cmd.ExecuteScalarAsync();
                    if (o != null && o != DBNull.Value)
                        audioPathMang = o.ToString();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetReuseAudioByVehicleNumber - VehicleInspectionDAL: " + ex);
            }
            return (audioPath, audioPathMang);
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleInspectionSynthetic(DateTime? FromDate, DateTime? ToDate, int LoadType)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[3];
                objParam[0] = new SqlParameter("@FromDate", FromDate == null ? DateTime.Now :  FromDate);
                objParam[1] = new SqlParameter("@ToDate", ToDate == null ? DateTime.Now : ToDate);
                objParam[2] = new SqlParameter("@LoadType", LoadType);

                    var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleInspectionSynthetic, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<TotalVehicleInspection> CountTotalVehicleInspectionSynthetic(DateTime? FromDate, DateTime? ToDate)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@FromDate", FromDate==null? DateTime.Now :FromDate),
                    new SqlParameter("@ToDate", ToDate==null? DateTime.Now :ToDate),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_CountTotalVehicleInspectionSynthetic, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TotalVehicleInspection>();
                    return data.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("CountTotalVehicleInspectionSynthetic - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByHour(DateTime? RegistrationTime)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@RegisterDateOnline", RegistrationTime==null? DateTime.Now :RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetTotalWeightByHour, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TotalWeightByHourModel>();
                    return data;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByHour - VehicleInspectionDAL: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByWeightGroup(DateTime? RegistrationTime)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@RegisterDateOnline", RegistrationTime==null? DateTime.Now :RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetTotalWeightByWeightGroup, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TotalWeightByHourModel>();
                    return data;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByWeightGroup - VehicleInspectionDAL: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }
        public async Task<List<TotalWeightByHourModel>> GetTotalWeightByTroughType(DateTime? RegistrationTime)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@RegisterDateOnline", RegistrationTime==null? DateTime.Now :RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetTotalWeightByTroughType, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TotalWeightByHourModel>();
                    return data;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTotalWeightByTroughType - VehicleInspectionDAL: " + ex);
            }
            return new List<TotalWeightByHourModel>();
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleProcessingIsLoading(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleProcessingIsLoading, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleWeighedInput(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleWeighedInput, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleCarCallList(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleCarCallList, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleCallTheScale(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleCallTheScale, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<CartoFactoryModel>> GetListVehicleListVehicles(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleNumber", searchModel.VehicleNumber==null? DBNull.Value :searchModel.VehicleNumber),
                    new SqlParameter("@PhoneNumber", searchModel.PhoneNumber==null? DBNull.Value :searchModel.PhoneNumber),
                    new SqlParameter("@VehicleStatus", searchModel.VehicleStatus==null? DBNull.Value :searchModel.VehicleStatus),
                    new SqlParameter("@LoadType", searchModel.LoadType==null? DBNull.Value :searchModel.LoadType),
                    new SqlParameter("@VehicleWeighingType", searchModel.VehicleWeighingType==null? DBNull.Value :searchModel.VehicleWeighingType),
                    new SqlParameter("@VehicleTroughStatus", searchModel.VehicleTroughStatus==null? DBNull.Value :searchModel.VehicleTroughStatus),
                    new SqlParameter("@TroughType", searchModel.TroughType==null? DBNull.Value :searchModel.TroughType),
                    new SqlParameter("@VehicleWeighingStatus", searchModel.VehicleWeighingStatus==null? DBNull.Value :searchModel.VehicleWeighingStatus),
                    new SqlParameter("@LoadingStatus", searchModel.LoadingStatus==null? DBNull.Value :searchModel.LoadingStatus),
                    new SqlParameter("@VehicleWeighedstatus", searchModel.VehicleWeighedstatus==null? DBNull.Value :searchModel.VehicleWeighedstatus),
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleListVehicles, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<TroughWeight>> GetListTroughWeightByVehicleInspectionId(int id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@Id", id),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListTroughWeightByVehicleInspectionId, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TroughWeight>();
                    return data;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListTroughWeightByVehicleInspectionId - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<int> InsertTroughWeight(TroughWeight model)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                 {
                        new SqlParameter("@VehicleInspectionId", (object?)model.VehicleInspectionId ?? DBNull.Value),
                        new SqlParameter("@TroughType", (object?)model.TroughType ?? DBNull.Value),
                        new SqlParameter("@VehicleTroughWeight", (object?)model.VehicleTroughWeight ?? DBNull.Value),
                        new SqlParameter("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value),
                        new SqlParameter("@StartDate", (object?)model.StartDate ?? DBNull.Value),
                        new SqlParameter("@EndDate", (object?)model.EndDate ?? DBNull.Value)
                 };

                var dt = _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_InsertTroughWeight, objParam);
                return dt;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("InsertTroughWeight - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }
        public async Task<int> UpdateTroughWeight(TroughWeight model)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@ID", model.Id),
                    new SqlParameter("@TroughType",model.TroughType!=null? model.TroughType:DBNull.Value),
                    new SqlParameter("@VehicleTroughWeight", model.VehicleTroughWeight),
                    new SqlParameter("@StartDate",model.StartDate!=null? model.StartDate:DBNull.Value),
                    new SqlParameter("@UpdateBy",model.UpdateBy),
                };
                var dt = _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_UpdateTroughWeight, objParam);
                return dt;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateTroughWeight - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }
        public async Task<int> DeleteTroughWeightByVehicleAndType(int vehicleInspectionId, int troughType)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionId", vehicleInspectionId),
                    new SqlParameter("@TroughType", troughType),
                };
                return _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_DeleteTroughWeightByVehicleAndType, objParam);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("DeleteTroughWeightByVehicleAndType - VehicleInspectionDAL: " + ex);
            }
            return -1;
        } 
        public async Task<TroughWeight> GetDetailTroughWeightById(int id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@ID", id),

                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetDetailTroughWeightById, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var data = dt.ToList<TroughWeight>();
                    return data[0];
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetDetailTroughWeightById - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<int> UpdateVehicleInspectionByVehicleNumber(string VehicleNumber)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@bien_so", VehicleNumber),

                };
                var dt = _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_UpdateVehicleInspectionByVehicleNumber, objParam);
                return dt;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetAudioPathByVehicleNumber - VehicleInspectionDAL: " + ex);
            }
            return 0;
        }
        public async Task<int> UpdateVehicleLoadTaken(int Id, int VehicleLoadTaken)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {

                    new SqlParameter("@ID", Id),
                    new SqlParameter("@VehicleLoadTaken",VehicleLoadTaken),
                    
                };
                var dt = _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_UpdateVehicleLoadTaken, objParam);
                return dt;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateVehicleLoadTaken - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }
        public async Task<int> UpdateDiffClassify(int id, int diffClassify)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                    new SqlParameter("@DiffClassify", diffClassify),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_UpdateVehicleDiffClassify, objParam);
                if (dt != null && dt.Rows.Count > 0)
                    return Convert.ToInt32(dt.Rows[0]["Result"]);
                return 0;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateDiffClassify - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }
        public async Task<int> UpdateNetWeightRepeatTruck(int id, decimal? netWeightRepeat, decimal? netWeightTruck, int? updatedBy)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                    new SqlParameter("@NetWeightRepeat", (object?)netWeightRepeat ?? DBNull.Value),
                    new SqlParameter("@NetWeightTruck", (object?)netWeightTruck ?? DBNull.Value),
                    new SqlParameter("@UpdatedBy", (object?)updatedBy ?? DBNull.Value),
                };
                return _DbWorker.ExecuteNonQuery(StoreProcedureConstant.SP_UpdateVehicleNetWeightRepeatTruck, objParam);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateNetWeightRepeatTruck - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }
        public async Task<List<CartoFactoryModel>> GetListCartoFactory_EX(CartoFactorySearchModel searchModel)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@RegisterDateOnline", searchModel.RegistrationTime==null? DBNull.Value :searchModel.RegistrationTime),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListCartoFactory_EX, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<CartoFactoryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }
        public async Task<List<VehicleInspectionTimeProductDeliveryModel>> GetListVehicleInspectionTimeProductDelivery(DateTime? FromDate, DateTime? ToDate, int LoadType)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[3];
                objParam[0] = new SqlParameter("@FromDate", FromDate == null ? DateTime.Now : FromDate);
                objParam[1] = new SqlParameter("@ToDate", ToDate == null ? DateTime.Now : ToDate);
                objParam[2] = new SqlParameter("@LoadType", LoadType);

                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetListVehicleInspectionTimeProductDelivery, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.ToList<VehicleInspectionTimeProductDeliveryModel>();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetListCartoFactory - VehicleInspectionDAL: " + ex);
            }
            return null;
        }

        public async Task<List<VehicleWeighInSkuModel>> GetWeighInSkuByVehicleIds(IEnumerable<int> vehicleIds)
        {
            try
            {
                var ids = vehicleIds?.Where(x => x > 0).Distinct().ToList();
                if (ids == null || ids.Count == 0) return new List<VehicleWeighInSkuModel>();
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionIds", string.Join(",", ids))
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetVehicleWeighInSkuByVehicleIds, objParam);
                if (dt != null && dt.Rows.Count > 0)
                    return dt.ToList<VehicleWeighInSkuModel>();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetWeighInSkuByVehicleIds - VehicleInspectionDAL: " + ex);
            }
            return new List<VehicleWeighInSkuModel>();
        }

        public async Task<VehicleWeighInSkuModel> InsertWeighInSku(int vehicleInspectionId, decimal weight, int? userId)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionId", vehicleInspectionId),
                    new SqlParameter("@Weight", SqlDbType.Decimal) { Precision = 18, Scale = 3, Value = weight },
                    new SqlParameter("@CreatedBy", (object?)userId ?? DBNull.Value),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_InsertVehicleWeighInSku, objParam);
                if (dt != null && dt.Rows.Count > 0)
                    return dt.ToList<VehicleWeighInSkuModel>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("InsertWeighInSku - VehicleInspectionDAL: " + ex);
            }
            return null;
        }

        public async Task<int> UpdateWeighInSku(long id, decimal weight, int? userId)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Weight", SqlDbType.Decimal) { Precision = 18, Scale = 3, Value = weight },
                    new SqlParameter("@UpdatedBy", (object?)userId ?? DBNull.Value),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_UpdateVehicleWeighInSku, objParam);
                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("Result"))
                    return Convert.ToInt32(dt.Rows[0]["Result"]);
                return 1;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateWeighInSku - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }

        public async Task<int> DeleteWeighInSku(long id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_DeleteVehicleWeighInSku, objParam);
                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("Result"))
                    return Convert.ToInt32(dt.Rows[0]["Result"]);
                return 1;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("DeleteWeighInSku - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }

        public async Task<int> ClearWeighInSkuByVehicleId(int vehicleInspectionId)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionId", vehicleInspectionId),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_ClearVehicleWeighInSkuByVehicleId, objParam);
                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("Result"))
                    return Convert.ToInt32(dt.Rows[0]["Result"]);
                return 1;
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("ClearWeighInSkuByVehicleId - VehicleInspectionDAL: " + ex);
            }
            return -1;
        }

        public async Task<List<VehicleMultiWeightModel>> GetMultiWeightByVehicleIds(IEnumerable<int> vehicleIds)
        {
            try
            {
                var ids = vehicleIds?.Where(x => x > 0).Distinct().ToList();
                if (ids == null || ids.Count == 0) return new List<VehicleMultiWeightModel>();
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionIds", string.Join(",", ids))
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_GetVehicleMultiWeightByVehicleIds, objParam);
                if (dt != null && dt.Rows.Count > 0)
                    return dt.ToList<VehicleMultiWeightModel>();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetMultiWeightByVehicleIds - VehicleInspectionDAL: " + ex);
            }
            return new List<VehicleMultiWeightModel>();
        }

        public async Task<VehicleMultiWeightModel> InsertMultiWeight(int vehicleInspectionId, byte weightKind, decimal weight, int? userId)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@VehicleInspectionId", vehicleInspectionId),
                    new SqlParameter("@WeightKind", weightKind),
                    new SqlParameter("@Weight", SqlDbType.Decimal) { Precision = 18, Scale = 3, Value = weight },
                    new SqlParameter("@CreatedBy", (object?)userId ?? DBNull.Value),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_InsertVehicleMultiWeight, objParam);
                if (dt != null && dt.Rows.Count > 0)
                    return dt.ToList<VehicleMultiWeightModel>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("InsertMultiWeight - VehicleInspectionDAL: " + ex);
            }
            return null;
        }

        public async Task<(int result, int vehicleId, byte kind, decimal parentSum)> UpdateMultiWeight(long id, decimal weight, int? userId)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Weight", SqlDbType.Decimal) { Precision = 18, Scale = 3, Value = weight },
                    new SqlParameter("@UpdatedBy", (object?)userId ?? DBNull.Value),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_UpdateVehicleMultiWeight, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var result = dt.Columns.Contains("Result") ? Convert.ToInt32(dt.Rows[0]["Result"]) : 1;
                    var vid = dt.Columns.Contains("VehicleInspectionId") ? Convert.ToInt32(dt.Rows[0]["VehicleInspectionId"]) : 0;
                    var kind = dt.Columns.Contains("WeightKind") ? Convert.ToByte(dt.Rows[0]["WeightKind"]) : (byte)0;
                    var sum = dt.Columns.Contains("ParentSum") ? Convert.ToDecimal(dt.Rows[0]["ParentSum"]) : 0m;
                    return (result, vid, kind, sum);
                }
                return (1, 0, 0, 0m);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UpdateMultiWeight - VehicleInspectionDAL: " + ex);
            }
            return (-1, 0, 0, 0m);
        }

        public async Task<(int result, int vehicleId, byte kind, decimal parentSum)> DeleteMultiWeight(long id)
        {
            try
            {
                SqlParameter[] objParam = new SqlParameter[]
                {
                    new SqlParameter("@Id", id),
                };
                var dt = _DbWorker.GetDataTable(StoreProcedureConstant.SP_DeleteVehicleMultiWeight, objParam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    var result = dt.Columns.Contains("Result") ? Convert.ToInt32(dt.Rows[0]["Result"]) : 1;
                    var vid = dt.Columns.Contains("VehicleInspectionId") ? Convert.ToInt32(dt.Rows[0]["VehicleInspectionId"]) : 0;
                    var kind = dt.Columns.Contains("WeightKind") ? Convert.ToByte(dt.Rows[0]["WeightKind"]) : (byte)0;
                    var sum = dt.Columns.Contains("ParentSum") ? Convert.ToDecimal(dt.Rows[0]["ParentSum"]) : 0m;
                    return (result, vid, kind, sum);
                }
                return (1, 0, 0, 0m);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("DeleteMultiWeight - VehicleInspectionDAL: " + ex);
            }
            return (-1, 0, 0, 0m);
        }

        /// <summary>
        /// Xe đăng ký online trong cửa sổ [start, end) — dùng cho báo cáo cân xuất hàng theo ngày.
        /// </summary>
        public async Task<List<CartoFactoryModel>> GetVehiclesForWeighOutDailyReport(
            DateTime startInclusive, DateTime endExclusive, string vehicleNumber)
        {
            var list = new List<CartoFactoryModel>();
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    await conn.OpenAsync();
                    var sql = @"
SELECT
    V.Id, V.RecordNumber, V.LoadingOrder, V.CustomerName, V.VehicleNumber, V.RegisterDateOnline,
    V.VehicleWeighingTimeComeIn, V.VehicleWeighingTimeComeOut, V.VehicleWeighingTimeComplete,
    V.VehicleTroughTimeComeIn, V.VehicleTroughTimeComeOut,
    V.VehicleWeightIn, V.VehicleWeightOut, V.NetWeightRepeat, V.NetWeightTruck,
    V.GoodsType, V.VehicleWeighingStatus, V.VehicleWeighedstatus, V.VehicleTroughStatus
FROM dbo.VehicleInspection V
WHERE V.RegisterDateOnline IS NOT NULL
  AND V.RegisterDateOnline >= @Start
  AND V.RegisterDateOnline < @End
ORDER BY V.RegisterDateOnline ASC, V.Id ASC;";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Start", startInclusive);
                        cmd.Parameters.AddWithValue("@End", endExclusive);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                list.Add(new CartoFactoryModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    RecordNumber = reader["RecordNumber"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["RecordNumber"]),
                                    LoadingOrder = reader["LoadingOrder"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["LoadingOrder"]),
                                    CustomerName = reader["CustomerName"] == DBNull.Value ? null : Convert.ToString(reader["CustomerName"]),
                                    VehicleNumber = reader["VehicleNumber"] == DBNull.Value ? null : Convert.ToString(reader["VehicleNumber"]),
                                    RegisterDateOnline = reader["RegisterDateOnline"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["RegisterDateOnline"]),
                                    VehicleWeighingTimeComeIn = reader["VehicleWeighingTimeComeIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["VehicleWeighingTimeComeIn"]),
                                    VehicleWeighingTimeComeOut = reader["VehicleWeighingTimeComeOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["VehicleWeighingTimeComeOut"]),
                                    VehicleWeighingTimeComplete = reader["VehicleWeighingTimeComplete"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["VehicleWeighingTimeComplete"]),
                                    VehicleTroughTimeComeIn = reader["VehicleTroughTimeComeIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["VehicleTroughTimeComeIn"]),
                                    VehicleTroughTimeComeOut = reader["VehicleTroughTimeComeOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["VehicleTroughTimeComeOut"]),
                                    VehicleWeightIn = reader["VehicleWeightIn"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["VehicleWeightIn"]),
                                    VehicleWeightOut = reader["VehicleWeightOut"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["VehicleWeightOut"]),
                                    NetWeightRepeat = reader["NetWeightRepeat"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["NetWeightRepeat"]),
                                    NetWeightTruck = reader["NetWeightTruck"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["NetWeightTruck"]),
                                    GoodsType = reader["GoodsType"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["GoodsType"]),
                                    VehicleWeighingStatus = reader["VehicleWeighingStatus"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["VehicleWeighingStatus"]),
                                    VehicleWeighedstatus = reader["VehicleWeighedstatus"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["VehicleWeighedstatus"]),
                                    VehicleTroughStatus = reader["VehicleTroughStatus"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["VehicleTroughStatus"])
                                });
                            }
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(vehicleNumber))
                {
                    list = list.Where(x => WeighOutDailyReportRules.PlateMatches(x.VehicleNumber, vehicleNumber)).ToList();
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetVehiclesForWeighOutDailyReport - VehicleInspectionDAL: " + ex);
            }
            return list;
        }

        /// <summary>
        /// OBD gắn xe cho WeighOutDailyReport.
        /// Giữ mã Delivery đã gắn trên xe; Net/Total/Ship-to lấy theo Delivery:
        /// ưu tiên ngày nghiệp vụ hiện tại + Version mới nhất (giống B6 — import/sửa OBD hiện lại trên báo cáo),
        /// không có thì lấy LoadingDate/Version mới nhất của Delivery đó; SUM mọi dòng cùng Delivery+ngày+version.
        /// </summary>
        public async Task<List<VehicleInspectionObdModel>> GetObdByVehicleIdsHistorical(IEnumerable<int> vehicleIds)
        {
            var result = new List<VehicleInspectionObdModel>();
            try
            {
                var ids = vehicleIds?.Where(x => x > 0).Distinct().ToList() ?? new List<int>();
                if (ids.Count == 0) return result;

                using (var conn = new SqlConnection(_connection))
                {
                    await conn.OpenAsync();
                    var idList = string.Join(",", ids);
                    var sql = @"
DECLARE @LoadingDate DATE = dbo.fn_GetObdBusinessDate(GETDATE());
DECLARE @Version INT = (SELECT MAX([Version]) FROM dbo.ObdConfig WHERE LoadingDate = @LoadingDate);

;WITH Linked AS (
    SELECT v.Id, v.VehicleInspectionId, v.ObdId, v.Delivery, v.UserCreateID, v.CreateDate
    FROM dbo.VehicleInspectionObd v
    WHERE v.VehicleInspectionId IN (" + idList + @")
),
BestVer AS (
    SELECT Delivery, LoadingDate, [Version]
    FROM (
        SELECT d.Delivery, d.LoadingDate, d.[Version],
            ROW_NUMBER() OVER (
                PARTITION BY d.Delivery
                ORDER BY
                    CASE
                        WHEN @Version IS NOT NULL
                             AND d.LoadingDate = @LoadingDate
                             AND d.[Version] = @Version
                        THEN 0 ELSE 1
                    END,
                    d.LoadingDate DESC,
                    d.[Version] DESC
            ) AS rn
        FROM (
            SELECT DISTINCT o.Delivery, o.LoadingDate, o.[Version]
            FROM dbo.ObdConfig o
            WHERE o.Delivery IN (SELECT DISTINCT Delivery FROM Linked)
        ) d
    ) x
    WHERE rn = 1
),
WeightByDelivery AS (
    SELECT o.Delivery,
           SUM(o.NetWeight) AS NetWeight,
           SUM(o.TotalWeight) AS TotalWeight,
           b.LoadingDate,
           b.[Version]
    FROM BestVer b
    INNER JOIN dbo.ObdConfig o
        ON o.Delivery = b.Delivery
       AND o.LoadingDate = b.LoadingDate
       AND o.[Version] = b.[Version]
    GROUP BY o.Delivery, b.LoadingDate, b.[Version]
),
ShipToByDelivery AS (
    SELECT Delivery, ShipToParty, ShipToPartyName
    FROM (
        SELECT o.Delivery,
               LTRIM(RTRIM(o.ShipToParty)) AS ShipToParty,
               LTRIM(RTRIM(o.ShipToPartyName)) AS ShipToPartyName,
               ROW_NUMBER() OVER (
                   PARTITION BY o.Delivery
                   ORDER BY o.ObdId DESC
               ) AS rn
        FROM WeightByDelivery w
        INNER JOIN dbo.ObdConfig o
            ON o.Delivery = w.Delivery
           AND o.LoadingDate = w.LoadingDate
           AND o.[Version] = w.[Version]
        WHERE (o.ShipToPartyName IS NOT NULL AND LTRIM(RTRIM(o.ShipToPartyName)) <> '')
           OR (o.ShipToParty IS NOT NULL AND LTRIM(RTRIM(o.ShipToParty)) <> '')
    ) s
    WHERE rn = 1
)
SELECT
    MIN(v.Id) AS Id,
    v.VehicleInspectionId,
    MAX(v.ObdId) AS ObdId,
    v.Delivery,
    MAX(v.UserCreateID) AS UserCreateID,
    MIN(v.CreateDate) AS CreateDate,
    w.LoadingDate,
    w.[Version],
    ISNULL(w.NetWeight, 0) AS NetWeight,
    w.TotalWeight,
    COALESCE(
        NULLIF(LTRIM(RTRIM(st.ShipToParty)), ''),
        MAX(NULLIF(LTRIM(RTRIM(oc.ShipToParty)), ''))
    ) AS ShipToParty,
    COALESCE(
        NULLIF(LTRIM(RTRIM(st.ShipToPartyName)), ''),
        MAX(NULLIF(LTRIM(RTRIM(oc.ShipToPartyName)), ''))
    ) AS ShipToPartyName
FROM Linked v
LEFT JOIN WeightByDelivery w ON w.Delivery = v.Delivery
LEFT JOIN ShipToByDelivery st ON st.Delivery = v.Delivery
LEFT JOIN dbo.ObdConfig oc ON oc.ObdId = v.ObdId
GROUP BY v.VehicleInspectionId, v.Delivery, w.LoadingDate, w.[Version], w.NetWeight, w.TotalWeight,
         st.ShipToParty, st.ShipToPartyName
ORDER BY v.VehicleInspectionId, MIN(v.CreateDate), v.Delivery;";
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result.Add(new VehicleInspectionObdModel
                            {
                                Id = Convert.ToInt64(reader["Id"]),
                                VehicleInspectionId = Convert.ToInt32(reader["VehicleInspectionId"]),
                                ObdId = Convert.ToInt64(reader["ObdId"]),
                                Delivery = Convert.ToInt64(reader["Delivery"]),
                                UserCreateID = reader["UserCreateID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UserCreateID"]),
                                CreateDate = reader["CreateDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreateDate"]),
                                NetWeight = reader["NetWeight"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["NetWeight"]),
                                TotalWeight = reader["TotalWeight"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["TotalWeight"]),
                                ShipToParty = reader["ShipToParty"] == DBNull.Value ? null : Convert.ToString(reader["ShipToParty"]),
                                ShipToPartyName = reader["ShipToPartyName"] == DBNull.Value ? null : Convert.ToString(reader["ShipToPartyName"]),
                                LoadingDate = reader["LoadingDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["LoadingDate"]),
                                Version = reader["Version"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Version"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetObdByVehicleIdsHistorical - VehicleInspectionDAL: " + ex);
            }
            return result;
        }

        /// <summary>
        /// MIN(StartDate) / MAX(EndDate) từ lịch sử máng — bù giờ ra máng khi phiếu xe trống hoặc bị ghi đè.
        /// </summary>
        public async Task<Dictionary<int, (DateTime? MinStart, DateTime? MaxEnd)>> GetTroughTimeAggByVehicleIds(IEnumerable<int> vehicleIds)
        {
            var map = new Dictionary<int, (DateTime? MinStart, DateTime? MaxEnd)>();
            try
            {
                var ids = vehicleIds?.Where(x => x > 0).Distinct().ToList() ?? new List<int>();
                if (ids.Count == 0) return map;

                using (var conn = new SqlConnection(_connection))
                {
                    await conn.OpenAsync();
                    var sql = @"
SELECT VehicleInspectionId, MIN(StartDate) AS MinStart, MAX(EndDate) AS MaxEnd
FROM dbo.TroughWeight
WHERE VehicleInspectionId IN (" + string.Join(",", ids) + @")
GROUP BY VehicleInspectionId;";
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var id = Convert.ToInt32(reader["VehicleInspectionId"]);
                            var minStart = reader["MinStart"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["MinStart"]);
                            var maxEnd = reader["MaxEnd"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["MaxEnd"]);
                            map[id] = (minStart, maxEnd);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetTroughTimeAggByVehicleIds - VehicleInspectionDAL: " + ex);
            }
            return map;
        }

        public async Task<Dictionary<string, decimal>> GetLatestWeightMaxByPlates(IEnumerable<string> plates)
        {
            var map = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var wanted = plates?
                    .Select(WeighOutDailyReportRules.NormalizePlate)
                    .Where(p => !string.IsNullOrEmpty(p))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList() ?? new List<string>();
                if (wanted.Count == 0) return map;

                using (var conn = new SqlConnection(_connection))
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(
                        "SELECT VehicleNumber, VehicleWeightMax, ExpirationDate, Id FROM dbo.Inspection", conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var best = new Dictionary<string, (DateTime? Exp, int Id, decimal Max)>(StringComparer.OrdinalIgnoreCase);
                        while (await reader.ReadAsync())
                        {
                            var plate = WeighOutDailyReportRules.NormalizePlate(
                                reader["VehicleNumber"] == DBNull.Value ? "" : Convert.ToString(reader["VehicleNumber"]));
                            if (string.IsNullOrEmpty(plate) || !wanted.Contains(plate)) continue;
                            var exp = reader["ExpirationDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ExpirationDate"]);
                            var id = Convert.ToInt32(reader["Id"]);
                            var max = reader["VehicleWeightMax"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["VehicleWeightMax"]);
                            if (!best.TryGetValue(plate, out var cur)
                                || (exp ?? DateTime.MinValue) > (cur.Exp ?? DateTime.MinValue)
                                || ((exp ?? DateTime.MinValue) == (cur.Exp ?? DateTime.MinValue) && id > cur.Id))
                            {
                                best[plate] = (exp, id, max);
                            }
                        }
                        foreach (var kv in best)
                            map[kv.Key] = kv.Value.Max;
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("GetLatestWeightMaxByPlates - VehicleInspectionDAL: " + ex);
            }
            return map;
        }
    }
}
