using System;
using System.Collections.Generic;
using System.Linq;

public static class MinimaxAIController
{
    // 최대 탐색 깊이 (미니맥스)
    private static readonly int maxDepth = 4;

    // 패턴 및 가중치 데이터 통합 관리
    // 각 항목은 패턴 배열과 그에 해당하는 평가 가중치를 의미합니다.
    private static readonly Dictionary<string, (string[] Patterns, float Weight)> PatternData = new Dictionary<string, (string[], float)>
    {
        // 흑돌 (o) 패턴
        { "o_OpenFour",     (new[] { "xoooo", "oooox" },                        95000) },  // 즉시 승리 직전
        { "o_ClosedFour",   (new[] { "-oooo", "oooo-" },                        9000) },   // 상대가 막아야 함
        { "o_SplitFour",    (new[] { "ooxoo", "oxooo", "oooxo" },           93000) },  // SplitFour 가중치 대폭 상향
        { "o_OpenThree",    (new[] { "xooox" },                                 3000) },
        { "o_DangerousThree",(new[] { "x-oox", "xo-ox", "xxoox", "xoxox", "ooxox" },  4000) },
        { "o_SplitThree",   (new[] { "oxoxo", "oxxoo", "ooxxo", "oxoo", "ooxo" },   500) }, // 가중치 낮게 유지


        // 백돌 (-) 패턴 (AI 자신)
        { "-_OpenFour",     (new[] { "x----x" },                         94000) }, // 즉시 승리 직전
        { "-_ClosedFour",   (new[] { "---- ", " ----" },        92000) }, // 상대가 막아야함.
        {"-_SplitFour",     (new [] {"--x--","-x---","---x-"},           91000) }, // SplitFour 가중치 대폭 상향
        { "-_OpenThree",    (new[] { "x---x" },                            2000) },
        { "-_DangerousThree",(new[] { "x--ox", "x-o-x", "xx--x", "x-xox", "--xox" },  2500) },
        { "-_SplitThree",   (new[] { "-x-x-", "-xx--", "--xx-", "-x--", "--x-" },  400) }, // 가중치 낮게 유지
    };

    private static readonly Dictionary<string, float> Weights = new Dictionary<string, float>
    {
        { "Win", 100000 },       // 즉시 승리
        { "DoubleThree_o", 90000}, // 4-3과 유사
        {"DoubleThree_-", 89000 }  // 4-3과 유사
    };
    #region 후보 이동 및 착수 결정

    /// <summary>
    /// 보드에서 후보 이동(주변에 돌이 있는 빈 칸)을 생성합니다.
    /// </summary>
    private static IEnumerable<(int row, int col)> GetCandidateMoves(GameManager.PlayerType[,] board)
{
    int rows = board.GetLength(0), cols = board.GetLength(1);
    var candidates = new HashSet<(int row, int col)>();
    int radius;

    // AI(백돌)의 첫 수인지 확인
    bool isAIFirstMove = true;
    int blackStoneRow = -1, blackStoneCol = -1; // 첫 번째 흑돌의 위치 저장
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (board[r, c] == GameManager.PlayerType.PlayerB) // 백돌이 이미 놓여 있으면 첫 수가 아님
            {
                isAIFirstMove = false;
                break;
            }
            if (board[r, c] == GameManager.PlayerType.PlayerA) // 흑돌 위치 저장
            {
                blackStoneRow = r;
                blackStoneCol = c;
            }
        }
        if (!isAIFirstMove) break;
    }

    if (isAIFirstMove)
    {
        // AI의 첫 수일 경우: 첫 번째 흑돌 주변 2칸 이내를 후보로
        radius = 2;
        if (blackStoneRow != -1) // 흑돌 위치를 찾았을 때만
        {
            for (int dr = -radius; dr <= radius; dr++)
            {
                for (int dc = -radius; dc <= radius; dc++)
                {
                    int newRow = blackStoneRow + dr;
                    int newCol = blackStoneCol + dc;
                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols && board[newRow, newCol] == GameManager.PlayerType.None)
                    {
                        candidates.Add((newRow, newCol));
                    }
                }
            }
        }
    }
    else
    {
        // AI의 첫 수가 아닐 경우: 기존 로직 (radius = 4)
        radius = 4;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (board[r, c] != GameManager.PlayerType.None)
                {
                    for (int dr = -radius; dr <= radius; dr++)
                    {
                        for (int dc = -radius; dc <= radius; dc++)
                        {
                            int newRow = r + dr, newCol = c + dc;
                            if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols && board[newRow, newCol] == GameManager.PlayerType.None)
                            {
                                candidates.Add((newRow, newCol));
                            }
                        }
                    }
                }
            }
        }
    }

    // 후보 리스트를 무작위로 섞기 (Random Shuffle)
    var shuffledCandidates = candidates.OrderBy(x => Guid.NewGuid()).ToList();
    return shuffledCandidates;
}

    /// <summary>
    /// 최적의 착수를 결정합니다.
    /// 후보 수마다 평가를 진행하고, 즉시 승리(또는 상대 승리 차단) 조건을 만족하면 바로 반환합니다.
    /// </summary>
    public static (int row, int col)? GetBestMove(GameManager.PlayerType[,] board)
    {
        float bestScore = float.MinValue;
        (int row, int col)? bestMove = null;

        foreach (var move in GetCandidateMoves(board))
        {
            float score = EvaluateCandidateMove(board, move);
            if (score >= Weights["Win"]) // 즉시 승리 또는 상대 승리 차단 조건
                return move;
            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }
        return bestMove;
    }

    /// <summary>
    /// 후보 수에 대해 공격(자신 돌을 둔 후)와 수비(상대 돌을 둔 후) 점수를 각각 평가하여 높은 점수를 반환합니다.
    /// </summary>
    private static float EvaluateCandidateMove(GameManager.PlayerType[,] board, (int row, int col) move)
    {
        float offensiveScore = EvaluateMoveScore(board, move, GameManager.PlayerType.PlayerB); // AI(백돌)
        float defensiveScore = EvaluateMoveScore(board, move, GameManager.PlayerType.PlayerA); // 상대(흑돌)
        return Math.Max(offensiveScore, defensiveScore);
    }

    /// <summary>
    /// 후보 칸에 주어진 플레이어의 돌을 두었을 때의 점수를 계산합니다.
    /// 승리 조건을 우선 체크하고, 그 외에는 등록된 패턴들을 검사합니다.
    /// </summary>
    private static float EvaluateMoveScore(GameManager.PlayerType[,] board, (int row, int col) move, GameManager.PlayerType player)
    {
        float score = 0;
        board[move.row, move.col] = player; // 임시 배치

        if (CheckGameWin(player, board))
        {
            score = Weights["Win"];
        }
        else
        {
            // 등록된 각 패턴에 대해 검사합니다.
            foreach (var key in PatternData.Keys)
            {
                var patternInfo = PatternData[key];
                if (CheckPatterns(board, move, player, patternInfo.Patterns, 3))
                {
                    score = Math.Max(score, patternInfo.Weight);
                }
                // 추가 조건: 상대의 경우 "OpenThree" 패턴과 닫힌4 위협을 함께 평가
                else if (key == "OpenThree" && player == GameManager.PlayerType.PlayerA && HasClosedFourAt(board, move, player))
                {
                    score = Math.Max(score, Weights["BlockedClosedFour"]);
                }
            }
        }

        board[move.row, move.col] = GameManager.PlayerType.None; // 상태 복구
        return score;
    }

    #endregion
    #region 패턴 검사 및 문자열 생성

    /// <summary>
    /// 주어진 위치 및 방향에서, 지정된 패턴 배열이 보이는지 확인합니다.
    /// 해당 방향은 4방향(가로, 세로, 두 대각선)을 검사하며, 양쪽 정보를 포함합니다.
    /// </summary>
    private static bool CheckPatterns(GameManager.PlayerType[,] board, (int row, int col) move, GameManager.PlayerType player, string[] patterns, int range)
    {
        if (patterns == null)
            return false;

        int[,] directions = new int[,] { { 0, 1 }, { 1, 0 }, { 1, 1 }, { -1, 1 } };
        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int dr = directions[i, 0], dc = directions[i, 1];
            string line = GetLine(board, move.row, move.col, dr, dc, player, range);
            foreach (var pattern in patterns)
            {
                if (line.Contains(pattern))
                    return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 중심 위치 (row, col)에서, 지정된 방향 (dr, dc)으로 양쪽 range 셀을 포함한 문자열을 생성합니다.
    /// 'o'는 지정 플레이어의 돌, 'x'는 빈 칸, '-'는 상대 돌 또는 범위 밖을 의미합니다.
    /// </summary>
    private static string GetLine(GameManager.PlayerType[,] board, int row, int col, int dr, int dc, GameManager.PlayerType player, int range)
    {
        int len = 2 * range + 1;
        char[] line = new char[len];
        int rows = board.GetLength(0), cols = board.GetLength(1);
        for (int i = 0; i < len; i++)
        {
            int r = row + (i - range) * dr;
            int c = col + (i - range) * dc;
            if (r < 0 || r >= rows || c < 0 || c >= cols)
                line[i] = '-';
            else if (board[r, c] == player)
                line[i] = 'o';
            else if (board[r, c] == GameManager.PlayerType.None)
                line[i] = 'x';
            else
                line[i] = '-';
        }
        return new string(line);
    }

#endregion
#region 승리 검사

    /// <summary>
    /// 주어진 플레이어의 승리 여부를 검사합니다.
    /// 가로, 세로, 우하향 대각선, 우상향 대각선을 모두 확인합니다.
    /// </summary>
    private static bool CheckGameWin(GameManager.PlayerType player, GameManager.PlayerType[,] board)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        int winCount = 5;
        return CheckDirectionalWin(board, player, winCount, (r, c, i) => (r, c + i)) ||      // 가로
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r + i, c)) ||      // 세로
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r + i, c + i)) ||  // 우하향 대각선
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r - i, c + i));    // 우상향 대각선
    }

    /// <summary>
    /// 지정된 방향 함수(direction)를 사용하여 승리 여부를 검사합니다.
    /// </summary>
    private static bool CheckDirectionalWin(GameManager.PlayerType[,] board, GameManager.PlayerType player, int winCount, Func<int, int, int, (int row, int col)> direction)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int count = 0;
                for (int i = 0; i < winCount; i++)
                {
                    var (newRow, newCol) = direction(r, c, i);
                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols &&
                        board[newRow, newCol] == player)
                    {
                        count++;
                        if (count == winCount)
                            return true;
                    }
                    else break;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// 닫힌4 (연속 4개 돌 중 적어도 한 쪽이 막힌 패턴)을 검사합니다.
    /// </summary>
    private static bool HasClosedFourAt(GameManager.PlayerType[,] board, (int row, int col) move, GameManager.PlayerType player)
    {
        int[,] directions = new int[,] { { 0, 1 }, { 1, 0 }, { 1, 1 }, { -1, 1 } };
        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int dr = directions[i, 0], dc = directions[i, 1];
            if (IsClosedFourInDirection(board, move.row, move.col, dr, dc, player))
                return true;
        }
        return false;
    }

    /// <summary>
    /// 지정된 방향에서 닫힌4 패턴을 검사합니다.
    /// </summary>
    private static bool IsClosedFourInDirection(GameManager.PlayerType[,] board, int row, int col, int dr, int dc, GameManager.PlayerType player)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        int count = 0;
        int startR = row, startC = col;

        // 반대 방향으로 확장하여 시작점을 찾음.
        while (startR - dr >= 0 && startR - dr < rows &&
               startC - dc >= 0 && startC - dc < cols &&
               board[startR - dr, startC - dc] == player)
        {
            startR -= dr;
            startC -= dc;
        }

        int rTemp = startR, cTemp = startC;
        // 지정 방향으로 연속 돌 개수를 센다.
        while (rTemp >= 0 && rTemp < rows &&
               cTemp >= 0 && cTemp < cols &&
               board[rTemp, cTemp] == player)
        {
            count++;
            rTemp += dr;
            cTemp += dc;
        }

        if (count != 4)
            return false;

        // 양쪽 끝 칸이 빈 칸이 아니라면 블록된 것으로 판단.
        bool leftBlocked = !(startR - dr >= 0 && startR - dr < rows &&
                             startC - dc >= 0 && startC - dc < cols &&
                             board[startR - dr, startC - dc] == GameManager.PlayerType.None);
        bool rightBlocked = !(rTemp >= 0 && rTemp < rows &&
                              cTemp >= 0 && cTemp < cols &&
                              board[rTemp, cTemp] == GameManager.PlayerType.None);

        return (leftBlocked || rightBlocked);
    }

    #endregion
    #region 보드 평가 및 미니맥스

    /// <summary>
    /// 전체 보드의 상태를 평가합니다.
    /// AI와 상대의 단순 연속 돌 패턴 점수를 비교하여 최종 평가 점수를 반환합니다.
    /// </summary>
    private static float EvaluateBoard_Final(GameManager.PlayerType[,] board)
    {
        float score = 0;
        score += EvaluatePatterns(board, GameManager.PlayerType.PlayerB); // AI 점수
        score -= EvaluatePatterns(board, GameManager.PlayerType.PlayerA); // 상대 점수
        return score;
    }

    /// <summary>
    /// 지정 플레이어의 단순 연속 돌 패턴 점수를 계산합니다.
    /// </summary>
    private static float EvaluatePatterns(GameManager.PlayerType[,] board, GameManager.PlayerType player)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        float localScore = 0;
        for (int r = 0; r < rows; r++)
        {
            int consecutive = 0;
            for (int c = 0; c < cols; c++)
            {
                if (board[r, c] == player)
                    consecutive++;
                else
                {
                    if (consecutive > 0)
                        localScore += GetPatternScore(consecutive);
                    consecutive = 0;
                }
            }
            if (consecutive > 0)
                localScore += GetPatternScore(consecutive);
        }
        return localScore;
    }

    /// <summary>
    /// 연속된 돌의 개수에 따라 점수를 계산합니다.
    /// </summary>
    private static float GetPatternScore(int consecutive)
    {
        return consecutive switch
        {
            2 => 10,
            3 => 100,
            4 => 1000,
            _ => 0,
        };
    }

    /// <summary>
    /// 미니맥스 알고리즘을 통해 최적의 수에 대한 점수를 재귀적으로 계산합니다.
    /// </summary>
    private static float DoMinimax(GameManager.PlayerType[,] board, int depth, bool isMaximizing)
    {
        if (CheckGameWin(GameManager.PlayerType.PlayerA, board))
            return -10000 + depth;
        if (CheckGameWin(GameManager.PlayerType.PlayerB, board))
            return 10000 - depth;
        if (depth >= maxDepth)
            return EvaluateBoard_Final(board);

        float bestScore;
        if (isMaximizing)
        {
            bestScore = float.MinValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = GameManager.PlayerType.PlayerB;
                float score = DoMinimax(board, depth + 1, false);
                board[move.row, move.col] = GameManager.PlayerType.None;
                bestScore = Math.Max(bestScore, score);
            }
        }
        else
        {
            bestScore = float.MaxValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = GameManager.PlayerType.PlayerA;
                float score = DoMinimax(board, depth + 1, true);
                board[move.row, move.col] = GameManager.PlayerType.None;
                bestScore = Math.Min(bestScore, score);
            }
        }
        return bestScore;
    }

    #endregion
}