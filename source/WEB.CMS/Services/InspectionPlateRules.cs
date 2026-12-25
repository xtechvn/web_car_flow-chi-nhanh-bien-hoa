using Utilities.Contants;

namespace WEB.CMS.Services
{
    /// <summary>Quy tắc đổi biển trên hồ sơ đăng kiểm và xe còn trong nhà máy.</summary>
    public static class InspectionPlateRules
    {
        public static string Normalize(string value)
        {
            return Repositories.Repositories.InspectionRepository.NormalizePlate(value);
        }

        public static bool SamePlate(string left, string right)
        {
            var a = Normalize(left);
            var b = Normalize(right);
            return a.Length > 0 && string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        public static bool PlatesDiffer(string oldPlate, string newPlate)
        {
            var a = Normalize(oldPlate);
            var b = Normalize(newPlate);
            return b.Length > 0 && !string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Xe còn trong nhà máy: chưa bị đánh rác và chưa cân ra.
        /// Xe đã cân ra giữ biển lịch sử, không đổi và không gen lại audio.
        /// </summary>
        public static bool IsOpenFactoryTrip(int? vehicleStatus, int? vehicleWeighingStatus)
        {
            if (vehicleStatus == (int)VehicleStatus.Rac) return false;
            if (vehicleWeighingStatus == (int)VehicleWeighingStatus.DA_Can_Ra) return false;
            return true;
        }
    }
}
