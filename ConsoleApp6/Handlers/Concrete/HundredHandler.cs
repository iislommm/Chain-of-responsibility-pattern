using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class HundredHandler : Handler
    {
        public HundredHandler() : base(100, "100 =>") { }
    }
}
