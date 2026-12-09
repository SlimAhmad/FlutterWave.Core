using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.ExternalFlutterWave.ExternalTransfers;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.Transfers;
using Moq;

namespace FlutterWave.Core.Tests.Unit.Services.Foundations.Transfers
{
    public partial class TransfersServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTransferFeesByAmountCurrencyAndTypeAsync()
        {
            // given
            decimal inputAmount = GetRandomFractionalAmount();
            string inputCurrency = GetRandomString();
            string inputType = GetRandomString();

            dynamic createRandomTransferFeesProperties =
                CreateRandomTransferFeesProperties();

            var randomExternalTransferFeesResponse = new ExternalTransferFeesResponse
            {
                Message = createRandomTransferFeesProperties.Message,
                Status = createRandomTransferFeesProperties.Status,
                Data = ((List<dynamic>)createRandomTransferFeesProperties.Data).Select(data =>
                {
                    return new ExternalTransferFeesResponse.Datum
                    {
                        Currency = data.Currency,
                        Fee = data.Fee,
                        FeeType = data.FeeType,
                    };
                }).ToList(),
            };

            var expectedTransferFees = new TransferFees
            {
                Response = new TransferFeesResponse
                {
                    Message = createRandomTransferFeesProperties.Message,
                    Status = createRandomTransferFeesProperties.Status,
                    Data = ((List<dynamic>)createRandomTransferFeesProperties.Data).Select(data =>
                    {
                        return new TransferFeesResponse.Datum
                        {
                            Currency = data.Currency,
                            Fee = data.Fee,
                            FeeType = data.FeeType,
                        };
                    }).ToList(),
                }
            };

            this.flutterWaveBrokerMock.Setup(broker =>
                broker.GetTransferFeesAsync(inputAmount, inputCurrency, inputType))
                    .ReturnsAsync(randomExternalTransferFeesResponse);

            // when
            TransferFees actualTransferFees =
                await this.transfersService.GetTransferFeesAsync(inputAmount, inputCurrency, inputType);

            // then
            actualTransferFees.Should().BeEquivalentTo(expectedTransferFees);

            this.flutterWaveBrokerMock.Verify(broker =>
                broker.GetTransferFeesAsync(inputAmount, inputCurrency, inputType),
                    Times.Once);

            this.flutterWaveBrokerMock.VerifyNoOtherCalls();
        }
    }
}
