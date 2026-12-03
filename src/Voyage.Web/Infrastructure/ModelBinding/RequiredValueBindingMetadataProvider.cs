using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Voyage.Common.Messages;

namespace Voyage.Web.Infrastructure.ModelBinding
{
    public class RequiredValueBindingMetadataProvider : IBindingMetadataProvider
    {
        public void CreateBindingMetadata(BindingMetadataProviderContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            var key = context.Key;

            if (key.MetadataKind != ModelMetadataKind.Property ||
                !key.ModelType.IsValueType ||
                Nullable.GetUnderlyingType(key.ModelType) != null)
            {
                return;
            }

            string displayName = context.Attributes
                .OfType<DisplayAttribute>()
                .Select(attribute => attribute.GetName())
                .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))
                ?? key.Name!;

            string message = string.Format(
                CultureInfo.CurrentCulture,
                ErrorMessages.RequiredField,
                displayName);

            var messages = context.BindingMetadata.ModelBindingMessageProvider as DefaultModelBindingMessageProvider
                ?? new DefaultModelBindingMessageProvider();

            messages.SetValueMustNotBeNullAccessor(_ => message);
            context.BindingMetadata.ModelBindingMessageProvider = messages;
        }
    }
}
