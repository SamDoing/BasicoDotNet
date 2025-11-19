using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Bernhoeft.GRT.Teste.IntegrationTests.Seedwork;
using FluentAssertions;
using Microsoft.OpenApi.Any;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Xunit;

namespace Bernhoeft.GRT.Teste.IntegrationTests.AvisosControllerTests
{
    public class CriarTests : HttpTestsBase
    {
        private readonly string _url = DefaultConfig.BaseUrl + "/api/v1/avisos";

        private async Task<T> GetById<T>(int id, T anonType) where T : class
        {
            var url = DefaultConfig.BaseUrl + $"/api/v1/avisos/{id}";

            var response = await _client.GetAsync(url);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, anonType);
            responseResult.Should().NotBeNull();

            return responseResult;
        }

        [Fact]
        public async Task Criar_ShouldReturnExpected()
        {
            #region Arrange
            var json = @"{""Titulo"": ""new Titulo"", ""Mensagem"": ""new""}";
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var expectedResultAfterCreate = new
            {
                Dados = new
                {
                    Titulo = "new Titulo",
                    Mensagem = "new",
                    Ativo = true
                }
            };
            #endregion

            #region Act/Assert
            var createResponse = await _client.PostAsync(_url, body);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            var createResult = await DeserializeHelper.DeserializeAnonAsync(createResponse, new { Dados = new { Id = 0 } });

            var responseAfter = await GetById(createResult.Dados.Id, expectedResultAfterCreate);
            responseAfter.Should().BeEquivalentTo(expectedResultAfterCreate);
            #endregion
        }

        [Theory]
        [InlineData("", "mm", "'Titulo' deve ser informado.")]
        [InlineData("tt", "", "'Mensagem' deve ser informado.")]
        public async Task Criar_ShouldReturnBadRequestWithMessageExpected(string titulo, string mensagem, string expectedMessage)
        {
            #region Arrange
            var json = $@"{{""Titulo"": ""{titulo}"", ""Mensagem"": ""{mensagem}""}}";
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var expectedResult = new
            {
                Mensagens = new[] {
                    expectedMessage
                }
            };
            #endregion

            #region Act
            var response = await _client.PostAsync(_url, body);
            #endregion

            #region Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseResult = await DeserializeHelper.DeserializeAnonAsync(response, expectedResult);
            responseResult.Should().BeEquivalentTo(expectedResult);
            #endregion
        }
    }
}
