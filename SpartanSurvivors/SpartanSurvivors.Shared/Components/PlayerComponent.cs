using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components.PlayerData;
using SpartanSurvivors.Shared.Helpers;
using BathrobeCore.Utilities;
using BathrobeCore;
using System;

namespace SpartanSurvivors.Shared.Components.PlayerData
{
    public enum State : sbyte
    {
        Idle,
        Walking,
    }
}

namespace SpartanSurvivors.Shared.Components
{
    public class PlayerComponent
    {
        public Facing Facing { get; set; } = Facing.Right;
        public float DefaultSpeed { get; set; } = 150;
        public float Speed { get; set; } = 150;
        public bool IsDying { get; set; } = false;
        public State State { get; set; }
        public Vector2 Orientation { get; set; }
        public float OrientationAngle { get; set; }
        public float OrientationAngleVelocity { get; set; }
        public int DefaultShieldRecuperation { get; set; }
        public int ShieldRecuperation { get; set; }
        public int DefaultShieldRecuperationSpeed { get; set; }
        public int ShieldRecuperationSpeed { get; set; }
        public double ShieldRecuperationTimer { get; set; }
        public double ShieldRechargeDelayTimer { get; set; }
        public Texture2D WeaponSpriteTexture2D { get; set; }
        public float WeaponRotation { get; set; }
        public float WeaponVelocity { get; set; }
        public SpriteEffects WeaponSpriteEffects { get; private set; }
        public Rectangle WeaponSpriteRectangle { get; private set; }
        public double TakeDamageDurationTimer { get; set; }
        public static float TakeDamageDuration { get; set; } = 160.0f;
        public static int TakeDamageColorR { get; set; } = 255;
        public static int TakeDamageColorG { get; set; } = 0;
        public static int TakeDamageColorB { get; set; } = 0;
        public static int TakeDamageColorShieldR = 255;
        public static int TakeDamageColorShieldG { get; set; } = 0;
        public static int TakeDamageColorShieldB { get; set; } = 0;
        public string HurtBloodSprite { get; set; }
        public bool CanMove { get; set; } = true;

        // Melee
        public double meleeDuration { get; set; }
        public double meleeTimer { get; set; } = 0;
        public bool IsMeleeSwinging { get; set; } = false;
        public float MeleeSwingTimer { get; set; } = 0f;
        public float MeleeSwingDuration { get; set; } = 0.4f; // 24 frames à 60 FPS
        public float MeleeSwingBaseRotation { get; set; } = 0f;
        public bool MeleeSwingIsLeft { get; set; } = false;
        public SpriteEffects MeleeSwingSpriteEffects { get; set; } = SpriteEffects.None;

        public void UpdateWeapon(GameTime gameTime, Vector2 position, bool isPaused)
        {
            if (isPaused || WeaponSpriteTexture2D == null)
                return;

            float targetAngle = (float)Math.Atan2(Orientation.Y, Orientation.X);
            {
                var dtheta = targetAngle - OrientationAngle;

                if (dtheta > Math.PI)
                    OrientationAngle += 2 * (float)Math.PI;
                else if (dtheta < -Math.PI)
                    OrientationAngle -= 2 * (float)Math.PI;

                var targetVel = (targetAngle - OrientationAngle) * 15f * (float)gameTime.ElapsedGameTime.TotalSeconds;
                OrientationAngleVelocity = MathExtended.Clamp(targetVel, OrientationAngleVelocity - 0.12f, OrientationAngleVelocity + 0.12f);

                OrientationAngle += OrientationAngleVelocity;     
            }

            if (IsMeleeSwinging)
            {
                MeleeSwingTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                float t = MeleeSwingTimer / MeleeSwingDuration;

                float swingDelta = MathHelper.ToRadians(110f);

                if (t < 1.0f)
                {
                    float angle;
                    if (t < 6f / 16f)
                    {
                        float t1 = t / (6f / 16f);
                        float ease = 1 - (1 - t1) * (1 - t1);
                        angle = MathHelper.Lerp(0f, swingDelta, ease);
                    }
                    else
                    {
                        float t2 = (t - 6f / 16f) / (10f / 16f);
                        float ease = t2 * t2;
                        angle = MathHelper.Lerp(swingDelta, 0f, ease);
                    }

                    // Relative to base rotation, direction handled by sign
                    WeaponRotation = MeleeSwingBaseRotation + (MeleeSwingIsLeft ? angle : -angle);
                }
                else
                {
                    WeaponRotation = MeleeSwingBaseRotation;
                    IsMeleeSwinging = false;
                    MeleeSwingTimer = 0f;
                }

                WeaponSpriteEffects = MeleeSwingSpriteEffects;

                // Position the sprite
                float handOffset = 8.0f;
                float facingSign = (MeleeSwingSpriteEffects == SpriteEffects.None) ? 1f : -1f;
                Vector2 offset = new Vector2(
                    (float)Math.Cos(MeleeSwingBaseRotation) * handOffset * facingSign,
                    (float)Math.Sin(MeleeSwingBaseRotation) * handOffset * facingSign
                );

                Vector2 handWorldPos = position + (offset * facingSign);
                WeaponSpriteRectangle = new Rectangle(
                    (int)(handWorldPos.X),
                    (int)(handWorldPos.Y),
                    WeaponSpriteTexture2D.Width,
                    WeaponSpriteTexture2D.Height
                );
            }
            else
            {
                var dtheta = targetAngle - WeaponRotation;

                if (dtheta > Math.PI)
                    WeaponRotation += 2 * (float)Math.PI;
                else if (dtheta < -Math.PI)
                    WeaponRotation -= 2 * (float)Math.PI;

                var targetVel = (targetAngle - WeaponRotation) * 15f * (float)gameTime.ElapsedGameTime.TotalSeconds;
                WeaponVelocity = MathExtended.Clamp(targetVel, WeaponVelocity - 0.12f, WeaponVelocity + 0.12f);

                WeaponRotation += WeaponVelocity;

                WeaponSpriteEffects = (WeaponRotation > Math.PI / 2 * -1 && WeaponRotation < Math.PI / 2)
                    ? SpriteEffects.None
                    : SpriteEffects.FlipVertically;

                // Center the weapon sprite on the player
                WeaponSpriteRectangle = new Rectangle(
                    (int)position.X + (WeaponSpriteEffects == SpriteEffects.None ? -5 : 5),
                    (int)position.Y,
                    WeaponSpriteTexture2D.Width,
                    WeaponSpriteTexture2D.Height);
            }
        }

        public Vector2 GetWeaponOrigin()
        {
            if (WeaponSpriteTexture2D == null)
                return Vector2.Zero;

            if (IsMeleeSwinging)
                return new Vector2(WeaponSpriteTexture2D.Width / 2, WeaponSpriteTexture2D.Height / 2); // Center
            else
                return new Vector2(10, WeaponSpriteTexture2D.Height / 2); // Default (left-middle)
        }
    }
}