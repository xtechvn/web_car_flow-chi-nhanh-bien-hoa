namespace XTECH_FRONTEND.Model
{
    public class DriverProfileDto
    {
        public string PlateNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string CustomerNames { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }

    public class DriverLoginRequest
    {
        public string PlateNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class DriverProfileSaveRequest
    {
        public string PlateNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string GPLX { get; set; } = string.Empty;
        public string Camp { get; set; } = string.Empty;
    }

    public class DriverProfileResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool Exists { get; set; }
        public DriverProfileDto? Profile { get; set; }
    }
}
