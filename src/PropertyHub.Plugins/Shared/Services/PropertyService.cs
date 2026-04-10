using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyHub.Plugins.Shared.Services
{
    public class PropertyService
    {
        private readonly IOrganizationService _service;
        private readonly ITracingService _tracing;

        public PropertyService(IOrganizationService service, ITracingService tracing)
        {
            _service = service;
            _tracing = tracing;
        }

        public void SetdefaultCity(Entity property)
        {
            try
            {
                if (property.Contains("cr56d_city"))
                {
                    return;
                }

                property["cr56d_city"] = "Lviv";

            }
            catch (Exception ex)
            {
                _tracing.Trace("Error in SetdefaultCity: {0}", ex.ToString());

                throw;
            }
        }
    }
}
