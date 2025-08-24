using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace SimRaceTelemetry.Models
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ForzaDashData
    {
        public int IsRaceOn;                 // 0 = Menüs, 1 = Im Rennen
        public uint TimestampMS;

        public float EngineMaxRpm;
        public float EngineIdleRpm;
        public float CurrentEngineRpm;

        public float AccelerationX;
        public float AccelerationY;
        public float AccelerationZ;

        public float VelocityX;
        public float VelocityY;
        public float VelocityZ;

        public float AngularVelocityX;
        public float AngularVelocityY;
        public float AngularVelocityZ;

        public float Yaw;
        public float Pitch;
        public float Roll;

        public float NormalizedSuspensionTravelFrontLeft;
        public float NormalizedSuspensionTravelFrontRight;
        public float NormalizedSuspensionTravelRearLeft;
        public float NormalizedSuspensionTravelRearRight;

        public float TireSlipRatioFrontLeft;
        public float TireSlipRatioFrontRight;
        public float TireSlipRatioRearLeft;
        public float TireSlipRatioRearRight;

        public float WheelRotationSpeedFrontLeft;
        public float WheelRotationSpeedFrontRight;
        public float WheelRotationSpeedRearLeft;
        public float WheelRotationSpeedRearRight;

        public float WheelOnRumbleStripFrontLeft;
        public float WheelOnRumbleStripFrontRight;
        public float WheelOnRumbleStripRearLeft;
        public float WheelOnRumbleStripRearRight;

        public float WheelInPuddleDepthFrontLeft;
        public float WheelInPuddleDepthFrontRight;
        public float WheelInPuddleDepthRearLeft;
        public float WheelInPuddleDepthRearRight;

        public float SurfaceRumbleFrontLeft;
        public float SurfaceRumbleFrontRight;
        public float SurfaceRumbleRearLeft;
        public float SurfaceRumbleRearRight;

        public float TireSlipAngleFrontLeft;
        public float TireSlipAngleFrontRight;
        public float TireSlipAngleRearLeft;
        public float TireSlipAngleRearRight;

        public float TireCombinedSlipFrontLeft;
        public float TireCombinedSlipFrontRight;
        public float TireCombinedSlipRearLeft;
        public float TireCombinedSlipRearRight;

        public float SuspensionTravelMetersFrontLeft;
        public float SuspensionTravelMetersFrontRight;
        public float SuspensionTravelMetersRearLeft;
        public float SuspensionTravelMetersRearRight;

        public int CarOrdinal;               // ID des Fahrzeugs
        public int CarClass;                 // ID der Fahrzeugklasse
        public int CarPerformanceIndex;      // Performance Index (z.B. 800)
        public int DrivetrainType;           // 0 = FWD, 1 = RWD, 2 = AWD
        public int NumCylinders;             // Zylinderanzahl

        public float PositionX;
        public float PositionY;
        public float PositionZ;

        public float Speed;                  // m/s
        public float Power;                  // Watt
        public float Torque;                 // Nm

        public float TireTempFrontLeft;
        public float TireTempFrontRight;
        public float TireTempRearLeft;
        public float TireTempRearRight;

        public float Boost;
        public float Fuel;
        public float DistanceTraveled;
        public float BestLap;
        public float LastLap;
        public float CurrentLap;
        public float CurrentRaceTime;

        public ushort LapNumber;
        public byte RacePosition;

        public byte Throttle;                   // Throttle 0-255
        public byte Brake;                   // Brake 0-255
        public byte Clutch;                  // Clutch 0-255
        public byte Handbrake;               // Handbrake 0-255
        public byte Gear;                    // aktueller Gang
        public sbyte Steer;                  // Steering -127 bis 127
        public sbyte NormalizedDrivingLine;  // -1 = nicht vorhanden, 0-2 = Linie
        public sbyte NormalizedAIBrakeDiff;  // AI Brake Differenz
    }

    public static class ForzaParser
    {
        public static ForzaDashData FromBytes(byte[] data)
        {
            if (data.Length < Marshal.SizeOf<ForzaDashData>())
                throw new Exception($"Ungültiges Paket: nur {data.Length} Bytes (erwartet mindestens {Marshal.SizeOf<ForzaDashData>()})");

            var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                return Marshal.PtrToStructure<ForzaDashData>(handle.AddrOfPinnedObject());
            }
            finally
            {
                handle.Free();
            }
        }

        public static float CalculateSpeedKmh(ForzaDashData d)
        {
            var speedMs = MathF.Sqrt(d.VelocityX * d.VelocityX +
                                     d.VelocityY * d.VelocityY +
                                     d.VelocityZ * d.VelocityZ);
            return speedMs * 3.6f;
        }
    }
}
