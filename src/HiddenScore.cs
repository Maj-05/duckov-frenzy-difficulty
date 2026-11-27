using System;
using UnityEngine;

namespace DeltaForceDifficulty
{
    /// <summary>
    /// 隐藏分：0-1000。撤出加分、阵亡扣分，然后把分数折算成难度/爆率的微调系数。
    /// 高分 = 更难、物资更好；低分 = 更轻松。
    /// </summary>
    internal class HiddenScore
    {
        private readonly ModConfig _cfg;

        public HiddenScore(ModConfig cfg) { _cfg = cfg; }

        public int Value { get { return _cfg.HiddenScore; } }

        /// <summary>分数对难度的影响：0.85x ~ 1.15x</summary>
        public float DifficultyFactor
        {
            get
            {
                if (!_cfg.HiddenScoreEnabled) return 1f;
                float t = (Value - 500f) / 500f;          // -1 .. 1
                return Mathf.Clamp(1f + t * 0.15f, 0.85f, 1.15f);
            }
        }

        /// <summary>分数对爆率的影响：0.85x ~ 1.2x</summary>
        public float LootFactor
        {
            get
            {
                if (!_cfg.HiddenScoreEnabled) return 1f;
                float t = (Value - 500f) / 500f;
                return Mathf.Clamp(1f + t * 0.2f, 0.8f, 1.2f);
            }
        }

        public void OnRaidEnd(bool dead)
        {
            if (dead) Value_Add(-_cfg.ScorePerDeath);
            else Value_Add(_cfg.ScorePerExtract);
        }

        public void Reset()
        {
            _cfg.HiddenScore = 500;
            _cfg.Save();
        }

        private void Value_Add(int delta)
        {
            _cfg.HiddenScore = Mathf.Clamp(_cfg.HiddenScore + delta, 0, 1000);
        }
    }
}
