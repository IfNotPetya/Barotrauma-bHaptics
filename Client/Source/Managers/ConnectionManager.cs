using Barotrauma;
using Microsoft.Xna.Framework;
using tact_csharp2;

namespace BarotraumabHaptics.Source.Managers
{
    public static class ConnectionManager
    {
        public enum ConnectionState
        {
            Uninitialized = 0,
            PlayerNotInstalled,
            PlayerNotRunning,
            Disconnected,
            Connected,
            Disposed
        }

        public static event Action<ConnectionState, ConnectionState>? StateChanged;

        public static ConnectionState State { get; private set; } = ConnectionState.Uninitialized;
        public static bool IsConnected => State == ConnectionState.Connected;

        public static void Refresh()
        {
            if (State == ConnectionState.Disposed)
                return;

            try
            {
                if (!BhapticsSDK2Wrapper.isPlayerInstalled())
                {
                    SetState(ConnectionState.PlayerNotInstalled);
                    return;
                }

                if (!BhapticsSDK2Wrapper.isPlayerRunning())
                {
                    SetState(ConnectionState.PlayerNotRunning);
                    return;
                }

                if (!BhapticsSDK2Wrapper.wsIsConnected())
                {
                    SetState(ConnectionState.Disconnected);
                    return;
                }

                SetState(ConnectionState.Connected);
            }
            catch (Exception e)
            {
                SetState(ConnectionState.Disconnected);
                BarotraumabHaptics.DebugConsole.NewMessage($"[bHaptics] Connection check failed: {e.Message}", Color.Red);
            }
        }

        public static void SetState(ConnectionState state)
        {
            if (State == state)
                return;
            ConnectionState prevState = State;
            BarotraumabHaptics.DebugConsole.NewMessage($"[bHaptics] Connection: {State} -> {state}", Color.Blue);
            State = state;
            StateChanged?.Invoke(prevState, state);
        }

        public static void Dispose()
        {
            try
            {
                BhapticsSDK2Wrapper.bHapticsShutdown();
            }
            catch (Exception ex)
            {
                BarotraumabHaptics.DebugConsole.NewMessage($"[bHaptics] Failed to shutdown bHaptics SDK2! Error: {ex.ToString()}", Color.Red);
            }
            finally
            {
                SetState(ConnectionState.Disposed);
            }
        }
    }
}
