using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationDALC : EntityBaseDataAccess<PaymentConsolidation>
    {
        public PaymentConsolidationDALC() : base("eCommercev2") { }
        protected override PaymentConsolidation GetItemFromReader(IDataReader dataReader)
        {
            PaymentConsolidation temp = new PaymentConsolidation();
            temp.PaymentConsolidationId = dataReader.GetInt32("PaymentConsolidationId", -1);
            temp.PreviousPeriodPaymentConsolidationId = dataReader.GetInt32("PreviousPeriodPaymentConsolidationId", -1);
            temp.PeriodBeginDate = dataReader.GetDateTime("PeriodBeginDate");
            temp.PeriodEndDate = dataReader.GetDateTime("PeriodEndDate");
            temp.CreateDate = dataReader.GetDateTime("CreateDate");
            temp.ApprovalDate = dataReader.GetNullableDateTime("ApprovalDate");
            temp.AccountingStatus = (PaymentConsolidationAccountingStatus)dataReader.GetByte("AccountingStatusId", 0);
            temp.OperatorId = dataReader.GetInt32("OperatorId", -1);
            temp.CurrentVersionId = dataReader.GetByte("CurrentVersionId", 0);
            temp.TransactionCurrencyId = dataReader.GetByte("TransactionCurrencyId", 0);
            temp.TransactionSegment = dataReader.GetString("TransactionSegment");
            return temp;
        }

        internal PaymentConsolidation GetPaymentConsolidation(int paymentConsolidationId)
        {
            return base.GetEntity("PaymentService.usp_PaymentConsolidation_Get_ByPaymentConsolidationId", paymentConsolidationId);
        }

        internal List<PaymentConsolidation> SearchPaymentConsolidation(DateTime? periodBeginDate, DateTime? periodEndDate, PaymentConsolidationAccountingStatus? accountingStatusId)
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidation_Search", periodBeginDate, periodEndDate, accountingStatusId);
        }

        internal List<PaymentConsolidation> SearchPaymentConsolidationForAxapta(DateTime? periodBeginDate, DateTime? periodEndDate)
        {
            return base.GetEntityList("PaymentService.usp_PaymentConsolidation_SearchForAxapta", periodBeginDate, periodEndDate);
        }
        internal int GetPreviousPeriodPaymentConsolidationId(DateTime periodBeginDate)
        {
            return int.Parse(base.ExecuteScalar("PaymentService.usp_PaymentConsolidation_GetPreviousPeriodPaymentConsolidationId", periodBeginDate).ToString());
        }

        internal PaymentConsolidation InsertPaymentConsolidation(PaymentConsolidation paymentConsolidation)
        {
            int id = base.InsertEntity("PaymentService.usp_PaymentConsolidation_Insert",
                paymentConsolidation.PreviousPeriodPaymentConsolidationId,
                paymentConsolidation.PeriodBeginDate,
                paymentConsolidation.PeriodEndDate,
                paymentConsolidation.CreateDate,
                paymentConsolidation.ApprovalDate,
                paymentConsolidation.AccountingStatus,
                paymentConsolidation.OperatorId,
                paymentConsolidation.CurrentVersionId,
                paymentConsolidation.TransactionCurrencyId,
                paymentConsolidation.TransactionSegment);
            paymentConsolidation.PaymentConsolidationId = id;
            return paymentConsolidation;
        }

        internal bool UpdatePaymentConsolidation(PaymentConsolidation paymentConsolidation)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidation_Update",
                paymentConsolidation.PaymentConsolidationId,
                paymentConsolidation.PreviousPeriodPaymentConsolidationId,
                paymentConsolidation.PeriodBeginDate,
                paymentConsolidation.PeriodEndDate,
                paymentConsolidation.CreateDate,
                paymentConsolidation.ApprovalDate,
                paymentConsolidation.AccountingStatus,
                paymentConsolidation.OperatorId,
                paymentConsolidation.CurrentVersionId) > 0;
        }

        internal bool ApprovePaymentConsolidation(int paymentConsolidationId)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidation_UpdateAccountingStatus",
                paymentConsolidationId, PaymentConsolidationAccountingStatus.AccountingComplate, DateTime.Now) > 0;
        }

        internal bool UpdatePaymentConsolidationAccountingStatusToNeedRecalculate(DateTime periodEndDate)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidation_UpdateAccountingStatusToNeedRecalculate",
                periodEndDate) > 0;
        }

        internal bool UpdatePaymentConsolidationOutputXML(int paymentConsolidationId, string outputXML)
        {
            return ExecuteNonQuery("PaymentService.usp_PaymentConsolidation_UpdateOutputXML",
                paymentConsolidationId, outputXML) > 0;
        }

        internal string GetPaymentConsolidationOutputXML(int paymentConsolidationId)
        {
            return ExecuteScalar("PaymentService.usp_PaymentConsolidation_GetOutputXML", paymentConsolidationId).ToString();
        }
    }
}
