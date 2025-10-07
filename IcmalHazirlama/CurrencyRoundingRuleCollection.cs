using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class CurrencyRoundingRuleCollection
    {
        private int DefaultRoundingPrecision = 2;
        private Dictionary<string, CurrencyRoundingRule> rules;
        public CurrencyRoundingRuleCollection()
        {
            this.rules = new Dictionary<string, CurrencyRoundingRule>();
        }

        public void Add(string fieldName, int precision)
        {
            CurrencyRoundingRule rule = new CurrencyRoundingRule();
            rule.FieldName = fieldName;
            rule.Precision = precision;
            this.rules.Add(fieldName, rule);
        }

        public int GetPrecision(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName))
                return this.DefaultRoundingPrecision;

            CurrencyRoundingRule theRule = null;
            if (this.rules.TryGetValue(fieldName, out theRule))
                return theRule.Precision;

            return this.DefaultRoundingPrecision;
        }
    }
    public class CurrencyRoundingRule
    {
        public string FieldName { get; set; }
        public int Precision { get; set; }
    }
}
