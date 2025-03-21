using System;
using System.Collections.Generic;

/*
 *추가해야할 사항
 * 1. 백돌 수비 전략
 * 2. 난이도 조절(공격,수비)
 */

public static class MinimaxAIController
{
    // 탐색 깊이 제한
    private static readonly int maxDepth = 4;

    /// <summary>
    /// 15x15 오목 보드에서 AI(백돌)의 최적 착수를 결정합니다.
    /// </summary>
    public static (int row, int col)? GetBestMove(Constants.PlayerType[,] board)
    {
        float bestScore = float.MinValue;
        (int row, int col)? bestMove = null;

        foreach (var move in GetCandidateMoves(board))
        {
            board[move.row, move.col] = Constants.PlayerType.PlayerB; // AI의 착수
            float score = DoMinimax(board, 0, isMaximizing: false);
            board[move.row, move.col] = Constants.PlayerType.None; // 백트래킹

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }


    /// <summary>
    /// 미니맥스 알고리즘.
    /// </summary>
    private static float DoMinimax(Constants.PlayerType[,] board, int depth, bool isMaximizing)
    {
        // 종료 조건: 승리, 깊이 제한
        if (CheckGameWin(Constants.PlayerType.PlayerA, board))
            return -10000 + depth;
        if (CheckGameWin(Constants.PlayerType.PlayerB, board))
            return 10000 - depth;
        if (depth >= maxDepth) // 보드 가득 찬 여부 체크 제거
            return EvaluateBoard(board);

        float bestScore;

        if (isMaximizing)
        {
            bestScore = float.MinValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = Constants.PlayerType.PlayerB;
                float score = DoMinimax(board, depth + 1, isMaximizing: false);
                board[move.row, move.col] = Constants.PlayerType.None;
                bestScore = Math.Max(bestScore, score);
            }
        }
        else
        {
            bestScore = float.MaxValue;
            foreach (var move in GetCandidateMoves(board))
            {
                board[move.row, move.col] = Constants.PlayerType.PlayerA;
                float score = DoMinimax(board, depth + 1, isMaximizing: true);
                board[move.row, move.col] = Constants.PlayerType.None;
                bestScore = Math.Min(bestScore, score);
            }
        }

        return bestScore;
    }



    /// <summary>
    /// 이미 놓인 돌 주변 빈 칸(반경 radius)을 후보 이동으로 반환합니다.
    /// </summary>
    private static IEnumerable<(int row, int col)> GetCandidateMoves(Constants.PlayerType[,] board)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        var candidates = new HashSet<(int row, int col)>();
        int radius = 4;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (board[r, c] != Constants.PlayerType.None)
                {
                    for (int dr = -radius; dr <= radius; dr++)
                    {
                        for (int dc = -radius; dc <= radius; dc++)
                        {
                            int newRow = r + dr;
                            int newCol = c + dc;
                            if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols &&
                                board[newRow, newCol] == Constants.PlayerType.None)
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

    /// <summary>
    /// 5목(오목) 승리 여부를 검사합니다.
    /// </summary>
    private static bool CheckGameWin(Constants.PlayerType player, Constants.PlayerType[,] board)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        int winCount = 5;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c <= cols - winCount; c++)
            {
                int count = 0;
                for (int k = 0; k < winCount; k++)
                {
                    if (board[r, c + k] == player)
                        count++;
                }

                if (count == winCount)
                    return true;
            }
        }

        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r <= rows - winCount; r++)
            {
                int count = 0;
                for (int k = 0; k < winCount; k++)
                {
                    if (board[r + k, c] == player)
                        count++;
                }

                if (count == winCount)
                    return true;
            }
        }

        for (int r = 0; r <= rows - winCount; r++)
        {
            for (int c = 0; c <= cols - winCount; c++)
            {
                int count = 0;
                for (int k = 0; k < winCount; k++)
                {
                    if (board[r + k, c + k] == player)
                        count++;
                }

                if (count == winCount)
                    return true;
            }
        }

        for (int r = winCount - 1; r < rows; r++)
        {
            for (int c = 0; c <= cols - winCount; c++)
            {
                int count = 0;
                for (int k = 0; k < winCount; k++)
                {
                    if (board[r - k, c + k] == player)
                        count++;
                }

                if (count == winCount)
                    return true;
            }
        }

        return false;
    }



    /// <summary>
    /// 보드 상태에 대한 평가 함수.
    /// </summary>
    private static float EvaluateBoard(Constants.PlayerType[,] board)
    {
        float score = 0;
        score += EvaluatePatterns(board, Constants.PlayerType.PlayerB);
        score -= EvaluatePatterns(board, Constants.PlayerType.PlayerA);
        return score;
    }

    /// <summary>
    /// 연속된 돌의 개수에 따른 평가.
    /// </summary>
    private static float EvaluatePatterns(Constants.PlayerType[,] board, Constants.PlayerType player)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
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
    /// 연속된 돌의 개수에 따른 점수 부여.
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
}