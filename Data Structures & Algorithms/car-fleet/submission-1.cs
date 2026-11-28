public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        
        int n = position.Length;
        var cars = new List<(int position, int speed)>();
        for(int i = 0; i < n; i++){
            cars.Add((position[i], speed[i]));
        }
        cars.Sort((a,b) => b.position.CompareTo(a.position));

        int fleet = 0;
        double previousTimeTaken = 0;

        foreach(var car in cars){
            double time = (double)(target - car.position) / car.speed;

            if(time > previousTimeTaken){
                fleet ++;
                previousTimeTaken = time;
            }
        }
        return fleet;
    }
}
