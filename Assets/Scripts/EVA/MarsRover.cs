using UnityEngine;
using MarsSurvive.Core;

namespace MarsSurvive.EVA
{
    public class MarsRover : MonoBehaviour
    {
        [Header("Rover Info")]
        public string RoverName = "Perseverance";
        public RoverType Type = RoverType.Exploration;
        public RoverStatus Status = RoverStatus.Docked;

        [Header("Specifications")]
        public float MaxRange = 10f;
        public float TravelSpeed = 1f;
        public float CargoCapacity = 100f;
        public float MaxBattery = 100f;
        public float BatteryDrainRate = 2f;

        [Header("Status")]
        public float CurrentBattery = 100f;
        public float CurrentCargo = 0f;
        public float DistanceFromBase = 0f;
        public float Durability = 100f;
        public float MaxDurability = 100f;

        [Header("Cargo")]
        public float IceCollected = 0f;
        public float RegolithCollected = 0f;
        public float RockSamplesCollected = 0f;

        [Header("Crew")]
        public int CrewOnBoard = 0;
        public int MaxCrew = 2;

        public System.Action<RoverStatus> OnStatusChanged;
        public System.Action<float> OnBatteryChanged;
        public System.Action OnMissionComplete;
        public System.Action OnMissionFailed;

        private float targetDistance = 0f;
        private bool isCollecting = false;

        public void StartMission(float distance)
        {
            if (Status != RoverStatus.Docked) return;
            if (CurrentBattery < 20f) return;

            targetDistance = distance;
            Status = RoverStatus.Deploying;
            OnStatusChanged?.Invoke(Status);

            Invoke(nameof(StartTraveling), 2f);
        }

        private void StartTraveling()
        {
            Status = RoverStatus.Traveling;
            OnStatusChanged?.Invoke(Status);
        }

        public void UpdateRover(float deltaTime)
        {
            switch (Status)
            {
                case RoverStatus.Traveling:
                    UpdateTraveling(deltaTime);
                    break;
                case RoverStatus.Collecting:
                    UpdateCollecting(deltaTime);
                    break;
                case RoverStatus.Returning:
                    UpdateReturning(deltaTime);
                    break;
                case RoverStatus.BrokenDown:
                    UpdateBrokenDown(deltaTime);
                    break;
            }

            if (Status != RoverStatus.Docked && Status != RoverStatus.BrokenDown && Status != RoverStatus.Lost)
            {
                CurrentBattery -= BatteryDrainRate * deltaTime;
                OnBatteryChanged?.Invoke(CurrentBattery / MaxBattery);

                if (CurrentBattery <= 0)
                {
                    CurrentBattery = 0;
                    BreakDown("Battery depleted");
                }
            }
        }

        private void UpdateTraveling(float deltaTime)
        {
            DistanceFromBase += TravelSpeed * deltaTime;
            Durability -= 0.05f * deltaTime;

            if (DistanceFromBase >= targetDistance)
            {
                DistanceFromBase = targetDistance;
                StartCollecting();
            }
        }

        private void StartCollecting()
        {
            Status = RoverStatus.Collecting;
            isCollecting = true;
            OnStatusChanged?.Invoke(Status);
        }

        private void UpdateCollecting(float deltaTime)
        {
            if (!isCollecting) return;

            float collectionRate = Type == RoverType.Science ? 2f : 1f;

            IceCollected += Random.Range(0f, 0.5f) * collectionRate * deltaTime;
            RegolithCollected += Random.Range(0.3f, 1f) * collectionRate * deltaTime;
            RockSamplesCollected += Random.Range(0f, 0.2f) * collectionRate * deltaTime;

            CurrentCargo = IceCollected + RegolithCollected + RockSamplesCollected;

            if (CurrentCargo >= CargoCapacity * 0.8f)
            {
                StartReturning();
            }
        }

        public void StartReturning()
        {
            Status = RoverStatus.Returning;
            isCollecting = false;
            OnStatusChanged?.Invoke(Status);
        }

        private void UpdateReturning(float deltaTime)
        {
            DistanceFromBase -= TravelSpeed * deltaTime;

            if (DistanceFromBase <= 0)
            {
                DistanceFromBase = 0;
                CompleteMission();
            }
        }

        private void UpdateBrokenDown(float deltaTime)
        {
            Durability -= 0.01f * deltaTime;
        }

        private void CompleteMission()
        {
            Status = RoverStatus.Docking;
            OnStatusChanged?.Invoke(Status);

            Invoke(nameof(FinishDocking), 2f);
        }

        private void FinishDocking()
        {
            Status = RoverStatus.Docked;
            OnStatusChanged?.Invoke(Status);
            OnMissionComplete?.Invoke();
        }

        public void BreakDown(string reason)
        {
            Status = RoverStatus.BrokenDown;
            isCollecting = false;
            OnStatusChanged?.Invoke(Status);
            OnMissionFailed?.Invoke();
        }

        public void RepairRover()
        {
            if (Status != RoverStatus.BrokenDown) return;

            Durability = MaxDurability;
            CurrentBattery = MaxBattery * 0.5f;
            Status = DistanceFromBase > 0 ? RoverStatus.Returning : RoverStatus.Docked;
            OnStatusChanged?.Invoke(Status);

            if (DistanceFromBase > 0)
            {
                StartReturning();
            }
        }

        public (float ice, float regolith, float rocks) UnloadCargo()
        {
            if (Status != RoverStatus.Docked) return (0, 0, 0);

            var cargo = (IceCollected, RegolithCollected, RockSamplesCollected);

            IceCollected = 0;
            RegolithCollected = 0;
            RockSamplesCollected = 0;
            CurrentCargo = 0;

            return cargo;
        }

        public void RechargeBattery()
        {
            if (Status == RoverStatus.Docked)
            {
                CurrentBattery = MaxBattery;
                OnBatteryChanged?.Invoke(1f);
            }
        }

        public void EmergencyRecall()
        {
            if (Status == RoverStatus.Traveling || Status == RoverStatus.Collecting)
            {
                StartReturning();
            }
        }

        public float GetHealthPercentage()
        {
            return Durability / MaxDurability;
        }

        public float GetBatteryPercentage()
        {
            return CurrentBattery / MaxBattery;
        }
    }
}
