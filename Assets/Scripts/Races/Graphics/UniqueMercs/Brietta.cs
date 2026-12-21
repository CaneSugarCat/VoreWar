using System;
using System.Collections.Generic;
using System.Linq;
using TaurusClothes;
using UnityEngine;

class Brietta : BlankSlate
{
    readonly Sprite[] Sprites = SpriteDictionary.BriettaBody;

    RaceFrameList SwallowAnimation = new RaceFrameList(new int[4] { 0, 1, 2, 3}, new float[4] { 1f, .1f, .1f, .1f });

    public Brietta()
    {
        CanBeGender = new List<Gender>() { Gender.Female };

        SpecialAccessoryCount = 0;
        ClothingShift = new Vector3(0, 0, 0);
        AvoidedEyeTypes = 0;
        AvoidedMouthTypes = 0;

        ExtendedBreastSprites = true;

        HairColors = 1;
        HairStyles = 1;
        SkinColors = 1;
        AccessoryColors = 1;
        EyeTypes = 1;
        EyeColors = 1;
        SecondaryEyeColors = 1;
        BodySizes = 3;
        AllowedMainClothingTypes = new List<MainClothing>();
        AllowedWaistTypes = new List<MainClothing>();
        MouthTypes = 0;
        AvoidedMainClothingTypes = 0;
        TailTypes = 2;
        BodyAccentTypes1 = 2;
        clothingColors = 1;

        AllowedMainClothingTypes = new List<MainClothing>()
        {
            new BriettaRobe(),
            new BriettaBikini(),
        };

        AllowedWaistTypes = new List<MainClothing>() //Bottoms
        {
        };

        AllowedClothingHatTypes = new List<ClothingAccessory>();

        ExtraMainClothing1Types = new List<MainClothing>() //Over
        {
            new BriettaCloak(),
            new BriettaHood(),
        };

        ExtraMainClothing2Types = new List<MainClothing>() //Stocking
        {
            new BriettaStockings(),
        };

        ExtraMainClothing3Types = new List<MainClothing>() //Hat
        {
            new BriettaHat(),
            new BriettaHatGlasses(),
            new BriettaGlasses(),
        };


        Body = new SpriteExtraInfo(4, BodySprite, WhiteColored);
        Head = new SpriteExtraInfo(15, HeadSprite, WhiteColored);
        BodyAccessory = new SpriteExtraInfo(16, AccessorySprite, WhiteColored); //Ears
        SecondaryAccessory = new SpriteExtraInfo(1, SecondaryAccessorySprite, WhiteColored); // Tail
        BodyAccent = new SpriteExtraInfo(2, BodyAccentSprite, WhiteColored); // Left Arm
        BodyAccent2 = new SpriteExtraInfo(8, BodyAccentSprite2, WhiteColored); // Right Arm
        BodyAccent3 = new SpriteExtraInfo(13, BodyAccentSprite3, WhiteColored); // Chest Fluff
        BodyAccent4 = new SpriteExtraInfo(19, BodyAccentSprite4, WhiteColored); // Spell Effect
        BodyAccent5 = new SpriteExtraInfo(19, BodyAccentSprite5, WhiteColored); // Burp Cloud
        BodyAccent6 = null;
        BodyAccent7 = null;
        BodyAccent8 = null;
        BodyAccent9 = null;
        BodyAccent10 = null;
        Mouth = null;
        Hair = null;
        Hair2 = null;
        Eyes = null;
        SecondaryEyes = null;
        Weapon = null;
        BackWeapon = null;
        BodySize = null;
        Breasts = new SpriteExtraInfo(11, BreastsSprite, WhiteColored);
        SecondaryBreasts = null;
        Belly = new SpriteExtraInfo(9, null, WhiteColored);
        BreastShadow = null;
        Dick = null;
        Balls = null;
    }

    internal override int BreastSizes => 4;
    internal override int DickSizes => 1;

    internal override void RunFirst(Actor_Unit actor)
    {
        base.RunFirst(actor);
    }

    internal override void SetBaseOffsets(Actor_Unit actor)
    {
        AddOffset(Belly, 0, -20 * .625f);
    }

    internal void SetUpAnimations(Actor_Unit actor)
    {
        actor.AnimationController.frameLists = new AnimationController.FrameList[]
        { new AnimationController.FrameList(),
          new AnimationController.FrameList(), };
        actor.AnimationController.frameLists[0].currentlyActive = false;
        actor.AnimationController.frameLists[1].currentlyActive = false;
    }
    protected override Sprite AccessorySprite(Actor_Unit actor)
    {
        if (actor.Unit.ClothingExtraType3 == 1 || actor.Unit.ClothingExtraType3 == 2) // Wearing hat
        {
            if (actor.AnimationController.frameLists[0].currentlyActive)
            {
                return Sprites[33];
            }
            return Sprites[32];
        }
        if (actor.AnimationController.frameLists[0].currentlyActive)
        {
            return Sprites[30];
        }
        if (actor.GetStomachSize(20) >= 15)
            return Sprites[21];
        return Sprites[29];
    }
    protected override Sprite SecondaryAccessorySprite(Actor_Unit actor)
    {
        return Sprites[3 + (actor.IsAttacking ? 1 : 0)];
    }
    protected override Sprite BackWeaponSprite(Actor_Unit actor) => null;
    internal override Sprite BellySprite(Actor_Unit actor, GameObject belly)
    {
        if (actor.HasBelly)
        {
            int size = actor.GetStomachSize(20);
            if (actor.PredatorComponent.IsUnitOfSpecificationInPrey(Race.Selicia, true, PreyLocation.stomach, PreyLocation.womb) && actor.GetStomachSize(20, 1) == 20)
                return Sprites[69];
            else if (actor.PredatorComponent.IsUnitOfSpecificationInPrey(Race.Selicia, false, PreyLocation.stomach, PreyLocation.womb))
            {
                if (actor.GetStomachSize(19, 0.5f) == 20)
                    return Sprites[68];
                if (actor.GetStomachSize(19, 0.55f) == 20)
                    return Sprites[67];
                if (actor.GetStomachSize(19, 0.6f) == 20)
                    return Sprites[66];
                if (actor.GetStomachSize(19, 0.65f) == 20)
                    return Sprites[65];
                if (actor.GetStomachSize(19, 0.7f) == 20)
                    return Sprites[64];
                if (actor.GetStomachSize(19, 0.75f) == 20)
                    return Sprites[63];
                if (actor.GetStomachSize(19, 0.8f) == 20)
                    return Sprites[62];
                if (actor.GetStomachSize(19, 0.85f) == 20)
                    return Sprites[61];
                if (actor.GetStomachSize(19, 0.90f) == 20)
                    return Sprites[60];
            }
            return Sprites[40 + size];
        }
        return null;
    }

    protected override Sprite BodyAccentSprite(Actor_Unit actor)
    {
        if (actor.IsCastingSpell)
        {
            return Sprites[6 + actor.Unit.BreastSize];
        }
        return Sprites[5];
    }

    protected override Sprite BodyAccentSprite2(Actor_Unit actor)
    {
        if (actor.IsCastingSpell)
        {
            return Sprites[15];
        }
        if (actor.HasBelly)
        {
            if (actor.Unit.BodySize == 2)
                return Sprites[12 + actor.Unit.BodySize];
        }
        if (actor.Unit.BodySize == 2)
            return Sprites[11];
        return Sprites[10];
    }

    protected override Sprite BodyAccentSprite3(Actor_Unit actor)
    {
        if (actor.AnimationController.frameLists[0].currentlyActive)
        {
            if (SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] == 1)
            {
                return Sprites[35];
            }
            else if (SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] != 0)
            {
                return Sprites[36];
            }
        }
        return Sprites[34];
    }

    protected override Sprite BodyAccentSprite4(Actor_Unit actor)
    {
        if (actor.IsCastingSpell)
        {
            return Sprites[37];
        }
        if (actor.IsCastingVoreSpell)
        {
            return Sprites[38];
        }
        return null;
    }

    protected override Sprite BodyAccentSprite5(Actor_Unit actor)
    {
        if (actor.IsBurping)
        {
            return Sprites[39];
        }
        return null;
    }

    protected override Color BodyAccessoryColor(Actor_Unit actor) => Color.white;
    protected override Color BodyColor(Actor_Unit actor) => Color.white;
    protected override Sprite BodySizeSprite(Actor_Unit actor) => null;
    protected override Sprite BodySprite(Actor_Unit actor)
    {
        return Sprites[0 + actor.Unit.BodySize];
    }

    protected override Sprite HeadSprite(Actor_Unit actor)
    {
        if (actor.IsAttacking)
            return Sprites[27];
        if (actor.IsCastingSpell)
            return Sprites[28];
        if (actor.IsBurping)
            return Sprites[22];

        if (actor.AnimationController.frameLists == null)
            SetUpAnimations(actor);

        if (actor.IsEating)
        {
            actor.AnimationController.frameLists[0].currentlyActive = true;
        }

        if (actor.AnimationController.frameLists[0].currentlyActive == false)
        {
            if (actor.GetStomachSize(20) >= 15)
                return Sprites[21];
            return Sprites[20];
        }

        if (actor.AnimationController.frameLists[0].currentTime >= SwallowAnimation.times[actor.AnimationController.frameLists[1].currentFrame])
        {
            actor.AnimationController.frameLists[0].currentFrame++;
            actor.AnimationController.frameLists[0].currentTime = 0f;

            if (actor.AnimationController.frameLists[0].currentFrame >= SwallowAnimation.frames.Length)
            {
                actor.AnimationController.frameLists[0].currentlyActive = false;
                actor.AnimationController.frameLists[0].currentTime = 0;
                actor.AnimationController.frameLists[0].currentFrame = 0;
            }
        }

        return Sprites[23 + SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame]];
    }
    protected override Sprite BreastsShadowSprite(Actor_Unit actor) => null;
    protected override Sprite BreastsSprite(Actor_Unit actor)
    {
        return Sprites[16 + actor.Unit.BreastSize];
    }
    internal override Color ClothingColor(Actor_Unit actor) => Color.white;
    protected override Sprite DickSprite(Actor_Unit actor) => null;
    protected override Color EyeColor(Actor_Unit actor) => Color.white;
    protected override Sprite EyesSecondarySprite(Actor_Unit actor) => null;
    protected override Sprite EyesSprite(Actor_Unit actor) => null;
    protected override Color HairColor(Actor_Unit actor) => Color.white;
    protected override Sprite HairSprite(Actor_Unit actor)
    {
        return null;
    }
    protected override Sprite HairSprite2(Actor_Unit actor)
    {
        return null;
    }
    protected override Sprite MouthSprite(Actor_Unit actor) => null;
    protected override Color ScleraColor(Actor_Unit actor) => Color.white;
    protected override Sprite WeaponSprite(Actor_Unit actor)
    {
        if (actor.IsAttacking)
            return Sprites[47];
        return Sprites[46];
    }


    class BriettaCloak : MainClothing
    {
        public BriettaCloak()
        {
            clothing1 = new SpriteExtraInfo(14, null, WhiteColored); // Top
            clothing2 = new SpriteExtraInfo(7, null, WhiteColored); // Mid
            clothing3 = new SpriteExtraInfo(3, null, WhiteColored); // Bot
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[31];
            DiscardUsesPalettes = false;
            Type = 198000;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            if (actor.HasBelly)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[4 + actor.GetStomachSize(20)];
            }
            else
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[0 + actor.Unit.BreastSize];
            }
            clothing2.GetSprite = (s) => SpriteDictionary.BriettaClothes[24 + actor.Unit.BodySize];
            clothing3.GetSprite = (s) => SpriteDictionary.BriettaClothes[actor.IsCastingSpell || actor.IsCastingVoreSpell ? 30 : 27 + actor.Unit.BreastSize];
            base.Configure(sprite, actor);
        }
    }

    class BriettaRobe: MainClothing
    {
        public BriettaRobe()
        {
            clothing1 = new SpriteExtraInfo(12, null, WhiteColored); // Top
            clothing2 = new SpriteExtraInfo(10, null, WhiteColored); // Mid
            clothing3 = new SpriteExtraInfo(6, null, WhiteColored); // Bot
            blocksDick = false;
            coversBreasts = true;
            DiscardSprite = SpriteDictionary.BriettaRobe[47];
            DiscardUsesPalettes = false;
            Type = 198999;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => SpriteDictionary.BriettaRobe[0 + actor.Unit.BreastSize];
            if (actor.HasBelly)
            {
                int size = actor.GetStomachSize(20);
                if (size >= 10)                
                    clothing2.GetSprite = (s) => SpriteDictionary.BriettaRobe[37 + size - 10];
                else
                    clothing2.GetSprite = (s) => SpriteDictionary.BriettaRobe[7 + (actor.Unit.BodySize * 10) + size];
                clothing3.GetSprite = (s) => null;
            }
            else
            {
                clothing2.GetSprite = null;
                clothing3.GetSprite = (s) => SpriteDictionary.BriettaRobe[4 + actor.Unit.BodySize];
            }
            base.Configure(sprite, actor);
        }
    }

    class BriettaHood : MainClothing
    {
        public BriettaHood()
        {
            clothing1 = new SpriteExtraInfo(14, null, WhiteColored);
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[33];
            DiscardUsesPalettes = false;
            Type = 198001;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[32];

            base.Configure(sprite, actor);
        }
    }

    class BriettaBikini : MainClothing
    {
        public BriettaBikini()
        {
            clothing1 = new SpriteExtraInfo(12, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(6, null, WhiteColored);
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[41];
            DiscardUsesPalettes = false;
            Type = 198003;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[34 + actor.Unit.BreastSize];
            clothing2.GetSprite = (s) => SpriteDictionary.BriettaClothes[38 + actor.Unit.BodySize];

            base.Configure(sprite, actor);
        }
    }

    class BriettaStockings : MainClothing
    {
        public BriettaStockings()
        {
            clothing1 = new SpriteExtraInfo(5, null, WhiteColored);
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[46];
            DiscardUsesPalettes = false;
            Type = 198004;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[43 + actor.Unit.BodySize];

            base.Configure(sprite, actor);
        }
    }

    class BriettaHatGlasses: MainClothing
    {
        public BriettaHatGlasses()
        {
            clothing1 = new SpriteExtraInfo(18, null, WhiteColored); // Hat
            clothing2 = new SpriteExtraInfo(17, null, WhiteColored); // Glasses
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[55];
            DiscardUsesPalettes = false;
            Type = 198005;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            if (actor.AnimationController.frameLists[0].currentlyActive && Races.Brietta.SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] == 0)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[52];
                clothing2.GetSprite = (s) => SpriteDictionary.BriettaClothes[49];
            }
            else if (actor.AnimationController.frameLists[0].currentlyActive)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[51];
                clothing2.GetSprite = (s) => SpriteDictionary.BriettaClothes[48];
            }
            else
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[50];
                clothing2.GetSprite = (s) => SpriteDictionary.BriettaClothes[47];
            }

            base.Configure(sprite, actor);
        }
    }

    class BriettaGlasses: MainClothing
    {
        public BriettaGlasses()
        {
            clothing1 = new SpriteExtraInfo(17, null, WhiteColored); // Glasses
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[53];
            DiscardUsesPalettes = false;
            Type = 198006;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            if (Races.Brietta.SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] == 0)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[49];
            }
            else if (actor.AnimationController.frameLists[0].currentlyActive)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[48];
            }
            else
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[47];
            }

            base.Configure(sprite, actor);
        }
    }

    class BriettaHat: MainClothing
    {
        public BriettaHat()
        {
            clothing1 = new SpriteExtraInfo(18, null, WhiteColored);
            blocksDick = false;
            coversBreasts = false;
            DiscardSprite = SpriteDictionary.BriettaClothes[54];
            DiscardUsesPalettes = false;
            Type = 198007;

        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            if (actor.AnimationController.frameLists[0].currentlyActive && Races.Brietta.SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] == 0)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[52];
            }
            else if (actor.AnimationController.frameLists[0].currentlyActive)
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[51];
            }
            else
            {
                clothing1.GetSprite = (s) => SpriteDictionary.BriettaClothes[50];
            }

            base.Configure(sprite, actor);
        }
    }

}
