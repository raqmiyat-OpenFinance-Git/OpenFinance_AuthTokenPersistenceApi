using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace OpenFinance_AuthTokenPersistenceApi.Common
{
    public static class PciDssSecurity
    {
        public static string MaskCardInDynamicJson(string json, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(json))
                return json;
            try
            {
                var jObj = JObject.Parse(json);

                // Fields to check (case-insensitive)
                var fieldsToMask = new[]
                {
                    "mpin",
                    "otp",
                    "smstext"
                 };

                foreach (var field in fieldsToMask)
                {
                    var prop = jObj.Properties()
                        .FirstOrDefault(p => string.Equals(p.Name.ToLower(), field, StringComparison.OrdinalIgnoreCase));

                    if (prop != null)
                    {
                        string value = Convert.ToString(prop.Value) ?? string.Empty;

                        if (value.Length > 0)
                        {
                            prop.Value = new string('*', value?.Length ?? 0);
                        }
                    }
                }

                return jObj.ToString();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"An error occurred while MaskCardInDynamicJson. Exception details: {ex}");
            }
            return json;
        }

        public static string MaskCardInDynamicString(string cardNumber, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return cardNumber;
            try
            {
                string value = Convert.ToString(cardNumber) ?? string.Empty;

                if (value.Length > 0)
                {
                    return new string('*', value?.Length ?? 0);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"An error occurred while MaskCardInDynamicString. Exception details: {ex}");
            }
            return cardNumber;
        }
    }
}
