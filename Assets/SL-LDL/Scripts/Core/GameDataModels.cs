using System;
using System.Collections.Generic;
using Newtonsoft.Json;

#region Server Communication Models

[Serializable]
internal class JackpotOpenRequest
{
    public string type = "JACKPOT_OPEN";
    public JackpotOpenPayload payload = new JackpotOpenPayload();
}

[Serializable]
internal class ScatterFeature
{
    public bool enabled;
    public Dictionary<string, int> anyCountPayouts;
    public int scatterSymbolId;
}

[Serializable]
internal class WildSubstitutionFeature
{
    public bool enabled;
    public int wildSymbolId;
    public List<int> substituteAllExcept;
}

[Serializable]
internal class ResultFeatures
{
    public ResultScatter scatter;
}

[Serializable]
internal class ResultScatter
{
    public bool triggered;
    public int scatterCount;
    public List<List<int>> positions;
    public double award;
}

[Serializable]
internal class JackpotOpenPayload
{
    public string tier;
}

[Serializable]
internal class InitData
{
    public string id = "initData";
    public ServerGameData gameData;
    public ServerFeatures features;
    public ServerUIData uiData;
    public ServerPlayer player;
    public JackpotData jackpotData;
}

[Serializable]
internal class JackpotData
{
    public JackpotValues values;
}

[Serializable]
internal class JackpotValues
{
    public string miniJackpot;
    public string minorJackpot;
    public string majorJackpot;
    public string grandJackpot;
}

[Serializable]
internal class JackpotSyncData
{
    public string gameId;
    public JackpotValues values;
}

[Serializable]
internal class ServerGameData
{
    public List<List<int>> lines;
    public List<double> bets;
    public double creditDivisor = 1;
    public int totalLines = 1;
}

[Serializable]
internal class ServerFeatures
{
    public double baseCoinValue = 1;

    public MoneyBagFeature moneyBag;

    // Rubber Ducky Loot
    public BonusFeature bonus;
    public FreeSpinFeature freeSpin;
    public RedHotRespinFeature redHotRespin;
    public FreeGamesFeature freeGames;
    public int betMultiplier;
    public int maxWinMultiplier;
    public int minWinMultiplier;

    public ScatterFeature scatter;
    public WildSubstitutionFeature wildSubstitution;
}

[Serializable]
internal class MoneyBagFeature
{
    public bool enabled;
    public int minTrigger;
    public int symbolId;
    public int bagCount;
}

[Serializable]
internal class FreeGamesFeature
{
    public bool enabled;
    public double payMultiplier;
    public int maxTotalFreeGames;

    // SL-DAR game:init fields
    public bool retrigger;
    public double multiplier;
    public int spinsCount;
    public int maxFreeSpins;
    public int triggerCount;
    public int retriggerSpinsCount;
}

// Rubber Ducky Loot game:init features
[Serializable]
internal class BonusFeature
{
    public List<double> payOut;
    public int minScatterTrigger;
    public int minFreeSpinTrigger;
}

[Serializable]
internal class FreeSpinFeature
{
    public int count;
    public bool isEnabled;
    public double multiplier;
}

[Serializable]
internal class RedHotRespinFeature
{
    public bool isEnabled;
    public double extraBonusChance;
}

[Serializable]
internal class ExtraSpinsData
{
    [JsonProperty("2")] public int _2;
    [JsonProperty("3")] public int _3;
    [JsonProperty("4")] public int _4;
    [JsonProperty("5")] public int _5;
}

[Serializable]
internal class ServerUIData
{
    public PaylineData paylines;
}

[Serializable]
internal class PaylineData
{
    public List<ServerSymbolInfo> symbols;
}

[Serializable]
internal class ServerSymbolInfo
{
    public int id;
    public string name;
    public string group;
    public List<double> multiplier;
    public double payout;
    public string description;
    public int minMatch;
}

[Serializable]
internal class ServerPlayer
{
    public double balance;
}

[Serializable]
internal class ServerSpinResponse
{
    public string id = "spinResult";
    public bool success;
    public List<List<string>> matrix;
    public ServerPlayerBalance player;
    public ServerPayload payload;
}

[Serializable]
internal class ServerPlayerBalance
{
    public double? balance;
}

[Serializable]
internal class ServerPayload
{
    public List<List<string>> reels;
    public double totalWin;
    public double winAmount;
    public double grandTotalWin;
    public List<ServerWinLine> winningLines;
    public List<ServerWinLine> lineWins;
    public double scatterWin;
    public ResultFeatures features;

    public int scatterCount;
    public bool scatterTriggered;
    public bool isRoundOver;
    public double totalRoundWin;
    public double netReturnRatio;
    public double totalBetAmount;
    public List<ServerWaysWin> waysWins;
    public ServerMoneyBagResult moneyBag;
    public ServerFreeGamesResult freeGames;

    // Rubber Ducky Loot result fields
    public double baseWin;
    public int bonusCount;
    public bool respinTriggered;
    public List<List<string>> respinMatrix;
    public List<List<int>> heldBonusPositions;
    public bool freeSpinTriggered;
    public int freeSpinsRemaining;
    public int freeSpinsTotal;
    public double freeSpinMultiplier;
}

[Serializable]
internal class ServerScatterWin
{
    public int count;
    public double payout;
    public object positions;
}

[Serializable]
internal class ServerWinLine
{
    public int lineId = -1;
    public int lineIndex = -1;
    public int symbolId;
    public string symbolName;
    public object positions;
    public List<ServerPosition> matchedPositions;
    public double payout;
    public double winAmount;
    public double multiplier;
    public double wildMultiplier;
}

[Serializable]
internal class ServerWaysWin
{
    public int symbolId;
    public int matchCount;
    public int waysCount;
    public List<ServerPosition> matchedPositions;
    public double basePayout;
    public double appliedMultiplier;
    public double winInCredits;
    public double winInCash;
    public string winType;
}

[Serializable]
internal class ServerPosition
{
    public int row;
    public int col;
}

[Serializable]
internal class ServerMoneyBagResult
{
    public bool triggered;
    public ServerMoneyBagResultDetail result;
}

[Serializable]
internal class ServerMoneyBagResultDetail
{
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

[Serializable]
internal class ServerFreeGamesResult
{
    public bool triggered;
    public bool retriggered;
    public bool active;
    public int spinsRemaining;
    public int totalSpins;
    public double totalWinCash;
    public double multiplier;
}

[Serializable]
internal class SpinRequest
{
    public string type = "SPIN";
    public SpinPayload payload;
}

[Serializable]
internal class SpinPayload
{
    public int betIndex;
    public bool isFreeSpin;
}

#endregion

#region Game Configuration (Client Side Converted)

[Serializable]
internal class GameConfig
{
    public int reelCount = 3;
    public int rowCount = 3;
    public int symbolCount = 14;
    public int paylineCount = 1;
    public List<List<int>> paylines;
    public List<double> availableBets;
    public List<SymbolInfo> symbols;

    public int wildSymbolId = 1;

    public int scatterSymbolId = 10;

    public double baseCoinValue = 1.0;
    public int betMultiplier = 1;
    public double creditDivisor = 1.0;
    public int maxWinMultiplier = 10000;
    public int minWinMultiplier = 10;
    public int initialFreeSpins = 12;
    public bool freeGamesEnabled;
    public bool freeGamesRetrigger;
    public double freeGamesMultiplier = 1;
    public int freeGamesSpinsCount;
    public int freeGamesMaxSpins;
    public int freeGamesTriggerCount = 3;
    public int freeGamesRetriggerSpinsCount;
    public ExtraSpinsData extraSpinsData;

    // Rubber Ducky Loot
    public List<double> bonusPayOut;
    public int bonusMinForRespin = 2;
    public int bonusMinForFreeSpins = 3;
    public bool respinEnabled;
    public double respinExtraBonusChance;

    public ScatterFeature scatterFeature;
    public WildSubstitutionFeature wildSubstitution;
}

[Serializable]
internal class SymbolInfo
{
    public int id;
    public string name;
    public string group;
    public List<double> multipliers;
    public bool isWild;
    public bool isScatter;
    public int wildMultiplier = 1;
    public int minMatch;
}

#endregion

#region Player & Game State (Client Side)

[Serializable]
internal class PlayerData
{
    public double balance;
    public int currentBetIndex;
}

[Serializable]
internal class SpinResult
{
    public List<List<int>> resultMatrix;
    public double winAmount;
    public double grandTotalWin;
    public List<WinLine> winLines;
    public PlayerData playerData;
    public FreeSpinData freeSpinData;
    public ScatterData scatterData;
    public OverlayScatterData overlayScatterData;
    public Dictionary<string, int> stickyWilds;

    public int serverSpinsRemaining;
    public int serverSpinsUsed;
    public int serverTotalSpins;
    public double serverTotalRoundWin;
    public bool isRoundOver;
    public bool isRetriggered;
    public double totalBetAmount;

    public MoneyBagResultData moneyBagData;

    // Rubber Ducky Loot
    public double baseWin;
    public int bonusCount;
    public double scatterWinAmount;
    public bool respinTriggered;
    public List<List<int>> respinMatrix;     // screen after the respin, same layout as resultMatrix; null when there is no respin
    public List<int> heldBonusPositions;     // held Bonus cells on the first screen, flat index (row * reelCount + col)
    public List<int> heldBonusReels;         // distinct reel indexes that contain a held Bonus (whole reel stays on the respin)
    public bool freeSpinTriggered;           // 3+ Bonus on the final screen (also true for a retrigger)
    public int freeSpinsRemaining;
    public int freeSpinsTotal;
    public double freeSpinMultiplier = 1;
    public bool isFreeSpinResult;            // this spin was played as a free spin (backend multiplier above 1)
    public bool isFreeSpinRetrigger;         // trigger that happened during free spins
}

[Serializable]
internal class WinLine
{
    public int lineId;
    public int symbolId;
    public List<int> positions;
    public double winAmount;
}

[Serializable]
internal class FreeSpinData
{
    public bool isTriggered;
    public int spinsAwarded;
    public int remainingSpins;
    public bool isBought;
}

[Serializable]
internal class ScatterData
{
    public bool isTriggered;
    public int scatterCount;
    public double winAmount;
    public List<int> positions;
}

[Serializable]
internal class OverlayScatterData
{
    public bool isTriggered;
    public int count;
    public int extraSpins;
    public List<List<int>> positions;
}

[Serializable]
internal class MoneyBagResultData
{
    public bool triggered;
    public int pickedIndex;
    public List<int> revealed;
    public int creditsAwarded;
    public double winInCash;
}

#endregion

#region Platform Communication

[Serializable]
internal class AuthData
{
    public string token;
    public string socketURL;
    public string nameSpace;
}

#endregion

#region Enums

internal enum GameState
{
    Initializing,
    Idle,
    Spinning,
    Stopping,
    ShowingWin,
    FreeSpinMode
}

internal enum SpinSpeed
{
    Normal,
    Turbo,
    QuickSpin
}

internal enum WinPopupType
{
    RegularWin,
    BigWin,
    FreeSpinTrigger,
    MoneyBagCollect,
    FreeSpinComplete
}

#endregion

#region Helper Classes for Conversion

internal static class InitDataConverter
{
    internal static GameConfig ConvertToGameConfig(InitData serverData)
    {
        var config = new GameConfig
        {
            reelCount = (serverData?.gameData?.lines != null && serverData.gameData.lines.Count > 0 && serverData.gameData.lines[0] != null) ? serverData.gameData.lines[0].Count : 5,
            rowCount = 3,
            symbolCount = (serverData?.uiData?.paylines?.symbols != null) ? serverData.uiData.paylines.symbols.Count : 14,
            paylineCount = (serverData?.gameData != null) ? serverData.gameData.totalLines : 1,
            paylines = serverData?.gameData?.lines,
            availableBets = serverData?.gameData?.bets,
            creditDivisor = (serverData?.features != null && serverData.features.baseCoinValue > 0) ? serverData.features.baseCoinValue : 1.0,
            baseCoinValue = (serverData?.features != null && serverData.features.baseCoinValue > 0) ? serverData.features.baseCoinValue : 1.0,
            symbols = new List<SymbolInfo>()
        };

        if (serverData?.uiData?.paylines?.symbols != null)
        {
            foreach (var serverSymbol in serverData.uiData.paylines.symbols)
            {
                bool isWildSymbol = serverSymbol.group == "wild" || serverSymbol.name == "Wild" || serverSymbol.name == "Double";
                bool isScatterSymbol = serverSymbol.group == "scatter" || serverSymbol.name == "Scatter" || serverSymbol.name == "Bonus";

                var symbolInfo = new SymbolInfo
                {
                    id = serverSymbol.id,
                    name = serverSymbol.name,
                    group = !string.IsNullOrEmpty(serverSymbol.group) ? serverSymbol.group : serverSymbol.description,
                    multipliers = new List<double>(),
                    isWild = isWildSymbol,
                    isScatter = isScatterSymbol,
                    minMatch = serverSymbol.minMatch > 0 ? serverSymbol.minMatch
                        : (serverSymbol.multiplier != null && serverSymbol.multiplier.Count > 0 ? Math.Max(1, config.reelCount - serverSymbol.multiplier.Count + 1) : 3)
                };

                if (serverSymbol.multiplier != null && serverSymbol.multiplier.Count > 0)
                    symbolInfo.multipliers.AddRange(serverSymbol.multiplier);
                else
                    symbolInfo.multipliers.Add(serverSymbol.payout);

                // This game's backend sends multipliers lowest match first (3x, 4x, 5x); the symbol card expects 5x first
                symbolInfo.multipliers.Reverse();

                if (isWildSymbol) config.wildSymbolId = serverSymbol.id;
                if (isScatterSymbol) config.scatterSymbolId = serverSymbol.id;

                config.symbols.Add(symbolInfo);
            }
        }

        if (serverData?.features != null)
        {
            config.scatterFeature = serverData.features.scatter;
            config.wildSubstitution = serverData.features.wildSubstitution;
            config.betMultiplier = serverData.features.betMultiplier > 0 ? serverData.features.betMultiplier : 1;
            config.maxWinMultiplier = serverData.features.maxWinMultiplier;
            config.minWinMultiplier = serverData.features.minWinMultiplier;

            config.scatterSymbolId = serverData.features.scatter?.scatterSymbolId ?? config.scatterSymbolId;
            config.wildSymbolId = serverData.features.wildSubstitution?.wildSymbolId ?? config.wildSymbolId;

            if (serverData.features.freeGames != null)
            {
                var fgf = serverData.features.freeGames;
                config.initialFreeSpins = fgf.spinsCount > 0 ? fgf.spinsCount : fgf.maxTotalFreeGames;
                config.freeGamesEnabled = fgf.enabled;
                config.freeGamesRetrigger = fgf.retrigger;
                config.freeGamesMultiplier = fgf.multiplier > 0 ? fgf.multiplier : (fgf.payMultiplier > 0 ? fgf.payMultiplier : 1);
                config.freeGamesSpinsCount = fgf.spinsCount;
                config.freeGamesMaxSpins = fgf.maxFreeSpins;
                config.freeGamesTriggerCount = fgf.triggerCount > 0 ? fgf.triggerCount : 3;
                config.freeGamesRetriggerSpinsCount = fgf.retriggerSpinsCount;
            }

            // Rubber Ducky Loot
            var bonusFeature = serverData.features.bonus;
            if (bonusFeature != null)
            {
                config.bonusPayOut = bonusFeature.payOut;
                if (bonusFeature.minScatterTrigger > 0) config.bonusMinForRespin = bonusFeature.minScatterTrigger;
                if (bonusFeature.minFreeSpinTrigger > 0) config.bonusMinForFreeSpins = bonusFeature.minFreeSpinTrigger;
            }

            var respinFeature = serverData.features.redHotRespin;
            if (respinFeature != null)
            {
                config.respinEnabled = respinFeature.isEnabled;
                config.respinExtraBonusChance = respinFeature.extraBonusChance;
            }

            var freeSpinFeature = serverData.features.freeSpin;
            if (freeSpinFeature != null)
            {
                config.freeGamesEnabled = freeSpinFeature.isEnabled;
                config.initialFreeSpins = freeSpinFeature.count;
                config.freeGamesSpinsCount = freeSpinFeature.count;
                config.freeGamesMultiplier = freeSpinFeature.multiplier > 0 ? freeSpinFeature.multiplier : 1;
                config.freeGamesTriggerCount = config.bonusMinForFreeSpins;
                // Seen in the backend logs: 3+ Bonus during free spins add the same count again, with no cap
                config.freeGamesRetrigger = true;
                config.freeGamesRetriggerSpinsCount = freeSpinFeature.count;
            }
        }

        return config;
    }

    internal static PlayerData ConvertToPlayerData(ServerPlayer serverPlayer, int defaultBetIndex = 0)
    {
        return new PlayerData
        {
            balance = serverPlayer != null ? serverPlayer.balance : 0,
            currentBetIndex = defaultBetIndex
        };
    }

    internal static SpinResult ConvertServerResponseToSpinResult(ServerSpinResponse serverResponse, double currentBalance, double betAmount, GameConfig gameConfig)
    {
        double winAmountVal = 0;
        if (serverResponse.payload != null)
        {
            winAmountVal = Math.Round(serverResponse.payload.winAmount > 0 ? serverResponse.payload.winAmount : serverResponse.payload.totalWin, 2);
        }

        double totalPay = (gameConfig != null && gameConfig.creditDivisor > 0) ? betAmount * gameConfig.creditDivisor : betAmount;
        double newBalance = serverResponse.player?.balance ?? CalculateNewBalance(currentBalance, totalPay, winAmountVal);

        int spinsRemaining = 0;
        int spinsUsed = 0;
        int totalSpins = 0;
        double totalRoundWin = 0;
        bool isRoundOver = false;

        if (serverResponse.payload?.freeGames != null)
        {
            var fg = serverResponse.payload.freeGames;
            spinsRemaining = fg.spinsRemaining;
            totalSpins = fg.totalSpins;
            spinsUsed = Math.Max(0, fg.totalSpins - fg.spinsRemaining);
            totalRoundWin = fg.totalWinCash;
            isRoundOver = fg.totalSpins > 0 && fg.spinsRemaining == 0;
            UnityEngine.Debug.Log($"[FG] triggered={fg.triggered} active={fg.active} remaining={fg.spinsRemaining}/{fg.totalSpins} used={spinsUsed} totalWinCash={fg.totalWinCash} x{fg.multiplier} roundOver={isRoundOver} retriggered={fg.retriggered}");
        }
        else if (serverResponse.payload != null)
        {
            isRoundOver = serverResponse.payload.isRoundOver;
            totalRoundWin = serverResponse.payload.totalRoundWin;
        }

        double featureWins = 0;
        if (serverResponse.payload != null)
        {
            if (serverResponse.payload.moneyBag?.result != null)
            {
                featureWins += serverResponse.payload.moneyBag.result.winInCash;
            }
        }

        double grandTotalWinVal = (serverResponse.payload != null && serverResponse.payload.grandTotalWin > 0)
            ? serverResponse.payload.grandTotalWin
            : Math.Max(winAmountVal, featureWins);

        int reelCountForScatter = gameConfig != null ? gameConfig.reelCount : 3;
        var combinedWinLines = ConvertWinningLines(serverResponse.payload?.lineWins ?? serverResponse.payload?.winningLines, serverResponse.payload?.waysWins, gameConfig);

        ResultScatter scatterInfo = serverResponse.payload?.features?.scatter;
        bool scatterTriggered = scatterInfo != null && scatterInfo.triggered;
        List<int> scatterFlatPositions = scatterTriggered ? FlattenPositions(scatterInfo.positions, reelCountForScatter) : null;

        if (scatterTriggered && scatterFlatPositions != null && scatterFlatPositions.Count > 0)
        {
            combinedWinLines.Add(new WinLine
            {
                lineId = -1,
                symbolId = gameConfig != null ? gameConfig.scatterSymbolId : 0,
                positions = scatterFlatPositions,
                winAmount = scatterInfo.award
            });
        }

        // Rubber Ducky Loot: scatterWin is a plain number with no positions; the Bonus cells are found in the matrix
        double scatterWinAmount = serverResponse.payload != null ? serverResponse.payload.scatterWin : 0;
        if (scatterWinAmount > 0)
        {
            int scatterId = gameConfig != null ? gameConfig.scatterSymbolId : 0;
            var scatterMatrix = ConvertReelsToMatrix(serverResponse.payload?.reels, serverResponse.payload?.respinMatrix ?? serverResponse.matrix, serverResponse.payload?.waysWins, gameConfig);
            List<int> scatterWinFlatPositions = new List<int>();
            for (int col = 0; col < scatterMatrix.Count; col++)
            {
                for (int row = 0; row < scatterMatrix[col].Count; row++)
                {
                    if (scatterMatrix[col][row] == scatterId)
                        scatterWinFlatPositions.Add(row * reelCountForScatter + col);
                }
            }
            if (scatterWinFlatPositions.Count > 0)
            {
                combinedWinLines.Add(new WinLine
                {
                    lineId = -1,
                    symbolId = scatterId,
                    positions = scatterWinFlatPositions,
                    winAmount = Math.Round(scatterWinAmount, 2)
                });
            }
        }

        // Rubber Ducky Loot: respin screen, held Bonus cells and free spin state
        var rdPayload = serverResponse.payload;
        List<List<int>> respinMatrixConverted = null;
        var heldBonusFlat = new List<int>();
        var heldBonusReelList = new List<int>();
        if (rdPayload != null && rdPayload.respinMatrix != null && rdPayload.respinMatrix.Count > 0)
        {
            respinMatrixConverted = ConvertReelsToMatrix(null, rdPayload.respinMatrix, null, gameConfig);
        }
        if (rdPayload != null && rdPayload.heldBonusPositions != null)
        {
            foreach (var held in rdPayload.heldBonusPositions)
            {
                if (held != null && held.Count >= 2)
                {
                    heldBonusFlat.Add(held[0] * reelCountForScatter + held[1]);
                    if (!heldBonusReelList.Contains(held[1])) heldBonusReelList.Add(held[1]);
                }
            }
        }
        double fsMultiplier = (rdPayload != null && rdPayload.freeSpinMultiplier > 0) ? rdPayload.freeSpinMultiplier : 1;
        // Free spins carry the x3 multiplier and normal spins send 1. freeSpinsTotal stays at its old value after a round, so it is not used for this.
        bool isFsResult = fsMultiplier > 1;
        bool fsTriggered = rdPayload != null && rdPayload.freeSpinTriggered;

        var result = new SpinResult
        {
            resultMatrix = ConvertReelsToMatrix(serverResponse.payload?.reels, serverResponse.matrix, serverResponse.payload?.waysWins, gameConfig),
            winAmount = winAmountVal,
            grandTotalWin = grandTotalWinVal,
            winLines = combinedWinLines,

            playerData = new PlayerData
            {
                balance = newBalance,
                currentBetIndex = 0
            },

            freeSpinData = (serverResponse.payload?.freeGames != null && serverResponse.payload.freeGames.triggered)
                ? new FreeSpinData
                {
                    isTriggered = true,
                    spinsAwarded = serverResponse.payload.freeGames.totalSpins,
                    remainingSpins = serverResponse.payload.freeGames.spinsRemaining,
                    isBought = false
                }
                : null,

            scatterData = scatterTriggered
                ? new ScatterData
                {
                    isTriggered = true,
                    scatterCount = scatterInfo.scatterCount,
                    winAmount = scatterInfo.award,
                    positions = scatterFlatPositions
                }
                : null,

            overlayScatterData = null,
            stickyWilds = null,

            serverSpinsRemaining = spinsRemaining,
            serverSpinsUsed = spinsUsed,
            serverTotalSpins = totalSpins,
            serverTotalRoundWin = totalRoundWin,
            isRoundOver = isRoundOver,
            isRetriggered = serverResponse.payload?.freeGames != null && serverResponse.payload.freeGames.retriggered,
            totalBetAmount = serverResponse.payload != null ? serverResponse.payload.totalBetAmount : 0,

            moneyBagData = (serverResponse.payload?.moneyBag != null && serverResponse.payload.moneyBag.triggered && serverResponse.payload.moneyBag.result != null)
                ? new MoneyBagResultData
                {
                    triggered = true,
                    pickedIndex = serverResponse.payload.moneyBag.result.pickedIndex,
                    revealed = serverResponse.payload.moneyBag.result.revealed,
                    creditsAwarded = serverResponse.payload.moneyBag.result.creditsAwarded,
                    winInCash = serverResponse.payload.moneyBag.result.winInCash
                }
                : null,

            // Rubber Ducky Loot
            baseWin = rdPayload != null ? Math.Round(rdPayload.baseWin, 2) : 0,
            bonusCount = rdPayload != null ? rdPayload.bonusCount : 0,
            scatterWinAmount = Math.Round(scatterWinAmount, 2),
            respinTriggered = rdPayload != null && rdPayload.respinTriggered,
            respinMatrix = respinMatrixConverted,
            heldBonusPositions = heldBonusFlat,
            heldBonusReels = heldBonusReelList,
            freeSpinTriggered = fsTriggered,
            freeSpinsRemaining = rdPayload != null ? rdPayload.freeSpinsRemaining : 0,
            freeSpinsTotal = rdPayload != null ? rdPayload.freeSpinsTotal : 0,
            freeSpinMultiplier = fsMultiplier,
            isFreeSpinResult = isFsResult,
            isFreeSpinRetrigger = fsTriggered && isFsResult
        };

        return result;
    }

    private static List<List<int>> ConvertReelsToMatrix(List<List<string>> serverReels, List<List<string>> serverMatrix, List<ServerWaysWin> waysWins, GameConfig gameConfig)
    {
        var sourceReels = serverMatrix ?? serverReels;
        int rowCount = gameConfig != null ? gameConfig.rowCount : 3;
        int reelCount = gameConfig != null ? gameConfig.reelCount : 3;

        if (sourceReels == null || sourceReels.Count == 0)
        {
            UnityEngine.Debug.LogError("Invalid server reels/matrix: sourceReels is null or empty");
            return GenerateDefaultMatrix(rowCount, reelCount);
        }

        int totalRows = sourceReels.Count;
        int totalCols = sourceReels[0].Count;

        var matrix = new List<List<int>>();

        for (int col = 0; col < totalCols; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < totalRows; row++)
            {
                if (col < sourceReels[row].Count)
                {
                    string symbolStr = sourceReels[row][col];
                    if (int.TryParse(symbolStr, out int symbolId))
                    {
                        column.Add(symbolId);
                    }
                    else
                    {
                        column.Add(0);
                    }
                }
                else
                {
                    column.Add(0);
                }
            }
            matrix.Add(column);
        }

        return matrix;
    }

    private static List<List<int>> GenerateDefaultMatrix(int rowCount = 3, int reelCount = 3)
    {
        var matrix = new List<List<int>>();
        for (int col = 0; col < reelCount; col++)
        {
            var column = new List<int>();
            for (int row = 0; row < rowCount; row++)
            {
                column.Add(0);
            }
            matrix.Add(column);
        }
        return matrix;
    }

    private static List<int> FlattenPositions(List<List<int>> positions, int reelCount)
    {
        var flat = new List<int>();
        if (positions == null) return flat;
        foreach (var pos in positions)
        {
            if (pos != null && pos.Count >= 2)
            {
                flat.Add(pos[0] * reelCount + pos[1]);
            }
        }
        return flat;
    }

    private static List<int> FlattenPositionObjects(object positions, int reelCount)
    {
        var flat = new List<int>();
        if (positions is Newtonsoft.Json.Linq.JArray arr)
        {
            foreach (var item in arr)
            {
                if (item is Newtonsoft.Json.Linq.JObject obj && obj["position"] is Newtonsoft.Json.Linq.JArray p && p.Count >= 2)
                {
                    flat.Add((int)p[0] * reelCount + (int)p[1]);
                }
            }
        }
        return flat;
    }

    private static List<WinLine> ConvertWinningLines(List<ServerWinLine> serverWinLines, List<ServerWaysWin> serverWaysWins, GameConfig gameConfig)
    {
        var winLines = new List<WinLine>();
        int reelCount = gameConfig != null ? gameConfig.reelCount : 3;

        if (serverWinLines != null && serverWinLines.Count > 0)
        {
            int index = 0;
            foreach (var line in serverWinLines)
            {
                var flatPositions = new List<int>();
                if (line.matchedPositions != null && line.matchedPositions.Count > 0)
                {
                    foreach (var pos in line.matchedPositions)
                    {
                        int flatIndex = pos.row * reelCount + pos.col;
                        flatPositions.Add(flatIndex);
                    }
                }
                else if (line.positions != null)
                {
                    if (line.positions is Newtonsoft.Json.Linq.JArray jArr)
                    {
                        foreach (var item in jArr)
                        {
                            if (item is Newtonsoft.Json.Linq.JArray subArr && subArr.Count >= 2)
                            {
                                int row = (int)subArr[0];
                                int col = (int)subArr[1];
                                flatPositions.Add(row * reelCount + col);
                            }
                            else if (item is Newtonsoft.Json.Linq.JArray subArr1 && subArr1.Count == 1)
                            {
                                flatPositions.Add((int)subArr1[0]);
                            }
                            else if (item is Newtonsoft.Json.Linq.JObject posObj && posObj["position"] is Newtonsoft.Json.Linq.JArray posArr && posArr.Count >= 2)
                            {
                                flatPositions.Add((int)posArr[0] * reelCount + (int)posArr[1]);
                            }
                            else if (int.TryParse(item.ToString(), out int pVal))
                            {
                                flatPositions.Add(pVal);
                            }
                        }
                    }
                    else if (line.positions is List<List<int>> list2D)
                    {
                        foreach (var pair in list2D)
                        {
                            if (pair.Count >= 2)
                            {
                                int row = pair[0];
                                int col = pair[1];
                                flatPositions.Add(row * reelCount + col);
                            }
                            else if (pair.Count == 1)
                            {
                                flatPositions.Add(pair[0]);
                            }
                        }
                    }
                    else if (line.positions is List<int> list1D)
                    {
                        flatPositions.AddRange(list1D);
                    }
                }

                int effectiveLineId = line.lineIndex >= 0 ? line.lineIndex : (line.lineId >= 0 ? line.lineId : index++);
                double effectiveWinAmount = Math.Round(line.payout > 0 ? line.payout : line.winAmount, 2);

                winLines.Add(new WinLine
                {
                    lineId = effectiveLineId,
                    symbolId = line.symbolId,
                    positions = flatPositions,
                    winAmount = effectiveWinAmount
                });
            }
            return winLines;
        }

        if (serverWaysWins != null && serverWaysWins.Count > 0)
        {
            int index = 0;
            foreach (var waysWin in serverWaysWins)
            {
                var flatPositions = new List<int>();
                if (waysWin.matchedPositions != null)
                {
                    foreach (var pos in waysWin.matchedPositions)
                    {
                        int flatIndex = pos.row * reelCount + pos.col;
                        flatPositions.Add(flatIndex);
                    }
                }

                winLines.Add(new WinLine
                {
                    lineId = index++,
                    symbolId = waysWin.symbolId,
                    positions = flatPositions,
                    winAmount = waysWin.winInCash
                });
            }
        }

        return winLines;
    }

    private static double CalculateNewBalance(double currentBalance, double totalPay, double winAmount)
    {
        return currentBalance + winAmount;
    }
}

#endregion