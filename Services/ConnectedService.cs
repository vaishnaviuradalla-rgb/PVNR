using static PVNR_VETERINARY.Middleware.CustomExceptions;
using System.ServiceModel;

namespace PVNR_VETERINARY.Services
{
    public class ConnectedService :IConnectedService
    {
        private readonly PGCHECK.PaymentReverificationSoapClient _client;
        private readonly ILogger<ConnectedService> _logger;

        public ConnectedService(PGCHECK.PaymentReverificationSoapClient client, ILogger<ConnectedService> logger)
        {
            _client = client;
            _logger = logger;
        }
        public async Task<string[]> PaymentReverificationStatus(string paymentID, string serviceid)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentID) || string.IsNullOrEmpty(serviceid))
                    throw new ValidationException("Invalid paymentID");

                _logger.LogInformation("Calling PGCHECK for paymentID: {paymentID} {serviceid}", paymentID, serviceid);

                var body = new PGCHECK.PaymentReverificationStatusRequestBody
                {
                    PaymentID = paymentID,
                    ServiceID = serviceid
                };

                var request = new PGCHECK.PaymentReverificationStatusRequest(body);

                var response = await _client.PaymentReverificationStatusAsync(paymentID,serviceid);

                if (response?.Body?.PaymentReverificationStatusResult == null)
                {
                    _logger.LogWarning("No result from PGCHECK for PaymentID: {paymentID}, ServiceID: {serviceid}", paymentID, serviceid);
                    throw new ValidationException("No data returned from external service");
                }

                var result = response.Body.PaymentReverificationStatusResult;

                _logger.LogInformation("PGCHECK Response for {paymentID}: {paymentID}, serviceID : {paymentID}", paymentID, serviceid, result);

                return result.ToArray()!;
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, $"Timeout while calling PGCHECK for PaymentID : {paymentID}, ServiceID:{serviceid}");
                throw new ValidationException("External service timeout");
            }
            catch (CommunicationException ex) // important for SOAP
            {
                _logger.LogError(ex, $"SOAP communication error for PaymentID : {paymentID}, ServiceID:{serviceid}");
                throw new ValidationException("External service communication error");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error for PaymentID : {paymentID}, ServiceID:{serviceid}");
                throw;
            }
        }
    }
}
