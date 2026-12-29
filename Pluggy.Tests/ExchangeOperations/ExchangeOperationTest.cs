using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Pluggy.SDK;
using Pluggy.SDK.Model;
using Pluggy.Tests.Transactions;

namespace Pluggy.Tests.ExchangeOperations
{
    [TestFixture]
    public class ExchangeOperationTest
    {
        private const string ITEM_ID = "a5c763cb-0952-457b-9936-630f79c5b016";
        private const string OPERATION_ID = "0b0c2c5e-5a0c-4b7e-9a63-0d4e8a1c2f11";
        private const string AUTH_RESPONSE = @"{""apiKey"":""test-api-key""}";

        // Example of the published OpenAPI spec
        private const string OPERATION = @"{
  ""id"": ""0b0c2c5e-5a0c-4b7e-9a63-0d4e8a1c2f11"",
  ""itemId"": ""a5c763cb-0952-457b-9936-630f79c5b016"",
  ""providerId"": ""92792126019929240"",
  ""operationNumber"": ""393874649456"",
  ""type"": ""BUY"",
  ""operationDate"": ""2026-03-07T08:30:00.000Z"",
  ""dueDate"": ""2026-09-07"",
  ""institution"": {
    ""cnpj"": ""12345678000195"",
    ""name"": ""Banco Exemplo""
  },
  ""intermediary"": null,
  ""exchangeRate"": {
    ""amount"": 5.1234,
    ""currencyCode"": ""BRL""
  },
  ""localAmount"": {
    ""amount"": 51234,
    ""currencyCode"": ""BRL""
  },
  ""foreignAmount"": {
    ""amount"": 10000,
    ""currencyCode"": ""USD""
  },
  ""outstandingBalance"": {
    ""amount"": 4000,
    ""currencyCode"": ""USD""
  },
  ""totalEffectiveRate"": null,
  ""advanceRate"": 1,
  ""foreignCurrencyDelivery"": ""WIRE_TRANSFER"",
  ""categoryCode"": ""90302"",
  ""events"": [
    {
      ""sequenceNumber"": ""000000000001"",
      ""type"": ""SETTLEMENT"",
      ""date"": ""2026-06-07T08:30:00.000Z"",
      ""dueDate"": null,
      ""exchangeRate"": null,
      ""localAmount"": null,
      ""foreignAmount"": {
        ""amount"": 6000,
        ""currencyCode"": ""USD""
      },
      ""outstandingBalance"": null,
      ""totalEffectiveRate"": null,
      ""advanceRate"": null,
      ""foreignCurrencyDelivery"": null,
      ""categoryCode"": null,
      ""foreignParty"": {
        ""name"": ""ACME Corp"",
        ""countryCode"": ""US"",
        ""relationshipCode"": ""50""
      }
    }
  ],
  ""createdAt"": ""2026-12-28T12:00:00.000Z"",
  ""updatedAt"": ""2026-12-28T12:00:00.000Z""
}";

        private static PluggyAPI CreateClient(MockHttpMessageHandler handler)
        {
            return new PluggyAPI("client-id", "client-secret", new HttpClient(handler), "https://api.pluggy.ai/");
        }

        private static string Page(string next)
        {
            return JsonConvert.SerializeObject(new { results = new[] { JObject.Parse(OPERATION) }, next });
        }

        [Test]
        public async Task FetchExchangeOperation_ParsesValuesAndNulls()
        {
            var handler = new MockHttpMessageHandler(AUTH_RESPONSE, OPERATION);

            var operation = await CreateClient(handler).FetchExchangeOperation(Guid.Parse(OPERATION_ID));

            Assert.AreEqual("/exchange-operations/" + OPERATION_ID, handler.RequestUris[1].PathAndQuery);
            Assert.AreEqual(ExchangeOperationType.BUY, operation.Type);
            Assert.AreEqual(new DateTime(2026, 9, 7), operation.DueDate);
            Assert.AreEqual(5.1234, operation.ExchangeRate.Amount);
            Assert.AreEqual("USD", operation.OutstandingBalance.CurrencyCode);
            Assert.AreEqual(ExchangeOperationForeignCurrencyDelivery.WIRE_TRANSFER, operation.ForeignCurrencyDelivery);
            Assert.IsNull(operation.Intermediary);
            Assert.IsNull(operation.TotalEffectiveRate);

            var settlement = operation.Events[0];
            Assert.AreEqual(ExchangeOperationEventType.SETTLEMENT, settlement.Type);
            Assert.AreEqual(6000, settlement.ForeignAmount.Amount);
            Assert.AreEqual("US", settlement.ForeignParty.CountryCode);
            Assert.IsNull(settlement.DueDate);
            Assert.IsNull(settlement.ExchangeRate);
            Assert.IsNull(settlement.AdvanceRate);
            Assert.IsNull(settlement.ForeignCurrencyDelivery);
        }

        [Test]
        public async Task FetchExchangeOperation_NullFieldsAndUnknownValues_DoNotBreakParsing()
        {
            var json = JObject.Parse(OPERATION);
            json["operationNumber"] = null;
            json["outstandingBalance"] = null;
            json["advanceRate"] = null;
            json["events"] = null;
            json["type"] = "NEW_TYPE";
            json["foreignCurrencyDelivery"] = "NEW_DELIVERY";
            var handler = new MockHttpMessageHandler(AUTH_RESPONSE, json.ToString());

            var operation = await CreateClient(handler).FetchExchangeOperation(Guid.Parse(OPERATION_ID));

            Assert.IsNull(operation.OperationNumber);
            Assert.IsNull(operation.OutstandingBalance);
            Assert.IsNull(operation.AdvanceRate);
            Assert.IsNull(operation.Events);
            Assert.AreEqual(ExchangeOperationType.UNKNOWN, operation.Type);
            Assert.AreEqual(ExchangeOperationForeignCurrencyDelivery.OTHER, operation.ForeignCurrencyDelivery);
        }

        [Test]
        public async Task FetchExchangeOperations_RequestsItemAndCursor()
        {
            var handler = new MockHttpMessageHandler(AUTH_RESPONSE, Page(null), Page(null));
            var client = CreateClient(handler);

            var page = await client.FetchExchangeOperations(Guid.Parse(ITEM_ID));
            await client.FetchExchangeOperations(Guid.Parse(ITEM_ID), "abc==");

            Assert.AreEqual(Guid.Parse(OPERATION_ID), page.Results[0].Id);
            Assert.IsNull(page.Next);
            Assert.AreEqual("/exchange-operations?itemId=" + ITEM_ID, handler.RequestUris[1].PathAndQuery);
            Assert.AreEqual("/exchange-operations?itemId=" + ITEM_ID + "&after=abc%3D%3D", handler.RequestUris[2].PathAndQuery);
        }

        [Test]
        public async Task FetchAllExchangeOperations_FollowsNext()
        {
            var next = "?itemId=" + ITEM_ID + "&after=abc%3D%3D";
            var handler = new MockHttpMessageHandler(AUTH_RESPONSE, Page(next), Page(null));

            var operations = await CreateClient(handler).FetchAllExchangeOperations(Guid.Parse(ITEM_ID));

            Assert.AreEqual(2, operations.Count);
            Assert.AreEqual(3, handler.RequestUris.Count); // auth + 2 pages
            Assert.AreEqual("/exchange-operations" + next, handler.RequestUris[2].PathAndQuery);
        }
    }
}
