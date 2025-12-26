using RestSharp;
using Newtonsoft.Json.Linq;

namespace APIClients.Context
{
    internal class Context
    {
        public string content = string.Empty;
        public string statuscode = string.Empty;
        public string token = string.Empty;

        public void GetMethod(string baseurl, string resource)
        {
            var client = new RestClient(EnvironmentData.baseurl);
            var request = new RestRequest(resource);
            var result = client.GetAsync(request).GetAwaiter().GetResult();
            content = result.Content ?? string.Empty;
            statuscode = result.StatusCode.ToString();
        }

        public void PostMethod(string baseurl, string resource, object body)
        {
            var client = new RestClient(EnvironmentData.baseurl);
            var request = new RestRequest(resource);
            request.AddJsonBody(body);
            request.AddHeader("Content-type", "application/json");
            request.AddHeader("Accept", "*/*");
            //request.AddHeader("Host", "<calculated when request is sent>");
            //request.AddHeader("Content-Length", "<calculated when request is sent>");
            var result = client.PostAsync(request).GetAwaiter().GetResult();
            content = result.Content ?? string.Empty;
            statuscode = result.StatusCode.ToString();

            if (!string.IsNullOrEmpty(content))
            {
                var json = JObject.Parse(content);
                token = json["token"]?.ToString() ?? string.Empty;
            }
        }

        public void PuttMethod(string baseurl, string resource, object body)
        {
            var client = new RestClient(EnvironmentData.baseurl);
            var request = new RestRequest(resource);
            request.AddJsonBody(body);
            request.AddHeader("Content-type", "application/json");
            request.AddHeader("Accept", "*/*");
            //request.AddHeader("Cookie", $"token={token}");
            request.AddHeader("Authorization", "Basic YWRtaW46cGFzc3dvcmQxMjM=");
            //  if (!string.IsNullOrEmpty(token))
            //  {
            //      request.AddHeader("Authorization", $"Bearer {token}");
            //   }
            var result = client.PutAsync(request).GetAwaiter().GetResult();
            content = result.Content ?? string.Empty;
            statuscode = result.StatusCode.ToString();
        }

        public void DeleteMethod(string baseurl, string resource)
        {
            var client = new RestClient(EnvironmentData.baseurl);
            var request = new RestRequest(resource);
            var result = client.DeleteAsync(request).GetAwaiter().GetResult();
            content = result.Content ?? string.Empty;
            statuscode = result.StatusCode.ToString();
        }
    }
}
