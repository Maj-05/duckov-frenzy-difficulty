param(
    [string]$GameDir = 'E:\steam\steamapps\common\Escape from Duckov'
)

$ErrorActionPreference = 'Stop'
$managed = Join-Path $GameDir 'Duckov_Data\Managed'
$core    = Join-Path $managed 'TeamSoda.Duckov.Core.dll'
$modDll  = Join-Path $PSScriptRoot 'bin\DeltaForceDifficulty.dll'

$cecil = 'E:\steam\steamapps\common\YAPYAP\BepInEx\core\Mono.Cecil.dll'
if (-not (Test-Path $cecil)) { throw "Mono.Cecil not found: $cecil" }
Add-Type -Path $cecil

$script:fail = 0
function Check([string]$name, $ok, [string]$detail = '') {
    if ([bool]$ok) { Write-Host ("  [PASS] " + $name) -ForegroundColor Green }
    else { Write-Host ("  [FAIL] " + $name + $(if ($detail) { "  -> $detail" } else { '' })) -ForegroundColor Red; $script:fail++ }
}
function Prop($type, [string]$n) { return @($type.Properties | Where-Object { $_.Name -eq $n })[0] }
function Field($type, [string]$n) { return @($type.Fields | Where-Object { $_.Name -eq $n })[0] }
function Meth($type, [string]$n) { return @($type.Methods | Where-Object { $_.Name -eq $n })[0] }

$asm = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($core)
Write-Host "Game API check: $core" -ForegroundColor Cyan

# 1. ModBehaviour
$mb = $asm.MainModule.GetType('Duckov.Modding.ModBehaviour')
Check 'Duckov.Modding.ModBehaviour exists' ($mb -ne $null)
$onAfter = Meth $mb 'OnAfterSetup'
Check 'ModBehaviour.OnAfterSetup is protected virtual' ($onAfter -and ((([int]$onAfter.Attributes) -band ([int][Mono.Cecil.MethodAttributes]::Family)) -ne 0))

# 2. GameRulesManager
$grm = $asm.MainModule.GetType('Duckov.Rules.GameRulesManager')
Check 'Duckov.Rules.GameRulesManager exists' ($grm -ne $null)
$pInst = Prop $grm 'Instance'
Check 'GameRulesManager.Instance (static)' ($pInst -and $pInst.GetMethod.IsStatic)
Check 'GameRulesManager.Current' ((Prop $grm 'Current') -ne $null)
$mNotify = Meth $grm 'NotifyRuleChanged'
Check 'GameRulesManager.NotifyRuleChanged (static)' ($mNotify -and $mNotify.IsStatic)
$pIdx = Prop $grm 'SelectedRuleIndex'
Check 'GameRulesManager.SelectedRuleIndex setter (non-public ok)' ($pIdx -and $pIdx.SetMethod)

# 3. Ruleset fields
$rs = $asm.MainModule.GetType('Duckov.Rules.Ruleset')
Check 'Duckov.Rules.Ruleset exists' ($rs -ne $null)
$ruleFields = @('damageFactor_ToPlayer','enemyHealthFactor','enemyReactionTimeFactor','enemyAttackTimeSpaceFactor','enemyAttackTimeFactor','recoilMultiplier','fogOfWar','advancedDebuffMode')
foreach ($f in $ruleFields) { Check ("Ruleset." + $f) ((Field $rs $f) -ne $null) }

# 4. LevelConfig loot
$lc = $asm.MainModule.GetType('LevelConfig')
Check 'LevelConfig exists' ($lc -ne $null)
$pLcInst = Prop $lc 'Instance'
Check 'LevelConfig.Instance (static)' ($pLcInst -and $pLcInst.GetMethod.IsStatic)
Check 'LevelConfig.LockRule' ((Prop $lc 'LockRule') -ne $null)
Check 'LevelConfig.Rule' ((Prop $lc 'Rule') -ne $null)
foreach ($f in @('lootboxItemCountMultiplier','lootBoxHighQualityChanceMultiplier')) { Check ("LevelConfig." + $f) ((Field $lc $f) -ne $null) }

# 5. RaidUtilities
$ru = $asm.MainModule.GetType('RaidUtilities')
Check 'RaidUtilities exists' ($ru -ne $null)
foreach ($ev in @('OnRaidEnd','OnRaidDead')) { Check ("RaidUtilities." + $ev) ((Field $ru $ev) -ne $null) }
$ri = @($ru.NestedTypes | Where-Object { $_.Name -eq 'RaidInfo' })[0]
Check 'RaidUtilities.RaidInfo.dead' ($ri -and ((Field $ri 'dead') -ne $null))

# 6. Built mod
if (Test-Path $modDll) {
    $mod = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($modDll)
    $t = $mod.MainModule.GetType('DeltaForceDifficulty.ModBehaviour')
    Check 'Mod DLL entry type exists' ($t -ne $null)
    Check 'Entry type derives Duckov.Modding.ModBehaviour' ($t -and $t.BaseType.FullName -eq 'Duckov.Modding.ModBehaviour')
    $refs = @($mod.MainModule.AssemblyReferences | ForEach-Object { $_.Name })
    Check 'References TeamSoda.Duckov.Core' ($refs -contains 'TeamSoda.Duckov.Core')
    Check 'No BepInEx dependency' (-not ($refs -contains 'BepInEx'))
} else {
    Check 'Mod DLL built (bin\DeltaForceDifficulty.dll)' $false
}

Write-Host ''
if ($script:fail -eq 0) { Write-Host 'ALL CHECKS PASSED' -ForegroundColor Green }
else { Write-Host ("{0} CHECK(S) FAILED" -f $script:fail) -ForegroundColor Red; exit 1 }
