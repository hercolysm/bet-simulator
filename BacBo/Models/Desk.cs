using BacBo.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Models
{
    public class Desk
    {
        private int _roundId;
        private DateTime _dateTime;
        private Data _firstDataPlayer;
        private Data _secondDataPlayer;
        private Data _firstDataBanker;
        private Data _secondDataBanker;
        private bool _roundOpened;
        private decimal _balance;
        private List<Player>? _players;
        public enum Results
        {
            PlayerWin,
            BankerWin,
            Tie
        }

        public Desk.Results Result;

        public Desk()
        {
            _roundId = 0;
            _firstDataPlayer = new Data();
            _secondDataPlayer = new Data();
            _firstDataBanker = new Data();
            _secondDataBanker = new Data();
            _roundOpened = false;
        }

        public void OpenRound()
        {
            _roundId++;
            _dateTime = DateTime.Now;
            _roundOpened = true;
            _players = new List<Player>();
        }

        public void CloseRound()
        {
            _roundOpened = false;
        }

        public string GetRoundId()
        {
            return _roundId.ToString();
        }

        public void PlayFirstDataPlayer()
        {
            _firstDataPlayer.Play();
        }

        public void PlaySecondDataPlayer()
        {
            _secondDataPlayer.Play();
        }

        public void PlayFirstDataBanker()
        {
            _firstDataBanker.Play();
        }

        public void PlaySecondDataBanker()
        {
            _secondDataBanker.Play();
        }

        public void GetResult()
        {
            if (PlayerWin())
            {
                Result = Results.PlayerWin;
            }
            else if (BankerWin())
            {
                Result = Results.BankerWin;
            }
            else if (Tie())
            {
                Result = Results.Tie;
            }
        }

        public Data GetFirstDataPlayer()
        {
            return _firstDataPlayer;
        }

        public Data GetSecondDataPlayer()
        {
            return _secondDataPlayer;
        }

        public Data GetFirstDataBanker()
        {
            return _firstDataBanker;
        }

        public Data GetSecondDataBanker()
        {
            return _secondDataBanker;
        }

        public int GetSumDataPlayer()
        {
            return _firstDataPlayer.Number + _secondDataPlayer.Number;
        }

        public int GetSumDataBanker()
        {
            return _firstDataBanker.Number + _secondDataBanker.Number;
        }

        public bool PlayerWin()
        {
            return GetSumDataPlayer() > GetSumDataBanker();
        }

        public bool BankerWin()
        {
            return GetSumDataPlayer() < GetSumDataBanker();
        }

        public bool Tie()
        {
            return GetSumDataPlayer() == GetSumDataBanker();
        }

        public void AddPlayer(Player Player)
        {
            _players.Add(Player);
        }
    }
}
