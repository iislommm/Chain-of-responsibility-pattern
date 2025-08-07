using MoneyChangeChain.Handlers.Abstract;
using MoneyChangeChain.Handlers.Concrete;
using MoneyChangeChain.Models;
using System;

namespace MoneyChangeChain.Services
{
    public class Service
    {
        private Handler chain;

        public Service()
        {
            BuildChain();
        }
        private void BuildChain()
        {
            var hundred = new HundredHandler();
            var fifty = new FiftyHandler();
            var ten = new TenHandler();
            var five = new FiveHandler();
            var one = new OneHandler();
            hundred.SetNext(fifty);
            fifty.SetNext(ten);
            ten.SetNext(five);
            five.SetNext(one);
            chain = hundred;
        }
        public int[] ProcessChange(int amount)
        {

            var request = new Request(amount);
            chain.HandleChange(request);
            return request.Result;
        }
    }
}
