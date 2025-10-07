using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationItemDefinitionDALC : EntityBaseDataAccess<PaymentConsolidationItemDefinition>
    {
        public PaymentConsolidationItemDefinitionDALC() : base("eCommercev2") { }
        
        protected override PaymentConsolidationItemDefinition GetItemFromReader(IDataReader dataReader)
        {
            PaymentConsolidationItemDefinition temp = new PaymentConsolidationItemDefinition();
            temp.PaymentConsolidationItemDefinitionId = dataReader.GetInt32("PaymentConsolidationItemDefinitionId", 0);
            temp.DisplayOrder = dataReader.GetString("DisplayOrder");
            temp.ItemDefinitionKeyword = dataReader.GetString("ItemDefinitionKeyword");
            temp.Description = dataReader.GetString("Description");
            temp.ParentId = dataReader.GetInt32("ParentId", 0);
            temp.Visible = dataReader.GetBoolean("Visible");
            temp.Readonly = dataReader.GetBoolean("Readonly");
            temp.ColoredRow = dataReader.GetBoolean("ColoredRow");
            temp.Formula = dataReader.GetString("Formula");
            temp.UseInXML = dataReader.GetBoolean("UseInXML");
            temp.LegacyBankCode = dataReader.GetNullableInt32("LegacyBankCode");
            temp.PaymentTypeId = dataReader.GetByte("PaymentTypeId", 0);
            temp.Sign = dataReader.GetNullableByte("Sign");
            temp.AccountingCode = dataReader.GetString("AccountingCode");
            temp.ParentAccountingCode = dataReader.GetString("ParentAccountingCode");
            temp.Direction = dataReader.GetString("Direction");
            temp.Round = dataReader.GetByte("Round", 0);
            temp.CurrencySymbol = dataReader.GetString("CurrencySymbol");
            temp.ItemDefinitionType = (ItemDefinitionTypeEnum)dataReader.GetByte("ItemDefinitionType", 0);
            temp.TransactionCurrencyId = dataReader.GetByte("TransactionCurrencyId", 0);
            temp.TransactionSegment = dataReader.GetString("TransactionSegment");
            temp.RCXRateReferance = dataReader.GetString("RCXRateReferance");
            temp.RCAmountReferance = dataReader.GetString("RCAmountReferance");
            temp.TCXRateReferance = dataReader.GetString("TCXRateReferance");
            temp.TCAmountReferance = dataReader.GetString("TCAmountReferance");
            temp.CurrTrans = dataReader.GetNullableByte("CurrTrans");
            temp.CurrSelTrans = dataReader.GetNullableByte("CurrSelTrans");
            return temp;
        }

        internal List<PaymentConsolidationItemDefinition> GetPaymentConsolidationItemDefinitionList()
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidationItemDefinition_Get");
        }

    }
}
