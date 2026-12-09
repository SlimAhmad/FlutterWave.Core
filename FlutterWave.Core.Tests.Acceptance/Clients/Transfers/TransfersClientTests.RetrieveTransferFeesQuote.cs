using System.Globalization;
using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.ExternalFlutterWave.ExternalTransfers;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.Transfers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace FlutterWave.Core.Tests.Acceptance.Clients.TransfersClient
{
    public partial class TransfersClientTests
    {
        [Fact]
        public async Task ShouldRetrieveTransferFeesForAnAmountCurrencyAndTypeAsync()
        {
            // given
            decimal inputAmount = GetRandomFractionalAmount();
            string inputCurrency = "NGN";
            string inputType = "account";

            ExternalTransferFeesResponse retrievedTransferFeesResult =
                CreateExternalTransferFeesResponseResult();

            TransferFees expectedTransferFees =
                ConvertToTransfersResponse(retrievedTransferFeesResult);

            this.wireMockServer.Given(
                Request.Create()
                .UsingGet()
                    .WithPath("/v3/transfers/fee")
                    .WithParam("amount", inputAmount.ToString(CultureInfo.InvariantCulture))
                    .WithParam("currency", inputCurrency)
                    .WithParam("type", inputType)
                    .WithHeader("Authorization", $"Bearer {this.apiKey}"))
                .RespondWith(
                    Response.Create()
                    .WithBodyAsJson(retrievedTransferFeesResult));

            // when
            TransferFees actualTransferFees =
                await this.flutterWaveClient.Transfers.RetrieveTransferFeesAsync(
                    inputAmount, inputCurrency, inputType);

            // then
            actualTransferFees.Should().BeEquivalentTo(expectedTransferFees);
        }
    }
}
