using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.ConfigModels
{
    public class DataBaseConfig
    {
        public DBConfig SqlServer { get; set; }
        public IPConfig Redis { get; set; }
        public IPConfig Elastic { get; set; }
    }

    public class DBConfig
    {
        /// <summary>DB CMS chi nhánh hiện tại (map khi location_type = RegistrationConsumer:LocationType).</summary>
        public string ConnectionString { get; set; }
        /// <summary>Hà Nam — LocationType = 0 hoặc 1.</summary>
        public string ConnectionString1 { get; set; }
        /// <summary>Long An — LocationType = 2.</summary>
        public string ConnectionString2 { get; set; }
        /// <summary>Bình Định — LocationType = 3 (Cargill_BinhDinh).</summary>
        public string ConnectionString3 { get; set; }
        /// <summary>Bình Dương — LocationType = 4 (Cargill_BinhDuong_v2).</summary>
        public string ConnectionString4 { get; set; }
    }

    public class IPConfig
    {
        public string Host { get; set; }
    }

    public class DomainConfig
    {
        public string ImageStatic { get; set; }
    }
}
