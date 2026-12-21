using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

class Vyrnus : BlankSlate
{
    readonly Sprite[] BodySprites = SpriteDictionary.VyrnusBody1;
    readonly Sprite[] BodySprites2 = SpriteDictionary.VyrnusBody2;
    readonly Sprite[] VoreSprites = SpriteDictionary.VyrnusBellies;

    internal BodyState bodyState = BodyState.Normal;

    RaceFrameList SwallowAnimation = new RaceFrameList(new int[9] { 0,1,2,3,4,5,6,7,8 }, new float[9] { .15f, .15f, .15f, .15f, .15f, .15f, .15f, .15f, .5f});
    RaceFrameList FaceAnimation = new RaceFrameList(new int[15] { 0, 1, 2, 3, 4, 5,6,7,8,9,10,11,12,1,0 }, new float[15] { .1f, .1f, .07f, .07f, .07f, .07f, .07f, .07f, .07f, .07f, .07f, .07f, .07f, .1f, .1f });

    internal enum BodyState
    {
        Normal,
        HindLeg,
    }

    public Vyrnus()
    {
        CanBeGender = new List<Gender>() { Gender.Male };
        GentleAnimation = true;
        Body = new SpriteExtraInfo(7, BodySprite, WhiteColored);
        Head = new SpriteExtraInfo(8, HeadSprite, WhiteColored);
        BodyAccessory = new SpriteExtraInfo(10, AccessorySprite, WhiteColored); // Horn
        SecondaryAccessory = new SpriteExtraInfo(11, SecondaryAccessorySprite, WhiteColored); // Tongue
        Hair = null;
        Hair2 = null;
        Belly = new SpriteExtraInfo(2, null, WhiteColored);
        Breasts = null;
        BodyAccent = new SpriteExtraInfo(1, BodyAccentSprite, WhiteColored); // Right Legs
        BodyAccent2 = new SpriteExtraInfo(1, BodyAccentSprite2, WhiteColored); // Tail
        BodyAccent3 = new SpriteExtraInfo(1, BodyAccentSprite3, WhiteColored); // Neck
        BodyAccent4 = new SpriteExtraInfo(2, BodyAccentSprite4, WhiteColored); // Belly Cover
        BodyAccent5 = new SpriteExtraInfo(4, BodyAccentSprite5, WhiteColored); // Left Hindleg
        BodyAccent6 = new SpriteExtraInfo(5, BodyAccentSprite6, WhiteColored); // Belly Glowscales
        BodyAccent7 = new SpriteExtraInfo(6, BodyAccentSprite7, WhiteColored); // Back Glowscales
        BodyAccent8 = new SpriteExtraInfo(9, BodyAccentSprite8, WhiteColored); // Throat
        clothingColors = 0;
        WholeBodyOffset = new Vector2(100 * .625f, 100 * .625f);        
    }

    internal override int BreastSizes => 5;

    internal void SetUpAnimations(Actor_Unit actor)
    {
        actor.AnimationController.frameLists = new AnimationController.FrameList[]
        {
            new AnimationController.FrameList(0, 0, false),
            new AnimationController.FrameList(0, 0, false),
        };
    }

    internal override void RunFirst(Actor_Unit actor)
    {
        if (actor.AnimationController.frameLists == null || actor.AnimationController.frameLists.Count() == 0) SetUpAnimations(actor);

        if (actor.GetStomachSize(39, 1) >= 20)
            bodyState = BodyState.HindLeg;
        else
            bodyState = BodyState.Normal;
    }

    internal override void SetBaseOffsets(Actor_Unit actor)
    {
        if (bodyState == BodyState.HindLeg)
        {
            AddOffset(Belly, -180 * .625f, -60 * .625f);
        }
        else
        {
            AddOffset(Belly, 0, 0 * .625f);
        }
    }

    internal override void RandomCustom(Unit unit)
    {
        base.RandomCustom(unit);
        unit.Name = "Zoey";
    }

    protected override Sprite BodySprite(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
        {
            if (actor.IsAttacking)
            {
                return BodySprites[31];
            }
            return BodySprites[30];
        }
        if (actor.IsAttacking)
        {
            return BodySprites2[41];
        }
        int mod = GetBellyStage(actor);
        return BodySprites2[35 + mod - 5 - (mod >= 6 ? 1:0)];
    }

    protected override Sprite HeadSprite(Actor_Unit actor)
    {
        Sprite[] sprites;
        if (bodyState == BodyState.Normal)
            sprites = BodySprites;
        else
            sprites = BodySprites2;

        if (actor.IsAttacking)
                return sprites[1];

        if (actor.AnimationController.frameLists == null)
            SetUpAnimations(actor);

        if (actor.IsEating)
        {
            if (actor.AnimationController.frameLists[1].currentTime >= SwallowAnimation.times[actor.AnimationController.frameLists[1].currentFrame])
            {
                actor.AnimationController.frameLists[1].currentFrame++;
                actor.AnimationController.frameLists[1].currentTime = 0f;

                if (actor.AnimationController.frameLists[1].currentFrame >= SwallowAnimation.frames.Length)
                {
                    actor.AnimationController.frameLists[1].currentlyActive = false;
                    actor.AnimationController.frameLists[1].currentTime = 0;
                    actor.AnimationController.frameLists[1].currentFrame = 0;
                }
            }
            if (actor.AnimationController.frameLists[1].currentFrame == 0)
            {
                return sprites[2];
            }
            if (actor.AnimationController.frameLists[1].currentFrame == 8)
            {
                return sprites[4];
            }
            return sprites[3];
        }


        if (State.Rand.Next(1600) == 0)
        {
            actor.AnimationController.frameLists[0].currentlyActive = true;
        }

        if (actor.AnimationController.frameLists[0].currentlyActive == false)
        {
            return sprites[0];
        }

        if (actor.AnimationController.frameLists[0].currentTime >= FaceAnimation.times[actor.AnimationController.frameLists[1].currentFrame])
        {
            actor.AnimationController.frameLists[0].currentFrame++;
            actor.AnimationController.frameLists[0].currentTime = 0f;

            if (actor.AnimationController.frameLists[0].currentFrame >= FaceAnimation.frames.Length)
            {
                actor.AnimationController.frameLists[0].currentlyActive = false;
                actor.AnimationController.frameLists[0].currentTime = 0;
                actor.AnimationController.frameLists[0].currentFrame = 0;
            }
        }

        if (actor.AnimationController.frameLists[0].currentFrame == 0 ||
            actor.AnimationController.frameLists[0].currentFrame == 14)
        {
            return sprites[5];
        }
        return sprites[6];

        // return sprites[FaceAnimation.frames[actor.AnimationController.frameLists[0].currentFrame]];
    }

    protected override Sprite AccessorySprite(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
        {
            if (actor.IsEating)
            {
                return BodySprites[52 + GetBellyStage(actor, true)];
            }
            if (actor.IsAttacking)
            {
                return BodySprites[57 + GetBellyStage(actor, true)];
            }
            return BodySprites[47 + GetBellyStage(actor, true)];
        }

        if (actor.IsEating)
        {
            return BodySprites2[61 + GetBellyStage(actor, true) - 5];
        }
        if (actor.IsAttacking)
        {
            return BodySprites2[65 + GetBellyStage(actor, true) - 5];
        }
        return BodySprites2[57 + GetBellyStage(actor, true) - 5];
    }

    internal override Sprite BellySprite(Actor_Unit actor, GameObject belly)
    {

        if (actor.HasBelly)
        {
            int size = actor.GetStomachSize(39);
            if (actor.PredatorComponent.IsUnitOfSpecificationInPrey(Race.Selicia, true, PreyLocation.stomach, PreyLocation.womb) && actor.GetStomachSize(39, 1) == 39)
                return VoreSprites[49];
            else if (actor.PredatorComponent.IsUnitOfSpecificationInPrey(Race.Selicia, false, PreyLocation.stomach, PreyLocation.womb))
            {
                if (actor.GetStomachSize(19, 0.5f) == 39)
                    return VoreSprites[48];
                if (actor.GetStomachSize(19, 0.55f) == 39)
                    return VoreSprites[47];
                if (actor.GetStomachSize(19, 0.6f) == 39)
                    return VoreSprites[46];
                if (actor.GetStomachSize(19, 0.65f) == 39)
                    return VoreSprites[45];
                if (actor.GetStomachSize(19, 0.7f) == 39)
                    return VoreSprites[44];
                if (actor.GetStomachSize(19, 0.75f) == 39)
                    return VoreSprites[43];
                if (actor.GetStomachSize(19, 0.8f) == 39)
                    return VoreSprites[42];
                if (actor.GetStomachSize(19, 0.85f) == 39)
                    return VoreSprites[41];
                if (actor.GetStomachSize(19, 0.90f) == 39)
                    return VoreSprites[40];
            }
            return VoreSprites[0 + size];
        }
        return null;
    }

    protected override Sprite BodyAccentSprite(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
            return BodySprites[27];
        return null;
    }

    protected override Sprite SecondaryAccessorySprite(Actor_Unit actor)
    {

        Sprite[] sprites;
        if (bodyState == BodyState.Normal)
            sprites = BodySprites;
        else
            sprites = BodySprites2;

        if (actor.IsAttacking || actor.IsEating)
            return null;

        if (actor.AnimationController.frameLists == null)
            SetUpAnimations(actor);

        if (actor.AnimationController.frameLists[0].currentlyActive == false)
        {
            return null;
        }

        if (actor.AnimationController.frameLists[0].currentTime >= FaceAnimation.times[actor.AnimationController.frameLists[1].currentFrame])
        {
            actor.AnimationController.frameLists[0].currentFrame++;
            actor.AnimationController.frameLists[0].currentTime = 0f;

            if (actor.AnimationController.frameLists[0].currentFrame >= FaceAnimation.frames.Length)
            {
                actor.AnimationController.frameLists[0].currentlyActive = false;
                actor.AnimationController.frameLists[0].currentTime = 0;
                actor.AnimationController.frameLists[0].currentFrame = 0;
            }
        }

        if (actor.AnimationController.frameLists[0].currentFrame == 0 ||
            actor.AnimationController.frameLists[0].currentFrame == 14)
        {
            return null;
        }
        return sprites[14 + FaceAnimation.frames[actor.AnimationController.frameLists[0].currentFrame]-1];
    }

    protected override Sprite BodyAccentSprite2(Actor_Unit actor)
    {
        Sprite[] sprites;
        if (bodyState == BodyState.Normal)
            sprites = BodySprites;
        else
            sprites = BodySprites2;
        return sprites[26];
    }

    protected override Sprite BodyAccentSprite3(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
            return null;
        int mod = GetBellyStage(actor);
        return BodySprites2[28 + mod - 5 - (mod == 6 ? 1 : 0)];

    }

    protected override Sprite BodyAccentSprite4(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal && !actor.HasBelly)
            return BodySprites[28];
        return null;
    }

    protected override Sprite BodyAccentSprite5(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
        {
            return BodySprites[29];
        }
        return BodySprites2[27];
    }

    protected override Sprite BodyAccentSprite6(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
        {
            return BodySprites[32 + GetBellyStage(actor, true)];
        }
        return BodySprites2[42 + GetBellyStage(actor, true)-5];
    }

    protected override Sprite BodyAccentSprite7(Actor_Unit actor)
    {
        if (bodyState == BodyState.Normal)
        {
            return BodySprites[(actor.IsAttacking ? 42 : 37) + GetBellyStage(actor, true)];
        }
        if (actor.IsAttacking)
            return BodySprites2[53 + GetBellyStage(actor, true) - 5];
        return BodySprites2[46 + GetBellyStage(actor) - 5];
    }
    protected override Sprite BodyAccentSprite8(Actor_Unit actor)
    {
        Sprite[] sprites;
        if (bodyState == BodyState.Normal)
            sprites = BodySprites;
        else
            sprites = BodySprites2;

        if (actor.AnimationController.frameLists == null)
            SetUpAnimations(actor);

        if (actor.IsEating)
        {
            if (actor.AnimationController.frameLists[1].currentTime >= SwallowAnimation.times[actor.AnimationController.frameLists[1].currentFrame])
            {
                actor.AnimationController.frameLists[1].currentFrame++;
                actor.AnimationController.frameLists[1].currentTime = 0f;

                if (actor.AnimationController.frameLists[1].currentFrame >= SwallowAnimation.frames.Length)
                {
                    actor.AnimationController.frameLists[1].currentlyActive = false;
                    actor.AnimationController.frameLists[1].currentTime = 0;
                    actor.AnimationController.frameLists[1].currentFrame = 0;
                }
            }
            if (actor.AnimationController.frameLists[1].currentFrame == 0 ||
                actor.AnimationController.frameLists[1].currentFrame == 8)
            {
                return null;
            }
            return sprites[7 + SwallowAnimation.frames[actor.AnimationController.frameLists[0].currentFrame] - 1];
        }

        return null;

    }

    private int GetBellyStage(Actor_Unit actor, bool get_level = false)
    {
        if (!actor.HasBelly)
        {
            return 0;
        }
        int size = actor.GetStomachSize(39);
        if (actor.PredatorComponent.IsUnitOfSpecificationInPrey(Race.Selicia, PreyLocation.stomach))
        {
            return get_level ? 8 : 10;
        }

        if (get_level)
        {
            if (size <= 4)
            {
                return 1;
            }
            if (size <= 9)
            {
                return 2;
            }
            if (size <= 14)
            {
                return 3;
            }
            if (size <= 19)
            {
                return 4;
            }
            if (size <= 24)
            {
                return 5;
            }
            if (size <= 26)
            {
                return 6;
            }
            if (size <= 34)
            {
                return 7;
            }
            if (size >= 35)
            {
                return 8;
            }
        }

        if (size <= 4)
        {
            return 1;
        }
        else if (size <= 9)
        {
            return 2;
        }
        else if (size <= 14)
        {
            return 3;
        }
        else if (size <= 19)
        {
            return 4;
        }
        else if (size <= 24)
        {
            return 5;
        }
        else if (size <= 26)
        {
            return 6;
        }
        else if (size <= 29)
        {
            return 7;
        }
        else if (size <= 31)
        {
            return 8;
        }
        else if (size <= 34)
        {
            return 9;
        }
        else if (size <= 37)
        {
            return 10;
        }
        else if (size <= 39)
        {
            return 11;
        }
        return 0;
    }    
}
