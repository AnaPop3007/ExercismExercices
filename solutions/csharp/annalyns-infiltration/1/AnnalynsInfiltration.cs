static class QuestLogic
{
    public static bool CanFastAttack(bool knightIsAwake) =>!knightIsAwake;

    public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)=> knightIsAwake||archerIsAwake||prisonerIsAwake==true?true:false;
    public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)=> archerIsAwake==false&&prisonerIsAwake==true?true:false;

    public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
    {
        if(petDogIsPresent==true&&archerIsAwake==false) return true;
        else if(QuestLogic.CanSignalPrisoner(archerIsAwake,prisonerIsAwake)==true&&knightIsAwake==false) return true;
         
         return false;
    }
    
}
