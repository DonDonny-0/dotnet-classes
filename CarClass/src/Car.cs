namespace CarClass.src
{
    public class Car(string make, string model, string registration, int year, int currentValue) 
    {
        private string Make { get; set; } = make;
        private string Model { get; set; } = model;
        private string Registration { get; set; } = registration;
        private int Year { get; set; } = year;
        private int CurrentValue { get; set; } = currentValue;

        public int GetCurrentValue()
        {
            return CurrentValue;
        }

        public int GetYear()
        {
            return Year;
        }

        public override string ToString()
        {
            return $"About This Car:\n\nMake: {Make}\nModel: {Model}\nRegistration: {Registration}\nYear of registration: {Year}\nCurrent Value: £{CurrentValue}";
        }
    }   
}
