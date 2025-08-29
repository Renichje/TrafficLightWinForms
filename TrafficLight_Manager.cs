using System;
using System.Threading;

public enum LightState
{
    Red,
    RedYellow,
    Green,
    GreenBlink,
    Yellow
}

public class TrafficLight_Manager
{
    public int RedTime { get; set; } = 5000;
    public int RedYellowTime { get; set; } = 2000;
    public int GreenTime { get; set; } = 5000;
    public int YellowTime { get; set; } = 2000;

    public LightState Current { get; private set; } = LightState.Red;

    public event Action<LightState>? OnStateChanged;

    private bool _running = false;
    private Thread? _thread;

    public void Start()
    {
        // Работа светофора запускается в отдельном потоке
        if (_running) return; // Защита от запуска второго потока

        _running = true;
        _thread = new Thread(Run); //Запускаем Run в новом потоке чтобы не блокировать интерфейс
        _thread.IsBackground = true; // Защита чтобы поток не жил без WinForm
        _thread.Start();
    }

    public void Stop()
    {
        // Завершает работу потока
        _running = false;
        _thread?.Join(); // дождёмся завершения, чтобы не висели "мертвые" потоки
    }

    private void Run()
    {
        while (_running)
        {
            switch (Current)
            {
                case LightState.Red:
                    OnStateChanged?.Invoke(LightState.Red); // Передает состояние светофора в интерфейс
                    Thread.Sleep(RedTime);
                    Current = LightState.RedYellow; // Переход к следующему состоянию
                    break;

                case LightState.RedYellow:
                    OnStateChanged?.Invoke(LightState.RedYellow);
                    Thread.Sleep(RedYellowTime);
                    Current = LightState.Green;
                    break;

                case LightState.Green:
                    OnStateChanged?.Invoke(LightState.Green);
                    Thread.Sleep(GreenTime);

                    // Моргаем зелёным 3 раза
                    for (int i = 0; i < 3; i++)
                    {
                        OnStateChanged?.Invoke(LightState.GreenBlink); // лампа выключена
                        Thread.Sleep(750);

                        OnStateChanged?.Invoke(LightState.Green); // лампа снова загорается
                        Thread.Sleep(750);
                    }

                    Current = LightState.Yellow;
                    break;

                case LightState.Yellow:
                    OnStateChanged?.Invoke(LightState.Yellow);
                    Thread.Sleep(YellowTime);
                    Current = LightState.Red;
                    break;
            }
        }
    }
}
