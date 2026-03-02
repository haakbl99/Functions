using Google.Protobuf.Compiler;
using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Text.Json.Nodes;

namespace AspNetIntegration
{
    public class Application_application
    {
        public static List<Application> Applications = new List<Application>();

        [Function("store_dummies")]
        public static HttpResponseData StoreDummies([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            int Id = Applications.Count + 1;
     
            storeApplication(new Application(Id, "application body, please give me job", "finished", DateTime.Now));
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
            response.WriteStringAsync("Dummy applications stored successfully.");
            return response;
        }

        public static List<Application> fetchApplications()
        {
            return Applications;
        }


        public static bool storeApplication(Application application)
        {
            Applications.Add(application);
            return true;
        }

        [Function("submit_app")]
        public static HttpResponseData RunPost([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req,
            [Microsoft.Azure.Functions.Worker.Http.FromBody] Application application)
        {
            bool success = false;
            //
            success = storeApplication(application);
            if (!success)
            {
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                errorResponse.Headers.Add("Content-Type", "text/plain; charset=utf-8");
                errorResponse.WriteStringAsync("Failed to store application.");
                return errorResponse;
            }
            var response = req.CreateResponse(HttpStatusCode.Accepted);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
            response.WriteStringAsync("pinwheel");
            return response;
        }

        [Function("get_apps")]
        public static HttpResponseData GetApplications([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            var applications = fetchApplications();
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            JsonArray ApplicationsJson = new JsonArray();
            foreach (Application app in applications)
            {
                ApplicationsJson.Add(app.Json());
            }
            response.WriteStringAsync(ApplicationsJson.ToString());
            return response;
        }
    }
    

    public class Application(int id, string title, string status, DateTime createdAt)
    { 
        public int Id { get; set; } = id;
        public string Title { get; set; } = title;
        public string Status { get; set; } = status;
        public DateTime CreatedAt { get; set; } = createdAt;

        public string Json()
        { 
            return $"{{\"id\": {Id}, \"title\": \"{Title}\", \"status\": \"{Status}\", \"createdAt\": \"{CreatedAt:O}\"}}";
        }
    }

    
}