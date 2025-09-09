using BacBo.Library;
using BacBo.Models;
using BacBo.Strategies;

Desk Desk = new Desk();
Analysis Analysis = new Analysis();

List<Player> players = new List<Player>();
//players.Add(new Player(100, new Strategy001()));
//players.Add(new Player(100, new Strategy002()));
//players.Add(new Player(100, new Strategy003()));
players.Add(new Player(100, new Strategy004()));

int totalRounds = 100;

for (int i = 0; i < totalRounds; i++)
{
    Desk.OpenRound();

    //Console.Clear();
    Console.WriteLine($"----- Round {Desk.GetRoundId()} Opened -----");
    Console.Write($"Player | Banker ");

    foreach (Player player in players)
    {
        if (player.WillBet(Analysis))
        {
            Desk.AddPlayer(player);
            Console.WriteLine($"New bet: {player.Strategy.Name} - {player.Bet.Choice.ToString()} - {player.Bet.Value}");
        }
    }

    Thread.Sleep(CustomConsole.Delay);

    Desk.PlayFirstDataPlayer();
    Desk.PlayFirstDataBanker();
    Desk.PlaySecondDataPlayer();
    Desk.PlaySecondDataBanker();
    Desk.GetResult();

    CustomConsole.OverWrite($"Player {Desk.GetFirstDataPlayer().Number} | Banker ");
    CustomConsole.OverWrite($"Player {Desk.GetFirstDataPlayer().Number} | Banker {Desk.GetSecondDataPlayer().Number}");
    CustomConsole.OverWrite($"Player {Desk.GetFirstDataPlayer().Number}+{Desk.GetSecondDataPlayer().Number}={Desk.GetSumDataPlayer()} | Banker {Desk.GetFirstDataBanker().Number}");
    CustomConsole.OverWrite($"Player {Desk.GetFirstDataPlayer().Number}+{Desk.GetSecondDataPlayer().Number}={Desk.GetSumDataPlayer()} | Banker {Desk.GetFirstDataBanker().Number}+{Desk.GetSecondDataBanker().Number}={Desk.GetSumDataBanker()}");

    if (Desk.PlayerWin())
    {
        Console.WriteLine(" - Player Win");
    }
    else if (Desk.BankerWin())
    {
        Console.WriteLine(" - Banker Win");
    }
    else if (Desk.Tie())
    {
        Console.WriteLine(" - Tie");
    }

    Analysis.Add(Desk);
    Analysis.UpdateLastResult(Desk);

    Desk.CloseRound();
    Console.WriteLine("----- Round Closed -----");
    Console.WriteLine("----- Analysis -----");
    Console.WriteLine($"TotalRounds: {Analysis.TotalRounds}");
    Console.WriteLine($"PlayerWin: {Analysis.PlayerWin}");
    Console.WriteLine($"BankerWin: {Analysis.BankerWin}");
    Console.WriteLine($"Tie: {Analysis.Tie}");
    Console.WriteLine($"LastResult: {Analysis.LastResult}");
    Console.WriteLine($"LastResultWithoutTie: {Analysis.LastResultWithoutTie}");
    Console.WriteLine($"ConsecutivePlayerWin: {Analysis.ConsecutivePlayerWin}");
    Console.WriteLine($"ConsecutiveBankerWin: {Analysis.ConsecutiveBankerWin}");
    Console.WriteLine($"ConsecutiveTie: {Analysis.ConsecutiveTie}");
    Console.WriteLine($"ConsecutiveTieOrPlayer: {Analysis.ConsecutiveTieOrPlayer}");
    Console.WriteLine($"ConsecutiveTieOrBanker: {Analysis.ConsecutiveTieOrBanker}");
    Thread.Sleep(CustomConsole.Delay);

}

var (PlayerWin, BankerWin, Tie) = Analysis.GetResults();
Console.WriteLine("----- Results -----");
Console.WriteLine($"Player win: {PlayerWin} ({(PlayerWin * 100) / totalRounds}%)");
Console.WriteLine($"Banker win: {BankerWin} ({(BankerWin * 100) / totalRounds}%)");
Console.WriteLine($"Tie: {Tie} ({(Tie * 100) / totalRounds}%)");

Console.WriteLine("----- Players -----");
foreach (Player player in players)
{
    Console.WriteLine(
          $" Strategy: {player.Strategy.GetNome()}"
        + $" - Initial Deposit: {player.InitialDeposit}"
        + $" - Balance: {player.Balance}"
        + $" - Amount of Rounds: {player.AmountOfRounds}"
        + $" - Highest Stake: {player.HighestStake}"
    );
}

Console.WriteLine($"ListConsecutivePlayerWin: "); 
for (var i = 1; i < Analysis.ListConsecutivePlayerWin.Length; i++)
{
    if (Analysis.ListConsecutivePlayerWin[i] > 0)
        Console.WriteLine($"{i}: {Analysis.ListConsecutivePlayerWin[i]} ({(Analysis.ListConsecutivePlayerWin[i]*100)/ Analysis.ListConsecutivePlayerWin[i-1]}%)");
}

Console.WriteLine($"ListConsecutiveBankerWin: ");
for (var i = 1; i < Analysis.ListConsecutiveBankerWin.Length; i++)
{
    if (Analysis.ListConsecutiveBankerWin[i] > 0)
        Console.WriteLine($"{i}: {Analysis.ListConsecutiveBankerWin[i]} ({(Analysis.ListConsecutiveBankerWin[i] * 100) / Analysis.ListConsecutiveBankerWin[i-1]}%)");
}

Console.WriteLine($"ListConsecutiveTie: ");
for (var i = 1; i < Analysis.ListConsecutiveTie.Length; i++)
{
    if (Analysis.ListConsecutiveTie[i] > 0)
        Console.WriteLine($"{i}: {Analysis.ListConsecutiveTie[i]} ({(Analysis.ListConsecutiveTie[i] * 100) / Analysis.ListConsecutiveTie[i-1]}%)");
}

Console.WriteLine($"ListConsecutiveTieOrPlayer: ");
for (var i = 0; i < Analysis.ListConsecutiveTieOrPlayer.Length; i++)
{
    if (Analysis.ListConsecutiveTieOrPlayer[i] > 0)
        Console.WriteLine($"{i}: {Analysis.ListConsecutiveTieOrPlayer[i]} ({(Analysis.ListConsecutiveTieOrPlayer[i] * 100) / Analysis.TotalRounds}%)");
}

Console.WriteLine($"ListConsecutiveTieOrBanker: ");
for (var i = 0; i < Analysis.ListConsecutiveTieOrBanker.Length; i++)
{
    if (Analysis.ListConsecutiveTieOrBanker[i] > 0)
        Console.WriteLine($"{i}: {Analysis.ListConsecutiveTieOrBanker[i]} ({(Analysis.ListConsecutiveTieOrBanker[i] * 100) / Analysis.TotalRounds}%)");
}