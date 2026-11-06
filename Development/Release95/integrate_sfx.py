from pathlib import Path
root=Path(__file__).resolve().parents[2]
def edit(path,old,new):
 p=root/path;s=p.read_text(encoding='utf-8-sig')
 if new in s:return
 assert old in s,(path,old[:80]);p.write_text(s.replace(old,new),encoding='utf-8')
edit('Assets/Script/Runtime/Legion/LegionGameController.cs',
 'if(name=="warning")Boot.Audio.PlayClip(warningSound,0.4f);else if(name=="card_pick"||name=="command")Boot.Audio.PlayClip(selectSound,0.35f);',
 'if(name=="warning"||name=="boss_enter")LegionSfx.Play(Sfx.Warning,.65f);else if(name=="card_pick"||name=="fusion")LegionSfx.Play(Sfx.Upgrade,.5f);else if(name=="command")LegionSfx.Play(Sfx.Command,.5f);else if(name=="experience_pickup")LegionSfx.Play(Sfx.Pickup,.16f);')
edit('Assets/Script/Runtime/Legion/LegionGameController.cs',
 'World.WeaponFired+=(source,target)=>alliedVfx73.Muzzle(source,target,World.GameTime);',
 '''World.WeaponFired+=(source,target)=>{alliedVfx73.Muzzle(source,target,World.GameTime);if(!source.IsEnemy)LegionSfx.Play(source.definition.kind==UnitKind.ArmorBreaker?Sfx.Piercing:source.definition.kind==UnitKind.Grenadier?Sfx.Grenade:Sfx.Rifle,.2f);};
            World.MeleeAttacked+=(source,target)=>{if(!source.IsEnemy)LegionSfx.Play(Sfx.Melee,.14f);};
            World.Healed+=(source,target)=>LegionSfx.Play(Sfx.Heal,.18f);
            World.ExplosionArtRequested+=(position,radius,kind)=>LegionSfx.Play(Sfx.Explosion,.28f);
            World.ProjectileImpacted+=(source,position)=>LegionSfx.Play(Sfx.Impact,.08f);''')
edit('Assets/Script/Runtime/Legion/LegionGameController.cs',
 'private void OnDeath(UnitRuntime u){',
 'private void OnDeath(UnitRuntime u){if(u.hp<=0&&!u.isDecoy)LegionSfx.Play(u.IsEnemy?Sfx.EnemyDeath:Sfx.AllyDeath,u.IsEnemy?.12f:.6f);')
edit('Assets/Script/Runtime/Legion/LegionGameController.cs',
 'Boot.LegionMeta.ClaimRun(result);ended=true;',
 'Boot.LegionMeta.ClaimRun(result);LegionSfx.Play(result.victory?Sfx.Victory:Sfx.Defeat,.7f);ended=true;')
edit('Assets/Script/Runtime/Legion/ExperiencePickups90.cs',
 'Experience+=pick.amount;pick.active=false;',
 'Experience+=pick.amount;pick.active=false;TraceEvent("experience_pickup","");')
edit('Assets/Script/Runtime/Legion/LegionUi.cs','onClick.AddListener(action);','onClick.AddListener(()=>{LegionSfx.Play(Sfx.Click,.3f);action?.Invoke();});')
