using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Xml;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using System.Xml.Linq;
using System.Net.Http.Headers;

namespace FacturacionDGII.Infrastructure.Utils
{
    public class RestApi
    {
        public string url;
        public string response;

        public RestApi(string url)
        {
            this.url = url;
        }

        public async Task GetRequest(string token, string trackId)
        {
            using (var client = new HttpClient())
            {
                if (trackId == null)
                {
                    client.DefaultRequestHeaders.Add("Accept", "application/xml");
                }
                else
                {
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                }

                if (trackId != null)
                {
                    client.DefaultRequestHeaders.Add("authorization", "Bearer " + token);
                    url += "?TrackId=" + trackId;
                }

                this.response = await client.GetStringAsync(url);
            }
        }

        public async Task<string> PostRequest(string pathOrXml, string token, string trackId)
        {
            using (HttpClient apiCallClient = new HttpClient())
            {
                try
                {
                    string restCallURL = url;
                    using (var apirequest = new HttpRequestMessage(HttpMethod.Post, restCallURL))
                    {
                        apirequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        if (token != null)
                        {
                            apirequest.Headers.Add("authorization", "Bearer " + token);
                        }

                        using (var content = new MultipartFormDataContent())
                        {
                            HttpContent streamContent;
                            string fileName;

                            // Check if pathOrXml is a file path or XML content
                            if (File.Exists(pathOrXml))
                            {
                                var fileStream = File.OpenRead(pathOrXml);
                                streamContent = new StreamContent(fileStream);
                                fileName = Path.GetFileName(pathOrXml);
                            }
                            else
                            {
                                // Treat as XML content string
                                var xmlBytes = Encoding.UTF8.GetBytes(pathOrXml);
                                streamContent = new ByteArrayContent(xmlBytes);
                                fileName = "request.xml";
                            }

                            streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
                            content.Add(streamContent, "xml", fileName);
                            apirequest.Content = content;

                            using (var apiCallResponse = await apiCallClient.SendAsync(apirequest))
                            {
                                string responseString = await apiCallResponse.Content.ReadAsStringAsync();
                                this.response = responseString;

                                if (!apiCallResponse.IsSuccessStatusCode)
                                {
                                    return $"Error: {apiCallResponse.StatusCode} - {responseString}";
                                }

                                dynamic json = JsonConvert.DeserializeObject(responseString);

                                if (token == null)
                                {
                                    return json?.token?.ToString() ?? "Token not found in response";
                                }

                                return json?.trackId?.ToString() ?? "TrackId not found in response";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return "Error in post request: " + ex.Message;
                }
            }
        }
    }
}
