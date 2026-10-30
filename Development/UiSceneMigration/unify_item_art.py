from pathlib import Path
p=Path('Assets/Script/Runtime/Legion/LegionCardArt.cs');s=p.read_text(encoding='utf8');a=s.index('        public static void RewardArt(');b=s.index('        public static LegionUiIcon.Kind Symbol',a)
s=s[:a]+'''        public static void RewardArt(this LegionUi ui,Transform parent,RewardKind kind,int index,float x,float y,float w,float h)
        {
            Sprite sprite;
            if(kind==RewardKind.UnitFragment)sprite=GameBootstrap.Instance.Assets.Load<Sprite>(GameBootstrap.Instance.LegionConfig.Unit("U0"+(index+1)).PortraitKey);
            else if(kind==RewardKind.CommandFragment||kind==RewardKind.EnhancementFragment)sprite=LegionUiAssets.Icon(Symbol(kind==RewardKind.CommandFragment?ProgressionRules.CommandId(index):"C"+(index+1).ToString("00")));
            else sprite=LegionUiAssets.Load(LegionUiAssets.RewardName(kind));
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,"RewardArt",x,y,w,h).gameObject);image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;
        }
''' +s[b:]
a=s.index('        public static void CardArt(');s=s[:a]+'''        public static void CardArt(this LegionUi ui,Transform parent,CardDefinitionSO card,float x,float y,float w,float h)
        {
            var image=UiSceneComponent.Get<Image>(ui.Box(parent,"CardArt",x,y,w,h).gameObject);image.raycastTarget=false;image.preserveAspect=true;
            image.sprite=card==null?null:card.category==CardCategory.Recruit?GameBootstrap.Instance.Assets.Load<Sprite>(GameBootstrap.Instance.LegionConfig.Unit(card.requiredUnit).PortraitKey):LegionUiAssets.Icon(Symbol(card.id));
            image.enabled=card!=null;
        }
    }
}
''';p.write_text(s,encoding='utf8')
