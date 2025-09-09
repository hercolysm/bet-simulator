using BacBo.Models;

namespace BacBo.Strategies
{
    public abstract class Strategy : IStrategy
    {
        public string Name;
        public decimal BetAmount;
        public int MaxBetByCycle;
        public int Fator;
        public int Cycle;
        public int Multiplier;
        public int ConsecutivePlayer;
        public int ConsecutiveBanker;
        public int ConsecutiveTie;
        protected Analysis? _analysis;
        protected Desk.Results? _lastChoice;

        public string GetNome()
        {
            return Name;
        }

        public void SetAnalysis(Analysis analysis)
        {
            this._analysis = analysis;
        }

        public abstract bool Bet();

        public abstract void NewCycle();

        public abstract void DestroyCycle();

        public abstract Desk.Results GetChoice();

        public virtual decimal GetBetAmount()
        {
            return BetAmount;
        }
    }
}
