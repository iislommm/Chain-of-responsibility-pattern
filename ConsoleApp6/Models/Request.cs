namespace MoneyChangeChain.Models
{
    public class Request
    {
        public int Amount { get; set; }
        public int[] Result { get; set; }
        public int CurrentIndex { get; set; }

        public Request(int amount)
        {
            Amount = amount;
            Result = new int[6]; 
            CurrentIndex = 0;
        }
    }
}
