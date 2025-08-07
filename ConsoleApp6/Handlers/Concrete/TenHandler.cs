using MoneyChangeChain.Handlers.Abstract;

namespace MoneyChangeChain.Handlers.Concrete
{
    public class TenHandler : Handler
    {
        public TenHandler() : base(10, "10 =>") { }
    }
}
