using FluentAssertions;
using FlutterWave.Core.Models.Services.Foundations.ExternalFlutterWave.ExternalVirtualAccount;
using FlutterWave.Core.Models.Services.Foundations.FlutterWave.VirtualAccounts;
using Force.DeepCloner;
using Moq;

namespace FlutterWave.Core.Tests.Unit.Services.Foundations.VirtualAccounts
{
    public partial class VirtualAccountsServiceTests
    {
        [Fact]
        public async Task ShouldPostCreateGhsVirtualAccountWithoutBvnAsync()
        {
            // given
            dynamic randomVirtualAccountProperties =
                CreateRandomVirtualAccountProperties();

            var inputCreateVirtualAccounts = new CreateVirtualAccounts
            {
                Request = new CreateVirtualAccountRequest
                {
                    Bvn = null,
                    Currency = "GHS",
                    Email = GetRandomString(),
                    FirstName = GetRandomString(),
                    IsPermanent = true,
                    LastName = GetRandomString(),
                    Narration = GetRandomString(),
                    PhoneNumber = GetRandomString(),
                    TxRef = GetRandomString()
                }
            };

            CreateVirtualAccountRequest inputRequest = inputCreateVirtualAccounts.Request;

            var expectedExternalCreateVirtualAccountRequest = new ExternalCreateVirtualAccountRequest
            {
                Bvn = null,
                Currency = "GHS",
                Email = inputRequest.Email,
                FirstName = inputRequest.FirstName,
                IsPermanent = inputRequest.IsPermanent,
                LastName = inputRequest.LastName,
                Narration = inputRequest.Narration,
                PhoneNumber = inputRequest.PhoneNumber,
                TxRef = inputRequest.TxRef
            };

            var returnedExternalCreateVirtualAccountResponse = new ExternalCreateVirtualAccountResponse
            {
                Data = new ExternalCreateVirtualAccountResponse.ExternalCreateVirtualAccountDataModel
                {
                    AccountNumber = randomVirtualAccountProperties.Data.AccountNumber,
                    Amount = randomVirtualAccountProperties.Data.Amount,
                    BankName = randomVirtualAccountProperties.Data.BankName,
                    OrderRef = randomVirtualAccountProperties.Data.OrderRef,
                    ResponseCode = randomVirtualAccountProperties.Data.ResponseCode,
                    ResponseMessage = randomVirtualAccountProperties.Data.ResponseMessage
                },
                Message = randomVirtualAccountProperties.Message,
                Status = randomVirtualAccountProperties.Status
            };

            CreateVirtualAccounts expectedCreateVirtualAccounts = inputCreateVirtualAccounts.DeepClone();

            expectedCreateVirtualAccounts.Response = new CreateVirtualAccountResponse
            {
                Data = new CreateVirtualAccountResponse.CreateVirtualAccountDataModel
                {
                    AccountNumber = randomVirtualAccountProperties.Data.AccountNumber,
                    Amount = randomVirtualAccountProperties.Data.Amount,
                    BankName = randomVirtualAccountProperties.Data.BankName,
                    OrderRef = randomVirtualAccountProperties.Data.OrderRef,
                    ResponseCode = randomVirtualAccountProperties.Data.ResponseCode,
                    ResponseMessage = randomVirtualAccountProperties.Data.ResponseMessage
                },
                Message = randomVirtualAccountProperties.Message,
                Status = randomVirtualAccountProperties.Status
            };

            this.flutterWaveBrokerMock.Setup(broker =>
                broker.PostCreateVirtualAccountRequestAsync(It.Is(
                    SameExternalCreateVirtualAccountRRequestAs(expectedExternalCreateVirtualAccountRequest))))
                        .ReturnsAsync(returnedExternalCreateVirtualAccountResponse);

            // when
            CreateVirtualAccounts actualCreateVirtualAccounts =
                await this.virtualAccountsService.PostCreateVirtualAccountRequestAsync(inputCreateVirtualAccounts);

            // then
            actualCreateVirtualAccounts.Should().BeEquivalentTo(expectedCreateVirtualAccounts);

            this.flutterWaveBrokerMock.Verify(broker =>
                broker.PostCreateVirtualAccountRequestAsync(It.Is(
                    SameExternalCreateVirtualAccountRRequestAs(expectedExternalCreateVirtualAccountRequest))),
                        Times.Once);

            this.flutterWaveBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}
