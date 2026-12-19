using System;

using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Overboard
{
    public enum GameStatus
    {
        Playing = 0,
        Paused = 1
    }

    /// <summary>Global game state that other systems can react to.</summary>
    [AutoStaticsCleanup]
    public static partial class GameState
    {
        private static float _timeScale = 1f;
        private static bool _audioPause;

        public static GameStatus Status { get; private set; } = GameStatus.Playing;

        public static bool IsPaused => Status == GameStatus.Paused;
        public static bool IsPlaying => Status == GameStatus.Playing;

        public static event Action<GameStatus> StatusChanged;

        public static void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            _timeScale = Time.timeScale;
            _audioPause = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            SetStatus(GameStatus.Paused);
        }

        public static void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            Time.timeScale = _timeScale;
            AudioListener.pause = _audioPause;
            SetStatus(GameStatus.Playing);
        }

        private static void SetStatus(GameStatus status)
        {
            if (status == Status)
            {
                return;
            }

            Status = status;
            StatusChanged?.Invoke(status);
        }
    }
}
