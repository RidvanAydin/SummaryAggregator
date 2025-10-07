using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationItemDefinitionProvider
    {
        private List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList;
        private static volatile PaymentConsolidationItemDefinitionProvider instance;
        private static volatile PaymentConsolidationItemDefinitionDALC dalc;
        private static object syncRoot = new object();

        public PaymentConsolidationItemDefinitionProvider()
        {
            dalc = new PaymentConsolidationItemDefinitionDALC();
        }

        public static PaymentConsolidationItemDefinitionProvider GetInstance()
        {
            if (instance == null)
                lock (syncRoot)
                    if (instance == null)
                        instance = new PaymentConsolidationItemDefinitionProvider();
            return instance;
        }

        private List<PaymentConsolidationItemDefinition> GetPaymentConsolidationItemDefinitionList()
        {
            if (paymentConsolidationItemDefinitionList != null)
                return paymentConsolidationItemDefinitionList;
            lock (syncRoot)
            {
                if (paymentConsolidationItemDefinitionList != null)
                    return paymentConsolidationItemDefinitionList;
                paymentConsolidationItemDefinitionList = dalc.GetPaymentConsolidationItemDefinitionList().OrderBy(each => each.DisplayOrder).ToList();
                return paymentConsolidationItemDefinitionList;
            }
        }

        public List<PaymentConsolidationItemDefinition> GetPaymentConsolidationItemDefinitionList(byte transactionCurrencyId, string transactionSegment)
        {
            return GetPaymentConsolidationItemDefinitionList().FindAll(e => e.TransactionCurrencyId == transactionCurrencyId && e.TransactionSegment == transactionSegment);
        }

        public PaymentConsolidationItemDefinition GetPaymentConsolidationItemDefinition(int paymentConsolidationItemDefinitionId)
        {
            return GetPaymentConsolidationItemDefinitionList().Find(each => each.PaymentConsolidationItemDefinitionId == paymentConsolidationItemDefinitionId);
        }
    }
}
