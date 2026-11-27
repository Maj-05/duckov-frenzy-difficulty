using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace DeltaForceDifficulty
{
    /// <summary>INI 配置：所有数值集中在这里，菜单修改后立即写盘。</summary>
    internal class ModConfig
    {
        public string ConfigPath { get; private set; }
        public bool FirstRun { get; private set; }

        // 常规
        public bool Enabled = true;
        public string Language = "zh";
        public string ToggleKey = "F8";
        public bool ShowMenuButton = true;

        // 难度
        public int Preset = 0;                 // 0 普通 / 1 机密 / 2 绝密 / 3 终夜 / 4 自定义
        public float DamageToPlayer = 1f;      // 对玩家伤害倍率
        public float EnemyHealth = 1f;         // 敌人生命倍率
        public float ReactionTime = 1f;        // 敌人反应时间（越小越快）
        public float AttackInterval = 1f;      // 敌人攻击间隔（越小越密）
        public float AttackDuration = 1f;      // 敌人攻击前摇（越小越快）
        public float Recoil = 1f;              // 玩家后坐力倍率
        public bool FogOfWar = false;
        public bool AdvancedDebuff = false;

        // 爆率
        public float LootItemCount = 1f;
        public float LootQuality = 1f;

        // 隐藏分
        public bool HiddenScoreEnabled = true;
        public int HiddenScore = 500;
        public int ScorePerExtract = 20;
        public int ScorePerDeath = 25;
        public bool LootScoreInfluence = true;

        private readonly Dictionary<string, string> _raw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static ModConfig Load(string modDir)
        {
            var c = new ModConfig();
            string dir = modDir;
            if (string.IsNullOrEmpty(dir))
                dir = Path.Combine(Application.dataPath, "Mods/DeltaForceDifficulty");
            c.ConfigPath = Path.Combine(dir, "config.ini");
            c.FirstRun = !File.Exists(c.ConfigPath);
            if (!c.FirstRun) c.ReadFile();
            if (c.FirstRun) c.ApplyPreset(2);   // 首次安装默认「绝密」体验，可随时改回
            return c;
        }

        public void Save()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("; 三角洲难度 Delta Force Difficulty - 配置文件");
                sb.AppendLine("; 也可以在游戏内按 " + ToggleKey + " 打开菜单修改");
                sb.AppendLine();
                sb.AppendLine("[General]");
                sb.AppendLine("Enabled=" + Bool(Enabled));
                sb.AppendLine("Language=" + Language);
                sb.AppendLine("ToggleKey=" + ToggleKey);
                sb.AppendLine("ShowMenuButton=" + Bool(ShowMenuButton));
                sb.AppendLine();
                sb.AppendLine("[Difficulty]");
                sb.AppendLine("; 0=普通 1=机密 2=绝密 3=终夜 4=自定义");
                sb.AppendLine("Preset=" + Preset.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("DamageToPlayer=" + F(DamageToPlayer));
                sb.AppendLine("EnemyHealth=" + F(EnemyHealth));
                sb.AppendLine("ReactionTime=" + F(ReactionTime));
                sb.AppendLine("AttackInterval=" + F(AttackInterval));
                sb.AppendLine("AttackDuration=" + F(AttackDuration));
                sb.AppendLine("Recoil=" + F(Recoil));
                sb.AppendLine("FogOfWar=" + Bool(FogOfWar));
                sb.AppendLine("AdvancedDebuff=" + Bool(AdvancedDebuff));
                sb.AppendLine();
                sb.AppendLine("[Loot]");
                sb.AppendLine("LootItemCount=" + F(LootItemCount));
                sb.AppendLine("LootQuality=" + F(LootQuality));
                sb.AppendLine();
                sb.AppendLine("[HiddenScore]");
                sb.AppendLine("HiddenScoreEnabled=" + Bool(HiddenScoreEnabled));
                sb.AppendLine("HiddenScore=" + HiddenScore.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("ScorePerExtract=" + ScorePerExtract.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("ScorePerDeath=" + ScorePerDeath.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LootScoreInfluence=" + Bool(LootScoreInfluence));

                File.WriteAllText(ConfigPath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception e) { Log.Error("保存配置失败: " + e.Message); }
        }

        private static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        private static string Bool(bool v) { return v ? "true" : "false"; }

        private void ReadFile()
        {
            try
            {
                foreach (string lineRaw in File.ReadAllLines(ConfigPath))
                {
                    string line = lineRaw.Trim();
                    if (line.Length == 0 || line[0] == ';' || line[0] == '#' || line[0] == '[') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    _raw[k] = v;
                }

                Enabled = GetBool("Enabled", Enabled);
                Language = Get("Language", Language);
                ToggleKey = Get("ToggleKey", ToggleKey);
                ShowMenuButton = GetBool("ShowMenuButton", ShowMenuButton);

                Preset = GetInt("Preset", Preset);
                DamageToPlayer = GetFloat("DamageToPlayer", DamageToPlayer);
                EnemyHealth = GetFloat("EnemyHealth", EnemyHealth);
                ReactionTime = GetFloat("ReactionTime", ReactionTime);
                AttackInterval = GetFloat("AttackInterval", AttackInterval);
                AttackDuration = GetFloat("AttackDuration", AttackDuration);
                Recoil = GetFloat("Recoil", Recoil);
                FogOfWar = GetBool("FogOfWar", FogOfWar);
                AdvancedDebuff = GetBool("AdvancedDebuff", AdvancedDebuff);

                LootItemCount = GetFloat("LootItemCount", LootItemCount);
                LootQuality = GetFloat("LootQuality", LootQuality);

                HiddenScoreEnabled = GetBool("HiddenScoreEnabled", HiddenScoreEnabled);
                HiddenScore = GetInt("HiddenScore", HiddenScore);
                ScorePerExtract = GetInt("ScorePerExtract", ScorePerExtract);
                ScorePerDeath = GetInt("ScorePerDeath", ScorePerDeath);
                LootScoreInfluence = GetBool("LootScoreInfluence", LootScoreInfluence);
            }
            catch (Exception e) { Log.Error("读取配置失败: " + e.Message); }
        }

        public void ApplyPreset(int index)
        {
            Preset = index;
            DifficultyPreset p = DifficultyPreset.FromIndex(index);
            if (p.Custom) return;   // 自定义：保留当前数值
            DamageToPlayer = p.DamageToPlayer;
            EnemyHealth = p.EnemyHealth;
            ReactionTime = p.ReactionTime;
            AttackInterval = p.AttackInterval;
            AttackDuration = p.AttackDuration;
            Recoil = p.Recoil;
            FogOfWar = p.FogOfWar;
            AdvancedDebuff = p.AdvancedDebuff;
            LootItemCount = p.LootItemCount;
            LootQuality = p.LootQuality;
        }

        private string Get(string k, string d)
        {
            string v; return _raw.TryGetValue(k, out v) ? v : d;
        }
        private bool GetBool(string k, bool d)
        {
            string v;
            if (!_raw.TryGetValue(k, out v)) return d;
            v = v.Trim().ToLowerInvariant();
            return v == "1" || v == "true" || v == "yes" || v == "on";
        }
        private int GetInt(string k, int d)
        {
            string v; int r;
            return _raw.TryGetValue(k, out v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out r) ? r : d;
        }
        private float GetFloat(string k, float d)
        {
            string v; float r;
            return _raw.TryGetValue(k, out v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out r) ? r : d;
        }
    }
}
