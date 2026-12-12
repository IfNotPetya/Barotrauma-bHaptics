using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class DeviceManager
    {
        public enum DeviceType
        {
            Suit,
            LeftSleeve,
            RightSleeve,

            Visor,
            LeftTactosyHands,
            RightTactosyHands,

            LeftTactosyFeet,
            RightTactosyFeet,

            LeftGlove,
            RightGlove
        }

        public static bool IsSuitConnected { get; private set; }
        public static bool IsLeftSleeveConnected { get; private set; }
        public static bool IsRightSleeveConnected { get; private set; }

        public static bool HasConnectedDevices => IsSuitConnected || IsLeftSleeveConnected || IsRightSleeveConnected;

        public static void Refresh()
        {
            if(!ConnectionManager.IsConnected)
            {
                Reset();
                return;
            }

            IsSuitConnected = BhapticsSDK2Wrapper.isbHapticsConnected((int)DeviceType.Suit);
            IsLeftSleeveConnected = BhapticsSDK2Wrapper.isbHapticsConnected((int)DeviceType.LeftSleeve);
            IsRightSleeveConnected = BhapticsSDK2Wrapper.isbHapticsConnected((int)DeviceType.RightSleeve);
        }

        public static void Reset()
        {
            IsSuitConnected = false;
            IsLeftSleeveConnected = false;
            IsRightSleeveConnected = false;
        }
    }
}
