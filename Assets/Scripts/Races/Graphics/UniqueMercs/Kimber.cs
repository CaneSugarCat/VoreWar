using System.Collections.Generic;
using System.Linq;
using UnityEngine;

class Kimber : DefaultRaceData
{
    readonly Sprite[] BodySprites = SpriteDictionary.KimberBody;
    readonly static Sprite[] ClothingSprites = SpriteDictionary.KimberClothes;
    readonly Sprite[] SilhouettesSprites = SpriteDictionary.KimberLightningboltSilhouettes;
    internal DisplayState displayState = DisplayState.Normal;

    bool fluffHidden = false;

    internal enum DisplayState
    {
        Normal,
        LightningBolt,
    }

    RaceFrameList LightningBoltEffect = new RaceFrameList(new int[6] { 0, 1, 2, 3, 4, 5}, new float[6] { .3f, .05f, .05f, .05f, .05f, .55f});
    internal Kimber()
    {

        SpecialAccessoryCount = 0;
        ClothingShift = new Vector3(0, 0, 0);
        AvoidedEyeTypes = 0;
        AvoidedMouthTypes = 0;

        clothingColors = 1;

        HeadTypes = 5;
        SpecialAccessoryCount = 1;
        AccessoryColors = 2;
        VulvaTypes = 2;
        BodyAccentTypes1 = 3; //Dick Types
        BodyAccentTypes2 = 2; //Male Body Types
        BodyAccentTypes3 = 2; //Chest Fluff toggle
        BodyAccentTypes4 = 2; //Eyelash toggle
        BodyAccentTypes5 = 2; //Wound toggle
        FurTypes = 2; // nsfw toggle; 0 is off
        EyeTypes = 1;
        EyeColors = 1;
        SecondaryEyeColors = 1;
        BodySizes = 2;        

        AllowedMainClothingTypes = new List<MainClothing>()
        {
            new PiercingTop(),
            new GenericTop1(),
            new GenericTop2(),
            new GenericTop3(),
            new GoldTop1(),
            new GoldTop2(),
            new SorcererOutfit(),
            new Armor(),
            new ArmorPantless(),
            new ChainmailBikini(),
            new Rags(),
        };

        AvoidedMainClothingTypes = 0;
        AvoidedEyeTypes = 0;

        AllowedWaistTypes = new List<MainClothing>()
        {
            new PiercingBot(),
            new GenericBot1(),
            new GenericBot2(),
            new GenericBot3(),
            new GenericBot4(),
        };


        ExtraMainClothing1Types = new List<MainClothing>()
        {
            new PiercingBelly()
    };

        clothingColors = ColorPaletteMap.GetPaletteCount(ColorPaletteMap.SwapType.AviansSkin);


        AllowedClothingHatTypes = new List<ClothingAccessory>();

        MouthTypes = 0;
        AvoidedMainClothingTypes = 0;

        ExtendedBreastSprites = false;

        Body = new SpriteExtraInfo(2, BodySprite, WhiteColored);
        BodyAccessory = new SpriteExtraInfo(12, AccessorySprite, WhiteColored); //Chest Fluff;
        Head = new SpriteExtraInfo(7, HeadSprite, WhiteColored);
        BodyAccent = new SpriteExtraInfo(1, BodyAccentSprite, WhiteColored); // Tail
        BodyAccent2 = new SpriteExtraInfo(1, BodyAccentSprite2, WhiteColored); // Left Arm
        BodyAccent3 = new SpriteExtraInfo(2, BodyAccentSprite3, WhiteColored); // Left Leg
        BodyAccent4 = new SpriteExtraInfo(4, BodyAccentSprite4, WhiteColored); // Right Leg
        BodyAccent5 = new SpriteExtraInfo(8, BodyAccentSprite5, WhiteColored); // Eyelashes
        BodyAccent6 = new SpriteExtraInfo(13, BodyAccentSprite6, WhiteColored); // Lower Magic Effect 
        BodyAccent7 = new SpriteExtraInfo(14, BodyAccentSprite7, WhiteColored); // Right Arm
        BodyAccent8 = new SpriteExtraInfo(15, BodyAccentSprite8, WhiteColored); // Arm wounds
        BodyAccent9 = new SpriteExtraInfo(15, BodyAccentSprite9, WhiteColored); // Left Hand
        BodyAccent10 = new SpriteExtraInfo(16, BodyAccentSprite10, WhiteColored); // Upper Magic Effect
        BodyAccent11 = new SpriteExtraInfo(17, BodyAccentSprite11, WhiteColored); // Lightning Silhouette
        BodyAccent12 = new SpriteExtraInfo(18, BodyAccentSprite12, WhiteColored); // Leg Silhouettes
        BodyAccent13 = new SpriteExtraInfo(18, BodyAccentSprite13, WhiteColored); // Body Silhouettes
        BodyAccent14 = new SpriteExtraInfo(18, BodyAccentSprite14, WhiteColored); // Head Silhouettes
        BodyAccent16 = new SpriteExtraInfo(0, BodyAccentSprite16, WhiteColored); // Lower Wounds
        Mouth = null;
        Hair = null;
        Hair2 = null;
        Eyes = null;
        SecondaryEyes = null;
        SecondaryAccessory = null;
        Belly = null;
        Weapon = new SpriteExtraInfo(16, WeaponSprite, WhiteColored);
        BackWeapon = null;
        BodySize = null;
        Breasts = new SpriteExtraInfo(5, BreastsSprite, WhiteColored); // Left Breast
        SecondaryBreasts = new SpriteExtraInfo(6, SecondaryBreastsSprite, WhiteColored); // Right Breast
        BreastShadow = null;
        Dick = new SpriteExtraInfo(4, DickSprite, WhiteColored);
        Balls = new SpriteExtraInfo(3, BallsSprite, WhiteColored);
        Pussy = new SpriteExtraInfo(3, BodyAccentSprite15, WhiteColored);
    }
    internal override void RunFirst(Actor_Unit actor)
    {
        if (actor.AnimationController.frameLists == null || actor.AnimationController.frameLists.Count() == 0) SetUpAnimations(actor);

        if (actor.AnimationController?.frameLists[0].currentlyActive ?? false)
            displayState = DisplayState.LightningBolt;
        else displayState = DisplayState.Normal;
        base.RunFirst(actor);
    }
    internal override void RandomCustom(Unit unit)
    {
        base.RandomCustom(unit);
        unit.Name = "Kimber";
        unit.ClothingType = 7;
    }
    internal override int BreastSizes => 2;
    internal override int DickSizes => 3;

    protected override Sprite AccessorySprite(Actor_Unit actor)
    {
        if (fluffHidden || actor.Unit.BodyAccentType3 == 1)
            return null;
        if (!actor.Unit.HasBreasts)
        {
            return BodySprites[9 + (actor.Unit.AccessoryColor * 10)];
        }
        return BodySprites[20 + (actor.Unit.BreastSize) + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BackWeaponSprite(Actor_Unit actor) => null;
    internal override Sprite BellySprite(Actor_Unit actor, GameObject belly) => null;
    protected override Sprite BodyAccentSprite(Actor_Unit actor)
    {
        return BodySprites[4 + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite2(Actor_Unit actor)
    {
        int offset = 0;
        if (actor.GetWeaponSprite() >= 4 && actor.IsAttacking)
        {
            offset = 1;
        }
        if (actor.IsCastingSpell)
        {
            offset = 2;
        }
        if (actor.HasJustVored)
        {
            offset = 3;
        }
        if (actor.HasJustFailedToVore)
        {
            offset = 4;
        }
        return BodySprites[60 + offset + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite3(Actor_Unit actor)
    {
        if (actor.Unit.BodySize >= 1)
        {
            return BodySprites[1 + (actor.Unit.AccessoryColor * 10)];
        }
        return BodySprites[0 + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite4(Actor_Unit actor)
    {
        if (actor.Unit.BodySize >= 1)
        {
            return BodySprites[3 + (actor.Unit.AccessoryColor * 10)];
        }
        return BodySprites[2 + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite5(Actor_Unit actor)
    {
        if (actor.Unit.BodyAccentType4 == 0) return null;
        if (actor.Unit.HeadType > 4)
        {
            if (actor.HasJustVored || actor.HasJustFailedToVore)
            {
                return BodySprites[89 + (actor.Unit.AccessoryColor * 10)];
            }
            return BodySprites[87 + (actor.Unit.AccessoryColor * 10)];
        }

        if (actor.HasJustVored || actor.HasJustFailedToVore)
        {
            return BodySprites[88 + (actor.Unit.AccessoryColor * 10)];
        }
        return BodySprites[86 + (actor.Unit.AccessoryColor * 10)];


    }
    protected override Sprite BodyAccentSprite6(Actor_Unit actor)
    {
        if (!actor.IsCastingSpell)
        {
            return null;
        }
        return BodySprites[126];
    }
    protected override Sprite BodyAccentSprite7(Actor_Unit actor)
    {
        int offset = 0;
        if (actor.IsSpecialAttacking)
        {
            offset = 1;
        }
        if (actor.GetWeaponSprite() < 4)
        {
            if (actor.IsAttacking)
                offset = 4;
            else
                offset = 3;
        }
        if (actor.GetWeaponSprite() >= 4)
        {
            if (actor.IsAttacking)
                offset = 6;
            else
                offset = 5;
        }
        return BodySprites[100 + offset + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite8(Actor_Unit actor)
    {
        if (actor.Unit.BodyAccentType5 == 0)
            return null;
        int offset = 0;
        if (actor.IsSpecialAttacking)
        {
            offset = 1;
        }
        if (actor.GetWeaponSprite() < 4)
        {
            if (actor.IsAttacking)
                offset = 3;
            else
                offset = 2;
        }
        if (actor.GetWeaponSprite() >= 4)
        {
            if (actor.IsAttacking)
                offset = 5;
            else
                offset = 4;
        }
        return BodySprites[100];
    }
    protected override Sprite BodyAccentSprite9(Actor_Unit actor)
    {
        int offset = 0;
        if (actor.GetWeaponSprite() >= 4 && actor.IsAttacking)
        {
            offset = 2;
        }
        if (actor.IsCastingSpell)
        {
            offset = 3;
        }
        if (actor.HasJustVored)
        {
            offset = 4;
        }
        if (actor.HasJustFailedToVore)
        {
            offset = 5;
        }
        return BodySprites[80 + offset + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BodyAccentSprite10(Actor_Unit actor)
    {
        if (actor.HasJustVored)
        {
            return BodySprites[127];
        }
        if (actor.HasJustFailedToVore)
        {
            return BodySprites[128];
        }
        return null;
    }
    protected override Sprite BodyAccentSprite11(Actor_Unit actor)
    {
        switch (displayState)
        {
            case DisplayState.Normal:
                break;
            case DisplayState.LightningBolt:
                if (actor.AnimationController.frameLists[0].currentlyActive)
                {
                    if (actor.AnimationController.frameLists[0].currentTime >= LightningBoltEffect.times[actor.AnimationController.frameLists[0].currentFrame])
                    {
                        actor.AnimationController.frameLists[0].currentFrame++;
                        actor.AnimationController.frameLists[0].currentTime = 0f;

                        if (actor.AnimationController.frameLists[0].currentFrame >= LightningBoltEffect.frames.Length)
                        {
                            actor.AnimationController.frameLists[0].currentFrame = 0;
                            actor.AnimationController.frameLists[0].currentTime = 0f;
                            actor.AnimationController.frameLists[0].currentlyActive = false;
                        }
                    }
                }
                if (LightningBoltEffect.frames[actor.AnimationController.frameLists[0].currentFrame] <= 4)
                {
                    return null;
                }
                return SilhouettesSprites[47 + LightningBoltEffect.frames[actor.AnimationController.frameLists[0].currentFrame]];
            default:
                break;
        }
        return null;
    }
    protected override Sprite BodyAccentSprite12(Actor_Unit actor)
    {
        switch (displayState)
        {
            case DisplayState.Normal:
                break;
            case DisplayState.LightningBolt:
                if (actor.AnimationController.frameLists[0].currentlyActive)
                {
                    if (actor.AnimationController.frameLists[0].currentTime >= LightningBoltEffect.times[actor.AnimationController.frameLists[0].currentFrame])
                    {
                        actor.AnimationController.frameLists[0].currentFrame++;
                        actor.AnimationController.frameLists[0].currentTime = 0f;

                        if (actor.AnimationController.frameLists[0].currentFrame >= LightningBoltEffect.frames.Length)
                        {
                            actor.AnimationController.frameLists[0].currentFrame = 0;
                            actor.AnimationController.frameLists[0].currentTime = 0f;
                            actor.AnimationController.frameLists[0].currentlyActive = false;
                        }
                    }
                }
                if (actor.AnimationController.frameLists[0].currentFrame == 0)
                {
                    return null;
                }
                return SilhouettesSprites[0 + LightningBoltEffect.frames[actor.AnimationController.frameLists[0].currentFrame] - 1 + (actor.AnimationController.frameLists[0].currentFrame == 6 ? -1 : 0)];
            default:
                break;
        }
        return null;
    }
    protected override Sprite BodyAccentSprite13(Actor_Unit actor)
    {
        switch (displayState)
        {
            case DisplayState.Normal:
                break;
            case DisplayState.LightningBolt:
                if (actor.AnimationController.frameLists[0].currentlyActive)
                {
                    if (actor.AnimationController.frameLists[0].currentTime >= LightningBoltEffect.times[actor.AnimationController.frameLists[0].currentFrame])
                    {
                        actor.AnimationController.frameLists[0].currentFrame++;
                        actor.AnimationController.frameLists[0].currentTime = 0f;

                        if (actor.AnimationController.frameLists[0].currentFrame >= LightningBoltEffect.frames.Length)
                        {
                            actor.AnimationController.frameLists[0].currentFrame = 0;
                            actor.AnimationController.frameLists[0].currentTime = 0f;
                            actor.AnimationController.frameLists[0].currentlyActive = false;
                        }
                    }
                }
                if (actor.AnimationController.frameLists[0].currentFrame == 0)
                {
                    return null;
                }
                return SilhouettesSprites[(!actor.Unit.HasBreasts ? 10 : (15 + 5*(actor.Unit.BreastSize))) + LightningBoltEffect.frames[actor.AnimationController.frameLists[0].currentFrame] - 1 + (actor.AnimationController.frameLists[0].currentFrame == 6 ? -1 : 0)];
            default:
                break;
        }
        return null;
    }
    protected override Sprite BodyAccentSprite14(Actor_Unit actor)
    {
        switch (displayState)
        {
            case DisplayState.Normal:
                break;
            case DisplayState.LightningBolt:
                if (actor.AnimationController.frameLists[0].currentlyActive)
                {
                    if (actor.AnimationController.frameLists[0].currentTime >= LightningBoltEffect.times[actor.AnimationController.frameLists[0].currentFrame])
                    {
                        actor.AnimationController.frameLists[0].currentFrame++;
                        actor.AnimationController.frameLists[0].currentTime = 0f;

                        if (actor.AnimationController.frameLists[0].currentFrame >= LightningBoltEffect.frames.Length)
                        {
                            actor.AnimationController.frameLists[0].currentFrame = 0;
                            actor.AnimationController.frameLists[0].currentTime = 0f;
                            actor.AnimationController.frameLists[0].currentlyActive = false;
                        }
                    }
                }
                if (actor.AnimationController.frameLists[0].currentFrame == 0)
                {
                    return null;
                }
                return SilhouettesSprites[25 + (actor.Unit.HeadType * 5) + LightningBoltEffect.frames[actor.AnimationController.frameLists[0].currentFrame] - 1 + (actor.AnimationController.frameLists[0].currentFrame == 6 ? -1 : 0)];
            default:
                break;
        }
        return null;
    }
    protected override Sprite BodyAccentSprite16(Actor_Unit actor)
    {
        if (actor.Unit.BodyAccentType5 == 0)
            return null;
        return BodySprites[118 + actor.Unit.BodySize];
    }
    protected override Sprite BodyAccentSprite15(Actor_Unit actor)
    {
        if (actor.Unit.HasVagina == false || actor.Unit.FurType == 0)
            return null;
        return BodySprites[107 + actor.Unit.VulvaType + (actor.Unit.VulvaType == 1 ? actor.Unit.AccessoryColor : 0)];
    }
    protected override Sprite BallsSprite(Actor_Unit actor)
    {
        if (actor.Unit.HasDick == false || actor.Unit.FurType == 0)
            return null;
        return BodySprites[65 + actor.Unit.BallsSize + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite DickSprite(Actor_Unit actor)
    {
        if (actor.Unit.HasDick == false || actor.Unit.FurType == 0)
            return null;
        return BodySprites[67 + actor.Unit.BodyAccentType1 + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Color BodyAccessoryColor(Actor_Unit actor) => Color.white;
    protected override Color BodyColor(Actor_Unit actor) => Color.white;
    protected override Sprite BodySizeSprite(Actor_Unit actor) => null;
    protected override Sprite BodySprite(Actor_Unit actor)
    {
        if (actor.Unit.HasBreasts)
        {
            if (actor.Unit.BodySize >= 1)
            {
                return BodySprites[8 + (actor.Unit.AccessoryColor * 10)];
            }
            return BodySprites[7 + (actor.Unit.AccessoryColor * 10)];
        }
        else
        {
            if (actor.Unit.BodyAccentType2 >= 1)
            {
                return BodySprites[5 + (actor.Unit.AccessoryColor * 10)];
            }
            return BodySprites[6 + (actor.Unit.AccessoryColor * 10)];
        }

    }
    protected override Sprite HeadSprite(Actor_Unit actor)
    {
        if (actor.HasJustVored || actor.HasJustFailedToVore)
        {
            return BodySprites[45 + actor.Unit.HeadType + (actor.Unit.AccessoryColor * 10)];
        }
        return BodySprites[40 + actor.Unit.HeadType + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite BreastsShadowSprite(Actor_Unit actor) => null;
    protected override Sprite BreastsSprite(Actor_Unit actor)
    {
        if (!actor.Unit.HasBreasts)
        {
            if (actor.Unit.FurType == 0)
            {
                return BodySprites[117];
            }
            return null;
        }
        return BodySprites[22 + (actor.Unit.FurType * 2) + (actor.Unit.BreastSize) + (actor.Unit.AccessoryColor * 10)];
    }
    protected override Sprite SecondaryBreastsSprite(Actor_Unit actor)
    {
        if (!actor.Unit.HasBreasts)
        {
            return null;
        }
        return BodySprites[26 + (actor.Unit.FurType * 2) + (actor.Unit.BreastSize) + (actor.Unit.AccessoryColor * 10)];
    }
    internal override Color ClothingColor(Actor_Unit actor) => Color.white;
    protected override Color EyeColor(Actor_Unit actor) => Color.white;
    protected override Sprite EyesSecondarySprite(Actor_Unit actor) => null;
    protected override Sprite EyesSprite(Actor_Unit actor) => null;
    protected override Color HairColor(Actor_Unit actor) => Color.white;
    protected override Sprite HairSprite(Actor_Unit actor) => null;
    protected override Sprite HairSprite2(Actor_Unit actor) => null;
    protected override Sprite MouthSprite(Actor_Unit actor) => null;
    protected override Color ScleraColor(Actor_Unit actor) => Color.white;
    protected override Sprite WeaponSprite(Actor_Unit actor) => BodySprites[129 + actor.GetWeaponSprite()];
    protected override Sprite SecondaryAccessorySprite(Actor_Unit actor) => null;

    internal void SetUpAnimations(Actor_Unit actor)
    {
        actor.AnimationController.frameLists = new AnimationController.FrameList[]
        {
            new AnimationController.FrameList(0, 0, false)
        };
    }

    class PiercingTop : MainClothing
    {
        public PiercingTop()
        {
            coversBreasts = false;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable male chest fluff but not female chest fluff
            if (!actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            // This should be nsfw only option
            if (actor.Unit.HasBreasts)
            {
                clothing1.GetSprite = (s) => ClothingSprites[4 + actor.Unit.BreastSize];
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[6];
            }

            base.Configure(sprite, actor);
        }
    }

    class GenericTop1 : MainClothing
    {
        public GenericTop1()
        {
            DiscardSprite = SpriteDictionary.Avians4[55];
            coversBreasts = false;
            femaleOnly = true;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, null);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            Type = 1555;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable chest fluff
            clothing1.GetSprite = (s) => ClothingSprites[48 + actor.Unit.BreastSize];
            clothing2.GetSprite = (s) => ClothingSprites[50];

            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);

            base.Configure(sprite, actor);
        }
    }

    class GenericTop2 : MainClothing
    {
        public GenericTop2()
        {
            DiscardSprite = SpriteDictionary.Avians4[55];
            coversBreasts = false;
            femaleOnly = true;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, null);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            Type = 1555;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable chest fluff
            Races.Kimber.fluffHidden = true;
            
            clothing1.GetSprite = (s) => ClothingSprites[51 + actor.Unit.BreastSize];
            clothing2.GetSprite = (s) => ClothingSprites[53];

            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);

            base.Configure(sprite, actor);
        }
    }

    class GenericTop3 : MainClothing
    {
        public GenericTop3()
        {
            DiscardSprite = SpriteDictionary.Avians4[74];
            coversBreasts = false;
            femaleOnly = true;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, null);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            Type = 1574;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => ClothingSprites[54 + actor.Unit.BreastSize];
            clothing2.GetSprite = (s) => ClothingSprites[56 + actor.Unit.BreastSize];

            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);

            base.Configure(sprite, actor);
        }
    }

    class GoldTop1 : MainClothing
    {
        public GoldTop1()
        {
            coversBreasts = false;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable male chest fluff but not female chest fluff
            if (!actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            if (actor.Unit.HasBreasts)
            {
                clothing1.GetSprite = (s) => ClothingSprites[58 + actor.Unit.BreastSize];
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[60];
            }

            base.Configure(sprite, actor);
        }
    }

    class GoldTop2 : MainClothing
    {
        public GoldTop2()
        {
            coversBreasts = false;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable male chest fluff but not female chest fluff
            if (!actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            if (actor.Unit.HasBreasts)
            {
                clothing1.GetSprite = (s) => ClothingSprites[61 + actor.Unit.BreastSize];
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[63];
            }

            base.Configure(sprite, actor);
        }
    }

    class SorcererOutfit : MainClothing
    {
        public SorcererOutfit()
        {
            coversBreasts = false;
            OccupiesAllSlots = true;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable male chest fluff but not female chest fluff
            if (!actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            if (actor.Unit.HasDick)
            {
                clothing1.GetSprite = (s) => ClothingSprites[21 + actor.Unit.BodySize];
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[19 + actor.Unit.BodySize];
            }

            if (actor.Unit.HasBreasts)
            {
                clothing2.GetSprite = (s) => ClothingSprites[23 + actor.Unit.BreastSize];
            }
            else
            {
                clothing2.GetSprite = (s) => ClothingSprites[25];
            }

            base.Configure(sprite, actor);
        }
    }

    class Armor : MainClothing
    {
        public Armor()
        {
            coversBreasts = false;
            OccupiesAllSlots = true;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            clothing3 = new SpriteExtraInfo(10, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable all chest fluff (male and female)
            Races.Kimber.fluffHidden = true;
            // This clothing also changes certain sprites for both right arm and left hand for certain poses

            clothing1.GetSprite = (s) => ClothingSprites[26 + actor.Unit.BodySize];

            if (actor.Unit.HasBreasts)
            {
                clothing2.GetSprite = (s) => ClothingSprites[32 + actor.Unit.BreastSize];
            }
            else
            {
                clothing2.GetSprite = (s) => ClothingSprites[34];
            }

            if (actor.Unit.HasDick)
            {
                clothing3.GetSprite = (s) => ClothingSprites[30 + actor.Unit.BodySize];
            }
            else
            {
                clothing3.GetSprite = (s) => null;
            }

            base.Configure(sprite, actor);
        }
    }

    class ArmorPantless : MainClothing
    {
        public ArmorPantless()
        {
            coversBreasts = false;
            OccupiesAllSlots = true;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable all chest fluff (male and female)
            if (!actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            // This clothing also changes certain sprites for both right arm and left hand for certain poses

            clothing1.GetSprite = (s) => ClothingSprites[28 + actor.Unit.BodySize];

            if (actor.Unit.HasBreasts)
            {
                clothing2.GetSprite = (s) => ClothingSprites[32 + actor.Unit.BreastSize];
            }
            else
            {
                clothing2.GetSprite = (s) => ClothingSprites[34];
            }

            base.Configure(sprite, actor);
        }
    }

    class ChainmailBikini : MainClothing
    {
        public ChainmailBikini()
        {
            coversBreasts = false;
            blocksDick = false;
            OccupiesAllSlots = true;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(11, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing is a bit coomplicated, some sprites depend if its nsfw or sfw

            if (actor.Unit.HasDick && actor.Unit.FurType == 0) // and its sfw (not sure how will be it coded)
            {
                clothing1.GetSprite = (s) => ClothingSprites[35 + actor.Unit.BodySize];
            }
            else if (actor.Unit.HasDick && actor.Unit.FurType == 1) // and its nsfw (not sure how will be it coded)
            {
                // if sheath 0 or 1:
                if (actor.Unit.BodyAccentType1 <= 1)                
                {
                    clothing1.GetSprite = (s) => ClothingSprites[37 + actor.Unit.BodySize];
                }
                else //(sheath 2)
                {
                    clothing1.GetSprite = (s) => ClothingSprites[39 + actor.Unit.BodySize];
                }
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[35 + actor.Unit.BodySize];
            }

            if (actor.Unit.HasBreasts)
            {
                clothing2.GetSprite = (s) => ClothingSprites[41 + actor.Unit.BreastSize];
            }
            else
            {
                clothing2.GetSprite = (s) => null;
            }

            base.Configure(sprite, actor);
        }
    }

    class Rags : MainClothing
    {
        public Rags()
        {
            DiscardSprite = State.GameManager.SpriteDictionary.Rags[23];
            coversBreasts = false;
            Type = 207;
            OccupiesAllSlots = true;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            clothing2 = new SpriteExtraInfo(13, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // This clothing should disable female chestfluff (male fluff can stay)
            // This clothing should disable all chest fluff (male and female)
            if (actor.Unit.HasBreasts)
                Races.Kimber.fluffHidden = true;
            else
                Races.Kimber.fluffHidden = false;
            clothing1.GetSprite = (s) => ClothingSprites[43 + actor.Unit.BodySize];

            if (actor.Unit.HasBreasts)
            {
                clothing2.GetSprite = (s) => ClothingSprites[45 + actor.Unit.BreastSize];
            }
            else
            {
                clothing2.GetSprite = (s) => ClothingSprites[47];
            }

            base.Configure(sprite, actor);
        }
    }



    class PiercingBot : MainClothing
    {
        public PiercingBot()
        {
            coversBreasts = false;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            // Since I'm unsure how this will be coded, here is what should go for what:
            // ClothingSprites[0] is specifically for females with no cock and if nsfw is on (vagina piercing)
            // ClothingSprites[1] is for sheath 0 and sheath 1 and if nsfw is on(sheath piercing)
            // ClothingSprites[2] is for sheath 2 and if nsfw is on(sheath + cock piercing)
            if (actor.Unit.FurType == 1)
            {
                if (actor.Unit.HasBreasts && !actor.Unit.HasDick)
                {
                    clothing1.GetSprite = (s) => ClothingSprites[0];
                }
                else if (actor.Unit.HasDick)
                {
                    if (actor.Unit.BodyAccentType1 <= 1)
                    {
                        clothing1.GetSprite = (s) => ClothingSprites[1];
                    }
                    else
                    {
                        clothing1.GetSprite = (s) => ClothingSprites[2];
                    }
                }
                else
                {
                    clothing1.GetSprite = (s) => null;
                }
            }
            else
            {
                clothing1.GetSprite = (s) => null;
            }


            base.Configure(sprite, actor);
        }
    }

    class GenericBot1 : MainClothing
    {
        public GenericBot1()
        {
            DiscardSprite = SpriteDictionary.Avians3[121];
            coversBreasts = false;
            clothing1 = new SpriteExtraInfo(9, null, null);
            Type = 1521;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            if (actor.Unit.HasDick && actor.Unit.FurType == 0) // and its sfw (not sure how will be it coded)
            {
                clothing1.GetSprite = (s) => ClothingSprites[9 + actor.Unit.BodySize];
            }
            else if (actor.Unit.HasDick && actor.Unit.FurType == 1) // and its nsfw (not sure how will be it coded)
            {
                clothing1.GetSprite = (s) => ClothingSprites[11 + actor.Unit.BodySize];
            }
            else
            {
                clothing1.GetSprite = (s) => ClothingSprites[7 + actor.Unit.BodySize];
            }
            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);
            base.Configure(sprite, actor);
        }
    }

    class GenericBot2 : MainClothing
    {
        public GenericBot2()
        {
            DiscardSprite = SpriteDictionary.Avians3[121];
            femaleOnly = true;
            coversBreasts = false;
            clothing1 = new SpriteExtraInfo(9, null, null);
            Type = 1521;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => ClothingSprites[13 + actor.Unit.BodySize];
            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);

            base.Configure(sprite, actor);
        }
    }

    class GenericBot3 : MainClothing
    {
        public GenericBot3()
        {
            DiscardSprite = SpriteDictionary.Avians3[140];
            coversBreasts = false;
            clothing1 = new SpriteExtraInfo(9, null, null);
            Type = 1540;
            DiscardUsesPalettes = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => ClothingSprites[15 + actor.Unit.BodySize];
            clothing1.GetPalette = (s) => ColorPaletteMap.GetPalette(ColorPaletteMap.SwapType.AviansSkin, actor.Unit.ClothingColor);

            base.Configure(sprite, actor);
        }
    }

    class GenericBot4 : MainClothing
    {
        public GenericBot4()
        {
            femaleOnly = true;
            coversBreasts = false;
            clothing1 = new SpriteExtraInfo(9, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => ClothingSprites[17 + actor.Unit.BodySize];

            base.Configure(sprite, actor);
        }
    }

    class PiercingBelly : MainClothing
    {
        public PiercingBelly()
        {
            coversBreasts = false;
            blocksDick = false;
            clothing1 = new SpriteExtraInfo(8, null, WhiteColored);
            FixedColor = true;
        }

        public override void Configure(CompleteSprite sprite, Actor_Unit actor)
        {
            clothing1.GetSprite = (s) => ClothingSprites[3];

            base.Configure(sprite, actor);
        }
    }
}
