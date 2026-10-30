from pathlib import Path
import json
R=Path(__file__).resolve().parents[1]
def edit(name,old,new):
 p=R/name;s=p.read_text(encoding='utf-8-sig');assert old in s,(name,old[:80]);p.write_text(s.replace(old,new),encoding='utf-8')
P='Assets/Script/Runtime/Legion/'
edit(P+'BattleShop.cs','public BattleShopPrice[] prices;','public float priceMultiplier=1.2f;\n        public BattleShopPrice[] prices;')
edit(P+'BattleShop.cs','value*multiplier','value*multiplier*priceMultiplier')
p=R/'Assets/Resources/Legion/ShopPrices.json';d=json.loads(p.read_text());d['priceMultiplier']=1.2;d['prices'].append(dict(id='C41',coins=30));p.write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
edit(P+'CardService.cs','public int FreeRolls {get;private set;}=1;public int AdRolls {get;private set;}','public int FreeRolls {get;private set;}=1;public int AdRolls {get;private set;}\n        public int PaidRolls {get;private set;} public bool AllTaken {get;private set;}\n        public int RollPrice=>(int)Math.Min(int.MaxValue,100L*(PaidRolls+1L));\n        public bool CanRoll=>world.IsShopping&&PendingRecruit==null&&world.BattleCoins>=RollPrice;\n        public bool CanAdRoll=>world.IsShopping&&PendingRecruit==null&&AdRolls<3;\n        public bool CanTakeAll=>world.IsShopping&&PendingRecruit==null&&!AllTaken&&(!Sold[0]||!Sold[1]||!Sold[2]);')
old='public bool Roll(){if(!world.IsChoosing||PendingRecruit!=null||IsLegendary||IsInitialRecruit||FreeRolls<=0)return false;FreeRolls--;Draw(Source);return true;}\n        public bool AdRoll(string transaction)\n        {if(!world.IsChoosing||PendingRecruit!=null||IsLegendary||IsInitialRecruit||AdRolls>=2||FreeRolls>0||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;AdRolls++;Draw(Source);return true;}'
new='''public bool Roll()
        {
            if(IsShop){if(!CanRoll||!world.SpendBattleCoins(RollPrice))return false;PaidRolls++;Draw(Source);return true;}
            if(!world.IsChoosing||PendingRecruit!=null||IsLegendary||IsInitialRecruit||FreeRolls<=0)return false;
            FreeRolls--;Draw(Source);return true;
        }
        public bool AdRoll(string transaction)=>AdRoll(transaction,Revision);
        public bool AdRoll(string transaction,int expectedRevision)
        {
            if(!CanAdRoll||expectedRevision!=Revision||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;
            AdRolls++;Draw(Source);return true;
        }
        public bool TakeAll(string transaction,int expectedRevision)
        {
            if(!CanTakeAll||expectedRevision!=Revision||string.IsNullOrEmpty(transaction)||!adTransactions.Add(transaction))return false;
            AllTaken=true;
            // Capacity first; the optional unit picker is deferred until the other goods are granted.
            for(int pass=0;pass<3;pass++)for(int slot=0;slot<3;slot++)
            {
                var o=Offers[slot];if(o==null||Sold[slot])continue;
                int priority=o.id=="C15"||o.id=="X03"?0:o.id=="C40"?2:1;
                if(priority!=pass||!CanApply(o))continue;
                if(o.definition!=null&&o.definition.category==CardCategory.Command&&EmptyCommandSlots<o.Quantity)continue;
                Sold[slot]=true;Revision++;Grant(o);
            }
            return true;
        }
        private void Grant(CardOffer offer)
        {
            if(offer.id=="C40"){PendingRecruit=offer;return;}
            world.TraceEvent("card_pick",offer.VariantId);
            if(offer.definition!=null&&offer.definition.category==CardCategory.Command)
            {
                int remaining=offer.Quantity;for(int i=0;i<CommandCapacity&&remaining>0;i++)if(Commands[i]==null){Commands[i]=offer.definition;remaining--;}
            }
            else world.ApplyCard(offer);
        }'''
edit(P+'CardService.cs',old,new)
old='''            if(offer.id=="C40"){PendingRecruit=offer;return true;}
            world.TraceEvent("card_pick",offer.VariantId);
            if(offer.definition!=null&&offer.definition.category==CardCategory.Command)
            {
                int remaining=offer.Quantity;for(int i=0;i<CommandCapacity&&remaining>0;i++)if(Commands[i]==null){Commands[i]=offer.definition;remaining--;}
            }
            else world.ApplyCard(offer);'''
edit(P+'CardService.cs',old,'            Grant(offer);if(PendingRecruit!=null)return true;')
edit(P+'RunBuild.cs',"number<=40?number-1:","number<=40?number-1:id[0]=='C'&&number==41?44:")
edit(P+'ProgressionRules.cs','CommandCount=14','CommandCount=15')
edit(P+'ProgressionRules.cs','n==38?13:-1','n==38?13:n==41?14:-1')
edit(P+'ProgressionRules.cs','index==12?"C35":"C38"','index==12?"C35":index==13?"C38":"C41"')
for name in ['ProgressionRules.cs','LegionProfile.cs']:edit(P+name,'0,1,0,0,0,0,1,1,0,0,0,0,0,0','0,1,0,0,0,0,1,1,0,0,0,0,0,0,0')
edit(P+'LegionUiIcon.cs','Scope,Pulse,Core }','Scope,Pulse,Core,Syringe }')
edit(P+'LegionUiAssets.cs','"ChestOpen","Sweep"','"ChestOpen","Sweep","Syringe"')
edit(P+'LegionCardArt.cs','case "C19":case "C37":return LegionUiIcon.Kind.Rage;','case "C19":return LegionUiIcon.Kind.Syringe;\n                case "C41":case "C37":return LegionUiIcon.Kind.Rage;')
edit('Assets/Editor/Ui15Art.cs','"已开宝箱","扫荡"','"已开宝箱","扫荡","兴奋剂"')
edit(P+'UnitRuntime.cs','targetLockedUntil,stationedUntil,knockedUntil,focusUntil;','targetLockedUntil,stationedUntil,knockedUntil,focusUntil,ironFistUntil;')
edit(P+'UnitRuntime.cs','knockedUntil=focusUntil=0;','knockedUntil=focusUntil=ironFistUntil=0;')
edit(P+'CombatWorld.Commands.cs','id=="C35"||id=="C38";','id=="C35"||id=="C38"||id=="C41";')
edit(P+'CombatWorld.Commands.cs','id=="C30"||id=="C38")return AllyCount;','id=="C30"||id=="C38"||id=="C41")return AllyCount;')
edit(P+'CombatWorld.Commands.cs','else if(id=="C25")BeginRally(point);','else if(id=="C41"){foreach(var u in Entities)if(u.Alive&&!u.IsEnemy&&!u.isDecoy)u.ironFistUntil=GameTime+CommandDuration(id,12);}\n            else if(id=="C25")BeginRally(point);')
edit(P+'CombatWorld.cs','if(!target.Alive||amount<=0)return;','if(!target.Alive||amount<=0)return;\n            if(source!=null&&!source.IsEnemy&&!source.isDecoy&&target.IsEnemy&&target.definition.heavy&&source.ironFistUntil>GameTime)amount*=1+Build.Value("C41",.2f)*CommandPower("C41");')
edit(P+'CombatWorld.cs','public event Action<Vector2,float> Exploded;','public event Action<Vector2,float> Exploded;\n        public event Action<Vector2,float,bool> ExplosionArtRequested;')
edit(P+'CombatWorld.Explosions.cs','public static float ExplosionFalloff','public const float BomberExplosionRadius=.9f;\n        public static float ExplosionFalloff')
edit(P+'CombatWorld.Explosions.cs','Exploded?.Invoke(source.position,radius);','Exploded?.Invoke(source.position,radius);ExplosionArtRequested?.Invoke(source.position,radius,source.definition.kind==UnitKind.Bomber);')
edit(P+'CombatWorld.Explosions.cs','u.attack*10,1.8f,true','u.attack*10,BomberExplosionRadius,true')
edit(P+'CombatWorld.Skills.cs','source.attack*10,1.8f,true','source.attack*10,BomberExplosionRadius,true')
edit(P+'CombatWorld.Actors.cs','Circle(u.position,1.8f)','Circle(u.position,BomberExplosionRadius)')
edit(P+'CombatWorld.Actors.cs','Exploded?.Invoke(point,radius);','Exploded?.Invoke(point,radius);ExplosionArtRequested?.Invoke(point,radius,false);')
