using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class FiftyHandler : Handler
    {
        public FiftyHandler() : base(50, "50 =>") { }
    }
}
