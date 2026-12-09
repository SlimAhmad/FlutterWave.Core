using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.Transfers;
using Moq;

namespace FlutterWave.Core.Tests.Unit.Services.Foundations.Transfers
{
    public partial class TransfersServiceTests
    {
        [Theory]
        [InlineData(0, null, null)]
        [InlineData(-1, "", "")]
        [InlineData(0, " ", " ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveTransferFeesIfAmountCurrencyOrTypeIsInvalidAsync(
            decimal invalidAmount, string invalidCurrency, string invalidType)
        {
            // given
            var invalidTransfersException =
                new InvalidTransfersException();

            invalidTransfersException.AddData(
                key: "Amount",
                values: "Value is required");

            invalidTransfersException.AddData(
                key: "Currency",
                values: "Value is required");

            invalidTransfersException.AddData(
                key: "Type",
                values: "Value is required");

            var expectedTransfersValidationException =
                new TransfersValidationException(invalidTransfersException);

            // when
            ValueTask<TransferFees> retrieveTransferFeesTask =
                this.transfersService.GetTransferFeesAsync(invalidAmount, invalidCurrency, invalidType);

            TransfersValidationException actualTransfersValidationException =
                await Assert.ThrowsAsync<TransfersValidationException>(
                    retrieveTransferFeesTask.AsTask);

            // then
            actualTransfersValidationException.Should()
                .BeEquivalentTo(expectedTransfersValidationException);

            this.flutterWaveBrokerMock.Verify(broker =>
                broker.GetTransferFeesAsync(
                    It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()),
                        Times.Never);

            this.flutterWaveBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}
