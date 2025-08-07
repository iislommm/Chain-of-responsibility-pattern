using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class FiveHandler : Handler
    {
        public FiveHandler() : base(5, "5 =>") { }
    }
}
