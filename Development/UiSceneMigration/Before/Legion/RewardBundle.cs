using System;
using System.Collections.Generic;
namespace Legion
{
    public enum RewardKind { Coins,Diamonds,UnitFragment,CommandFragment,EnhancementFragment,AdTicket,BlindBox }
    [Serializable]public sealed class RewardEntry {public RewardKind kind;public int index,amount;public string name;}
    [Serializable]public sealed class RewardBundle
    {
        public string title="获得奖励";public List<RewardEntry> entries=new List<RewardEntry>();
        public void Add(RewardKind kind,int index,int amount,string name){if(amount<=0)return;foreach(var e in entries)if(e.kind==kind&&e.index==index){e.amount+=amount;return;}entries.Add(new RewardEntry{kind=kind,index=index,amount=amount,name=name});}
        public string Summary(){var s="";foreach(var e in entries)s+=e.name+" ×"+e.amount+"\n";return s;}
    }
}
