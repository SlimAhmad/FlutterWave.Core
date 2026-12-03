using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.ExternalFlutterWave.ExternalTransactions;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.Transactions;
using Moq;

namespace FlutterWave.Core.Tests.Unit.Services.Foundations.Transactions
{
    public partial class TransactionServiceTests
    {
        [Fact]
        public async Task ShouldVerifyTransactionRequestWithTransactionReferenceIfCardAndCustomerAreMissingAsync()
        {
            // given
            string randomReference = GetRandomString();
            string inputTransactionReference = randomReference;

            dynamic verifyTransactionRandomProperties =
                CreateRandomVerifyTransactionProperties();

            var randomExternalVerifyTransactionResponse = new ExternalVerifyTransactionResponse
            {
                Message = verifyTransactionRandomProperties.Message,
                Status = verifyTransactionRandomProperties.Status,
                Data = new ExternalVerifyTransactionResponse.ExternalVerifyTransactionDataModel
                {
                    Id = verifyTransactionRandomProperties.Data.Id,
                    TxRef = verifyTransactionRandomProperties.Data.TxRef,
                    FlwRef = verifyTransactionRandomProperties.Data.FlwRef,
                    Amount = verifyTransactionRandomProperties.Data.Amount,
                    Currency = verifyTransactionRandomProperties.Data.Currency,
                    ChargedAmount = verifyTransactionRandomProperties.Data.ChargedAmount,
                    Status = verifyTransactionRandomProperties.Data.Status,
                    PaymentType = verifyTransactionRandomProperties.Data.PaymentType,
                    CreatedAt = verifyTransactionRandomProperties.Data.CreatedAt,
                    Card = null,
                    Customer = null
                }
            };

            var expectedVerifyTransaction = new VerifyTransaction
            {
                Response = new VerifyTransactionResponse
                {
                    Message = verifyTransactionRandomProperties.Message,
                    Status = verifyTransactionRandomProperties.Status,
                    Data = new VerifyTransactionResponse.VerifyTransactionDataModel
                    {
                        Id = verifyTransactionRandomProperties.Data.Id,
                        TxRef = verifyTransactionRandomProperties.Data.TxRef,
                        FlwRef = verifyTransactionRandomProperties.Data.FlwRef,
                        Amount = verifyTransactionRandomProperties.Data.Amount,
                        Currency = verifyTransactionRandomProperties.Data.Currency,
                        ChargedAmount = verifyTransactionRandomProperties.Data.ChargedAmount,
                        Status = verifyTransactionRandomProperties.Data.Status,
                        PaymentType = verifyTransactionRandomProperties.Data.PaymentType,
                        CreatedAt = verifyTransactionRandomProperties.Data.CreatedAt,
                        Card = null,
                        Customer = null
                    }
                }
            };

            this.flutterWaveBrokerMock.Setup(broker =>
                broker.PostVerifyTransactionAsync(inputTransactionReference))
                    .ReturnsAsync(randomExternalVerifyTransactionResponse);

            // when
            VerifyTransaction actualVerifyTransaction =
                await this.transactionsService.PostVerifyTransactionAsync(inputTransactionReference);

            // then
            actualVerifyTransaction.Should().BeEquivalentTo(expectedVerifyTransaction);

            this.flutterWaveBrokerMock.Verify(broker =>
                broker.PostVerifyTransactionAsync(inputTransactionReference),
                    Times.Once);

            this.flutterWaveBrokerMock.VerifyNoOtherCalls();
        }
    }
}
