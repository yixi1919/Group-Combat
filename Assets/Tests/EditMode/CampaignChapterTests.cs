using System;
using System.Linq;
using Legion;
using NUnit.Framework;
using UnityEngine;
public sealed class CampaignChapterTests
{
    [Test]public void CampaignHasTenChaptersAndPreservesFirstChapterIds()
    {
        var c=Resources.Load<LegionGameConfig>("Legion/GameConfig");Assert.That(c.stages.Length,Is.EqualTo(80));Assert.That(c.stages[0].id,Is.EqualTo("S0101"));Assert.That(c.stages[7].id,Is.EqualTo("S0108"));
        var p=new LegionProfile();Assert.False(p.IsStageUnlocked(8));p.stageStars[7]=1;Assert.True(p.IsStageUnlocked(8));Assert.False(p.IsStageUnlocked(79));p.stageStars[78]=1;Assert.True(p.IsStageUnlocked(79));
    }
    [Test]public void FirstChapterRejectsBladeEvenIfFullyGrown()
    {
        var c=new LegionConfigRepository(Resources.Load<LegionGameConfig>("Legion/GameConfig"));var p=new LegionProfile();p.levels[6]=60;
        for(int stage=0;stage<8;stage++){var w=new CombatWorld(c,p,stage,119);w.StartRun();Assert.False(w.Cards.CanApply(c.Card("C36")));Assert.False(w.Cards.CanApply(c.Card("C37")));Assert.IsNull(w.Spawn(c.Unit("U07"),Vector2.zero));}
        var later=new CombatWorld(c,p,8,119);later.StartRun();Assert.True(later.Cards.CanApply(c.Card("C36")));Assert.NotNull(later.Spawn(c.Unit("U07"),Vector2.zero));Assert.True(later.Cards.CanApply(c.Card("C37")));
    }
    [Test]public void LegacyEightStagesAndChestFlagsMigrateWithoutWrapping()
    {
        var p=new LegionProfile{stageStars=new[]{1,3,7,0,0,0,0,1},stageChestClaimed=null,stageChestMask=129,cameraSize=9.6f,cameraRevision=0};ProgressionRules.Migrate(p,DateTime.UtcNow);
        Assert.That(p.stageStars.Length,Is.EqualTo(80));Assert.That(p.stageStars[2],Is.EqualTo(7));Assert.True(p.ChestClaimed(7));Assert.False(p.ChestClaimed(39));p.stageChestClaimed[39]=true;Assert.True(p.ChestClaimed(39));Assert.False(p.ChestClaimed(71));Assert.That(p.cameraSize,Is.EqualTo(4.8f));
        p.cameraSize=2.4f;Assert.True(LegionMetaService.IsValid(p));p.cameraSize=7.2f;Assert.True(LegionMetaService.IsValid(p));p.cameraSize=12;Assert.False(LegionMetaService.IsValid(p));p.cameraSize=2;Assert.False(LegionMetaService.IsValid(p));
    }
}
