using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Pluggy.SDK.Utils;

namespace Pluggy.SDK.Model
{
    /// <summary>A foreign exchange operation. Amendments are not applied to it: apart from <see cref="OutstandingBalance"/> and <see cref="DueDate"/>, it keeps the values it was contracted with, and later changes appear only in <see cref="Events"/>.</summary>
    public class ExchangeOperation
    {
        /// <summary>Primary identifier</summary>
        [JsonProperty("id")]
        public Guid Id { get; set; }

        /// <summary>Identifier of the item linked to the operation</summary>
        [JsonProperty("itemId")]
        public Guid ItemId { get; set; }

        /// <summary>Identifier of the operation at the institution</summary>
        [JsonProperty("providerId")]
        public string ProviderId { get; set; }

        /// <summary>Registration number of the operation at the Central Bank of Brazil. Null when it has none yet.</summary>
        [JsonProperty("operationNumber")]
        public string OperationNumber { get; set; }

        /// <summary>Type of operation: the value the institution reports</summary>
        [JsonProperty("type")]
        public ExchangeOperationType Type { get; set; }

        /// <summary>When the operation was contracted</summary>
        [JsonProperty("operationDate")]
        public DateTime OperationDate { get; set; }

        /// <summary>Due date of the operation</summary>
        [JsonProperty("dueDate")]
        public DateTime DueDate { get; set; }

        /// <summary>Institution authorized to carry out the operation</summary>
        [JsonProperty("institution")]
        public ExchangeOperationInstitution Institution { get; set; }

        /// <summary>Intermediary institution of the operation, or null</summary>
        [JsonProperty("intermediary")]
        public ExchangeOperationInstitution Intermediary { get; set; }

        /// <summary>Exchange rate, in BRL per unit of foreign currency</summary>
        [JsonProperty("exchangeRate")]
        public ExchangeOperationMoney ExchangeRate { get; set; }

        /// <summary>Value of the operation in BRL</summary>
        [JsonProperty("localAmount")]
        public ExchangeOperationMoney LocalAmount { get; set; }

        /// <summary>Value of the operation in the foreign currency</summary>
        [JsonProperty("foreignAmount")]
        public ExchangeOperationMoney ForeignAmount { get; set; }

        /// <summary>Outstanding balance of the operation, or null</summary>
        [JsonProperty("outstandingBalance")]
        public ExchangeOperationMoney OutstandingBalance { get; set; }

        /// <summary>Total effective rate (VET): cost in BRL per unit of foreign currency, including fees and taxes. It is not a total amount.</summary>
        [JsonProperty("totalEffectiveRate")]
        public ExchangeOperationMoney TotalEffectiveRate { get; set; }

        /// <summary>Share of the local currency advanced, as a fraction: 1 is 100%</summary>
        [JsonProperty("advanceRate")]
        public double? AdvanceRate { get; set; }

        /// <summary>How the foreign currency is delivered</summary>
        [JsonProperty("foreignCurrencyDelivery")]
        public ExchangeOperationForeignCurrencyDelivery ForeignCurrencyDelivery { get; set; }

        /// <summary>5 digit code of the nature of the operation, as reported by the institution</summary>
        [JsonProperty("categoryCode")]
        public string CategoryCode { get; set; }

        /// <summary>Events of the operation, oldest first. Null when they were never collected, empty when the institution has none.</summary>
        [JsonProperty("events")]
        public IList<ExchangeOperationEvent> Events { get; set; }

        /// <summary>When the operation was first stored</summary>
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>When the operation was last stored</summary>
        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>Something that happened to an exchange operation. It carries only the values the institution reported for it: everything but the sequence number, type and date can be null.</summary>
    public class ExchangeOperationEvent
    {
        /// <summary>Sequence number of the event, assigned by the Central Bank of Brazil</summary>
        [JsonProperty("sequenceNumber")]
        public string SequenceNumber { get; set; }

        /// <summary>Kind of event</summary>
        [JsonProperty("type")]
        public ExchangeOperationEventType Type { get; set; }

        /// <summary>When the event happened</summary>
        [JsonProperty("date")]
        public DateTime Date { get; set; }

        /// <summary>Due date of the operation</summary>
        [JsonProperty("dueDate")]
        public DateTime? DueDate { get; set; }

        /// <summary>Exchange rate, in BRL per unit of foreign currency</summary>
        [JsonProperty("exchangeRate")]
        public ExchangeOperationMoney ExchangeRate { get; set; }

        /// <summary>Value of the operation in BRL</summary>
        [JsonProperty("localAmount")]
        public ExchangeOperationMoney LocalAmount { get; set; }

        /// <summary>Value of the operation in the foreign currency</summary>
        [JsonProperty("foreignAmount")]
        public ExchangeOperationMoney ForeignAmount { get; set; }

        /// <summary>Outstanding balance of the operation</summary>
        [JsonProperty("outstandingBalance")]
        public ExchangeOperationMoney OutstandingBalance { get; set; }

        /// <summary>Total effective rate (VET): cost in BRL per unit of foreign currency, including fees and taxes. It is not a total amount.</summary>
        [JsonProperty("totalEffectiveRate")]
        public ExchangeOperationMoney TotalEffectiveRate { get; set; }

        /// <summary>Share of the local currency advanced, as a fraction: 1 is 100%</summary>
        [JsonProperty("advanceRate")]
        public double? AdvanceRate { get; set; }

        /// <summary>How the foreign currency is delivered</summary>
        [JsonProperty("foreignCurrencyDelivery")]
        public ExchangeOperationForeignCurrencyDelivery? ForeignCurrencyDelivery { get; set; }

        /// <summary>5 digit code of the nature of the operation, as reported by the institution</summary>
        [JsonProperty("categoryCode")]
        public string CategoryCode { get; set; }

        /// <summary>Party abroad in the event</summary>
        [JsonProperty("foreignParty")]
        public ExchangeOperationForeignParty ForeignParty { get; set; }
    }

    /// <summary>An amount and its currency</summary>
    public class ExchangeOperationMoney
    {
        /// <summary>Amount</summary>
        [JsonProperty("amount")]
        public double Amount { get; set; }

        /// <summary>ISO 4217 currency code</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
    }

    /// <summary>A financial institution</summary>
    public class ExchangeOperationInstitution
    {
        /// <summary>CNPJ, as reported by the institution. It can be alphanumeric.</summary>
        [JsonProperty("cnpj")]
        public string Cnpj { get; set; }

        /// <summary>Name of the institution</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Party abroad in an exchange operation event</summary>
    public class ExchangeOperationForeignParty
    {
        /// <summary>Name of the party</summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>Country of the party</summary>
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        /// <summary>Code of the relationship between the client and the party</summary>
        [JsonProperty("relationshipCode")]
        public string RelationshipCode { get; set; }
    }

    /// <summary>Type of an exchange operation</summary>
    [JsonConverter(typeof(TolerantEnumConverter), "UNKNOWN")]
    public enum ExchangeOperationType
    {
        /// <summary>Reported as a purchase of foreign currency</summary>
        BUY,

        /// <summary>Reported as a sale of foreign currency</summary>
        SELL,

        /// <summary>A value this SDK version does not know</summary>
        UNKNOWN,
    }

    /// <summary>Kind of exchange operation event</summary>
    [JsonConverter(typeof(TolerantEnumConverter), "OTHER")]
    public enum ExchangeOperationEventType
    {
        /// <summary>The operation was contracted</summary>
        CONTRACTING,

        /// <summary>The terms of the operation were changed</summary>
        AMENDMENT,

        /// <summary>The operation was cancelled</summary>
        CANCELLATION,

        /// <summary>The operation was settled, in full or in part</summary>
        SETTLEMENT,

        /// <summary>The operation was written off</summary>
        WRITE_OFF,

        /// <summary>A write-off was reversed</summary>
        WRITE_OFF_REVERSAL,

        /// <summary>The operation was annulled</summary>
        ANNULMENT,

        /// <summary>A value not covered by the ones above</summary>
        OTHER,
    }

    /// <summary>How the foreign currency is delivered</summary>
    [JsonConverter(typeof(TolerantEnumConverter), "OTHER")]
    public enum ExchangeOperationForeignCurrencyDelivery
    {
        /// <summary>Foreign currency deposit account in Brazil</summary>
        DOMESTIC_FOREIGN_CURRENCY_ACCOUNT,

        /// <summary>Exporter's deposit or payment account at an institution abroad</summary>
        EXPORTER_ACCOUNT_OR_PAYMENT_ABROAD,

        /// <summary>Cash or traveller's cheques</summary>
        CASH_OR_TRAVELLERS_CHEQUES,

        /// <summary>Prepaid card</summary>
        PREPAID_CARD,

        /// <summary>Wire transfer</summary>
        WIRE_TRANSFER,

        /// <summary>No movement of funds</summary>
        NO_MOVEMENT,

        /// <summary>The institution's generic "others" option</summary>
        OTHERS,

        /// <summary>Sight letter of credit</summary>
        SIGHT_LETTER_OF_CREDIT,

        /// <summary>Term letter of credit</summary>
        TERM_LETTER_OF_CREDIT,

        /// <summary>Deposit account</summary>
        DEPOSIT_ACCOUNT,

        /// <summary>Cheque</summary>
        CHEQUE,

        /// <summary>Securities</summary>
        SECURITIES,

        /// <summary>Symbolic operation</summary>
        SYMBOLIC,

        /// <summary>Exporter's deposit account held abroad</summary>
        EXPORTER_ACCOUNT_HELD_ABROAD,

        /// <summary>Reciprocal payments and credits agreement</summary>
        RECIPROCAL_PAYMENTS_AGREEMENT,

        /// <summary>A value not covered by the ones above</summary>
        OTHER,
    }
}
