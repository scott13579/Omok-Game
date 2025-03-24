using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine; // Random 함수 사용. Unity 프로젝트가 아니면 System.Random 사용

public static class MinimaxAIController
{
    // 난이도 열거형
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    // 난이도별 maxDepth 설정
    private static int GetMaxDepth(DifficultyLevel difficulty)
    {
        switch (difficulty)
        {
            case DifficultyLevel.Easy:
                return 2;
            case DifficultyLevel.Medium:
                return 3;
            case DifficultyLevel.Hard:
                return 4;
            default:
                return 4;
        }
    }

    // 난이도별 평가 가중치
    private static readonly Dictionary<DifficultyLevel, Dictionary<string, float>> DifficultyWeights = new Dictionary<DifficultyLevel, Dictionary<string, float>>
    {
        { DifficultyLevel.Easy, new Dictionary<string, float>
            {
                { "Win", 50000 },
                { "BlockedClosedFour", 25000 },
                { "Opponent_OpenThree", 500 }
            }
        },
        { DifficultyLevel.Medium, new Dictionary<string, float>
            {
                { "Win", 100000 },
                { "BlockedClosedFour", 50000 },
                { "Opponent_OpenThree", 1000 }
            }
        },
        { DifficultyLevel.Hard, new Dictionary<string, float>
            {
                { "Win", 100000 },
                { "BlockedClosedFour", 50000 },
                { "Opponent_OpenThree", 1000 }
            }
        }
    };

    // 난이도별 실수 확률
    private static float GetMistakeProbability(DifficultyLevel difficulty)
    {
        switch (difficulty)
        {
            case DifficultyLevel.Easy:
                return 0.4f; // 40% 확률로 실수
            case DifficultyLevel.Medium:
                return 0.1f; // 10% 확률로 실수
            case DifficultyLevel.Hard:
                return 0f;   // 실수 없음
            default:
                return 0f;
        }
    }

    // 패턴 및 가중치 데이터 (기존과 동일)
    private static readonly Dictionary<string, (string[] Patterns, float Weight)> PatternData = new Dictionary<string, (string[], float)>
    {
        { "OpenThree",    (new[] { "ooo" },                             3000) },
        { "SplitThree",   (new[] { "oxoxo", "oxxoo", "ooxxo", "oxoo", "ooxo" }, 2000) },
        { "SplitFour",    (new[] { "ooxoo", "oxooo", "oooxo" },           40000) }
    };
    #region 후보 이동 및 착수 결정

    private static IEnumerable<(int row, int col)> GetCandidateMoves(GameManager.PlayerType[,] board)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        var candidates = new HashSet<(int row, int col)>();
        int radius = 4;  // 탐색 반경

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
                            if (newRow >= 0 && newRow < rows &&
                                newCol >= 0 && newCol < cols &&
                                board[newRow, newCol] == GameManager.PlayerType.None)
                            {
                                candidates.Add((newRow, newCol));
                            }
                        }
                    }
                }
            }
        }
        return candidates;
    }


    public static (int row, int col)? GetBestMove(GameManager.PlayerType[,] board, DifficultyLevel difficulty)
    {
        float bestScore = float.MinValue;
        (int row, int col)? bestMove = null; // 사용되지 않음
        List<(int row, int col)> bestMoves = new List<(int row, int col)>(); // 최고 점수를 가진 수들을 저장

        foreach (var move in GetCandidateMoves(board))
        {
            float score = DoMinimax(board, 0, true, difficulty); // 난이도 정보 전달
            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear(); // 더 높은 점수를 찾으면 리스트 초기화
                bestMoves.Add(move);
            }
            else if (score == bestScore) // 동일한 최고 점수면 리스트에 추가
            {
                bestMoves.Add(move);
            }
        }

        // 실수 확률 적용
        if (UnityEngine.Random.Range(0f, 1f) < GetMistakeProbability(difficulty))
        {
            var candidateMoves = GetCandidateMoves(board).ToList(); // 모든 후보 리스트 가져오기
            if (candidateMoves.Count > 0) // 후보가 있으면
            {
                return candidateMoves[UnityEngine.Random.Range(0, candidateMoves.Count)]; // 무작위 선택
            }
            else
            {
                return null; // 후보가 없으면 null
            }
        }
        else // 실수를 안 할 때
        {
            if (bestMoves.Count > 0) // 최고 점수를 갖는 후보들이 있으면
            {
                return bestMoves[UnityEngine.Random.Range(0, bestMoves.Count)]; // 그 중에서 무작위 선택
            }
            else
            {
                return null; // 최고 점수 후보도 없으면 null
            }
        }
    }

    #endregion
    #region 보드 평가 및 미니맥스
    private static float EvaluateCandidateMove(GameManager.PlayerType[,] board, (int row, int col) move, DifficultyLevel difficulty)
    {
        float offensiveScore = EvaluateMoveScore(board, move, GameManager.PlayerType.PlayerB, difficulty); // AI
        float defensiveScore = EvaluateMoveScore(board, move, GameManager.PlayerType.PlayerA, difficulty); // 상대
        return Math.Max(offensiveScore, defensiveScore);
    }

    private static float EvaluateMoveScore(GameManager.PlayerType[,] board, (int row, int col) move, GameManager.PlayerType player, DifficultyLevel difficulty)
    {
        float score = 0;
        board[move.row, move.col] = player; // 임시 배치

        var weights = DifficultyWeights[difficulty]; // 난이도별 가중치 가져오기

        if (CheckGameWin(player, board)) // 승리 체크
        {
            score = weights["Win"]; // 난이도별 가중치 적용
        }
        else
        {
            foreach (var key in PatternData.Keys) // 패턴 체크
            {
                var patternInfo = PatternData[key];
                if (CheckPatterns(board, move, player, patternInfo.Patterns, 3))
                {
                    score = Math.Max(score, patternInfo.Weight); // 패턴 가중치는 난이도와 무관
                }
                else if (key == "OpenThree" && player == GameManager.PlayerType.PlayerA && HasClosedFourAt(board, move, player))
                {
                    score = Math.Max(score, weights["BlockedClosedFour"]); // 난이도별 가중치 적용
                }
            }
        }

        board[move.row, move.col] = GameManager.PlayerType.None; // 상태 복구
        return score;
    }

    private static float EvaluateBoard_Final(GameManager.PlayerType[,] board)
    {
        float score = 0;
        score += EvaluatePatterns(board, GameManager.PlayerType.PlayerB); // AI 점수
        score -= EvaluatePatterns(board, GameManager.PlayerType.PlayerA); // 상대 점수
        return score;
    }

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

    private static float DoMinimax(GameManager.PlayerType[,] board, int depth, bool isMaximizing, DifficultyLevel difficulty)
    {
        // 승리 조건 체크 (난이도와 무관하게 항상 동일)
        if (CheckGameWin(GameManager.PlayerType.PlayerA, board))
            return -10000 + depth;
        if (CheckGameWin(GameManager.PlayerType.PlayerB, board))
            return 10000 - depth;

        // 최대 깊이 도달
        if (depth >= GetMaxDepth(difficulty)) // 난이도별 maxDepth 사용
            return EvaluateBoard_Final(board);

        float bestScore;
        if (isMaximizing) // AI 턴
        {
            bestScore = float.MinValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = GameManager.PlayerType.PlayerB; // AI 돌 놓기
                float score = DoMinimax(board, depth + 1, false, difficulty); // 재귀 호출, 난이도 정보 전달
                board[move.row, move.col] = GameManager.PlayerType.None; // 원상 복구
                bestScore = Math.Max(bestScore, score); // 최대값 찾기
            }
        }
        else // 상대 턴
        {
            bestScore = float.MaxValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = GameManager.PlayerType.PlayerA; // 상대 돌 놓기
                float score = DoMinimax(board, depth + 1, true, difficulty); // 재귀 호출, 난이도 정보 전달
                board[move.row, move.col] = GameManager.PlayerType.None; // 원상 복구
                bestScore = Math.Min(bestScore, score);  //최소값 찾기
            }
        }
        return bestScore;
    }

    #endregion
    #region 패턴 검사 및 문자열 생성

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

    private static bool CheckGameWin(GameManager.PlayerType player, GameManager.PlayerType[,] board)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        int winCount = 5;
        return CheckDirectionalWin(board, player, winCount, (r, c, i) => (r, c + i)) ||      // 가로
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r + i, c)) ||      // 세로
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r + i, c + i)) ||  // 우하향 대각선
               CheckDirectionalWin(board, player, winCount, (r, c, i) => (r - i, c + i));    // 우상향 대각선
    }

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

    private static bool IsClosedFourInDirection(GameManager.PlayerType[,] board, int row, int col, int dr, int dc, GameManager.PlayerType player)
    {
        int rows = board.GetLength(0), cols = board.GetLength(1);
        int count = 0;
        int startR = row, startC = col;

        // 반대 방향으로 확장
        while (startR - dr >= 0 && startR - dr < rows &&
               startC - dc >= 0 && startC - dc < cols &&
               board[startR - dr, startC - dc] == player)
        {
            startR -= dr;
            startC -= dc;
        }

        int rTemp = startR, cTemp = startC;
        // 정방향으로 카운트
        while (rTemp >= 0 && rTemp < rows &&
               cTemp >= 0 && cTemp < cols &&
               board[rTemp, cTemp] == player)
        {
            count++;
            rTemp += dr;
            cTemp += dc;
        }

        if (count != 4) return false;

        // 블럭 여부 (양쪽 끝 확인)
        bool leftBlocked = !(startR - dr >= 0 && startR - dr < rows &&
                             startC - dc >= 0 && startC - dc < cols &&
                             board[startR - dr, startC - dc] == GameManager.PlayerType.None);
        bool rightBlocked = !(rTemp >= 0 && rTemp < rows &&
                              cTemp >= 0 && cTemp < cols &&
                              board[rTemp, cTemp] == GameManager.PlayerType.None);

        return (leftBlocked || rightBlocked); // 한쪽이라도 막히면 닫힌 4
    }

    #endregion
}