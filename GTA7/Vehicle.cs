using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal abstract class Vehicle : MovingObject
    {
        private const float AccelerationRate = 600f;
        private const float DecelerationRate = 800f;

        protected virtual float MaximumSpeed => 250f;

        public Vehicle(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        {
        }


        /// <summary>
        /// Get the "hitbox" that updates with its new position everytime you call it.
        /// </summary>
        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)(position.X - Width / 2f),
                    (int)(position.Y - Height / 2f),
                    (int)Width,
                    (int)Height);
            }
        }

        public bool CheckCollision(Vehicle other)
        {
            return Bounds.Intersects(other.Bounds);
        }

        public void Accelerate(Vector2 direction, float deltaTime)
        {
            //Makes sure the direction is not more than 1.
            if (direction.LengthSquared() > 1f)
            {
                direction.Normalize();
            }

            //Sets up how quick we want to move us
            Vector2 targetSpeed = direction * MaximumSpeed;
            
            //Find the difference between how fast we are moving and how fast we want to move
            Vector2 speedDifference = targetSpeed - speed;
            float distance = speedDifference.Length();

            //If we are not doing anything we should decelerate, but if we are moving we should accelerate.
            float maxChange = (direction == Vector2.Zero ? DecelerationRate : AccelerationRate) * deltaTime;

            //If we want to accelerate more than out maxspeed we go to the maxspeed otherwise we continue accelerating.
            if (distance <= maxChange)
            {
                speed = targetSpeed;
            }
            else if (distance > 0f)
            {
                speed += speedDifference / distance * maxChange;
            }
        }
    }
}
