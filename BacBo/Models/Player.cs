using BacBo.Strategies;

namespace BacBo.Models
{
    public class Player
    {
        public readonly decimal InitialDeposit;
        public Strategy Strategy;
        public decimal HighestStake { get; private set; }
        public decimal Balance { get; private set; }
        public int AmountOfRounds { get; private set; }
        public Bet? Bet { get; private set; }

        public Player(decimal InitialDeposit, Strategy Strategy) 
        {
            this.InitialDeposit = InitialDeposit;
            this.Balance = InitialDeposit;
            this.Strategy = Strategy;
            AmountOfRounds = 0;
        }

        public void SetHighestStake(decimal CurrentBet)
        {
            if (CurrentBet > HighestStake)
                HighestStake = CurrentBet;
        }

        public bool WillBet(Analysis Analysis)
        {
            Bet = null;
            Strategy.SetAnalysis(Analysis);

            if (CheckBalance(Convert.ToDecimal(2.5)))
                return InsufficientBalance();

            // vai apostar ou não 
            if (Strategy.Bet())
            {   
                Strategy.NewCycle();

                var NextBetAmount = Strategy.GetBetAmount();

                if (CheckBalance(NextBetAmount))
                    return InsufficientBalance();

                // qual apostar player/banker/tie e valor
                Bet = new Bet(Strategy.GetChoice(), NextBetAmount);

                AmountOfRounds++;

                // valor apostado
                Balance -= NextBetAmount;
                SetHighestStake(NextBetAmount);

                return true;
            }

            Strategy.DestroyCycle();

            return false;
        }

        private bool CheckBalance(decimal Value)
        {
            return Balance < Value;
        }

        public bool InsufficientBalance()
        {
            return false;
        }
    }
}
