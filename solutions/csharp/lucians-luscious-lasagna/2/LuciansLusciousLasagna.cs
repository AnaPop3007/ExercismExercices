class Lasagna
{
    
    public int ExpectedMinutesInOven()=>40;
    
    
    // TODO: define the 'ExpectedMinutesInOven()' method

    public int RemainingMinutesInOven(int time)=> this.ExpectedMinutesInOven() - time;
    
    
    // TODO: define the 'RemainingMinutesInOven()' method

    public int PreparationTimeInMinutes(int layers)=>2*layers;
    
    
    // TODO: define the 'PreparationTimeInMinutes()' method

    public int ElapsedTimeInMinutes(int layers, int time)=>this.PreparationTimeInMinutes(layers)+time;
    
    
    // TODO: define the 'ElapsedTimeInMinutes()' method
}
