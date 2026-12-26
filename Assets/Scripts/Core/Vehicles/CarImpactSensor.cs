using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Reports the speed of every solid collision along its contact normal to the car (Fragile Vehicle reads it). No allocation.</summary>
    public class CarImpactSensor : MonoBehaviour
    {
        public RoadCar car;

        void OnCollisionEnter2D(Collision2D c)
        {
            if (car == null || c.contactCount == 0) return;
            car.NoteImpact(Mathf.Abs(Vector2.Dot(c.relativeVelocity, c.GetContact(0).normal)));
        }
    }
}
