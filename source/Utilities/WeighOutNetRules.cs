using System;
using System.Collections.Generic;
using System.Linq;

namespace Utilities
{
    /// <summary>
    /// B6 Net cân đầu ra là một giá trị user nhập. Đổi Blank / Đã cân ra không được cộng dồn.
    /// </summary>
    public static class WeighOutNetRules
    {
        public const byte KindOut = 1;

        public static bool IsSingleValueKind(byte weightKind) => weightKind == KindOut;

        /// <summary>Kind 1 đã có dòng thì lần lưu sau phải update, không insert thêm.</summary>
        public static bool ShouldUpdateExistingOutLine(byte weightKind, int existingOutLineCount)
            => IsSingleValueKind(weightKind) && existingOutLineCount > 0;

        /// <summary>
        /// Đổi trạng thái B6 chỉ đổi status. Trọng lượng user giữ nguyên.
        /// </summary>
        public static decimal? WeightAfterStatusChange(decimal? currentWeightOut, int? newStatus)
        {
            _ = newStatus;
            return currentWeightOut;
        }

        /// <summary>
        /// Lấy số kg user thực sự nhập khi Kind 1 bị insert trùng.
        /// Dòng lặp lại cùng số, hoặc bằng tổng các dòng trước (số đã bị cộng trên UI), bị bỏ qua.
        /// Dòng khác được coi là lần user sửa.
        /// </summary>
        public static decimal? CanonicalOutKg(IEnumerable<decimal> weightsInLineOrder)
        {
            if (weightsInLineOrder == null) return null;

            decimal? canonical = null;
            decimal rawSum = 0m;
            foreach (var weight in weightsInLineOrder)
            {
                if (weight <= 0m) continue;
                if (canonical == null)
                {
                    canonical = weight;
                    rawSum = weight;
                    continue;
                }

                if (weight == canonical.Value || weight == rawSum)
                {
                    rawSum += weight;
                    continue;
                }

                canonical = weight;
                rawSum += weight;
            }

            return canonical;
        }

        public static decimal? CanonicalOutKg(IEnumerable<decimal> weightsInLineOrder, decimal? parentFallback)
        {
            var canonical = CanonicalOutKg(weightsInLineOrder);
            if (canonical.HasValue && canonical.Value > 0m) return canonical;
            if (parentFallback.HasValue && parentFallback.Value > 0m) return parentFallback;
            return null;
        }
    }
}
