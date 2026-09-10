using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DurableFunctions_Khumalo
{
    public static class Function1
    {
        [Function(nameof(Function1))]
        public static async Task<List<string>> RunOrchestrator(
            [OrchestrationTrigger] TaskOrchestrationContext context)
        {
            ILogger logger = context.CreateReplaySafeLogger(nameof(Function1));
            logger.LogInformation("Running orchestrator for order processing.");
            var outputs = new List<string>();

            // Call the activity functions sequentially
            outputs.Add(await context.CallActivityAsync<string>(nameof(OrderConfirmed), "Order has been confirmed"));
            outputs.Add(await context.CallActivityAsync<string>(nameof(InventoryAdjusted), "Inventory has been adjusted "));
            outputs.Add(await context.CallActivityAsync<string>(nameof(PaymentDetailsSent), "Payment details have been sent"));

            // Returns the results of the activities
            return outputs;
        }

        [Function(nameof(OrderConfirmed))]
        public static string OrderConfirmed([ActivityTrigger] object input, FunctionContext executionContext)
        {
            ILogger logger = executionContext.GetLogger("OrderConfirmed");
            logger.LogInformation("Order confirmed.");
            return "Order confirmed";
        }

        [Function(nameof(InventoryAdjusted))]
        public static string InventoryAdjusted([ActivityTrigger] object input, FunctionContext executionContext)
        {
            ILogger logger = executionContext.GetLogger("InventoryAdjusted");
            logger.LogInformation("Inventory adjusted accordingly.");
            return "Inventory adjusted accordingly";
        }

        [Function(nameof(PaymentDetailsSent))]
        public static string PaymentDetailsSent([ActivityTrigger] object input, FunctionContext executionContext)
        {
            ILogger logger = executionContext.GetLogger("PaymentDetailsSent");
            logger.LogInformation("Payment details sent.");
            return "Payment details sent";
        }

        [Function("Function1_HttpStart")]
        public static async Task<HttpResponseData> HttpStart(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req,
            [DurableClient] DurableTaskClient client,
            FunctionContext executionContext)
        {
            ILogger logger = executionContext.GetLogger("Function1_HttpStart");

            // Function input comes from the request content.
            string instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                nameof(Function1));

            logger.LogInformation("Started orchestration with ID = '{instanceId}'.", instanceId);

            // Returns an HTTP 202 response with an instance management payload.
            // See https://learn.microsoft.com/azure/azure-functions/durable/durable-functions-http-api#start-orchestration
            return await client.CreateCheckStatusResponseAsync(req, instanceId);
        }
    }
}
