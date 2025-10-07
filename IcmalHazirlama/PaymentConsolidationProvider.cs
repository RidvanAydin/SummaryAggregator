using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationProvider
    {
        private static volatile PaymentConsolidationProvider instance;
        private static volatile PaymentConsolidationDALC dalc;
        private static object syncRoot = new object();

        public PaymentConsolidationProvider()
        {
            dalc = new PaymentConsolidationDALC();
        }

        public static PaymentConsolidationProvider GetInstance()
        {
            if (instance == null)
                lock (syncRoot)
                    if (instance == null)
                        instance = new PaymentConsolidationProvider();
            return instance;
        }

        public PaymentConsolidation GetPaymentConsolidation(int paymentConsolidationId)
        {
            return dalc.GetPaymentConsolidation(paymentConsolidationId);
        }

        public List<PaymentConsolidation> SearchPaymentConsolidation(DateTime? periodBeginDate, DateTime? periodEndDate, PaymentConsolidationAccountingStatus? accountingStatusId)
        {
            return dalc.SearchPaymentConsolidation(periodBeginDate, periodEndDate, accountingStatusId);
        }
        public List<PaymentConsolidation> SearchPaymentConsolidationForAxapta(DateTime? periodBeginDate, DateTime? periodEndDate)
        {
            return dalc.SearchPaymentConsolidationForAxapta(periodBeginDate, periodEndDate);
        }

        public int InsertPaymentConsolidation(PaymentConsolidation paymentConsolidation)
        {
            paymentConsolidation = dalc.InsertPaymentConsolidation(paymentConsolidation);
            if (paymentConsolidation.PaymentConsolidationId <= 0)
                return -1;
            return paymentConsolidation.PaymentConsolidationId;
        }

        public bool UpdatePaymentConsolidation(PaymentConsolidation paymentConsolidation)
        {
            return dalc.UpdatePaymentConsolidation(paymentConsolidation);
        }

        public bool ApprovePaymentConsolidation(int paymentConsolidationId)
        {
            return dalc.ApprovePaymentConsolidation(paymentConsolidationId);
        }

        public bool UpdatePaymentConsolidationAccountingStatusToNeedRecalculate(DateTime periodEndDate)
        {
            return dalc.UpdatePaymentConsolidationAccountingStatusToNeedRecalculate(periodEndDate);
        }

        public bool UpdatePaymentConsolidationOutputXML(int paymentConsolidationId, string outputXML)
        {
            return dalc.UpdatePaymentConsolidationOutputXML(paymentConsolidationId, outputXML);
        }

        public string GetPaymentConsolidationOutputXML(int paymentConsolidationId)
        {
            return dalc.GetPaymentConsolidationOutputXML(paymentConsolidationId);
        }
    }
}
