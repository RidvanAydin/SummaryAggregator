using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationHistoryProvider
    {
        private static volatile PaymentConsolidationHistoryProvider instance;
        private static volatile PaymentConsolidationHistoryDALC dalc;
        private static object syncRoot = new object();

        public PaymentConsolidationHistoryProvider()
        {
            dalc = new PaymentConsolidationHistoryDALC();
        }

        public static PaymentConsolidationHistoryProvider GetInstance()
        {
            if (instance == null)
                lock (syncRoot)
                    if (instance == null)
                        instance = new PaymentConsolidationHistoryProvider();
            return instance;
        }

        public PaymentConsolidationHistory GetPaymentConsolidationHistory(int paymentConsolidationId, byte historyVersionId)
        {
            return dalc.GetPaymentConsolidationHistory(paymentConsolidationId, historyVersionId);
        }

        public bool InsertPaymentConsolidationHistory(PaymentConsolidationHistory paymentConsolidationHistory)
        {
            return dalc.InsertPaymentConsolidationHistory(paymentConsolidationHistory);
        }

        internal bool UpdatePaymentConsolidationHistoryOutputXML(int paymentConsolidationId, byte historyVersionId, string outputXML)
        {
            return dalc.UpdatePaymentConsolidationHistoryOutputXML(paymentConsolidationId, historyVersionId, outputXML);
        }

        internal string GetPaymentConsolidationHistoryOutputXML(int paymentConsolidationId, byte historyVersionId)
        {
            return dalc.GetPaymentConsolidationHistoryOutputXML(paymentConsolidationId, historyVersionId);
        }
    }

    public class PaymentConsolidationHistoryDALC : EntityBaseDataAccess<PaymentConsolidationHistory>
    {
        public PaymentConsolidationHistoryDALC() : base("eCommercev2") { }
        protected override PaymentConsolidationHistory GetItemFromReader(IDataReader dataReader)
        {
            PaymentConsolidationHistory temp = new PaymentConsolidationHistory();
            temp.PaymentConsolidationId = dataReader.GetInt32("PaymentConsolidationId", -1);
            temp.PreviousPeriodPaymentConsolidationId = dataReader.GetInt32("PreviousPeriodPaymentConsolidationId", -1);
            temp.PeriodBeginDate = dataReader.GetDateTime("PeriodBeginDate");
            temp.PeriodEndDate = dataReader.GetDateTime("PeriodEndDate");
            temp.CreateDate = dataReader.GetDateTime("CreateDate");
            temp.ApprovalDate = dataReader.GetDateTime("ApprovalDate"); //nullable 
            temp.AccountingStatus = (PaymentConsolidationAccountingStatus)dataReader.GetByte("AccountingStatusId", 0);
            temp.OperatorId = dataReader.GetInt32("OperatorId", -1);
            temp.HistoryVersionId = dataReader.GetByte("HistoryVersionId", 0);
            temp.HistoryDate = dataReader.GetDateTime("HistoryDate");
            temp.TransactionCurrencyId = dataReader.GetByte("TransactionCurrencyId", 0);
            temp.TransactionSegment = dataReader.GetString("TransactionSegment");
            return temp;
        }

        internal List<PaymentConsolidationHistory> GetPaymentConsolidationHistoryList(int paymentConsolidationId)
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidationHistory_Get_ByPaymentConsolidationId",
                paymentConsolidationId);
        }

        internal PaymentConsolidationHistory GetPaymentConsolidationHistory(int paymentConsolidationId, byte historyVersionId)
        {
            return base.GetEntity("PaymentService.usp_PaymentConsolidationHistory_Get_ByPaymentConsolidationIdAndHistoryVersionId",
                paymentConsolidationId, historyVersionId);
        }

        internal bool InsertPaymentConsolidationHistory(PaymentConsolidationHistory paymentConsolidationHistory)
        {
            return base.ExecuteNonQuery("PaymentService.usp_PaymentConsolidationHistory_Insert",
                paymentConsolidationHistory.PaymentConsolidationId,
                paymentConsolidationHistory.PreviousPeriodPaymentConsolidationId,
                paymentConsolidationHistory.PeriodBeginDate,
                paymentConsolidationHistory.PeriodEndDate,
                paymentConsolidationHistory.CreateDate,
                paymentConsolidationHistory.ApprovalDate,
                paymentConsolidationHistory.AccountingStatus,
                paymentConsolidationHistory.OperatorId,
                paymentConsolidationHistory.HistoryVersionId,
                paymentConsolidationHistory.HistoryDate,
                paymentConsolidationHistory.TransactionCurrencyId,
                paymentConsolidationHistory.TransactionSegment) > 0;
        }

        internal bool UpdatePaymentConsolidationHistoryOutputXML(int paymentConsolidationId, byte historyVersionId, string outputXML)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidationHistory_UpdateOutputXML",
                paymentConsolidationId, historyVersionId, outputXML) > 0;
        }

        internal string GetPaymentConsolidationHistoryOutputXML(int paymentConsolidationId, byte historyVersionId)
        {
            return ExecuteScalar("PaymentService.usp_PaymentConsolidationHistory_GetOutputXML", paymentConsolidationId).ToString();
        }
    }
}
