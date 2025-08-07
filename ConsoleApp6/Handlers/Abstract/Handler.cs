using MoneyChangeChain.Models;
using System;

namespace MoneyChangeChain.Handlers.Abstract
{
    public abstract class Handler
    {
        protected Handler nextHandler;
        protected int denomination;
        protected string name;

        public Handler(int denomination, string name)
        {
            this.denomination = denomination;
            this.name = name;
        }

        public void SetNext(Handler handler)
        {
            nextHandler = handler;
        }

        public virtual void HandleChange(Request request)
        {
            int count = request.Amount / denomination;
            request.Result[request.CurrentIndex] = count;
            request.Amount %= denomination;
            request.CurrentIndex++;


            if (nextHandler != null && request.Amount > 0)
            {
                nextHandler.HandleChange(request);
            }
        }
    }
}
