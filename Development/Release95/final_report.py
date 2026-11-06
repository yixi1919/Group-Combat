from pathlib import Path
import hashlib,json,re,wave

folder=Path(__file__).resolve().parent
root=folder.parents[1]
load=lambda name:json.loads((folder/name).read_text(encoding='utf-8-sig'))
regression=load('regression-tests.json');build=load('build-result.json');battle=load('battle-sweep-simulation.json');economy=load('economy-model.json')
envelope=json.loads((root/'Development/ConfigSource/balance.json').read_text(encoding='utf-8-sig'));data=json.loads(envelope['payload'])
source=root/'Development/Balance/军团数值平衡表.xlsx'
assert hashlib.sha256(source.read_bytes()).hexdigest()==data['sourceHash']
config=(root/'Assets/Resources/Legion/GameConfig.asset').read_text(encoding='utf-8-sig')
assert data['sourceHash'] in config and envelope['contentHash'] in config
assert len(data['stages'])==80 and len(data['units'])==37 and len(data['cards'])==47
assert len(battle['rows'])==15 and all(r['victory'] and r['finished'] for r in battle['rows'])
assert regression['failed']==0 and build['errors']==0 and build['result']=='Succeeded'

with wave.open(str(folder/'sfx-preview.wav'),'wb') as output:
    output.setparams((1,2,22050,0,'NONE','not compressed'))
    for entry in load('sfx-manifest.json'):
        with wave.open(str(root/'Assets/Resources/Legion/Audio/Sfx'/(entry['name']+'.wav')),'rb') as source_audio:
            output.writeframes(source_audio.readframes(source_audio.getnframes()))
        output.writeframes(b'\0\0'*5512)

lines=['# 2026-11-05 收尾整合验收记录','',
'本轮代码、素材与80关数据已落地；数值属于第一版可继续实测调整的基线。未清空或重置现有玩家存档。Android真机验收与TapTap发布准备不在本轮范围。','',
'## 完成内容','',
'- 制作并接入18个原创程序合成SFX，含战斗、拾取、选卡、指令、升级、领奖、胜负及界面反馈；带独立冷却、并发限制、反馈声部和音量控制。',
'- 修复业务数据无效但校验和正常时的备份恢复；重复结算保留奖励展示；非法结算拒绝；入场中断体力返还一次；保存失败重试与退出保存。',
'- 修复关底Boss仍存活时可能提前胜利的问题。仍不支持中途续战，进入战场后杀进程不补发未完成战斗奖励。',
'- 10章80关全部配置；第2～10章各两种变种，共18种；普通、怪潮、精英与召唤池分开。图鉴支持全部30种敌人及三页浏览。',
'- 调整兵种等级收益、治疗成长、科技/防具/初始增援价格、首通/重刷/补给收益。重刷固定获得2～6钻石。等级不再是唯一参考面板。',
'- 保留已有单位预制体和本轮前已有的卡牌/表现数据；导表保留现有预制体，避免覆盖手工枪口和表现。优化经验拾取扫描，规则保持一致。','',
'## 验证','',
f'- 本轮相关Unity回归：{regression["passed"]}通过，0失败，包含存档、奖励、音效、经验拾取、Boss、章节与图鉴。',
'- Python导表测试：9通过，包含总表与实际导出数据一致性。',
'- 全部80关的时间窗连续性、敌人引用、变种投放与建议面板合法性通过检查。',
'- 15个关键关卡模拟全部通过：种子9501，游戏原始0.05秒步长，收集安全范围经验与基础避险，不用广告/指令，不依赖随机升星。',
f'- Windows开发试玩构建成功，{build["errors"]}错误、{build["warnings"]}警告；程序：`Builds/Windows/LegionSurvivors.exe`。','',
'| 关卡 | 主力Lv. | 防具Lv. | 武器科技 | 初始增援 | 通关时间 |','|---:|---:|---:|---:|---:|---:|']
for row in battle['rows']:
    i=row['stage']-1;seconds=round(row['seconds'])
    lines.append(f'| {i+1} | {row["level"]} | {int(i*.8)} | {min(9,i//8)} | {min(4,i//16)} | {seconds//60}:{seconds%60:02d} |')
lines+=['','## 养成与资源模型','',
'参考路线：六个基础兵种逐步升至30级，裂锋兵解锁后同步升至步枪手等级；同时投资防具、武器科技和少量初始增援。末关参考防具63、武器科技9、初始增援4，单位均一星。','',
f'保守模型累计约{economy["total_replays"]}次旧关胜利收益，多数推进节点约1～3次，章节解锁/增援等节点可能更多。模型计入全部七个兵种的实际升级成本、参考防具/科技/增援和首通宝箱，只计一次签到金币及一次日首胜，不计后续每日福利、广告、随机掉落。实玩资源需求会因路线和每日领取而变化。','',
'金币提供可预期的基础成长；钻石可用于体力、碎片兑换和指令槽，避免关键升级被随机碎片卡死。面板提示为建议，不是硬性入场门槛。','',
'## 验证边界与剩余事项','',
'- 这不是“任何玩家每关都必须刷固定次数”的保证。不同种子、操作与选卡会改变结果，严格的“刚好通关”仍需真人逐关复调；本轮完成的是可运行的内容与首版成长曲线。',
'- 早期全量历史测试检查为366通过、28失败，原始结果见 `initial-tests.json` 与 `initial-test-failures.txt`。多项仍按旧时长、旧刷怪数或旧UI结构断言，未逐一迁移，不能声称全量测试全绿。本轮相关回归98项最终全部通过。',
'- Android包、真机性能/触控/切后台，以及TapTap资质、隐私、签名、上传均留到下一轮。','',
'## 查看与复现','',
'- [SFX连续试听](sfx-preview.wav)；顺序见 `sfx-manifest.json`。',
'- [变种渲染预览](variants-preview.png)、[图鉴小屏预览](codex-overview.png)。',
'- 原始战斗记录：`battle-sweep-simulation.json`；资源模型：`economy-model.json`；Unity回归：`regression-tests.json`；构建：`build-result.json`。',
'- 数据源与重建说明见 [README](README.md)。`Before` 保留修改前的工作簿。',
'- 本报告生成时已校验总表哈希、导出JSON与实际GameConfig来源一致。','']
(folder/'验收记录.md').write_text('\n'.join(lines),encoding='utf-8')
print('Report generated; workbook, export and GameConfig hashes match.')
