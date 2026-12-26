using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>The driver's head: tells the car when the roof touches a road.</summary>
    public class CarRoofSensor : MonoBehaviour
    {
        public RoadCar car;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (car != null && !car.IsInvincible && other.GetComponent<RoadChunk>() != null)
                car.HeadHit = true;
        }
    }
}
