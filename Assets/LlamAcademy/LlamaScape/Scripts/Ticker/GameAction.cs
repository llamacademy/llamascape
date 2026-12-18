using System;

namespace LlamAcademy.LlamaScape.Ticker
{
    public class GameAction
    {
        public Action Action;
        public ActionType Type;
        public int Rate;

        public GameAction(Action action, ActionType type, int rate)
        {
            Action = action;
            Type = type;
            Rate = rate;
        }
    }
}
