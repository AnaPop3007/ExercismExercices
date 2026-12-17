class Lasagna
{
    
    public int ExpectedMinutesInOven()
    {
        return 40;
    }
    
    // TODO: define the 'ExpectedMinutesInOven()' method

    public int RemainingMinutesInOven(int time)
    {
        return this.ExpectedMinutesInOven() - time;
    }
    
    // TODO: define the 'RemainingMinutesInOven()' method

    public int PreparationTimeInMinutes(int layers)
    {
        return 2*layers;
    }
    
    // TODO: define the 'PreparationTimeInMinutes()' method

    public int ElapsedTimeInMinutes(int layers, int time)
    {
        return this.PreparationTimeInMinutes(layers)+time;
    }
    
    // TODO: define the 'ElapsedTimeInMinutes()' method
}
