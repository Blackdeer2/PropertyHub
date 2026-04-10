using Microsoft.Xrm.Sdk;
using PropertyHub.Plugins.Base;
using PropertyHub.Plugins.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyHub.Plugins.Features.Property
{
    public class PropertyCreatePlugin : PluginBase
    {
        protected override void ExecutePlugin(
            PluginContext context)
        {
            // Check message name.
            if (context.Context.MessageName != "Create")
            {
                return;
            }

            // Check target.
            if (!context.Context.InputParameters
                .Contains("Target"))
            {
                return;
            }

            var entity = (Entity)context.Context
                .InputParameters["Target"];

            // Check entity type.
            if (entity.LogicalName != "ph_property")
            {
                return;
            }

            // Call business logic.
            var propertyService = new PropertyService(
                context.Service,
                context.Tracing
            );

            propertyService.SetDefaultCity(entity);
        }
    }
}