using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WorldRichestPeople
{
    public class RichestPeopleAIService
    {
        internal const string Endpoint = "YOUR_END_POINT_NAME";
        internal const string DeploymentName = "DEPLOYMENT_NAME";
        internal const string Key = "API_KEY";

        internal bool IsValid { get; set; }

        internal IChatClient? Client { get; set; }

        public RichestPeopleAIService()
        {
            _ = ValidateCredential();
        }

        internal async Task ValidateCredential()
        {
            GetAzureOpenAIClient();

            try
            {
                if (Client != null)
                {
                    IsValid = true;
                    await Client!.CompleteAsync("Hello, AI Validation");
                }
                else
                {
                    IsValid = false;
                }
            }
            catch (Exception)
            {
                IsValid = false;
            }
        }

        public async Task<List<RichestPeopleModel>> GetTopRichestByYear(int year)
        {
            if (IsValid)
            {
                var systemMessage =
                    "You generate structured datasets. Output only valid JSON array with exactly 10 objects.";

                var userMessage =
                    $"Create a JSON array of the top 10 richest people for the year {year}. " +
                    "Use this exact schema (property names must match exactly):\n" +
                    "[\n" +
                    "  {\n" +
                    "    \"Name\": \"string\",\n" +
                    "    \"NetWorth\": number,   // in USD billions, e.g., 185.4\n" +
                    "    \"Age\": number,        // integer-like\n" +
                    "    \"Nationality\": \"string\",\n" +
                    "    \"PrimarySource\": \"string\"\n" +
                    "  }\n" +
                    "]\n" +
                    "Rules:\n" +
                    "- Exactly 10 items.\n" +
                    "- Only output the JSON array (no comments, no extra text).\n" +
                    "- NetWorth and Age must be numbers (not strings).";

                var response = await GetAnswerFromGPT(systemMessage + "\n\n" + userMessage);
                var json = ExtractJsonArray(response);

                if (!string.IsNullOrWhiteSpace(json))
                {
                    return JsonSerializer.Deserialize<List<RichestPeopleModel>>(json)
                           ?? new List<RichestPeopleModel>();
                }

                return new List<RichestPeopleModel>();
            }
            else
            {
                var executingAssembly = typeof(App).GetTypeInfo().Assembly;

                using (var stream = executingAssembly.GetManifestResourceStream("WorldRichestPeople.Resources.billionariedata.json"))
                {
                    if (stream == null)
                    {
                        return new List<RichestPeopleModel>();
                    }

                    using (var textStream = new StreamReader(stream))
                    {
                        string json = textStream.ReadToEnd();

                        var allData = JsonSerializer.Deserialize<Dictionary<string, List<RichestPeopleModel>>>(
                            json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );

                        return allData.TryGetValue(year.ToString(), out var list)
                            ? list.Select((p, i) => { p.Rank = i + 1; return p; }).ToList()
                            : new List<RichestPeopleModel>();
                    }
                }
            }
        }

        private void GetAzureOpenAIClient()
        {
            try
            {
                var client = new AzureOpenAIClient(new Uri(Endpoint), new AzureKeyCredential(Key))
                    .AsChatClient(modelId: DeploymentName);
                this.Client = client;
            }
            catch
            {
                this.Client = null;
            }
        }

        private async Task<string> GetAnswerFromGPT(string prompt)
        {
            if (Client == null) return "";
            try
            {
                var response = await Client.CompleteAsync(prompt);
                return response?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private static string ExtractJsonArray(string response)
        {
            if (string.IsNullOrWhiteSpace(response)) return "";
            var match = Regex.Match(response, @"\[[\s\S]*\]", RegexOptions.Singleline);
            return match.Success ? match.Value.Trim() : "";
        }
    }
}
