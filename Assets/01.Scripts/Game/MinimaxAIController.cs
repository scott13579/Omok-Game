using System;
using System.Collections.Generic;
using System.Linq;

// 실제 GameManager 클래스가 있는 네임스페이스를 사용해야 할 수 있습니다.
// 예: using YourProjectName;

/// <summary>
/// Minimax 알고리즘과 알파-베타 가지치기를 사용하여 오목 AI의 최적 수를 계산하는 정적 클래스입니다.
/// </summary>
public static class MinimaxAIController
{
    private static Random random = new Random();
    private static readonly int maxDepth = 2; // 탐색 깊이
    private static readonly float WIN_SCORE = 1000000f; // 승리 점수 (매우 큰 값)
    private static readonly float OPPONENT_SCORE_WEIGHT = 1.1f; // 상대방 점수에 대한 가중치 (방어 중시)

    #region 가중치 정의
    // --- 연속 패턴 가중치 ---
    private static readonly Dictionary<(int count, int openEnds), float> ConsecutiveWeights = new Dictionary<(int count, int openEnds), float> {
        { (5, 0), WIN_SCORE }, { (5, 1), WIN_SCORE }, { (5, 2), WIN_SCORE }, // 5목 (승리)
        { (4, 2), 90000f },  // 열린 4
        { (4, 1), 8000f },   // 닫힌 4
        { (3, 2), 5000f },   // 열린 3
        { (3, 1), 400f },    // 닫힌 3
        { (2, 2), 50f },     // 열린 2
        { (2, 1), 5f },      // 닫힌 2
    };
    // --- 떨어진 패턴 가중치 ---
    private static readonly float JUMP_THREE_OPEN_SCORE = 4500f; // 열린 점프 3 (O.OO)
    private static readonly float JUMP_THREE_CLOSED_SCORE = 350f; // 닫힌 점프 3
    private static readonly float SPLIT_FOUR_OPEN_SCORE = 80000f; // 열린 스플릿 4 (OO.OO)
    private static readonly float SPLIT_FOUR_CLOSED_SCORE = 7000f; // 닫힌 스플릿 4

    // --- 초반 위치 보너스 가중치 ---
    private static readonly float CENTER_BONUS = 50f; // 중앙 보너스
    private static readonly float NEAR_CENTER_BONUS_1 = 25f; // 중앙 근처 (3x3) 보너스
    private static readonly float NEAR_CENTER_BONUS_2 = 10f; // 중앙 근처 (5x5) 보너스
    private static readonly int EARLY_GAME_MOVE_COUNT_THRESHOLD = 10; // 초반으로 간주할 총 돌 개수
    #endregion

    #region Helper 함수
    /// <summary>
    /// 주어진 좌표가 보드 내에 있는지 확인합니다.
    /// </summary>
    private static bool IsInside(int r, int c, int rows, int cols) => r >= 0 && r < rows && c >= 0 && c < cols;

    /// <summary>
    /// 보드에서 돌 정보를 가져옵니다. 경계 밖이면 None을 반환합니다.
    /// </summary>
    private static GameManager.PlayerType GetStone(GameManager.PlayerType[,] board, int r, int c, int rows, int cols)
    {
        if (!IsInside(r, c, rows, cols)) {
            return GameManager.PlayerType.None;
        }
        return board[r, c];
    }
    #endregion

    #region 후보 이동, 착수 결정, 승리 검사
    /// <summary>
    /// 현재 보드 상태에서 AI가 둘 수 있는 후보 위치 목록을 반환합니다.
    /// </summary>
    private static IEnumerable<(int row, int col)> GetCandidateMoves(GameManager.PlayerType[,] board)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        var candidates = new HashSet<(int row, int col)>();
        int radius = 1; // 기존 돌 주변 1칸만 탐색

        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (board[r, c] != GameManager.PlayerType.None) { // 이미 돌이 있는 위치 주변 탐색
                    for (int dr = -radius; dr <= radius; dr++) {
                        for (int dc = -radius; dc <= radius; dc++) {
                            if (dr == 0 && dc == 0) continue;
                            int nr = r + dr;
                            int nc = c + dc;
                            if (IsInside(nr, nc, rows, cols) && board[nr, nc] == GameManager.PlayerType.None) { // 빈칸이면 후보로 추가
                                candidates.Add((nr, nc));
                            }
                        }
                    }
                }
            }
        }

        // 후보가 없으면 (첫 수 등) 중앙 또는 중앙 근처 빈칸 추가
        if (candidates.Count == 0) {
             int centerR = rows / 2; int centerC = cols / 2;
             if (IsInside(centerR, centerC, rows, cols) && board[centerR, centerC] == GameManager.PlayerType.None) {
                 candidates.Add((centerR, centerC));
             } else { // 중앙이 비어있지 않으면 보드 전체 빈칸 중 랜덤 선택 (안전 장치)
                 var emptyCells = new List<(int, int)>();
                 for(int r=0; r<rows; ++r) for(int c=0; c<cols; ++c) if(IsInside(r,c,rows,cols) && board[r,c] == GameManager.PlayerType.None) emptyCells.Add((r,c));
                 if(emptyCells.Count > 0) candidates.Add(emptyCells[random.Next(emptyCells.Count)]);
             }
        }
        return candidates;
    }

    /// <summary>
    /// Minimax 알고리즘을 사용하여 최적의 수를 찾아 반환합니다.
    /// </summary>
    // ... (이전 코드) ...

    /// <summary>
    /// Minimax 알고리즘을 사용하여 최적의 수를 찾아 반환합니다. (제한된 후보 수 탐색 적용)
    /// </summary>
    public static (int row, int col)? GetBestMove(GameManager.PlayerType[,] board)
    {
        var candidateMovesList = GetCandidateMoves(board).ToList();
        if (candidateMovesList.Count == 0) return null;

        // 이동 순서 최적화: 후보 수를 평가하여 점수가 높은 순으로 정렬
        var scoredMoves = new List<(float score, (int row, int col) move)>();
        foreach (var move in candidateMovesList)
        {
            board[move.row, move.col] = GameManager.PlayerType.PlayerB;
            float quickScore = EvaluateBoard_Optimized(board); // 현재 상태 평가
            board[move.row, move.col] = GameManager.PlayerType.None;
            scoredMoves.Add((quickScore, move));
        }
        var orderedCandidateMoves = scoredMoves.OrderByDescending(m => m.score).Select(m => m.move).ToList();

        // --- 제한된 후보 수 탐색 (Limited Candidate Search) ---
        // 상위 N개의 후보 수만 깊은 탐색 대상으로 선정
        int maxCandidatesToExploreDeeply = 5; // 깊게 탐색할 최대 후보 수 (조정 가능)
        var topCandidates = orderedCandidateMoves.Take(maxCandidatesToExploreDeeply).ToList();
        // ----------------------------------------------------

        float bestScore = float.MinValue;
        List<(int row, int col)> bestMoves = new List<(int row, int col)>();

        // 정렬된 후보 중 상위 N개에 대해서만 Minimax 탐색 수행
        // foreach (var move in orderedCandidateMoves) // 기존 코드
        foreach (var move in topCandidates) // 수정된 코드: 상위 N개만 탐색
        {
            board[move.row, move.col] = GameManager.PlayerType.PlayerB;
            float score = DoMinimax(board, 0, false, float.MinValue, float.MaxValue); // Minimax 시작
            board[move.row, move.col] = GameManager.PlayerType.None;

            if (score > bestScore) {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add(move);
            } else if (score == bestScore) {
                bestMoves.Add(move);
            }
        }

        // 최고 점수를 받은 이동 중 하나를 무작위로 선택하여 반환
        if (bestMoves.Count > 0) {
            return bestMoves[random.Next(bestMoves.Count)];
        }

        // 만약 깊은 탐색 대상에서 좋은 수를 못 찾았거나 모든 후보가 깊은 탐색 대상이 아니었다면,
        // 초기 평가 점수가 가장 높았던 수 중 하나를 선택 (안전 장치)
        if (orderedCandidateMoves.Count > 0)
        {
             // 최고 점수 후보 중 아직 bestMoves에 없는 첫 번째 수를 반환하거나, 그냥 첫번째 수를 반환
             var fallbackMove = orderedCandidateMoves.First(); // 가장 좋아보였던 첫 수
             // 좀 더 정교하게 하려면, DoMinimax 점수와 초기 평가 점수를 비교하는 로직 추가 가능
             return fallbackMove;
        }

        // 여기까지 오면 둘 곳이 없는 경우 (이론상 candidateMovesList.Count == 0에서 걸러짐)
        return null;
    }

    // ... (DoMinimax 및 다른 함수들) ...

     /// <summary>
     /// 특정 플레이어가 승리했는지 확인합니다. (5목 달성 여부)
     /// </summary>
     /// <remarks>
     /// 이 함수는 기본적인 5목 승리만 확인합니다. 렌주룰(금수)은 GameManager에서 별도로 처리해야 할 수 있습니다.
     /// 필요시 GameManager의 승리 판정 함수를 직접 호출하는 것을 고려할 수 있습니다.
     /// </remarks>
     private static bool CheckGameWin(GameManager.PlayerType player, GameManager.PlayerType[,] board)
    {
        int rows = board.GetLength(0); int cols = board.GetLength(1); int winCount = 5;
        int[,] directions = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } }; // 가로, 세로, 우하향, 좌하향
        for (int r = 0; r < rows; r++) { for (int c = 0; c < cols; c++) {
            if (board[r, c] == player) {
                for (int i = 0; i < directions.GetLength(0); i++) {
                    int dr = directions[i, 0], dc = directions[i, 1]; int count = 0;
                    for (int k = 0; k < winCount; k++) { // 5칸 연속 확인
                        int nr = r + k * dr, nc = c + k * dc;
                        if (IsInside(nr, nc, rows, cols) && board[nr, nc] == player) count++;
                        else break; // 범위를 벗어나거나 다른 돌이면 중단
                    }
                    if (count == winCount) return true; // 5개 연속이면 승리
                }
            }
        } }
        return false; // 5개 연속을 찾지 못함
    }
    #endregion

    #region 보드 평가
    /// <summary>
    /// 현재 보드 상태를 평가하여 점수를 반환합니다. (Single Pass Scan + 초반 위치 가중치 적용)
    /// </summary>
    private static float EvaluateBoard_Optimized(GameManager.PlayerType[,] board)
    {
        float patternScore = 0;    // 패턴 기반 점수
        float positionalScore = 0; // 위치 기반 점수
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        int moveCount = 0;         // 총 돌 개수

        int[,] directions = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } }; // 4방향 탐색

        // 1. 패턴 기반 점수 계산 및 총 돌 개수 세기
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                 if (board[r,c] != GameManager.PlayerType.None) moveCount++;

                // 각 셀에서 4방향으로 라인 세그먼트 평가
                for (int i = 0; i < directions.GetLength(0); i++) {
                    int dr = directions[i, 0]; int dc = directions[i, 1];
                    var segmentResult = EvaluateLineSegment(board, r, c, dr, dc, rows, cols);
                    patternScore += segmentResult.maxAiScore; // AI 점수 추가
                    patternScore -= segmentResult.maxOpponentScore * OPPONENT_SCORE_WEIGHT; // 상대 점수는 감점 (가중치 적용)
                }
            }
        }

        // 2. 초반 위치 보너스 계산 (돌 개수가 임계값 이하일 때만)
        if (moveCount <= EARLY_GAME_MOVE_COUNT_THRESHOLD) {
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    float bonus = GetPositionalBonus(r, c, rows, cols);
                    if (bonus > 0) { // 보너스가 있는 위치에 대해서만
                        if (board[r, c] == GameManager.PlayerType.PlayerB) positionalScore += bonus; // AI 돌이면 보너스 추가
                        else if (board[r, c] == GameManager.PlayerType.PlayerA) positionalScore -= bonus * OPPONENT_SCORE_WEIGHT; // 상대 돌이면 보너스 감점 (방해)
                    }
                }
            }
        }

        // 3. 최종 점수 반환
        return patternScore + positionalScore;
    }

    /// <summary>
    /// 주어진 위치에 대한 보너스 점수를 계산합니다. 중앙에 가까울수록 높습니다.
    /// </summary>
    private static float GetPositionalBonus(int r, int c, int rows, int cols)
    {
        int centerR = rows / 2; int centerC = cols / 2;
        // 중앙으로부터 떨어진 거리 계산 (체비쇼프 거리)
        int maxDist = Math.Max(Math.Abs(r - centerR), Math.Abs(c - centerC));
        if (maxDist == 0) return CENTER_BONUS;          // 정중앙
        if (maxDist == 1) return NEAR_CENTER_BONUS_1;  // 3x3 영역
        if (maxDist == 2) return NEAR_CENTER_BONUS_2;  // 5x5 영역
        return 0; // 그 외 영역
    }

    /// <summary>
    /// 주어진 시작점과 방향으로 9칸 길이의 라인 세그먼트를 평가합니다.
    /// 연속 패턴과 떨어진 패턴을 모두 고려하여 AI와 상대방의 최대 점수를 반환합니다.
    /// </summary>
    private static (float maxAiScore, float maxOpponentScore) EvaluateLineSegment(
        GameManager.PlayerType[,] board, int r, int c, int dr, int dc, int rows, int cols)
    {
        const int LOOK_BEHIND = 4;
        const int LOOK_AHEAD = 4;
        const int SEGMENT_LENGTH = LOOK_BEHIND + 1 + LOOK_AHEAD; // 총 9칸 분석

        // 9칸 세그먼트 정보를 문자로 변환하여 배열에 저장 (경계는 '#')
        char[] segment = new char[SEGMENT_LENGTH];
        for (int i = 0; i < SEGMENT_LENGTH; i++)
        {
            int k = i - LOOK_BEHIND; // 현재 위치(r,c) 기준 오프셋
            int cr = r + k * dr;
            int cc = c + k * dc;

            if (!IsInside(cr, cc, rows, cols)) { // 보드 경계 밖이면
                segment[i] = '#';
            } else {                             // 보드 안이면
                segment[i] = StoneToChar(board[cr, cc]);
            }
        }

        float maxAiScore = 0;
        float maxOpponentScore = 0;

        // AI(PlayerB)와 상대방(PlayerA) 각각에 대해 패턴 점수 계산
        for (int playerIndex = 0; playerIndex < 2; playerIndex++)
        {
            GameManager.PlayerType player = (playerIndex == 0) ? GameManager.PlayerType.PlayerB : GameManager.PlayerType.PlayerA;
            char playerChar = StoneToChar(player);
            float currentMaxScore = 0; // 현재 플레이어의 세그먼트 내 최고 점수

            int consecutiveCount = 0;  // 연속된 돌 개수
            bool precedingOpen = false; // 현재 연속 시퀀스 시작점 바로 앞이 비어있는지 여부

            // 세그먼트 스캔
            for (int i = 0; i < SEGMENT_LENGTH; i++)
            {
                // --- 1. 연속 패턴 처리 ---
                if (segment[i] == playerChar) { // 현재 위치가 해당 플레이어의 돌인 경우
                    if (consecutiveCount == 0) { // 연속 시퀀스 시작
                        precedingOpen = (i > 0 && segment[i - 1] == 'x'); // 시작점 앞이 비었는지 확인
                    }
                    consecutiveCount++;
                } else { // 연속이 끊긴 경우 (다른 돌, 빈칸, 경계)
                    if (consecutiveCount >= 2) { // 최소 2개 이상 연속되었어야 유의미
                        int openEnds = 0;
                        if (precedingOpen) openEnds++;    // 시작점 앞이 열려있음
                        if (segment[i] == 'x') openEnds++; // 끝나는 지점 다음이 빈칸이면 열려있음

                        if (consecutiveCount >= 5) { // 5목 이상이면 승리 점수
                             currentMaxScore = Math.Max(currentMaxScore, WIN_SCORE);
                        } else if (ConsecutiveWeights.TryGetValue((consecutiveCount, openEnds), out float score)) { // 가중치 표에서 점수 조회
                             currentMaxScore = Math.Max(currentMaxScore, score);
                        }
                    }
                    consecutiveCount = 0; // 연속 카운트 초기화
                    precedingOpen = (segment[i] == 'x'); // 다음 시퀀스를 위해 현재 위치가 빈칸인지 저장
                }

                // 세그먼트 끝에 도달했을 때, 진행 중이던 연속 시퀀스 처리
                if (i == SEGMENT_LENGTH - 1 && consecutiveCount >= 2) {
                     int openEnds = 0;
                     if (precedingOpen) openEnds++; // 시작점 앞 열림 여부만 고려
                     if (consecutiveCount >= 5) {
                         currentMaxScore = Math.Max(currentMaxScore, WIN_SCORE);
                     } else if (ConsecutiveWeights.TryGetValue((consecutiveCount, openEnds), out float score)) {
                         currentMaxScore = Math.Max(currentMaxScore, score);
                     }
                }

                // --- 2. 떨어진 패턴 처리 (현재 위치 'i'에서 끝나는 패턴 탐지) ---
                currentMaxScore = Math.Max(currentMaxScore, CheckGappedPatternsEndingAt(segment, i, playerChar));

            } // --- 세그먼트 스캔 루프 종료 ---

            // 계산된 최고 점수를 AI 또는 상대방에게 할당
            if (player == GameManager.PlayerType.PlayerB) maxAiScore = currentMaxScore;
            else maxOpponentScore = currentMaxScore;
        } // --- 플레이어 루프 종료 ---

        return (maxAiScore, maxOpponentScore);
    }

    /// <summary>
    /// PlayerType enum 값을 평가 로직에서 사용할 간단한 문자로 변환합니다.
    /// </summary>
    private static char StoneToChar(GameManager.PlayerType stone)
    {
        switch(stone) {
            case GameManager.PlayerType.PlayerA: return 'A'; // 상대
            case GameManager.PlayerType.PlayerB: return 'B'; // AI
            case GameManager.PlayerType.None:    return 'x'; // 빈칸
            default: return '?'; // 예외 상황
        }
    }

    /// <summary>
    /// 주어진 세그먼트에서 특정 인덱스 `i`에서 끝나는 떨어진 패턴(점프 3, 스플릿 4)을 찾아 점수를 반환합니다.
    /// </summary>
    private static float CheckGappedPatternsEndingAt(char[] segment, int i, char playerChar)
    {
        float maxScore = 0;
        char N = 'x'; // 빈칸 문자
        int len = segment.Length;

        // --- 점프 3 (P.PP 또는 PP.P) --- 길이 4 패턴
        // P . P P (i 위치가 마지막 P)
        if (i >= 3 && segment[i] == playerChar && segment[i-1] == playerChar && segment[i-2] == N && segment[i-3] == playerChar) {
            int openEnds = (i - 4 >= 0 && segment[i - 4] == N ? 1 : 0) + (i + 1 < len && segment[i + 1] == N ? 1 : 0);
            maxScore = Math.Max(maxScore, GetGappedScore(3, openEnds, true));
        }
        // P P . P (i 위치가 마지막 P)
        if (i >= 3 && segment[i] == playerChar && segment[i-1] == N && segment[i-2] == playerChar && segment[i-3] == playerChar) {
            int openEnds = (i - 4 >= 0 && segment[i - 4] == N ? 1 : 0) + (i + 1 < len && segment[i + 1] == N ? 1 : 0);
            maxScore = Math.Max(maxScore, GetGappedScore(3, openEnds, true));
        }

        // --- 스플릿 4 (PPP.P, PP.PP, P.PPP) --- 길이 5 패턴
        // P P P . P (i 위치가 마지막 P)
        if (i >= 4 && segment[i] == playerChar && segment[i-1] == N && segment[i-2] == playerChar && segment[i-3] == playerChar && segment[i-4] == playerChar) {
            int openEnds = (i - 5 >= 0 && segment[i - 5] == N ? 1 : 0) + (i + 1 < len && segment[i + 1] == N ? 1 : 0);
            maxScore = Math.Max(maxScore, GetGappedScore(4, openEnds, false));
        }
        // P P . P P (i 위치가 마지막 P)
        if (i >= 4 && segment[i] == playerChar && segment[i-1] == playerChar && segment[i-2] == N && segment[i-3] == playerChar && segment[i-4] == playerChar) {
             int openEnds = (i - 5 >= 0 && segment[i - 5] == N ? 1 : 0) + (i + 1 < len && segment[i + 1] == N ? 1 : 0);
             // PP.PP는 양쪽이 막혀도 한 수로 4를 만들 수 있으므로, 한쪽이라도 열리면 높은 점수 부여 고려
             maxScore = Math.Max(maxScore, GetGappedScore(4, openEnds >= 1 ? 2 : 0, false)); // 1개 이상 열리면 openEnds=2(열린 4) 취급
        }
        // P . P P P (i 위치가 마지막 P)
        if (i >= 4 && segment[i] == playerChar && segment[i-1] == playerChar && segment[i-2] == playerChar && segment[i-3] == N && segment[i-4] == playerChar) {
            int openEnds = (i - 5 >= 0 && segment[i - 5] == N ? 1 : 0) + (i + 1 < len && segment[i + 1] == N ? 1 : 0);
            maxScore = Math.Max(maxScore, GetGappedScore(4, openEnds, false));
        }

        return maxScore;
    }

    /// <summary>
    /// 떨어진 패턴의 종류(점프 3/스플릿 4), 돌 개수, 열린 끝 개수에 따라 적절한 점수를 반환합니다.
    /// </summary>
    private static float GetGappedScore(int count, int openEnds, bool isJumpThree) {
        if (isJumpThree && count == 3) { // 점프 3
            if (openEnds == 2) return JUMP_THREE_OPEN_SCORE;
            if (openEnds == 1) return JUMP_THREE_CLOSED_SCORE;
        } else if (!isJumpThree && count == 4) { // 스플릿 4
            if (openEnds == 2) return SPLIT_FOUR_OPEN_SCORE;
            if (openEnds == 1) return SPLIT_FOUR_CLOSED_SCORE;
        }
        return 0; // 해당 패턴 점수 없음
    }

    #endregion

    #region 미니맥스
    /// <summary>
    /// Minimax 알고리즘의 재귀 함수입니다. 알파-베타 가지치기를 적용합니다.
    /// </summary>
    /// <param name="board">현재 보드 상태</param>
    /// <param name="depth">현재 탐색 깊이</param>
    /// <param name="isMaximizing">현재 최대화 플레이어(AI) 차례인지 여부</param>
    /// <param name="alpha">알파 값 (최대화 플레이어가 보장할 수 있는 최소 점수)</param>
    /// <param name="beta">베타 값 (최소화 플레이어가 보장할 수 있는 최대 점수)</param>
    /// <returns>현재 상태의 평가 점수</returns>
    private static float DoMinimax(GameManager.PlayerType[,] board, int depth, bool isMaximizing, float alpha, float beta)
    {
        // 종료 조건 1: 게임 승패 결정 확인
        if (CheckGameWin(GameManager.PlayerType.PlayerA, board)) return -WIN_SCORE + depth; // 상대 승리 (AI 패배), 깊이에 따라 점수 차감
        if (CheckGameWin(GameManager.PlayerType.PlayerB, board)) return WIN_SCORE - depth;  // AI 승리, 깊이에 따라 점수 차감 (빨리 이기는 것이 좋음)

        var candidateMoves = GetCandidateMoves(board).ToList();

        // 종료 조건 2: 최대 탐색 깊이 도달 또는 더 이상 둘 곳 없음
        if (depth >= maxDepth || candidateMoves.Count == 0) {
             return EvaluateBoard_Optimized(board); // 현재 상태 평가 점수 반환
        }

        if (isMaximizing) { // AI 차례 (점수 최대화)
            float bestScore = float.MinValue;
            foreach (var move in candidateMoves) {
                board[move.row, move.col] = GameManager.PlayerType.PlayerB; // 수 놓기
                float score = DoMinimax(board, depth + 1, false, alpha, beta); // 상대 차례로 재귀 호출
                board[move.row, move.col] = GameManager.PlayerType.None;    // 수 되돌리기 (Backtracking)
                bestScore = Math.Max(bestScore, score);
                alpha = Math.Max(alpha, bestScore); // 알파 값 갱신
                if (beta <= alpha) break; // 알파-베타 가지치기: 이 분기는 더 탐색해도 상대가 선택하지 않을 것
            }
            return bestScore;
        } else { // 상대 차례 (점수 최소화)
            float bestScore = float.MaxValue;
            foreach (var move in candidateMoves) {
                board[move.row, move.col] = GameManager.PlayerType.PlayerA; // 수 놓기
                float score = DoMinimax(board, depth + 1, true, alpha, beta);  // AI 차례로 재귀 호출
                board[move.row, move.col] = GameManager.PlayerType.None;     // 수 되돌리기
                bestScore = Math.Min(bestScore, score);
                beta = Math.Min(beta, bestScore); // 베타 값 갱신
                if (beta <= alpha) break; // 알파-베타 가지치기: 이 분기는 더 탐색해도 AI가 선택하지 않을 것
            }
            return bestScore;
        }
    }
    #endregion
}

/*
 핵심 목표: AI는 특정 수를 두었을 때 예상되는 미래의 보드 상태가 자신에게 얼마나 유리한지를 하나의 숫자 값, 즉 '점수(Score)'로 표현하려고 합니다. 이 점수가 높을수록 AI에게 유리한 상태입니다. 그리고 이 점수를 계산하는 과정에서 '가중치(Weight)'가 사용됩니다.

동작 과정 상세 설명:

최종 결정 (GetBestMove 함수):

AI가 둘 수 있는 후보 수들을 찾습니다 (GetCandidateMoves).
각 후보 수를 두었을 때의 상태를 Minimax 알고리즘으로 탐색합니다 (DoMinimax).
DoMinimax는 각 후보 수에 대한 최종 평가 **점수(Score)**를 반환합니다.
GetBestMove는 이 **점수(Score)**가 가장 높은 후보 수를 최선의 수로 선택합니다. (이 과정에서 이동 순서 최적화를 위해 EvaluateBoard_Optimized를 이용한 빠른 평가 점수인 quickScore도 사용됩니다.)
Minimax 탐색 (DoMinimax 함수):

재귀적으로 수를 놓아보며 지정된 깊이(maxDepth)까지 탐색합니다.
탐색이 끝나는 지점(리프 노드: 최대 깊이 도달, 게임 종료 등)에 도달하면, 해당 보드 상태의 **점수(Score)**를 평가하기 위해 EvaluateBoard_Optimized 함수를 호출합니다.
AI 차례에서는 자식 노드들의 점수 중 가장 높은 점수를 선택하고, 상대방 차례에서는 가장 낮은 점수를 선택하여 부모 노드로 반환합니다. 이 과정을 통해 루트 노드(현재 상태)까지 점수가 전달됩니다.
보드 상태 평가 (EvaluateBoard_Optimized 함수): 핵심!

이 함수는 현재 보드 상태가 AI에게 얼마나 좋은지를 나타내는 **하나의 종합 점수(Score)**를 계산하는 역할을 합니다.
이 종합 점수는 크게 두 가지 요소의 합으로 이루어집니다: patternScore와 positionalScore.
a. 패턴 점수 (patternScore) 계산:
보드의 모든 칸(r, c)과 모든 방향(dr, dc)(가로, 세로, 대각선 2개)을 검사합니다.
각 칸, 각 방향에 대해 EvaluateLineSegment 함수를 호출하여 해당 라인(9칸)에서의 AI와 상대방의 최대 패턴 **점수(maxAiScore, maxOpponentScore)**를 얻습니다.
얻어온 maxAiScore는 patternScore에 더합니다.
얻어온 maxOpponentScore에는 **OPPONENT_SCORE_WEIGHT(가중치)**를 곱한 후 patternScore에서 <0xEB><0xBA><0x8D>니다. 즉, 상대방의 좋은 패턴은 AI 점수를 깎는데, 이때 OPPONENT_SCORE_WEIGHT(1.1f)만큼 더 큰 비중(가중치)을 두어 깎는 것입니다 (방어를 더 중요하게 생각).
b. 위치 점수 (positionalScore) 계산 (초반 게임에만 적용):
게임 초반(moveCount <= EARLY_GAME_MOVE_COUNT_THRESHOLD)일 때만 계산합니다.
보드의 모든 칸(r, c)을 검사합니다.
GetPositionalBonus 함수를 호출하여 해당 칸의 위치 **가중치(bonus: CENTER_BONUS 등)**를 얻습니다.
만약 그 칸에 AI 돌이 있으면, positionalScore에 해당 bonus **(가중치)**를 더합니다.
만약 상대방 돌이 있으면, positionalScore에서 bonus * OPPONENT_SCORE_WEIGHT **(가중치 * 가중치)**를 <0xEB><0xBA><0x8D>니다. (상대방이 좋은 위치를 차지한 것에 대한 페널티)
c. 최종 점수 반환: 계산된 patternScore + positionalScore가 이 보드 상태의 최종 **점수(Score)**가 되어 DoMinimax로 반환됩니다.
라인 평가 (EvaluateLineSegment 함수):

주어진 칸과 방향으로 9칸 길이의 라인(segment)을 분석합니다.
AI와 상대방 각각에 대해 라인 내에서 만들 수 있는 가장 좋은 패턴(연속 또는 떨어짐)을 찾습니다.
a. 연속 패턴:
연속된 돌의 개수(consecutiveCount)와 양쪽이 열렸는지(openEnds)를 파악합니다.
ConsecutiveWeights 딕셔너리에서 (count, openEnds)에 해당하는 가중치(Weight) 값을 조회합니다. 이 값이 해당 패턴의 기본 점수가 됩니다. (예: (3, 2) 즉, 열린 3의 가중치는 5000)
이 기본 점수(가중치)를 이용하여 해당 플레이어의 라인 내 최대 점수인 currentMaxScore를 갱신합니다.
b. 떨어진 패턴:
CheckGappedPatternsEndingAt 함수를 호출합니다.
이 함수는 GetGappedScore를 호출하여, 특정 떨어진 패턴(예: 열린 점프 3)에 해당하는 미리 정의된 가중치(Weight)(예: JUMP_THREE_OPEN_SCORE = 4500)를 점수로써 얻어옵니다.
이 점수(가중치) 역시 currentMaxScore 갱신에 사용됩니다.
최종적으로 이 라인에서 AI와 상대방이 각각 얻을 수 있는 최대 **점수(maxAiScore, maxOpponentScore)**를 계산하여 EvaluateBoard_Optimized로 반환합니다.
위치 보너스 (GetPositionalBonus 함수):

칸의 위치가 중앙에서 얼마나 떨어져 있는지 계산합니다.
미리 정의된 위치별 가중치(Weight) (CENTER_BONUS, NEAR_CENTER_BONUS_1 등) 중 하나를 반환합니다.
요약:

**가중치(Weight)**는 게임 규칙과 전략에 기반하여 "이런 패턴은 이 정도 중요하다", "이 위치는 이 정도 가치가 있다" 라고 미리 정해놓은 값 또는 비율입니다. (ConsecutiveWeights, CENTER_BONUS, OPPONENT_SCORE_WEIGHT 등)
AI는 보드를 분석하면서 발견되는 여러 패턴이나 위치 정보에 해당하는 **가중치(Weight)**들을 가져옵니다.
이 가중치들을 정해진 규칙(더하기, 빼기, 곱하기 등)에 따라 조합하고 계산하여 **종합적인 평가 값인 점수(Score)**를 만듭니다. (EvaluateBoard_Optimized의 반환 값)
Minimax 알고리즘은 이 최종 **점수(Score)**를 비교하여 AI에게 가장 높은 점수를 가져다 줄 것으로 예상되는 수를 선택합니다.
즉, 가중치는 점수를 계산하기 위한 재료이고, 점수는 그 재료들을 버무려 만든 **최종 요리(평가 결과)**라고 생각하시면 이해하기 쉬울 것입니다.
 
 */