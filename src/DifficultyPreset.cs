using System;

namespace DeltaForceDifficulty
{
    /// <summary>难度预设。数值全部是「相对原版的倍率」。</summary>
    internal struct DifficultyPreset
    {
        public string NameZh;
        public string NameEn;
        public bool Custom;

        public float DamageToPlayer;
        public float EnemyHealth;
        public float ReactionTime;
        public float AttackInterval;
        public float AttackDuration;
        public float Recoil;
        public bool FogOfWar;
        public bool AdvancedDebuff;
        public float LootItemCount;
        public float LootQuality;

        public static readonly DifficultyPreset[] All = new DifficultyPreset[]
        {
            new DifficultyPreset { NameZh = "普通", NameEn = "Standard", DamageToPlayer = 1f, EnemyHealth = 1f, ReactionTime = 1f,
                AttackInterval = 1f, AttackDuration = 1f, Recoil = 1f, FogOfWar = false, AdvancedDebuff = false, LootItemCount = 1f, LootQuality = 1f },

            new DifficultyPreset { NameZh = "机密", NameEn = "Confidential", DamageToPlayer = 1.5f, EnemyHealth = 2.0f, ReactionTime = 0.75f,
                AttackInterval = 0.85f, AttackDuration = 0.9f, Recoil = 1.15f, FogOfWar = true, AdvancedDebuff = false, LootItemCount = 1.5f, LootQuality = 1.8f },

            new DifficultyPreset { NameZh = "绝密", NameEn = "Top Secret", DamageToPlayer = 2.0f, EnemyHealth = 2.5f, ReactionTime = 0.6f,
                AttackInterval = 0.7f, AttackDuration = 0.8f, Recoil = 1.3f, FogOfWar = true, AdvancedDebuff = true, LootItemCount = 2.0f, LootQuality = 2.5f },

            new DifficultyPreset { NameZh = "终夜", NameEn = "Terminal Night", DamageToPlayer = 2.5f, EnemyHealth = 3.0f, ReactionTime = 0.45f,
                AttackInterval = 0.6f, AttackDuration = 0.7f, Recoil = 1.5f, FogOfWar = true, AdvancedDebuff = true, LootItemCount = 3.0f, LootQuality = 1.5f },

            new DifficultyPreset { NameZh = "自定义", NameEn = "Custom", Custom = true, DamageToPlayer = 1f, EnemyHealth = 1f, ReactionTime = 1f,
                AttackInterval = 1f, AttackDuration = 1f, Recoil = 1f, LootItemCount = 1f, LootQuality = 1f }
        };

        public static DifficultyPreset FromIndex(int i)
        {
            if (i < 0 || i >= All.Length) i = 0;
            return All[i];
        }

        public static string NameOf(int i, bool en)
        {
            DifficultyPreset p = FromIndex(i);
            return en ? p.NameEn : p.NameZh;
        }
    }
}
