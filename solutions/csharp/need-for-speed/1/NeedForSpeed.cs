class RemoteControlCar(int _speed, int _batteryDrain, int _batteryPercentage = 100, int _distanceDriven = 0)
{
    public bool BatteryDrained() => _batteryPercentage < _batteryDrain;

    public int DistanceDriven() => _distanceDriven;

    public void Drive()
    {
        if (!BatteryDrained())
        {
            _batteryPercentage -= _batteryDrain;
            _distanceDriven += _speed;
        }
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);

    public int TotalDistanceCanDrive() => (_batteryPercentage / _batteryDrain) * _speed;
}

class RaceTrack(int _distance)
{
    public bool TryFinishTrack(RemoteControlCar car) => car.TotalDistanceCanDrive() >= _distance;
}
