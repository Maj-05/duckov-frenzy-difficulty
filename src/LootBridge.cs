using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace DeltaForceDifficulty
{
    /// <summary>
    /// 物资爆率：直接读写 <c>LevelConfig</c> 的私有倍率字段。
    /// 以「首次抓到的原值 × 玩家倍率」计算，避免反复应用时叠乘。
    /// </summary>
    internal class LootBridge
    {
        private const string FieldCount = "lootboxItemCountMultiplier";
        private const string FieldQuality = "lootBoxHighQualityChanceMultiplier";

        private readonly ModConfig _cfg;
        private readonly HiddenScore _score;
        private readonly Dictionary<int, float[]> _orig = new Dictionary<int, float[]>();

        private static FieldInfo _fCount;
        private static FieldInfo _fQuality;
        private static bool _resolved;

        internal string Status = "";

        public LootBridge(ModConfig cfg, HiddenScore score)
        {
            _cfg = cfg;
            _score = score;
        }

        public void Apply()
        {
            try
            {
                LevelConfig lc = LevelConfig.Instance;
                if (lc == null) { Status = Loc.T("等待关卡配置…", "Waiting for level config…"); return; }

                Resolve();

                int id = lc.GetInstanceID();
                if (!_orig.ContainsKey(id))
                {
                    _orig[id] = new float[]
                    {
                        Raw(_fCount, lc, 1f),
                        Raw(_fQuality, lc, 1f)
                    };
                }

                float hs = (_cfg.LootScoreInfluence && _score != null) ? _score.LootFactor : 1f;
                float count = Mathf.Clamp(_orig[id][0] * _cfg.LootItemCount * hs, 0.1f, 20f);
                float quality = Mathf.Clamp(_orig[id][1] * _cfg.LootQuality * hs, 0.1f, 20f);

                if (_fCount != null) _fCount.SetValue(lc, count);
                if (_fQuality != null) _fQuality.SetValue(lc, quality);

                Status = string.Format(Loc.T("物资：数量 x{0:0.##} / 品质 x{1:0.##}", "Loot: count x{0:0.##} / quality x{1:0.##}"), count, quality);
            }
            catch (Exception e)
            {
                Status = "Loot 应用失败: " + e.Message;
                Log.Error("Loot 应用失败: " + e);
            }
        }

        private static void Resolve()
        {
            if (_resolved) return;
            _fCount = typeof(LevelConfig).GetField(FieldCount, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _fQuality = typeof(LevelConfig).GetField(FieldQuality, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            _resolved = true;
            if (_fCount == null) Log.Error("未找到 LevelConfig." + FieldCount);
            if (_fQuality == null) Log.Error("未找到 LevelConfig." + FieldQuality);
        }

        private static float Raw(FieldInfo f, object obj, float fallback)
        {
            if (f == null) return fallback;
            object v = f.GetValue(obj);
            return v is float ? (float)v : fallback;
        }
    }
}
