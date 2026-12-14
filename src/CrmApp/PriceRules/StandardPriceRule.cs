namespace CrmApp
{
    public class StandardPriceRule : IPriceRules
    {
        public double Calc(double price)
        {
            return price;
        }
    }
}
