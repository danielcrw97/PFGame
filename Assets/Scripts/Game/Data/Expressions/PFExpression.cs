using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public struct PFExpressionVariable
    {

    }

    public enum ExpressionOperator
    {
        Addition,
        Multiplication,
    }

    public struct PFExpression
    {
        public PFExpressionVariable LHSVariable;
        public PFExpressionVariable RHSVariable;
        public ExpressionOperator ExpressionOperator;

        public int Evaluate()
        {
            return 0;
        }
    }
}
