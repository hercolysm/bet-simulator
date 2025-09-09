using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Models
{
    public class Analysis
    {
        public int TotalRounds;
        public int PlayerWin;
        public int BankerWin;
        public int Tie;
        public int ConsecutivePlayerWin;
        public int ConsecutiveBankerWin;
        public int ConsecutiveTie;
        public int ConsecutiveTieOrPlayer;
        public int ConsecutiveTieOrBanker;
        public int[] ListConsecutivePlayerWin;
        public int[] ListConsecutiveBankerWin;
        public int[] ListConsecutiveTie;
        public int[] ListConsecutiveTieOrPlayer;
        public int[] ListConsecutiveTieOrBanker;
        public Desk.Results? LastResult;
        public Desk.Results? LastResultWithoutTie;

        public Analysis()
        {
            TotalRounds = 0;
            PlayerWin = 0;
            BankerWin = 0;
            Tie = 0;
            ConsecutivePlayerWin = 0;
            ConsecutiveBankerWin = 0;
            ConsecutiveTie = 0;
            ConsecutiveTieOrPlayer = 0;
            ConsecutiveTieOrBanker = 0;
            ListConsecutivePlayerWin = new int[50];
            ListConsecutiveBankerWin = new int[50];
            ListConsecutiveTie = new int[50];
            ListConsecutiveTieOrPlayer = new int[50];
            ListConsecutiveTieOrBanker = new int[50];
            LastResult = null;
            LastResultWithoutTie = null;
        }

        public void Add(Desk Desk)
        {
            TotalRounds++;

            if (Desk.PlayerWin())
            {
                PlayerWin++;
                ConsecutivePlayerWin++;
                ConsecutiveBankerWin = 0;
                //ListConsecutiveTie[ConsecutiveTie]++;
                ConsecutiveTie = 0;
                ConsecutiveTieOrPlayer++;
                //ListConsecutiveTieOrBanker[ConsecutiveTieOrBanker]++;
                ConsecutiveTieOrBanker = 0;
            }
            else if (Desk.BankerWin())
            {
                BankerWin++;
                ConsecutiveBankerWin++;
                ConsecutivePlayerWin = 0;
                ConsecutiveTie = 0;
                ConsecutiveTieOrBanker++;
                //ListConsecutiveTieOrPlayer[ConsecutiveTieOrPlayer]++;
                ConsecutiveTieOrPlayer = 0;
            }
            else if (Desk.Tie())
            {
                Tie++;
                ConsecutiveTie++;
                //ListConsecutivePlayerWin[ConsecutivePlayerWin]++;
                ConsecutivePlayerWin = 0;
                //ListConsecutiveBankerWin[ConsecutiveBankerWin]++;
                ConsecutiveBankerWin= 0;
            }

            ListConsecutivePlayerWin[ConsecutivePlayerWin]++;
            ListConsecutiveBankerWin[ConsecutiveBankerWin]++;
            ListConsecutiveTie[ConsecutiveTie]++;

            /*if (LastResult.Equals(Desk.Result))
            {
                if (Desk.Result.Equals(Desk.Results.PlayerWin))
                {
                    ConsecutivePlayerWin++;
                }
            }*/
        }

        public void UpdateLastResult(Desk Desk)
        {
            LastResult = Desk.Result;

            if (Desk.PlayerWin() || Desk.BankerWin())
            {
                LastResultWithoutTie = LastResult;
            }
        }

        public (int PlayerWin, int BankerWin, int Tie) GetResults()
        {
            return (PlayerWin, BankerWin, Tie);
        }
    }
}
