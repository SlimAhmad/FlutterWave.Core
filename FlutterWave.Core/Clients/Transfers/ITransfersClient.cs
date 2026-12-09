using FlutterWave.Core.Models.Services.Foundations.FlutterWave.Transfers;
using System.Threading.Tasks;

namespace FlutterWave.Core.Clients.Transfer
{
    public interface ITransfersClient
    {
        /// <exception cref="TransfersClientValidationException" />
        /// <exception cref="TransfersClientDependencyException" />
        /// <exception cref="TransfersClientServiceException" />
        ValueTask<AllTransfers> RetrieveAllTransfersAsync();

        ValueTask<TransferRates> RetrieveTransferRatesAsync(
            string destinationCurrency, decimal amount, string sourceCurrency);

        ValueTask<TransferFees> RetrieveAllTransferFeesAsync(
            int amount);

        /// <summary>
        /// Quotes FlutterWave's fee for a transfer of the amount in the currency, before sending it.
        /// The type is "account" (a bank account), "mobilemoney" or "barter".
        /// </summary>
        ValueTask<TransferFees> RetrieveTransferFeesAsync(
            decimal amount, string currency, string type);

        ValueTask<RetryTransfers> RetryTransfersAsync(
            int transactionId);

        ValueTask<FetchTransfers> RetrieveTransferAsync(
            int transactionId);

        ValueTask<FetchRetryTransfers> TransferRetryAsync(
            int transactionId);

        ValueTask<FetchBulkTransfers> RetrieveBulkTransferAsync(
            string batchId);

        ValueTask<InitiateTransfers> InitiateTransferAsync(
        InitiateTransfers transfers);

        ValueTask<BulkCreateTransfers> CreateBulkTransferAsync(
        BulkCreateTransfers transfers);
    }
}
