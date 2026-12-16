using WEB.CMS.Services.VehicleActivityLog;

namespace WEB.CMS.Tests
{
    public class VehicleActivityLogTests
    {
        [Theory]
        [InlineData("30E-45333", "30E45333")]
        [InlineData("30e 11111", "30E11111")]
        [InlineData("70H.06082", "70H06082")]
        [InlineData("  30E45333  ", "30E45333")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void NormalizePlate_strips_noise_and_uppercases(string? input, string expected)
        {
            Assert.Equal(expected, VehicleActivityLogService.NormalizePlate(input!));
        }

        [Fact]
        public void MapUpdateStatusModule_known_steps()
        {
            Assert.Contains("B3", VehicleActivityLogService.MapUpdateStatusModule(3));
            Assert.Contains("B5", VehicleActivityLogService.MapUpdateStatusModule(5));
            Assert.Equal("Cập nhật trạng thái xe", VehicleActivityLogService.MapUpdateStatusModule(99));
        }

        [Fact]
        public void SearchRequest_defaults_are_safe()
        {
            var req = new VehicleActivitySearchRequest();
            Assert.Equal(1, req.Page);
            Assert.Equal(10, req.PageSize);
            Assert.Null(req.From);
            Assert.Null(req.To);
        }

        [Fact]
        public void SearchResult_items_list_not_null()
        {
            var result = new VehicleActivitySearchResult();
            Assert.NotNull(result.Items);
            Assert.Empty(result.Items);
        }

        [Fact]
        public void WriteRequest_occurredAt_optional()
        {
            var req = new VehicleActivityWriteRequest
            {
                Plate = "30E45333",
                Action = "REGISTER_FE",
                TitleVi = "Xe được đăng ký trên app tài xế",
                OccurredAt = new DateTime(2026, 12, 13, 22, 40, 56)
            };
            Assert.Equal("30E45333", req.Plate);
            Assert.Equal(new DateTime(2026, 12, 13, 22, 40, 56), req.OccurredAt);
        }

        [Fact]
        public void AudioFact_carries_user_facing_text()
        {
            var fact = new VehicleActivityAudioFact { Ok = false, Text = "Loa máng: chưa có / chưa về" };
            Assert.False(fact.Ok);
            Assert.Contains("máng", fact.Text, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(1, "nhà máy")]
        [InlineData(3, "cân")]
        [InlineData(5, "máng")]
        public void MapUpdateStatusTitle_mentions_step(int type, string keyword)
        {
            var title = VehicleActivityLogService.MapUpdateStatusTitle(type);
            Assert.Contains(keyword, title, StringComparison.OrdinalIgnoreCase);
        }
    }
}
