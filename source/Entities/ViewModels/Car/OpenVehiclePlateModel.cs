namespace Entities.ViewModels.Car
{
    /// <summary>Xe chưa cân ra — dùng khi đổi biển đăng kiểm và gen lại audio.</summary>
    public class OpenVehiclePlateModel
    {
        public int Id { get; set; }
        public string VehicleNumber { get; set; }
        public string AudioPath { get; set; }
        public string AudioPathMang { get; set; }
    }
}
