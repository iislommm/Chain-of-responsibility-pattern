using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class OneHandler : Handler
    {
        public OneHandler() : base(1, "1 =>") { }
    }
}
