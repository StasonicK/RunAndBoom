using System;
using System.Collections;
using BananaParty.YandexGames;

namespace CodeBase.Services.LeaderBoard
{
    public class YandexLeaderboardService : ILeaderboardService
    {
        private const int TopPlayersCount = 5;

        public event Action OnInitializeSuccess;
        public event Action<LeaderboardGetEntriesResponse> OnSuccessGetEntries;
        public event Action<LeaderboardEntryResponse> OnSuccessGetEntry;
        public event Action<string> OnGetEntryError;
        public event Action<string> OnGetEntriesError;
        public event Action<string> OnSetValueError;
        public event Action OnSetValueSuccess;

        public bool IsInitialized() =>
            YandexGamesSdk.IsInitialized;

        public IEnumerator Initialize()
        {
            yield return YandexGamesSdk.Initialize(() => OnInitializeSuccess?.Invoke());
        }

        public void GetPlayerEntry(string leaderboardName) =>
            Leaderboard.GetPlayerEntry(leaderboardName: leaderboardName,
                onSuccessCallback: entry => OnSuccessGetEntry?.Invoke(entry),
                onErrorCallback: error => OnGetEntryError?.Invoke(error));

        public void GetEntries(string leaderboardName) =>
            Leaderboard.GetEntries(leaderboardName: leaderboardName,
                onSuccessCallback: entries => OnSuccessGetEntries?.Invoke(entries), topPlayersCount: TopPlayersCount,
                onErrorCallback: error => OnGetEntriesError?.Invoke(error));

        public void SetValue(string leaderboardName, int value) =>
            Leaderboard.SetScore(leaderboardName: leaderboardName, score: value,
                onErrorCallback: error => OnSetValueError?.Invoke(error),
                onSuccessCallback: () => OnSetValueSuccess?.Invoke());
    }
}