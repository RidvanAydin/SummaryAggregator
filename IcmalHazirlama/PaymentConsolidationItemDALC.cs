using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationItemDALC : EntityBaseDataAccess<PaymentConsolidationItem>
    {
        public PaymentConsolidationItemDALC() : base("eCommercev2") { }
        protected override PaymentConsolidationItem GetItemFromReader(IDataReader dataReader)
        {
            PaymentConsolidationItem temp = new PaymentConsolidationItem();
            temp.PaymentConsolidationItemId = dataReader.GetInt32("PaymentConsolidationItemId", -1);
            temp.PaymentConsolidationId = dataReader.GetInt32("PaymentConsolidationId", -1);
            temp.PaymentConsolidationItemDefinitionId = dataReader.GetInt32("PaymentConsolidationItemDefinitionId", 0);
            temp.Amount = dataReader.GetDecimal("Amount");
            temp.IsOverridenByUser = dataReader.GetBoolean("IsOverridenByUser");
            temp.ComputedAmount = dataReader.GetDecimal("ComputedAmount");
            return temp;
        }

        internal PaymentConsolidationItem GetPaymentConsolidationItem(int paymentConsolidationItemId)
        {
            return base.GetEntity("PaymentService.usp_PaymentConsolidationItem_Get_ByPaymentConsolidationItemId", paymentConsolidationItemId);
        }

        internal List<PaymentConsolidationItem> GetPaymentConsolidationItemListByPaymentConsolidationId(int paymentConsolidationId)
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidationItem_Get_ByPaymentConsolidationId", paymentConsolidationId);
        }

        internal PaymentConsolidationItem InsertPaymentConsolidationItem(PaymentConsolidationItem paymentConsolidationItem)
        {
            int id = base.InsertEntity("PaymentService.usp_PaymentConsolidationItem_Insert",
                paymentConsolidationItem.PaymentConsolidationId,
                paymentConsolidationItem.PaymentConsolidationItemDefinitionId,
                paymentConsolidationItem.Amount,
                paymentConsolidationItem.IsOverridenByUser,
                paymentConsolidationItem.ComputedAmount);
            paymentConsolidationItem.PaymentConsolidationItemId = id;
            return paymentConsolidationItem;
        }

        internal bool UpdatePaymentConsolidationItem(PaymentConsolidationItem paymentConsolidationItem)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidationItem_Update",
                paymentConsolidationItem.PaymentConsolidationItemId,
                paymentConsolidationItem.PaymentConsolidationId,
                paymentConsolidationItem.PaymentConsolidationItemDefinitionId,
                paymentConsolidationItem.Amount,
                paymentConsolidationItem.IsOverridenByUser,
                paymentConsolidationItem.ComputedAmount) > 0;
        }

    }

    //public class PaymentConsolidationItem
    //{

    //    public int PaymentConsolidationItemId { get; set; }

    //    public int PaymentConsolidationId { get; set; }

    //    public int PaymentConsolidationItemDefinitionId { get; set; }

    //    public decimal Amount { get; set; }

    //    public bool IsOverridenByUser { get; set; }

    //    public decimal? ComputedAmount { get; set; }


    //    public PaymentConsolidationItemForeignCurrencySummary ForeignCurrencySummary { get; set; }
    //}

    //public class PaymentConsolidationItemForeignCurrencySummary
    //{

    //    public byte CurrTrans { get; set; }

    //    public byte CurrSelTrans { get; set; }

    //    public decimal RCXRate { get; set; }

    //    public decimal RCAmount { get; set; }

    //    public decimal TCXRate { get; set; }

    //    public decimal TCAmount { get; set; }
    //}
}
