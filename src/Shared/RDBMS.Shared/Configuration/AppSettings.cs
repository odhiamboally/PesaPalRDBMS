using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Configuration;

public class AppSettings
{
    public MediatRSettings? MediatR {  get; set; }

    public class MediatRSettings
    {
        public string LicenseKey { get; set; } = string.Empty;
    }


}
