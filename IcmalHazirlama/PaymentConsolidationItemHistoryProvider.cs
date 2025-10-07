using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationItemHistoryProvider
    {
        private static volatile PaymentConsolidationItemHistoryProvider instance;
        private static volatile PaymentConsolidationItemHistoryDALC dalc;
        private static object syncRoot = new object();

        public PaymentConsolidationItemHistoryProvider()
        {
            dalc = new PaymentConsolidationItemHistoryDALC();
        }

        public static PaymentConsolidationItemHistoryProvider GetInstance()
        {
            if (instance == null)
                lock (syncRoot)
                    if (instance == null)
                        instance = new PaymentConsolidationItemHistoryProvider();
            return instance;
        }

        public PaymentConsolidationItemHistory GetPaymentConsolidationItemHistory(int paymentConsolidationItemId)
        {
            return dalc.GetPaymentConsolidationItemHistory(paymentConsolidationItemId);
        }

        public List<PaymentConsolidationItemHistory> GetPaymentConsolidationItemHistoryListByPaymentConsolidationIdAndHistoryVersionId(int paymentConsolidationItemId, byte historyVersionId)
        {
            return dalc.GetPaymentConsolidationItemHistoryListByPaymentConsolidationIdAndHistoryVersionId(paymentConsolidationItemId, historyVersionId);
        }

        public bool InsertPaymentConsolidationItemHistory(PaymentConsolidationItemHistory paymentConsolidationItemHistory)
        {
            return dalc.InsertPaymentConsolidationItemHistory(paymentConsolidationItemHistory);
        }
    }

    public class PaymentConsolidationItemHistoryDALC : EntityBaseDataAccess<PaymentConsolidationItemHistory>
    {
        public PaymentConsolidationItemHistoryDALC() : base("eCommercev2") { }
        protected override PaymentConsolidationItemHistory GetItemFromReader(IDataReader dataReader)
        {
            PaymentConsolidationItemHistory temp = new PaymentConsolidationItemHistory();
            temp.PaymentConsolidationItemId = dataReader.GetInt32("PaymentConsolidationItemId", -1);
            temp.PaymentConsolidationId = dataReader.GetInt32("PaymentConsolidationId", -1);
            temp.PaymentConsolidationItemDefinitionId = dataReader.GetInt32("PaymentConsolidationItemDefinitionId", 0);
            temp.Amount = dataReader.GetDecimal("Amount");
            temp.IsOverridenByUser = dataReader.GetBoolean("IsOverridenByUser");
            temp.ComputedAmount = dataReader.GetDecimal("ComputedAmount");
            temp.HistoryVersionId = dataReader.GetByte("HistoryVersionId", 0);
            return temp;
        }

        internal PaymentConsolidationItemHistory GetPaymentConsolidationItemHistory(int paymentConsolidationItemId)
        {
            return base.GetEntity("PaymentService.usp_PaymentConsolidationItemHistory_Get_ByPaymentConsolidationItemId", paymentConsolidationItemId);
        }

        internal List<PaymentConsolidationItemHistory> GetPaymentConsolidationItemHistoryListByPaymentConsolidationIdAndHistoryVersionId(int paymentConsolidationId, byte historyVersionId)
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidationItemHistory_Get_ByPaymentConsolidationIdAndHistoryVersionId", paymentConsolidationId, historyVersionId);
        }

        internal bool InsertPaymentConsolidationItemHistory(PaymentConsolidationItemHistory paymentConsolidationItemHistory)
        {
            return base.ExecuteNonQuery("PaymentService.usp_PaymentConsolidationItemHistory_Insert",
                paymentConsolidationItemHistory.PaymentConsolidationItemId,
                paymentConsolidationItemHistory.PaymentConsolidationId,
                paymentConsolidationItemHistory.PaymentConsolidationItemDefinitionId,
                paymentConsolidationItemHistory.Amount,
                paymentConsolidationItemHistory.IsOverridenByUser,
                paymentConsolidationItemHistory.ComputedAmount,
                paymentConsolidationItemHistory.HistoryVersionId) > 0;
        }
    }
}
