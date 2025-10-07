using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationFactory
    {
        private CurrencyRoundingRuleCollection roundingRules;
        public PaymentConsolidationFactory()
        {
            roundingRules = new CurrencyRoundingRuleCollection();
            roundingRules.Add("YurtDisi.Kur.USD", 4);
            roundingRules.Add("YurtDisiEUR.Kur.EUR", 4);
        }
        public PaymentConsolidationFactory(CurrencyRoundingRuleCollection roundingRules)
        {
            this.roundingRules = roundingRules;
        }

        public PaymentConsolidationSummary PreparePaymentConsolidation(DateTime periodBeginDate, DateTime periodEndDate, byte transactionCurrencyId, string transactionSegment, int operatorId)
        {
            PaymentConsolidationSummary pc = new PaymentConsolidationSummary();
            PaymentConsolidationDALC pcDALC = new PaymentConsolidationDALC();

            pc.PaymentConsolidationId = -1;
            pc.PeriodBeginDate = periodBeginDate;
            pc.PeriodEndDate = periodEndDate;
            pc.AccountingStatus = PaymentConsolidationAccountingStatus.PendingAccounting;
            pc.ApprovalDate = null;
            pc.CreateDate = DateTime.Now;
            pc.CurrentVersionId = 0;
            pc.OperatorId = operatorId;
            pc.PreviousPeriodPaymentConsolidationId = pcDALC.GetPreviousPeriodPaymentConsolidationId(periodBeginDate);
            pc.PaymentConsolidationItemList = new List<PaymentConsolidationItemSummary>();
            pc.TransactionCurrencyId = transactionCurrencyId;
            pc.TransactionSegment = transactionSegment;
            PaymentConsolidationItemDefinitionProvider pcidProvider = PaymentConsolidationItemDefinitionProvider.GetInstance();
            List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList =
                pcidProvider.GetPaymentConsolidationItemDefinitionList(transactionCurrencyId, transactionSegment);

            ECommerceSaleActivityDataDALC saleActivitiyDALC = new ECommerceSaleActivityDataDALC();
            ECommerceSaleActivityData saleActivityData = saleActivitiyDALC.GetECommerceSaleActivityData(periodBeginDate, periodEndDate, transactionCurrencyId, transactionSegment);

            //ExpressionEvaluatorDecimal exEvaluator = new ExpressionEvaluatorDecimal();

            foreach (PaymentConsolidationItemDefinition id in paymentConsolidationItemDefinitionList)
            {
                PaymentConsolidationItemSummary pcis = new PaymentConsolidationItemSummary();
                pcis.PaymentConsolidationId = -1;
                pcis.Description = id.Description;
                pcis.Readonly = id.Readonly;
                pcis.Visible = id.Visible;
                pcis.ColoredRow = id.ColoredRow;
                pcis.ItemDefinitionKeyword = id.ItemDefinitionKeyword;
                pcis.CurrencySymbol = id.CurrencySymbol;
                pcis.TransactionCurrencyId = transactionCurrencyId;
                pcis.PaymentConsolidationItemDefinitionId = id.PaymentConsolidationItemDefinitionId;
                pcis.IsOverridenByUser = false;
                if (id.ItemDefinitionType == ItemDefinitionTypeEnum.ExternalItemType)
                {
                    ECommerceSaleActivityDataItem dataItem =
                        saleActivityData.DataItemList.Find(each =>
                            id.LegacyBankCode.HasValue ?
                                each.LegacyBankCode == id.LegacyBankCode && each.PaymentTypeId == id.PaymentTypeId :
                                each.ItemDefinitionKeyword == id.ItemDefinitionKeyword);

                    if (dataItem != null)
                    {
                        int precision = this.roundingRules.GetPrecision(dataItem.ItemDefinitionKeyword);    // Bunun daha doğru bir yerini bulmalıyız. İcmalde kur için 4 decimal isteniyor.
                        pcis.Amount = decimal.Round(dataItem.Amount, precision);
                    }
                }
                pcis.ComputedAmount = null;
                pc.PaymentConsolidationItemList.Add(pcis);
                //if (id.ItemDefinitionType == ItemDefinitionTypeEnum.CalculatedItemType)
                //    exEvaluator.Context.AddParam(pcis.ItemDefinitionKeyword, id.Formula);
                //else
                //    exEvaluator.Context.AddParam(pcis.ItemDefinitionKeyword, pcis.Amount.ToString());
            }

            LoadForeignCurrencySummary(pc.PaymentConsolidationItemList, paymentConsolidationItemDefinitionList);

            return pc;
        }

        private void LoadForeignCurrencySummary(List<PaymentConsolidationItemSummary> paymentConsolidationItemSummaryList, List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList)
        {
            foreach (PaymentConsolidationItemDefinition item in paymentConsolidationItemDefinitionList)
            {
                if (!item.CurrSelTrans.HasValue || !item.CurrTrans.HasValue)
                    continue;

                PaymentConsolidationItemSummary summary = paymentConsolidationItemSummaryList.Find(e => e.PaymentConsolidationItemDefinitionId == item.PaymentConsolidationItemDefinitionId);
                summary.ForeignCurrencySummary = new PaymentConsolidationItemForeignCurrencySummary();
                summary.ForeignCurrencySummary.CurrTrans = item.CurrTrans.Value;
                summary.ForeignCurrencySummary.CurrSelTrans = item.CurrSelTrans.Value;
                summary.ForeignCurrencySummary.RCXRate = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.RCXRateReferance).Amount;
                summary.ForeignCurrencySummary.RCAmount = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.RCAmountReferance).Amount;
                summary.ForeignCurrencySummary.TCXRate = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.TCXRateReferance).Amount;
                summary.ForeignCurrencySummary.TCAmount = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.TCAmountReferance).Amount;
            }
        }

        public PaymentConsolidationHistorySummary PreparePaymentConsolidationHistory(PaymentConsolidation paymentConsolidation, List<PaymentConsolidationItem> paymentConsolidationItemList)
        {
            PaymentConsolidationHistorySummary history = new PaymentConsolidationHistorySummary();
            history.AccountingStatus = paymentConsolidation.AccountingStatus;
            history.ApprovalDate = paymentConsolidation.ApprovalDate;
            history.CreateDate = paymentConsolidation.CreateDate;
            history.HistoryDate = DateTime.Now;
            history.HistoryVersionId = paymentConsolidation.CurrentVersionId;
            history.OperatorId = paymentConsolidation.OperatorId;
            history.PaymentConsolidationId = paymentConsolidation.PaymentConsolidationId;
            history.PeriodBeginDate = paymentConsolidation.PeriodBeginDate;
            history.PeriodEndDate = paymentConsolidation.PeriodEndDate;
            history.PreviousPeriodPaymentConsolidationId = paymentConsolidation.PreviousPeriodPaymentConsolidationId;
            history.TransactionCurrencyId = paymentConsolidation.TransactionCurrencyId;
            history.TransactionSegment = paymentConsolidation.TransactionSegment;
            history.PaymentConsolidationItemHistoryList = new List<PaymentConsolidationItemHistorySummary>();
            foreach (PaymentConsolidationItem item in paymentConsolidationItemList)
            {
                PaymentConsolidationItemHistorySummary historyItem = new PaymentConsolidationItemHistorySummary();
                historyItem.Amount = item.Amount;
                historyItem.ComputedAmount = item.ComputedAmount;
                historyItem.HistoryVersionId = history.HistoryVersionId;
                historyItem.IsOverridenByUser = item.IsOverridenByUser;
                historyItem.PaymentConsolidationId = item.PaymentConsolidationId;
                historyItem.PaymentConsolidationItemDefinitionId = item.PaymentConsolidationItemDefinitionId;
                historyItem.PaymentConsolidationItemId = item.PaymentConsolidationItemId;
                history.PaymentConsolidationItemHistoryList.Add(historyItem);
            }
            return history;
        }
    }
}
